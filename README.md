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

## Course benchmark results

Expand a family to see every result. Distances are rounded to four decimal places. Routes list the 1-based point IDs in visit order.

<details>
<summary>Tsiligirides problem 1 (18 instances)</summary>

| Budget | Method | Score | Distance | Route |
| ---: | --- | ---: | ---: | --- |
| 5 | Score per distance | 15 | 4.7570 | 1 → 29 → 19 |
| 5 | Nearest point | 5 | 2.8711 | 1 → 2 → 19 |
| 5 | Nearest with quarter-mean threshold | 15 | 4.7570 | 1 → 29 → 19 |
| 5 | Nearest with mean minus standard deviation threshold | 10 | 1.7889 | 1 → 29 |
| 10 | Score per distance | 30 | 8.3602 | 1 → 29 → 18 → 30 |
| 10 | Nearest point | 25 | 9.7686 | 1 → 2 → 19 → 29 → 18 |
| 10 | Nearest with quarter-mean threshold | 25 | 9.8606 | 1 → 29 → 19 → 7 → 8 |
| 10 | Nearest with mean minus standard deviation threshold | 30 | 8.3602 | 1 → 29 → 18 → 30 |
| 15 | Score per distance | 35 | 14.2296 | 1 → 29 → 18 → 30 → 19 |
| 15 | Nearest point | 35 | 12.4106 | 1 → 2 → 19 → 29 → 18 → 30 |
| 15 | Nearest with quarter-mean threshold | 45 | 14.4778 | 1 → 29 → 19 → 7 → 8 → 4 → 3 |
| 15 | Nearest with mean minus standard deviation threshold | 30 | 8.3602 | 1 → 29 → 18 → 30 |
| 20 | Score per distance | 60 | 18.5666 | 1 → 29 → 18 → 30 → 17 → 16 |
| 20 | Nearest point | 50 | 19.0814 | 1 → 2 → 19 → 29 → 18 → 30 → 17 |
| 20 | Nearest with quarter-mean threshold | 55 | 18.3654 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 |
| 20 | Nearest with mean minus standard deviation threshold | 60 | 18.5666 | 1 → 29 → 18 → 30 → 17 → 16 |
| 25 | Score per distance | 70 | 21.6194 | 1 → 29 → 18 → 30 → 17 → 16 → 15 |
| 25 | Nearest point | 65 | 22.6170 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 |
| 25 | Nearest with quarter-mean threshold | 85 | 24.0167 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 |
| 25 | Nearest with mean minus standard deviation threshold | 70 | 21.6194 | 1 → 29 → 18 → 30 → 17 → 16 → 15 |
| 30 | Score per distance | 90 | 28.5320 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 |
| 30 | Nearest point | 75 | 25.6698 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 |
| 30 | Nearest with quarter-mean threshold | 105 | 29.3484 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 |
| 30 | Nearest with mean minus standard deviation threshold | 90 | 28.5320 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 |
| 35 | Score per distance | 110 | 34.8506 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 |
| 35 | Nearest point | 100 | 34.8385 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 |
| 35 | Nearest with quarter-mean threshold | 125 | 33.6308 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 |
| 35 | Nearest with mean minus standard deviation threshold | 110 | 34.8506 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 |
| 40 | Score per distance | 120 | 39.0099 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 |
| 40 | Nearest point | 115 | 38.2421 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 |
| 40 | Nearest with quarter-mean threshold | 160 | 39.7973 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 |
| 40 | Nearest with mean minus standard deviation threshold | 120 | 39.0099 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 |
| 46 | Score per distance | 150 | 44.1498 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 |
| 46 | Nearest point | 135 | 44.7468 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 |
| 46 | Nearest with quarter-mean threshold | 190 | 45.7185 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 |
| 46 | Nearest with mean minus standard deviation threshold | 150 | 44.1498 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 |
| 50 | Score per distance | 170 | 48.2648 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 |
| 50 | Nearest point | 155 | 47.8487 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 |
| 50 | Nearest with quarter-mean threshold | 190 | 45.7185 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 |
| 50 | Nearest with mean minus standard deviation threshold | 170 | 48.2648 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 |
| 55 | Score per distance | 200 | 54.1860 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 |
| 55 | Nearest point | 180 | 54.1742 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 |
| 55 | Nearest with quarter-mean threshold | 200 | 54.8448 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 |
| 55 | Nearest with mean minus standard deviation threshold | 200 | 54.1860 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 |
| 60 | Score per distance | 200 | 54.1860 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 |
| 60 | Nearest point | 195 | 58.2319 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 |
| 60 | Nearest with quarter-mean threshold | 200 | 54.8448 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 |
| 60 | Nearest with mean minus standard deviation threshold | 200 | 54.1860 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 |
| 65 | Score per distance | 235 | 64.1597 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 |
| 65 | Nearest point | 230 | 64.4068 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 |
| 65 | Nearest with quarter-mean threshold | 210 | 62.6762 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 → 30 |
| 65 | Nearest with mean minus standard deviation threshold | 235 | 64.1597 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 |
| 70 | Score per distance | 245 | 67.4358 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 21 → 20 |
| 70 | Nearest point | 255 | 68.4875 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 |
| 70 | Nearest with quarter-mean threshold | 235 | 69.9936 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 → 30 → 18 → 16 |
| 70 | Nearest with mean minus standard deviation threshold | 245 | 68.1447 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 31 |
| 73 | Score per distance | 255 | 72.6512 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 21 → 20 → 10 → 9 |
| 73 | Nearest point | 270 | 72.1000 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 |
| 73 | Nearest with quarter-mean threshold | 235 | 69.9936 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 → 30 → 18 → 16 |
| 73 | Nearest with mean minus standard deviation threshold | 245 | 68.1447 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 31 |
| 75 | Score per distance | 255 | 73.8685 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 21 → 20 → 31 |
| 75 | Nearest point | 270 | 72.1000 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 |
| 75 | Nearest with quarter-mean threshold | 245 | 73.0465 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 → 30 → 18 → 16 → 15 |
| 75 | Nearest with mean minus standard deviation threshold | 245 | 68.1447 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 31 |
| 80 | Score per distance | 255 | 73.8685 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 21 → 20 → 31 |
| 80 | Nearest point | 270 | 72.1000 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 |
| 80 | Nearest with quarter-mean threshold | 265 | 79.9591 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 → 30 → 18 → 16 → 15 → 5 → 6 |
| 80 | Nearest with mean minus standard deviation threshold | 245 | 68.1447 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 31 |
| 85 | Score per distance | 260 | 83.3480 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 21 → 20 → 31 → 19 |
| 85 | Nearest point | 280 | 81.2263 | 1 → 2 → 19 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 |
| 85 | Nearest with quarter-mean threshold | 270 | 84.3975 | 1 → 29 → 19 → 7 → 8 → 4 → 3 → 9 → 10 → 11 → 12 → 13 → 22 → 21 → 20 → 28 → 32 → 27 → 23 → 24 → 26 → 25 → 31 → 30 → 18 → 16 → 15 → 5 → 6 → 14 |
| 85 | Nearest with mean minus standard deviation threshold | 245 | 68.1447 | 1 → 29 → 18 → 30 → 17 → 16 → 15 → 5 → 6 → 4 → 3 → 11 → 12 → 13 → 22 → 23 → 24 → 26 → 25 → 27 → 32 → 28 → 31 |

