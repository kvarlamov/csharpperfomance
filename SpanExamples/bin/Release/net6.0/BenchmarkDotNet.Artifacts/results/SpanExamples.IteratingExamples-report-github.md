```

BenchmarkDotNet v0.13.12, Windows 11 (10.0.22631.3296/23H2/2023Update/SunValley3)
AMD Ryzen 7 5800H with Radeon Graphics, 1 CPU, 16 logical and 8 physical cores
.NET SDK 6.0.301
  [Host]     : .NET 6.0.6 (6.0.622.26707), X64 RyuJIT AVX2
  DefaultJob : .NET 6.0.6 (6.0.622.26707), X64 RyuJIT AVX2


```
| Method          | _count | Mean        | Error     | StdDev    | Allocated |
|---------------- |------- |------------:|----------:|----------:|----------:|
| **ForIterator**     | **100**    |    **41.69 ns** |  **0.355 ns** |  **0.296 ns** |         **-** |
| ForeachIterator | 100    |    74.89 ns |  0.061 ns |  0.057 ns |         - |
| SpanIterator    | 100    |    27.77 ns |  0.110 ns |  0.103 ns |         - |
| **ForIterator**     | **1000**   |   **353.16 ns** |  **0.994 ns** |  **0.882 ns** |         **-** |
| ForeachIterator | 1000   |   696.47 ns |  0.811 ns |  0.719 ns |         - |
| SpanIterator    | 1000   |   233.57 ns |  1.230 ns |  1.027 ns |         - |
| **ForIterator**     | **10000**  | **3,500.43 ns** | **23.929 ns** | **22.383 ns** |         **-** |
| ForeachIterator | 10000  | 6,923.93 ns | 14.747 ns | 13.073 ns |         - |
| SpanIterator    | 10000  | 2,351.68 ns | 46.411 ns | 47.661 ns |         - |
