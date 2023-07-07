using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
     class OrienteeringProblem4
    {
        private List<Node> points;
        private decimal Tmax;
        public OrienteeringProblem4(List<Node> points, decimal Tmax)
        {
            this.points = points;
            this.Tmax = Tmax;
        }
        private decimal Distance(Node p1, Node p2)
        {
            double x_diff = Convert.ToDouble(p2.x - p1.x);
            double y_diff = Convert.ToDouble(p2.y - p1.y);
            return Convert.ToDecimal(Math.Sqrt(Math.Pow(x_diff, 2) + Math.Pow(y_diff, 2)));
        }
        public (List<(Node point, decimal currentTime)> path, decimal totalScore) Solve()
        {
            var solution = new List<(Node point, decimal currentTime)>();
            var remainingPoints = new List<Node>(points);
            var currentPoint = remainingPoints[0];
            remainingPoints.RemoveAt(0);
            solution.Add((currentPoint, 0));
            decimal currentTime = 0;
            decimal totalScore = currentPoint.score;

            // Calculate the average score of all the points
            decimal averageScore = points.Sum(p => p.score) / points.Count;

            // Calculate the standard deviation of the points' scores
            decimal sumOfSquares = points.Sum(p => p.score * p.score);
            decimal mean = averageScore;
            decimal standardDeviation = Convert.ToDecimal(Math.Sqrt(Convert.ToDouble(sumOfSquares / points.Count - mean * mean)));

            while (remainingPoints.Count > 0)
            {
                Node nextPoint = null;

                // Select all the points that are within Tmax and sort them by their distance to the current point
                var validPoints = remainingPoints
                    .Where(p => currentTime + Distance(currentPoint, p) <= Tmax)
                    .OrderBy(p => Distance(currentPoint, p))
                    .ToList();

                // Select the first point whose score is greater than or equal to (average minus standard deviation)
                foreach (var point in validPoints)
                {
                    if (point.score >= mean - standardDeviation)
                    {
                        nextPoint = point;
                        break;
                    }
                }
                if (nextPoint == null)
                {
                    break;
                }
                currentTime += Distance(currentPoint, nextPoint);
                currentPoint = nextPoint;
                remainingPoints.Remove(nextPoint);
                solution.Add((nextPoint, currentTime));
                totalScore += nextPoint.score;
            }
            return (solution, totalScore);
        }
    }
}
