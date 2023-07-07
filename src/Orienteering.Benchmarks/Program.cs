using System.Globalization;
using Orienteering;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: Orienteering.Benchmarks <instance-directory>");
    return 2;
}

var methodNames = new[] { "score-per-distance", "nearest", "nearest-quarter-mean", "nearest-mean-minus-sd" };
string currentFile = null;
try
{
    string directory = Path.GetFullPath(args[0]);
    string[] files = Directory.GetFiles(directory, "*.txt", SearchOption.AllDirectories);
    Array.Sort(files, StringComparer.Ordinal);
    if (files.Length == 0)
    {
        Console.Error.WriteLine($"No .txt instances found in {directory}.");
        return 1;
    }

    Console.WriteLine("instance,method,budget,score,distance,route");
    foreach (string file in files)
    {
        currentFile = Path.GetRelativePath(directory, file).Replace(Path.DirectorySeparatorChar, '/');
        var instance = ProblemInstance.Read(file);
        for (int method = 0; method < methodNames.Length; method++)
        {
            var (path, score) = instance.Solve(method);
            string route = string.Join(" ", path.Select(step => step.point.index));
            string csvFile = "\"" + currentFile.Replace("\"", "\"\"") + "\"";
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{csvFile},{methodNames[method]},{instance.Budget:G29},{score:G29},{path[^1].currentTime:G29},{route}"));
        }
    }

    return 0;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or FormatException or ArithmeticException)
{
    Console.Error.WriteLine(currentFile == null ? error.Message : $"{currentFile}: {error.Message}");
    return 1;
}