</details>

<details>
<summary>Tsiligirides problem 3 (20 instances)</summary>

| Budget | Method | Score | Distance | Route |
| ---: | --- | ---: | ---: | --- |
| 15 | Score per distance | 190 | 13.2413 | 1 → 23 → 8 → 6 → 15 → 5 → 21 |
| 15 | Nearest point | 130 | 13.4980 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 |
| 15 | Nearest with quarter-mean threshold | 150 | 14.0248 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 |
| 15 | Nearest with mean minus standard deviation threshold | 180 | 14.3021 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 |
| 20 | Score per distance | 270 | 19.2348 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 |
| 20 | Nearest point | 190 | 19.8377 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 |
| 20 | Nearest with quarter-mean threshold | 190 | 18.6615 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 |
| 20 | Nearest with mean minus standard deviation threshold | 220 | 18.3072 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 |
| 25 | Score per distance | 310 | 22.1759 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 |
| 25 | Nearest point | 220 | 22.3377 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 |
| 25 | Nearest with quarter-mean threshold | 240 | 24.2485 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 |
| 25 | Nearest with mean minus standard deviation threshold | 270 | 23.1417 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 |
| 30 | Score per distance | 360 | 28.1666 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 |
| 30 | Nearest point | 250 | 27.6919 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 |
| 30 | Nearest with quarter-mean threshold | 260 | 28.8352 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 |
| 30 | Nearest with mean minus standard deviation threshold | 310 | 29.0748 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 |
| 35 | Score per distance | 420 | 34.5318 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 |
| 35 | Nearest point | 280 | 34.8879 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 |
| 35 | Nearest with quarter-mean threshold | 280 | 33.7116 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 |
| 35 | Nearest with mean minus standard deviation threshold | 340 | 33.5043 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 |
| 40 | Score per distance | 470 | 39.3663 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 |
| 40 | Nearest point | 310 | 39.3173 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 |
| 40 | Nearest with quarter-mean threshold | 310 | 38.1411 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 |
| 40 | Nearest with mean minus standard deviation threshold | 370 | 38.5053 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 |
| 45 | Score per distance | 500 | 44.7205 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 |
| 45 | Nearest point | 340 | 44.3183 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 |
| 45 | Nearest with quarter-mean threshold | 340 | 43.1421 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 |
| 45 | Nearest with mean minus standard deviation threshold | 400 | 41.7855 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 |
| 50 | Score per distance | 540 | 49.7289 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 |
| 50 | Nearest point | 370 | 47.5986 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 |
| 50 | Nearest with quarter-mean threshold | 370 | 46.4223 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 |
| 50 | Nearest with mean minus standard deviation threshold | 440 | 48.9544 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 |
| 55 | Score per distance | 570 | 54.7299 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 |
| 55 | Nearest point | 380 | 52.5230 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 |
| 55 | Nearest with quarter-mean threshold | 380 | 51.3468 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 |
| 55 | Nearest with mean minus standard deviation threshold | 480 | 54.2319 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 |
| 60 | Score per distance | 600 | 58.0101 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 |
| 60 | Nearest point | 470 | 59.6356 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 |
| 60 | Nearest with quarter-mean threshold | 470 | 58.4594 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 |
| 60 | Nearest with mean minus standard deviation threshold | 480 | 54.2319 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 |
| 65 | Score per distance | 610 | 62.9345 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 26 |
| 65 | Nearest point | 470 | 59.6356 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 |
| 65 | Nearest with quarter-mean threshold | 470 | 58.4594 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 |
| 65 | Nearest with mean minus standard deviation threshold | 480 | 54.2319 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 |
| 70 | Score per distance | 640 | 65.1790 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 |
| 70 | Nearest point | 560 | 68.4053 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 |
| 70 | Nearest with quarter-mean threshold | 560 | 67.2291 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 |
| 70 | Nearest with mean minus standard deviation threshold | 480 | 54.2319 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 |
| 75 | Score per distance | 680 | 70.4565 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 |
| 75 | Nearest point | 590 | 72.0302 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 |
| 75 | Nearest with quarter-mean threshold | 630 | 74.1540 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 |
| 75 | Nearest with mean minus standard deviation threshold | 480 | 54.2319 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 |
| 80 | Score per distance | 680 | 70.4565 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 |
| 80 | Nearest point | 670 | 78.2713 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 |
| 80 | Nearest with quarter-mean threshold | 670 | 77.0951 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 |
| 80 | Nearest with mean minus standard deviation threshold | 560 | 78.9036 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 14 → 21 |
| 85 | Score per distance | 690 | 83.8804 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 27 |
| 85 | Nearest point | 720 | 82.9586 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 85 | Nearest with quarter-mean threshold | 720 | 81.7823 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 85 | Nearest with mean minus standard deviation threshold | 640 | 84.8971 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 14 → 21 → 18 → 17 |
| 90 | Score per distance | 710 | 89.0016 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 27 → 33 → 24 |
| 90 | Nearest point | 720 | 82.9586 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 90 | Nearest with quarter-mean threshold | 720 | 81.7823 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 90 | Nearest with mean minus standard deviation threshold | 680 | 87.8381 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 14 → 21 → 18 → 17 → 16 |
| 95 | Score per distance | 730 | 93.3124 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 27 → 33 → 24 → 28 → 25 → 2 |
| 95 | Nearest point | 720 | 82.9586 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 95 | Nearest with quarter-mean threshold | 720 | 81.7823 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 95 | Nearest with mean minus standard deviation threshold | 730 | 94.7504 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 14 → 21 → 18 → 17 → 16 → 22 |
| 100 | Score per distance | 740 | 99.1862 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 27 → 33 → 24 → 28 → 25 → 26 → 2 |
| 100 | Nearest point | 720 | 82.9586 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 100 | Nearest with quarter-mean threshold | 720 | 81.7823 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 100 | Nearest with mean minus standard deviation threshold | 730 | 94.7504 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 14 → 21 → 18 → 17 → 16 → 22 |
| 105 | Score per distance | 730 | 100.0046 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 22 |
| 105 | Nearest point | 720 | 82.9586 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 105 | Nearest with quarter-mean threshold | 720 | 81.7823 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 105 | Nearest with mean minus standard deviation threshold | 730 | 94.7504 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 14 → 21 → 18 → 17 → 16 → 22 |
| 110 | Score per distance | 730 | 100.0046 | 1 → 23 → 8 → 6 → 15 → 5 → 21 → 18 → 17 → 16 → 14 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 22 |
| 110 | Nearest point | 720 | 82.9586 | 1 → 25 → 2 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 110 | Nearest with quarter-mean threshold | 720 | 81.7823 | 1 → 25 → 24 → 28 → 15 → 29 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 27 → 33 → 31 → 12 → 11 → 10 → 26 → 23 → 8 → 6 → 21 → 18 → 14 → 16 → 17 → 22 |
| 110 | Nearest with mean minus standard deviation threshold | 730 | 94.7504 | 1 → 23 → 8 → 6 → 15 → 5 → 4 → 7 → 3 → 9 → 32 → 13 → 30 → 31 → 12 → 11 → 10 → 19 → 20 → 14 → 21 → 18 → 17 → 16 → 22 |

