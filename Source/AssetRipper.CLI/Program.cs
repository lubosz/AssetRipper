using CommandLine;
using AssetRipper.Import.Logging;

namespace AssetRipper.CLI;

class Program
{
  public class Options
  {
    [Option('i', "input", Required = true, HelpText = "Input asset path.")]
    public required string InputPath { get; set; }

    [Option('o', "output", Required = false, HelpText = "Output path.")]
    public string? OutputPath { get; set; }

    [Option('v', "verbose", Required = false, HelpText = "Set output to verbose messages.")]
    public bool Verbose { get; set; }
  }

  static void ExtractAsset(string inputPath, string? outputPath) {

    string fileName = Path.GetFileName(inputPath);
    string outputDirectoryName = Path.GetFileNameWithoutExtension(inputPath);
    Console.WriteLine($"Extracting {fileName}...");
    outputPath ??= Directory.GetCurrentDirectory();


    string targetPath = Path.Combine(outputPath, outputDirectoryName);
    Console.WriteLine($"Target path: {targetPath}");

    // if (Directory.Exists(targetPath)) {
    //   Console.WriteLine($"ERROR: Target path {targetPath} already exists! Use -f to overwrite.");
    //   return;
    // }
    Directory.CreateDirectory(targetPath);

    string[]? sourcePaths = [inputPath];

    GUI.Web.GameFileLoader.LoadAndProcess(sourcePaths);

  }

  static void Main(string[] args)
  {
    Logger.Add(new ConsoleLogger(false));
    Logger.Error(LogCategory.General, "Logging like heroes....");

    Parser.Default.ParseArguments<Options>(args).WithParsed<Options>(o =>
    {
      bool inputExists = File.Exists(o.InputPath);
      if (!inputExists)
      {
        Console.WriteLine($"ERROR: Input path `{o.InputPath}` does not exist!");
        return;
      }

      if (o.OutputPath != null) {
        bool outputExists = Directory.Exists(o.OutputPath);
        if (!outputExists)
        {
          Console.WriteLine($"ERROR: Output path `{o.OutputPath}` does not exist!");
          return;
        }
      }

      ExtractAsset(o.InputPath, o.OutputPath);

    });
  }
}
