# Orienteering Heuristics

A C# Windows Forms application for comparing four greedy approaches to the single-route Orienteering Problem. The objective is to collect as much score as possible by visiting a subset of points within a Euclidean travel budget.

Final project for **Design & Analysis of Algorithms**, Shiraz University, second semester of 2022–23.

## Run locally

On Windows, install a [.NET SDK](https://dotnet.microsoft.com/en-us/download/dotnet) that supports the target framework in the desktop project file. From the repository root, run the following command.

```powershell
dotnet run --project src/Orienteering/Orienteering.csproj
```

Select **Load** to open the included sample, then select **Run** for any method. Each result shows the total score, route distance, solver runtime, and 1-based point IDs. To use your own instance, enter its path in **Instance file**.

## Algorithms

Each method starts at point 1 and adds one unvisited point at a time. A point is eligible when the next leg fits within the remaining budget.

| Method | Selection rule | Worst-case time |
| --- | --- | --- |
| Score per distance | Pick the eligible point with the largest score-to-distance ratio. Zero-length legs use a small positive distance. | `O(n²)` |
| Nearest point | Pick the closest eligible point. | `O(n²)` |
| Nearest with quarter-mean threshold | Sort eligible points by distance and pick the first with a score at least one quarter of the mean score. | `O(n² log n)` |
| Nearest with mean minus standard deviation threshold | Sort eligible points by distance and pick the first with a score at least the mean minus the population standard deviation. | `O(n² log n)` |

Here, `n` is the number of input points. Each method uses `O(n)` auxiliary space. The score thresholds are computed across all input points.

**Scope.** The assignment specifies point 2 as the destination. The original methods treat it as an ordinary candidate and stop when their selection rule yields no further move. They produce budget-limited routes with an unrestricted endpoint and offer no optimality guarantee.

## Instance format

The first line contains the travel budget and path count. Use `1` for the path count. Each remaining row contains `x y score`. Separate fields with spaces or tabs, and use a decimal point for fractional values. Point IDs follow row order after the header.

## Course benchmarks

The 53 distinct instances supplied with the Shiraz University assignment are reproduced with permission. The files retain their original names and contents.

| Instance family | Course distribution file | Instances |
| --- | --- | ---: |
| [Tsiligirides problem 1](benchmarks/tsiligirides-1) | `Tsiligirides 1.zip` | 18 |
| [Tsiligirides problem 3](benchmarks/tsiligirides-3) | `Tsiligirides 3.zip` | 20 |
| [Set 64-1](benchmarks/set-64-1) | `set_64_1.zip` | 14 |
| [Set 66-1](benchmarks/set-66-1) | `set_66_1_050.txt` | 1 |

The archived desktop build's `T1.txt` contains the same budget and points as [Tsiligirides problem 1, budget 5](benchmarks/tsiligirides-1/tsiligirides_problem_1_budget_05.txt).

Install a .NET SDK that supports the target framework in the benchmark runner's project file. From the repository root, run all four methods with the following command.

```text
dotnet run --project src/Orienteering.Benchmarks --configuration Release -- benchmarks
```

The runner writes CSV to standard output with 212 result rows, one per method and instance. Each row includes the budget, score, distance and route as space-separated point IDs. The runner uses the same parser and solvers as the Windows app and runs without the desktop interface.

## Sample results

The included [sample instance](examples/sample-route.txt) has nine points and a travel budget of 16.

| Method | Score | Distance |
| --- | ---: | ---: |
| Score per distance | 41 | 15.1270 |
| Nearest point | 43 | 12.1290 |
| Nearest with quarter-mean threshold | 43 | 11.0486 |
| Nearest with mean minus standard deviation threshold | 36 | 12.9508 |

On this instance, the quarter-mean method matches the highest score and covers the shortest distance.

<details>
<summary>Windows application preview</summary>

![Four heuristics displayed side by side after running the included sample](docs/windows-app.png)

</details>

## Contributors

- **Shahin Kohzadpour** implemented the application code and all four algorithms.
- **Behbod SorayaNeshan** designed and prepared the original Windows Forms interface.
