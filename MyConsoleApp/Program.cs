using System.Text;

string salesDirectory = "sales";
string outputFile = "SalesSummary.txt";

GenerateSalesSummary(salesDirectory, outputFile);

static void GenerateSalesSummary(string directoryPath, string outputPath)
{
    var report = new StringBuilder();
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");

    decimal totalSales = 0;
    var details = new Dictionary<string, decimal>();

    foreach (var file in Directory.GetFiles(directoryPath))
    {
        decimal fileTotal = 0;

        foreach (var line in File.ReadAllLines(file))
        {
            fileTotal += decimal.Parse(line);
        }

        details.Add(Path.GetFileName(file), fileTotal);
        totalSales += fileTotal;
    }

    report.AppendLine($" Total Sales: {totalSales:C}");
    report.AppendLine();
    report.AppendLine(" Details:");

    foreach (var item in details)
    {
        report.AppendLine($"  {item.Key}: {item.Value:C}");
    }

    File.WriteAllText(outputPath, report.ToString());
}
