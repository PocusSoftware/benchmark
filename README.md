# FiveM Enhanced Runtime Benchmarks

Benchmarks to compare the performance of different scripting runtimes in FiveM
Enhanced, similar to [AvarianKnight/cfx-runtime-benchmarks].

## Results

Ran with the following specs:

- CPU: `Intel Core i7-12700F`
- GPU: `NVIDIA GeForce RTX 2080`
- RAM: `64 GB 4800Mhz DDR5`
- Server build: `139`
- Client build: `138`

### Resource Monitor Overhead

> [!NOTE]
> This does not necessarily indicate the performance of a runtime!

This is the overhead that a runtime may show in the resource monitor when not
actively running any code.

| Lua 5.4 | Node.js 26 | .NET 10.0 |
|---------|------------|-----------|
| 0.00ms | 0.01ms | 0.02ms |

### Client Benchmarks

#### Iterations: `1,000,000`

| Test | Lua 5.4 | Node.js 26 | .NET 10.0 |
|------|---------|------------|-----------|
| Game Natives: Void Return Type | 330.22ms | 249.55ms | 274.99ms |
| Game Natives: Number Return Type | 272.01ms | 91.21ms | 131.03ms |
| Game Natives: String Return Type | 542.23ms | 309.23ms | 358.83ms |
| Game Natives: Vector Return Type | 366.69ms | 195.46ms | 228.59ms |
| Cfx Natives: Void Return Type | 265.59ms | 10.50ms | 18.681ms |
| Cfx Natives: Number Return Type | 244.83ms | 22.95ms | 36.34ms |
| Cfx Natives: String Return Type | 260.41ms | 52.07ms | 42.54ms |
| String Concatenation (Simple) | 21.64s | 47.79ms | 143.91s |
| String Concatenation (Optimized) | 23.49ms | 20.53ms | 1.72ms |
| Vector2 Math | 12.52ms | 1.27ms | 0.23ms |
| Vector3 Math | 15.66ms | 0.27ms | 0.22ms |

#### Iterations: `10,000`

| Test | Lua 5.4 | Node.js 26 | .NET 10.0 |
|------|---------|------------|-----------|
| Game Natives: Void Return Type | 3.24ms | 2.59ms | 3.32ms |
| Game Natives: Number Return Type | 2.63ms | 1.10ms | 1.41ms |
| Game Natives: String Return Type | 5.27ms | 3.60ms | 4.09ms |
| Game Natives: Vector Return Type | 3.85ms | 2.12ms | 2.58ms |
| Cfx Natives: Void Return Type | 2.28ms | 0.12ms | 0.19ms |
| Cfx Natives: Number Return Type | 2.43ms | 0.21ms | 0.37ms |
| Cfx Natives: String Return Type | 2.70ms | 0.47ms | 0.41ms |
| String Concatenation (Simple) | 1.82ms | 0.08ms | 4.65ms |
| String Concatenation (Optimized) | 0.2ms | 0.07ms | 0.02ms |
| Vector2 Math | 0.11ms | 0.07ms | 0.002ms |
| Vector3 Math | 0.16ms | 0.19ms | 0.002ms |

### Server Benchmarks

#### Iterations: `1,000,000`

| Test | Lua 5.4 | Node.js 26 | .NET 10.0 |
|------|---------|------------|-----------|
| Cfx Natives: Void Return Type | 125.25ms | 14.46ms | 18.53ms |
| Cfx Natives: Number Return Type | 162.09ms | 21.72ms | 33.58ms |
| Cfx Natives: String Return Type | 192.93ms | 44.68ms | 43.98ms |
| String Concatenation (Simple) | 21.14s | 29.63ms | 239.89s |
| String Concatenation (Optimized) | 22.66ms | 12.44ms | 4.28ms |
| Vector2 Math | 12.41ms | 1.93ms | 0.52ms |
| Vector3 Math | 15.65ms | 1.43ms | 0.37ms |

#### Iterations: `10,000`

| Test | Lua 5.4 | Node.js 26 | .NET 10.0 |
|------|---------|------------|-----------|
| Cfx Natives: Void Return Type | 1.19ms | 0.09ms | 0.18ms |
| Cfx Natives: Number Return Type | 1.57ms | 0.24ms | 0.34ms |
| Cfx Natives: String Return Type | 1.59ms | 0.40ms | 0.40ms |
| String Concatenation (Simple) | 2.75ms | 0.03ms | 307.92ms |
| String Concatenation (Optimized) | 0.25ms | 0.08ms | 0.02ms |
| Vector2 Math | 0.12ms | 0.003ms | 0.002ms |
| Vector3 Math | 0.14ms | 0.008ms | 0.002ms |

## Running

By default the benchmark runs `1,000,000` iterations. To configure this, use
`setr benchmark_iterationCount <count>`.

### Server Benchmarks

To run benchmarks on the server, in the server console:

1. Run `profiler record 500`.
2. Run `benchmark_server`.
3. Wait for the profiler to finish.
4. Run `profiler view`.

### Client Benchmarks

To run benchmarks on the client, in the client console:

1. Run `profiler record 500`.
2. Run `benchmark_client`.
3. Wait for the profiler to finish.
4. Run `profiler view`.

[avarianknight/cfx-runtime-benchmarks]: https://github.com/AvarianKnight/cfx-runtime-benchmarks
