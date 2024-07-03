using CommandLine;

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

    static void Main(string[] args)
    {
        Parser.Default.ParseArguments<Options>(args).WithParsed<Options>(o => {
            Console.WriteLine($"input: {o.InputPath} output: {o.OutputPath} verbose: {o.Verbose}");

            bool inputExists = File.Exists(o.InputPath);
            if (!inputExists) {
              Console.WriteLine($"ERROR: Input path `{o.InputPath}` does not exist!");
            } else {
              Console.WriteLine($"GREAT SUCCESS: Input path `{o.InputPath}` does exist!");
            }
        });
    }
}
