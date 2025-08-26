using System.Text.RegularExpressions;

namespace GBRename;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args == null || args.Length < 1)
        {
            Console.WriteLine("Please supply a path as an argument");
            return;
        }

        string scanDir = args[0];
        if (!Directory.Exists(scanDir))
        {
            Console.WriteLine("Please specify a path that exists.");
            return;
        }

        var pattern = new Regex(@"^\d{4}\s\-\s.*$", RegexOptions.IgnoreCase);
        Console.WriteLine($"Scanning path [{scanDir}] using pattern: {pattern}");
        foreach (var filePath in Directory.GetFiles(scanDir))
        {
            var file = new FileInfo(filePath);
            if (!pattern.Match(file.Name).Success)
            {
                Console.WriteLine($"Skipping [{file}]...");
                continue;
            }

            // remove the first 7 characters
            var stripped = Path.Combine(scanDir, file.Name.Substring(7));
            if (File.Exists(stripped))
            {
                Console.WriteLine($"File [{stripped}] already exists. Skipping...");
                continue;
            }

            // rename the file
            File.Move(filePath, stripped);
            Console.WriteLine($"File [{file}] renamed to: {stripped}");
        }
    }
}
