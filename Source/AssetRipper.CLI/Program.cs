using CommandLine;
using AssetRipper.Import.Logging;
using AssetRipper.Primitives;

namespace AssetRipper.CLI;

class Program
{
  public class Options
  {
    [Option('i', "input", Required = true, HelpText = "Input asset path.")]
    public required string InputPath { get; set; }

    [Option('o', "output", Required = false, HelpText = "Output path.")]
    public string? OutputPath { get; set; }

    [Option('f', "force", Required = false, HelpText = "Force overwrite output.")]
    public bool Force { get; set; }

    [Option('u', "unity-version", Required = false, HelpText = "Force Unity version for decoding.")]
    public string? Version { get; set; }
  }

  static void ExtractAsset(Options o) {

    string fileName = Path.GetFileName(o.InputPath);
    string outputDirectoryName = Path.GetFileNameWithoutExtension(o.InputPath);
    Logger.Info($"Extracting {fileName}...");
    o.OutputPath ??= Directory.GetCurrentDirectory();

    string targetPath = Path.Combine(o.OutputPath, outputDirectoryName);
    Logger.Debug($"Target path: {targetPath}");

    if (Directory.Exists(targetPath) && !o.Force) {
      Logger.Error($"Target path {targetPath} already exists! Use -f to overwrite.");
      return;
    }

    Directory.CreateDirectory(targetPath);

    string[]? sourcePaths = [o.InputPath];

    if (o.Version != null) {
      GUI.Web.GameFileLoader.Settings.ImportSettings.DefaultVersion = UnityVersion.Parse(o.Version);
    }

    GUI.Web.GameFileLoader.LoadAndProcess(sourcePaths);

    GUI.Web.GameFileLoader.Export(targetPath);
  }

  static int Main(string[] args)
  {
    Logger.Add(new ConsoleLogger(false));

    Parser.Default.ParseArguments<Options>(args).WithParsed<Options>(o =>
    {
      bool inputExists = File.Exists(o.InputPath);
      if (!inputExists)
      {
        Logger.Error($"Input path `{o.InputPath}` does not exist!");
        return;
      }

      if (o.OutputPath != null) {
        bool outputExists = Directory.Exists(o.OutputPath);
        if (!outputExists)
        {
          Logger.Error($"Output path `{o.OutputPath}` does not exist!");
          return;
        }
      }
      ExtractAsset(o);
    });

    return 0;
  }
}
