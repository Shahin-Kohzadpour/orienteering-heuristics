# Orienteering Heuristics

A C# Windows Forms application for comparing four greedy approaches to the single-route Orienteering Problem. The objective is to collect as much score as possible by visiting a subset of points within a Euclidean travel budget.

Final project for **Design & Analysis of Algorithms**, Shiraz University, second semester of 2022–23.

[Original assignment brief (PDF)](docs/assignment.pdf)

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

<a name="course-benchmarks"></a>

## Course benchmark results

Across 53 course instances, **score per distance** placed first on 37 instances, including 28 outright wins.

- [Performance analysis and ranking](docs/benchmark-analysis.md)
- [All 212 results and reproduction instructions](docs/benchmark-results.md)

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