</details>

<details>
<summary>Set 64-1 (14 instances)</summary>

| Budget | Method | Score | Distance | Route |
| ---: | --- | ---: | ---: | --- |
| 15 | Score per distance | 252 | 14.1421 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 |
| 15 | Nearest point | 270 | 14.1421 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 |
| 15 | Nearest with quarter-mean threshold | 270 | 14.1421 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 |
| 15 | Nearest with mean minus standard deviation threshold | 264 | 14.1421 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 |
| 20 | Score per distance | 366 | 19.7990 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 |
| 20 | Nearest point | 330 | 19.7990 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 |
| 20 | Nearest with quarter-mean threshold | 330 | 19.7990 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 |
| 20 | Nearest with mean minus standard deviation threshold | 330 | 19.7990 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 |
| 25 | Score per distance | 438 | 24.0416 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 |
| 25 | Nearest point | 360 | 24.0416 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 |
| 25 | Nearest with quarter-mean threshold | 360 | 24.0416 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 |
| 25 | Nearest with mean minus standard deviation threshold | 372 | 24.0416 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 |
| 30 | Score per distance | 522 | 29.6985 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 |
| 30 | Nearest point | 444 | 29.6985 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 |
| 30 | Nearest with quarter-mean threshold | 444 | 29.6985 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 |
| 30 | Nearest with mean minus standard deviation threshold | 444 | 29.6985 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 |
| 35 | Score per distance | 588 | 33.9411 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 |
| 35 | Nearest point | 528 | 33.9411 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 |
| 35 | Nearest with quarter-mean threshold | 528 | 33.9411 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 |
| 35 | Nearest with mean minus standard deviation threshold | 528 | 33.9411 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 |
| 40 | Score per distance | 720 | 39.5980 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 |
| 40 | Nearest point | 618 | 39.5980 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 |
| 40 | Nearest with quarter-mean threshold | 618 | 39.5980 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 |
| 40 | Nearest with mean minus standard deviation threshold | 630 | 39.5980 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 |
| 45 | Score per distance | 828 | 43.8406 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 → 37 → 44 → 50 |
| 45 | Nearest point | 672 | 43.8406 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 |
| 45 | Nearest with quarter-mean threshold | 672 | 43.8406 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 |
| 45 | Nearest with mean minus standard deviation threshold | 696 | 43.8406 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 41 → 34 |
| 50 | Score per distance | 924 | 49.4975 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 → 37 → 44 → 50 → 43 → 49 → 42 → 48 |
| 50 | Nearest point | 768 | 49.4975 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 |
| 50 | Nearest with quarter-mean threshold | 768 | 49.4975 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 |
| 50 | Nearest with mean minus standard deviation threshold | 798 | 49.4975 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 41 → 34 → 27 → 21 → 16 → 22 |
| 55 | Score per distance | 978 | 53.7401 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 → 37 → 44 → 50 → 43 → 49 → 42 → 48 → 41 → 47 → 52 |
| 55 | Nearest point | 822 | 53.7401 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 |
| 55 | Nearest with quarter-mean threshold | 822 | 53.7401 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 |
| 55 | Nearest with mean minus standard deviation threshold | 882 | 53.7401 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 41 → 34 → 27 → 21 → 16 → 22 → 28 → 35 → 42 |
| 60 | Score per distance | 1032 | 59.3970 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 → 37 → 44 → 50 → 43 → 49 → 42 → 48 → 41 → 47 → 52 → 56 → 60 → 57 → 53 |
| 60 | Nearest point | 876 | 59.3970 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 |
| 60 | Nearest with quarter-mean threshold | 876 | 59.3970 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 |
| 60 | Nearest with mean minus standard deviation threshold | 948 | 59.3970 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 41 → 34 → 27 → 21 → 16 → 22 → 28 → 35 → 42 → 48 → 53 → 47 → 52 |
| 65 | Score per distance | 1092 | 64.2254 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 → 37 → 44 → 50 → 43 → 49 → 42 → 48 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 54 → 59 → 55 |
| 65 | Nearest point | 948 | 63.6396 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 48 → 42 → 35 |
| 65 | Nearest with quarter-mean threshold | 948 | 63.6396 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 48 → 42 → 35 |
| 65 | Nearest with mean minus standard deviation threshold | 990 | 63.6396 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 41 → 34 → 27 → 21 → 16 → 22 → 28 → 35 → 42 → 48 → 53 → 47 → 52 → 56 → 60 → 57 |
| 70 | Score per distance | 1122 | 69.3244 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 → 37 → 44 → 50 → 43 → 49 → 42 → 48 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 54 → 59 → 55 → 22 |
| 70 | Nearest point | 1080 | 69.2965 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 48 → 42 → 35 → 28 → 22 → 29 → 36 |
| 70 | Nearest with quarter-mean threshold | 1080 | 69.2965 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 48 → 42 → 35 → 28 → 22 → 29 → 36 |
| 70 | Nearest with mean minus standard deviation threshold | 1074 | 69.8823 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 41 → 34 → 27 → 21 → 16 → 22 → 28 → 35 → 42 → 48 → 53 → 47 → 52 → 56 → 60 → 57 → 58 → 54 → 49 → 43 |
| 75 | Score per distance | 1206 | 74.9813 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 → 37 → 44 → 50 → 43 → 49 → 42 → 48 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 54 → 59 → 55 → 22 → 16 → 21 → 15 → 11 |
| 75 | Nearest point | 1164 | 74.9533 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 48 → 42 → 35 → 28 → 22 → 29 → 36 → 43 → 49 → 54 → 58 |
| 75 | Nearest with quarter-mean threshold | 1164 | 74.9533 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 48 → 42 → 35 → 28 → 22 → 29 → 36 → 43 → 49 → 54 → 58 |
| 75 | Nearest with mean minus standard deviation threshold | 1188 | 74.1249 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 41 → 34 → 27 → 21 → 16 → 22 → 28 → 35 → 42 → 48 → 53 → 47 → 52 → 56 → 60 → 57 → 58 → 54 → 49 → 43 → 36 → 29 → 37 |
| 80 | Score per distance | 1248 | 79.8097 | 1 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 25 → 18 → 13 → 19 → 26 → 34 → 27 → 35 → 28 → 36 → 29 → 37 → 44 → 50 → 43 → 49 → 42 → 48 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 54 → 59 → 55 → 22 → 16 → 21 → 15 → 11 → 7 → 10 → 20 |
| 80 | Nearest point | 1176 | 79.1960 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 48 → 42 → 35 → 28 → 22 → 29 → 36 → 43 → 49 → 54 → 58 → 61 → 63 → 2 |
| 80 | Nearest with quarter-mean threshold | 1182 | 79.7817 | 1 → 3 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 6 → 4 → 7 → 10 → 14 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 26 → 20 → 15 → 11 → 16 → 21 → 27 → 34 → 41 → 47 → 52 → 56 → 60 → 57 → 53 → 48 → 42 → 35 → 28 → 22 → 29 → 36 → 43 → 49 → 54 → 58 → 61 → 63 → 64 |
| 80 | Nearest with mean minus standard deviation threshold | 1296 | 79.7817 | 1 → 5 → 8 → 12 → 17 → 23 → 30 → 38 → 31 → 24 → 18 → 13 → 9 → 14 → 10 → 7 → 11 → 15 → 20 → 26 → 19 → 25 → 32 → 39 → 45 → 51 → 46 → 40 → 33 → 41 → 34 → 27 → 21 → 16 → 22 → 28 → 35 → 42 → 48 → 53 → 47 → 52 → 56 → 60 → 57 → 58 → 54 → 49 → 43 → 36 → 29 → 37 → 44 → 50 → 55 → 59 |

