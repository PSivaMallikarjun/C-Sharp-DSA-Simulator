using System.Diagnostics;
using TorchSharp;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;

namespace AlgoWeave.DsaSimulator.Services;

public sealed record TransformerMetrics(
    int TrainingExamples,
    int ValidationExamples,
    int TestExamples,
    double TrainingLoss,
    double ValidationLoss,
    double TestLoss,
    double TestPerplexity,
    double UnigramBaselinePerplexity,
    long ParameterCount,
    double TrainingSeconds);

public sealed class AlgoWeaveMiniTransformer : Module<Tensor, Tensor, Tensor>
{
    public const int VocabularySize = 128;
    public const int MaximumContext = 96;
    private const int EmbeddingSize = 48;

    private readonly TorchSharp.Modules.Embedding tokenEmbedding;
    private readonly TorchSharp.Modules.Embedding positionEmbedding;
    private readonly TorchSharp.Modules.TransformerEncoder transformer;
    private readonly TorchSharp.Modules.Linear decoder;

    public AlgoWeaveMiniTransformer() : base("AlgoWeaveMini")
    {
        tokenEmbedding = Embedding(VocabularySize, EmbeddingSize);
        positionEmbedding = Embedding(MaximumContext, EmbeddingSize);
        var encoderLayer = TransformerEncoderLayer(EmbeddingSize, 4, 96, dropout: 0.1);
        transformer = TransformerEncoder(encoderLayer, 1);
        decoder = Linear(EmbeddingSize, VocabularySize);
        RegisterComponents();
    }

    public override Tensor forward(Tensor tokens, Tensor mask)
    {
        using var positions = torch.arange(0, tokens.shape[0], 1, dtype: ScalarType.Int64).unsqueeze(1);
        using var tokenVectors = tokenEmbedding.forward(tokens);
        using var positionVectors = positionEmbedding.forward(positions);
        using var hidden = tokenVectors + positionVectors;
        using var encoded = transformer.call(hidden, mask);
        return decoder.forward(encoded);
    }

    public static Tensor CreateCausalMask(long size)
    {
        using var mask = torch.ones(new long[] { size, size }).triu(1);
        using var floatMask = mask.to_type(ScalarType.Float32);
        using var allowedPositions = mask == 0;
        using var blockedPositions = mask == 1;
        using var blocked = floatMask.masked_fill(blockedPositions, float.NegativeInfinity);
        return blocked.masked_fill(allowedPositions, 0.0f);
    }
}

public sealed class AlgoWeaveMiniGpt : IDisposable
{
    public const string ModelName = "AlgoWeave-DSA Mini";
    private const int ContextLength = 64;
    private const int BatchSize = 8;
    private const int Epochs = 12;

    private readonly SemaphoreSlim trainingLock = new(1, 1);
    private readonly SemaphoreSlim inferenceLock = new(1, 1);
    private AlgoWeaveMiniTransformer? model;
    private TransformerMetrics? metrics;

    public bool IsTrained => model is not null;
    public TransformerMetrics? Metrics => metrics;

    public async Task<TransformerMetrics> TrainAsync(CancellationToken cancellationToken = default)
    {
        await trainingLock.WaitAsync(cancellationToken);
        try
        {
            if (model is not null && metrics is not null) return metrics;
            var result = await Task.Run(TrainModel, cancellationToken);
            model = result.Model;
            metrics = result.Metrics;
            return result.Metrics;
        }
        finally
        {
            trainingLock.Release();
        }
    }

    public async Task<string> GenerateAsync(string question, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Enter a DSA question before generating a model hint.", nameof(question));

        await trainingLock.WaitAsync(cancellationToken);
        AlgoWeaveMiniTransformer trainedModel;
        try
        {
            trainedModel = model ?? throw new InvalidOperationException("Train AlgoWeave first to generate a model hint.");
        }
        finally
        {
            trainingLock.Release();
        }

        await inferenceLock.WaitAsync(cancellationToken);
        try
        {
            return await Task.Run(() => GenerateText(trainedModel, question), cancellationToken);
        }
        finally
        {
            inferenceLock.Release();
        }
    }

