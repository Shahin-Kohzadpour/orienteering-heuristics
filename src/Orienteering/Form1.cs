using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Orienteering
{
    public partial class Form1 : Form
    {
        private static readonly string SamplePath = Path.Combine("examples", "sample-route.txt");
        private List<Node> nodes;
        private decimal budget;

        public Form1()
        {
            InitializeComponent();
            pathBox.Text = SamplePath;
        }

        private void LoadInstance(object sender, EventArgs e)
        {
            nodes = null;
            foreach (var (run, output) in methods)
            {
                run.Enabled = false;
                output.Clear();
            }

            try
            {
                string path = pathBox.Text.Trim().Trim('"');
                if (path == SamplePath && !File.Exists(path))
                    path = Path.Combine(AppContext.BaseDirectory, SamplePath);

                (nodes, budget) = ReadInstance(path);
                statusLabel.Text = $"Loaded {nodes.Count} points. Budget: {budget:G29}.";
                foreach (var (run, _) in methods)
                    run.Enabled = true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or FormatException)
            {
                statusLabel.Text = error is FormatException
                    ? error.Message
                    : "Could not open the instance. Check the file path and try again.";
            }
        }

        private static (List<Node> points, decimal budget) ReadInstance(string path)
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

            return (points, limit);
        }

        private static string[] SplitFields(string line) =>
            line?.Split((char[])null, StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

        private static bool TryReadNumber(string text, out decimal value) =>
            decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        private void RunMethod(int method)
        {
            var timer = Stopwatch.StartNew();
            var (path, score) = method switch
            {
                0 => new OrienteeringProblem(nodes, budget).Solve(),
                1 => new OrienteeringProblem2(nodes, budget).Solve(),
                2 => new OrienteeringProblem3(nodes, budget).Solve(),
                3 => new OrienteeringProblem4(nodes, budget).Solve(),
                _ => throw new ArgumentOutOfRangeException(nameof(method))
            };
            timer.Stop();

            var output = methods[method].output;
            output.Text = $"Score: {score:G29}\r\n" +
                $"Distance: {path[^1].currentTime:F4}   Runtime: {timer.Elapsed.TotalMilliseconds:F3} ms\r\n\r\n" +
                $"Route: {string.Join(" → ", path.Select(step => step.point.index))}";
        }
    }
}
