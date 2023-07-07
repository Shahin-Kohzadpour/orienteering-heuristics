# Benchmark analysis

The score-per-distance heuristic placed first on **37 of 53 instances**, including **28 outright wins**. It achieved 96.9% of the best observed score on average and led three of the four benchmark families.

## Overall ranking

For each instance, divide a method's score by the highest score among the four methods on that instance. Average these percentages across the 53 instances, giving each instance equal weight. The budget-use column averages route distance divided by the instance budget.

| Rank | Method | Mean share of best score | First places including ties | Outright wins | Mean budget used |
| ---: | --- | ---: | ---: | ---: | ---: |
| 1 | Score per distance | 96.9% | 37 | 28 | 96.1% |
| 2 | Nearest with quarter-mean threshold | 88.7% | 13 | 7 | 95.3% |
| 3 | Nearest with mean minus standard deviation threshold | 88.1% | 9 | 1 | 92.4% |
| 4 | Nearest point | 84.2% | 8 | 5 | 94.3% |

## Results by instance family

Each percentage is the mean share of the best observed score within that family. Set 66-1 contains a single instance.

| Family | Instances | Score per distance | Quarter-mean threshold | Mean minus standard deviation threshold | Nearest point |
| --- | ---: | ---: | ---: | ---: | ---: |
| Tsiligirides problem 1 | 18 | 91.6% | **96.0%** | 88.3% | 84.2% |
| Tsiligirides problem 3 | 20 | **99.7%** | 83.1% | 86.2% | 81.8% |
| Set 64-1 | 14 | **99.3%** | 88.4% | 90.9% | 88.3% |
| Set 66-1 | 1 | **100.0%** | 75.3% | 87.0% | 72.8% |

## Interpreting the middle ranks

The quarter-mean threshold was strongest on Tsiligirides problem 1 and led the other threshold by 0.6 percentage points in the overall ranking. In a direct comparison, the mean-minus-standard-deviation threshold scored higher on 30 instances, scored lower on 17 and tied on 6. It also used the least budget on average.

Giving each family equal weight puts the mean-minus-standard-deviation threshold second at 88.1% and the quarter-mean threshold third at 85.7%. Score per distance remains first at 97.7%. Equal-family weighting gives the single Set 66-1 instance as much influence as an entire larger family.

[See all 212 results and reproduce the benchmark runs](benchmark-results.md).
