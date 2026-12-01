namespace AoC2026.Services;

public class InputFileLoader(IWebHostEnvironment environment)
{
    public async Task<List<string>> LoadInputAsync(string fileName)
    {
        var filePath = Path.Combine(environment.WebRootPath, fileName);
        Console.WriteLine($"Loading input file: {filePath}");

        if (!File.Exists(filePath))
        {
            return new List<string>();
        }

        var lines = await File.ReadAllLinesAsync(filePath);
        return lines.ToList();
    }
}

