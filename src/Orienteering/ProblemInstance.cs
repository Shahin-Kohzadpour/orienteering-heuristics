using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Orienteering
{
    internal sealed class ProblemInstance
    {
        private readonly List<Node> points;

        private ProblemInstance(List<Node> points, decimal budget)
        {
            this.points = points;
            Budget = budget;
        }

        internal int PointCount => points.Count;
        internal decimal Budget { get; }

        internal static ProblemInstance Read(string path)
        {
            using var reader = File.OpenText(path);
            var header = SplitFields(reader.ReadLine());
            if (header.Length != 2 || !TryReadNumber(header[0], out decimal limit) || limit < 0 ||
                !int.TryParse(header[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int paths) || paths != 1)
            {
                throw new FormatException("Line 1 must contain a nonnegative budget and a path count of 1.");
            }

            var points = new List<Node>();
            string line;
            int lineNumber = 1;
            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                var fields = SplitFields(line);
                if (fields.Length == 0)
                    continue;

                if (fields.Length != 3 || !TryReadNumber(fields[0], out decimal x) ||
                    !TryReadNumber(fields[1], out decimal y) || !TryReadNumber(fields[2], out decimal score))
                {
                    throw new FormatException($"Line {lineNumber} must contain x, y, and score values.");
                }

                points.Add(new Node { x = x, y = y, score = score, index = points.Count + 1 });
            }

            if (points.Count < 2)
                throw new FormatException("Add at least two point rows after the budget.");

            return new ProblemInstance(points, limit);
        }

        private static string[] SplitFields(string line) =>
            line?.Split((char[])null, StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

        private static bool TryReadNumber(string text, out decimal value) =>
            decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        internal (List<(Node point, decimal currentTime)> path, decimal score) Solve(int method)
        {
            return method switch
            {
                0 => new OrienteeringProblem(points, Budget).Solve(),
                1 => new OrienteeringProblem2(points, Budget).Solve(),
                2 => new OrienteeringProblem3(points, Budget).Solve(),
                3 => new OrienteeringProblem4(points, Budget).Solve(),
                _ => throw new ArgumentOutOfRangeException(nameof(method))
            };
        }
    }
}
