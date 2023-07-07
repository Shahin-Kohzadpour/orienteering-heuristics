using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    class OrienteeringProblem2
    {
        private List<Node> points;
        private decimal Tmax;
        public OrienteeringProblem2(List<Node> points, decimal Tmax)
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

            while (remainingPoints.Count > 0)
            {
                Node nextPoint = null;
                decimal minDistance = decimal.MaxValue;

                foreach (var point in remainingPoints)
                {
                    decimal distance = Distance(currentPoint, point);

                    if (distance < minDistance && currentTime + distance <= Tmax)
                    {
                        minDistance = distance;
                        nextPoint = point;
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
