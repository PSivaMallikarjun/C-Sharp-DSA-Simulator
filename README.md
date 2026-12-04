# AlgoWeave-DSA Mini

An educational C# Blazor app for exploring deterministic data-structure and algorithm examples alongside a tiny, experimental character-level transformer.

## Run locally

Requirements: .NET 10 SDK.

```powershell
dotnet run --project src\AlgoWeave.DsaSimulator\AlgoWeave.DsaSimulator.csproj
```

Open the local URL printed by ASP.NET Core. The app needs no account, API key, or external model service.

## What is included

The deterministic workbench runs examples for Two Sum, array reversal, binary search, quick sort, maximum subarray, balanced brackets, tree inorder traversal, breadth-first search, Fibonacci, coin change, and longest common subsequence. Each example accepts input, validates it, reports the result, and explains the main step and complexity.

`AlgoWeave-DSA Mini` is a small causal Transformer trained on an authored set of DSA question-and-answer examples. Training is started manually, runs in the app process, and keeps weights in memory only. The UI reports training, validation, and held-out test losses, test perplexity, a train-only unigram baseline, parameter count, and elapsed training time. Examples are split before token windows are made to reduce train/test leakage.

## Limitations

This is an educational experiment, not a general-purpose GPT model. Its small synthetic corpus and character-level vocabulary mean generated hints can be inaccurate, repetitive, or incomplete. Model-generated content is not verified; use the deterministic workbench and inspect code before relying on any answer. Do not use the generated text for production or correctness-critical decisions.

The transformer uses TorchSharp CPU operations. Its trained weights are not persisted, so restarting the app requires training again.