    private static (AlgoWeaveMiniTransformer Model, TransformerMetrics Metrics) TrainModel()
    {
        torch.random.manual_seed(23);
        var split = SplitExamples(DsaCorpus.Examples);
        var trainingWindows = CreateWindows(split.Training);
        var validationWindows = CreateWindows(split.Validation);
        var testWindows = CreateWindows(split.Test);
        if (trainingWindows.Count == 0 || validationWindows.Count == 0 || testWindows.Count == 0)
            throw new InvalidOperationException("The built-in corpus needs enough examples for train, validation, and test splits.");

        var trainingTokens = split.Training.SelectMany(example => Encode(ToCorpusText(example))).ToArray();
        var model = new AlgoWeaveMiniTransformer();
        try
        {
            using var criterion = CrossEntropyLoss();
            using var optimizer = torch.optim.AdamW(model.parameters(), lr: 0.002);
            var random = new Random(23);
            var timer = Stopwatch.StartNew();
            var finalTrainingLoss = 0.0;

            for (var epoch = 0; epoch < Epochs; epoch++)
            {
                model.train();
                var epochLoss = 0.0;
                var batchCount = 0;
                var shuffledWindows = trainingWindows.OrderBy(_ => random.Next()).ToArray();

                foreach (var batch in shuffledWindows.Chunk(BatchSize))
                {
                    using var scope = torch.NewDisposeScope();
                    var (inputs, targets) = CreateBatch(batch);
                    using var inputTensor = torch.tensor(inputs, dtype: ScalarType.Int64).reshape(ContextLength, batch.Length);
                    using var targetTensor = torch.tensor(targets, dtype: ScalarType.Int64);
                    using var mask = AlgoWeaveMiniTransformer.CreateCausalMask(ContextLength);
                    using var logits = model.forward(inputTensor, mask);
                    using var flattenedLogits = logits.reshape(-1, AlgoWeaveMiniTransformer.VocabularySize);
                    using var loss = criterion.forward(flattenedLogits, targetTensor);

                    optimizer.zero_grad();
                    loss.backward();
                    torch.nn.utils.clip_grad_norm_(model.parameters(), 1.0);
                    optimizer.step();

                    epochLoss += loss.item<float>();
                    batchCount++;
                }

                finalTrainingLoss = epochLoss / Math.Max(1, batchCount);
            }

            timer.Stop();
            model.eval();
            var validationLoss = Evaluate(model, validationWindows);
            var testLoss = Evaluate(model, testWindows);
            var baselinePerplexity = CalculateUnigramPerplexity(trainingTokens, testWindows);
            var parameterCount = model.parameters().Sum(parameter => parameter.numel());
            var resultMetrics = new TransformerMetrics(
                split.Training.Count,
                split.Validation.Count,
                split.Test.Count,
                finalTrainingLoss,
                validationLoss,
                testLoss,
                Math.Exp(Math.Min(testLoss, 20)),
                baselinePerplexity,
                parameterCount,
                timer.Elapsed.TotalSeconds);

            return (model, resultMetrics);
        }
        catch
        {
            model.Dispose();
            throw;
        }
    }

    private static (List<DsaExample> Training, List<DsaExample> Validation, List<DsaExample> Test)
        SplitExamples(IReadOnlyList<DsaExample> examples)
    {
        if (examples.Any(example => string.IsNullOrWhiteSpace(example.Question) || string.IsNullOrWhiteSpace(example.Answer)))
            throw new InvalidDataException("The DSA training corpus contains an empty question or answer.");

        var random = new Random(23);
        var shuffled = examples.OrderBy(_ => random.Next()).ToList();
        var trainingCount = (int)(shuffled.Count * 0.7);
        var validationCount = (int)(shuffled.Count * 0.15);
        return (
            shuffled.Take(trainingCount).ToList(),
            shuffled.Skip(trainingCount).Take(validationCount).ToList(),
            shuffled.Skip(trainingCount + validationCount).ToList());
    }

    private static List<long[]> CreateWindows(IEnumerable<DsaExample> examples)
    {
        var windows = new List<long[]>();
        foreach (var example in examples)
        {
            var tokens = Encode(ToCorpusText(example)).ToArray();
            for (var start = 0; start + ContextLength < tokens.Length; start += ContextLength / 2)
            {
                windows.Add(tokens.Skip(start).Take(ContextLength + 1).ToArray());
            }
        }

        return windows;
    }

