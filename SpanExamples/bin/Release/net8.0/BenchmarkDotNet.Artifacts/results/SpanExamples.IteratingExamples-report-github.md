```

BenchmarkDotNet v0.13.12, Windows 11 (10.0.26100.6584)
AMD Ryzen 7 5800H with Radeon Graphics, 1 CPU, 16 logical and 8 physical cores
.NET SDK 8.0.303
  [Host]     : .NET 8.0.7 (8.0.724.31311), X64 RyuJIT AVX2
  DefaultJob : .NET 8.0.7 (8.0.724.31311), X64 RyuJIT AVX2


```
| Method          | _count | Mean        | Error     | StdDev     | Allocated |
|---------------- |------- |------------:|----------:|-----------:|----------:|
| **ForIterator**     | **100**    |    **43.56 ns** |  **0.563 ns** |   **0.499 ns** |         **-** |
| ForeachIterator | 100    |    52.90 ns |  0.407 ns |   0.381 ns |         - |
| SpanIterator    | 100    |    27.94 ns |  0.159 ns |   0.149 ns |         - |
| **ForIterator**     | **1000**   |   **370.86 ns** |  **1.949 ns** |   **1.823 ns** |         **-** |
| ForeachIterator | 1000   |   486.49 ns |  4.244 ns |   3.763 ns |         - |
| SpanIterator    | 1000   |   238.72 ns |  2.227 ns |   1.975 ns |         - |
| **ForIterator**     | **10000**  | **3,631.46 ns** | **42.914 ns** |  **38.042 ns** |         **-** |
| ForeachIterator | 10000  | 3,289.02 ns | 57.810 ns |  51.247 ns |         - |
| SpanIterator    | 10000  | 2,775.58 ns | 82.135 ns | 230.316 ns |         - |