</details>

<details>
<summary>Set 66-1 (1 instance)</summary>

| Budget | Method | Score | Distance | Route |
| ---: | --- | ---: | ---: | --- |
| 50 | Score per distance | 810 | 48.6926 | 1 → 22 → 14 → 6 → 5 → 4 → 3 → 11 → 19 → 27 → 35 → 43 → 51 → 59 → 60 → 61 → 62 → 63 → 64 → 65 → 66 → 58 → 50 → 42 → 34 |
| 50 | Nearest point | 590 | 48.1180 | 1 → 2 → 38 → 30 → 22 → 14 → 6 → 5 → 4 → 3 → 11 → 12 → 13 → 21 → 20 → 19 → 27 → 28 → 29 → 37 → 36 → 35 → 43 → 44 → 45 → 46 |
| 50 | Nearest with quarter-mean threshold | 610 | 48.6926 | 1 → 22 → 14 → 6 → 5 → 4 → 3 → 11 → 12 → 13 → 21 → 20 → 19 → 27 → 28 → 29 → 37 → 36 → 35 → 43 → 44 → 45 → 46 → 47 → 48 |
| 50 | Nearest with mean minus standard deviation threshold | 705 | 49.4382 | 1 → 14 → 6 → 5 → 4 → 3 → 11 → 12 → 13 → 20 → 19 → 27 → 28 → 36 → 35 → 43 → 44 → 52 → 51 → 59 → 60 → 61 → 53 → 54 |

</details>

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