    private static (long[] Inputs, long[] Targets) CreateBatch(IReadOnlyList<long[]> batch)
    {
        var inputs = new long[ContextLength * batch.Count];
        var targets = new long[ContextLength * batch.Count];
        for (var batchIndex = 0; batchIndex < batch.Count; batchIndex++)
        {
            for (var position = 0; position < ContextLength; position++)
            {
                var offset = position * batch.Count + batchIndex;
                inputs[offset] = batch[batchIndex][position];
                targets[offset] = batch[batchIndex][position + 1];
            }
        }

        return (inputs, targets);
    }

    private static double Evaluate(AlgoWeaveMiniTransformer model, IReadOnlyList<long[]> windows)
    {
        using var criterion = CrossEntropyLoss();
        using var noGrad = torch.no_grad();
        var totalLoss = 0.0;
        var totalTokens = 0;
        foreach (var batch in windows.Chunk(BatchSize))
        {
            using var scope = torch.NewDisposeScope();
            var (inputs, targets) = CreateBatch(batch);
            using var inputTensor = torch.tensor(inputs, dtype: ScalarType.Int64).reshape(ContextLength, batch.Length);
            using var targetTensor = torch.tensor(targets, dtype: ScalarType.Int64);
            using var mask = AlgoWeaveMiniTransformer.CreateCausalMask(ContextLength);
            using var logits = model.forward(inputTensor, mask);
            using var flattenedLogits = logits.reshape(-1, AlgoWeaveMiniTransformer.VocabularySize);
            using var loss = criterion.forward(flattenedLogits, targetTensor);
            totalLoss += loss.item<float>() * targets.Length;
            totalTokens += targets.Length;
        }

        return totalTokens == 0 ? double.PositiveInfinity : totalLoss / totalTokens;
    }

    private static double CalculateUnigramPerplexity(IReadOnlyList<long> trainingTokens, IReadOnlyList<long[]> testWindows)
    {
        var counts = new int[AlgoWeaveMiniTransformer.VocabularySize];
        foreach (var token in trainingTokens) counts[(int)token]++;
        var denominator = trainingTokens.Count + AlgoWeaveMiniTransformer.VocabularySize;
        var negativeLogLikelihood = 0.0;
        var count = 0;
        foreach (var token in testWindows.SelectMany(window => window.Skip(1)))
        {
            negativeLogLikelihood -= Math.Log((counts[(int)token] + 1.0) / denominator);
            count++;
        }

        return count == 0 ? double.PositiveInfinity : Math.Exp(negativeLogLikelihood / count);
    }

    private static string GenerateText(AlgoWeaveMiniTransformer model, string question)
    {
        model.eval();
        using var scope = torch.NewDisposeScope();
        using var noGrad = torch.no_grad();
        var prompt = $"Q: {question.Trim()}\nA:";
        var tokens = Encode(prompt).TakeLast(AlgoWeaveMiniTransformer.MaximumContext).ToList();
        var answer = new System.Text.StringBuilder();

        for (var generated = 0; generated < 240; generated++)
        {
            var context = tokens.TakeLast(AlgoWeaveMiniTransformer.MaximumContext).ToArray();
            using var input = torch.tensor(context, dtype: ScalarType.Int64).reshape(context.Length, 1);
            using var mask = AlgoWeaveMiniTransformer.CreateCausalMask(context.Length);
            using var logits = model.forward(input, mask);
            using var lastPosition = logits.select(0, logits.shape[0] - 1);
            using var nextTokenScores = lastPosition.select(0, 0);
            using var nextToken = nextTokenScores.argmax(0);
            var token = nextToken.item<long>();
            if (token == '\n') break;
            tokens.Add(token);
            answer.Append((char)token);
        }

        return answer.ToString().Trim();
    }

    private static string ToCorpusText(DsaExample example) => $"Q: {example.Question}\nA: {example.Answer}\n\n";

    private static IEnumerable<long> Encode(string text) =>
        text.Select(character => character <= 127 ? (long)character : '?');

    public void Dispose()
    {
        model?.Dispose();
        trainingLock.Dispose();
        inferenceLock.Dispose();
    }
}
