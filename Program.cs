using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AccessibilityAgent
{
    /// <summary>
    /// Main entry point for the Accessibility Agent (A11y Agent)
    /// Analyzes and fixes WCAG 2.2 accessibility issues in codebases
    /// </summary>
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                // Parse command line arguments
                var options = ParseArguments(args);

                if (!ValidateOptions(options))
                {
                    PrintUsage();
                    return;
                }

                // Setup dependency injection
                var services = new ServiceCollection();
                ConfigureServices(services, options);
                var serviceProvider = services.BuildServiceProvider();

                // Get the accessibility analyzer
                var analyzer = serviceProvider.GetRequiredService<IAccessibilityAnalyzer>();

                Console.WriteLine("\n🙋  Accessibility Agent (A11y Agent) v1.0.0");
                Console.WriteLine("========================================\n");
                Console.WriteLine($"Mode: {options.Mode}");
                Console.WriteLine($"Scanning: {options.ScanPath}");
                Console.WriteLine($"WCAG Level: {options.WcagLevel}");
                Console.WriteLine();

                // Run analysis or fix mode
                if (options.Mode == "analyze")
                {
                    await RunAnalysisMode(analyzer, options);
                }
                else if (options.Mode == "fix")
                {
                    await RunFixMode(analyzer, options);
                }

                Console.WriteLine("\n✅ Accessibility Agent completed successfully!");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ Error: {ex.Message}");
                Console.ResetColor();
                Environment.Exit(1);
            }
        }

        static async Task RunAnalysisMode(IAccessibilityAnalyzer analyzer, CliOptions options)
        {
            Console.WriteLine("Running WCAG 2.2 accessibility analysis...\n");

            var issues = await analyzer.AnalyzeDirectoryAsync(options.ScanPath, options);

            if (issues.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\u2705 No accessibility issues found!");
                Console.ResetColor();
                return;
            }

            // Display issues
            PrintIssues(issues);

            // Generate report if requested
            if (options.GenerateReport)
            {
                await GenerateReport(issues, options);
            }
        }

        static async Task RunFixMode(IAccessibilityAnalyzer analyzer, CliOptions options)
        {
            Console.WriteLine("Running accessibility fixes (dry-run: {0})...\n", options.DryRun ? "enabled" : "disabled");

            var results = await analyzer.FixAccessibilityIssuesAsync(options.ScanPath, options);

            Console.WriteLine($"\nFixed: {results.Fixed} issues");
            Console.WriteLine($"Failed: {results.Failed} issues");
            Console.WriteLine($"Skipped: {results.Skipped} issues");

            if (options.GenerateReport)
            {
                await GenerateReport(results.Issues, options);
            }
        }

        static void PrintIssues(List<AccessibilityIssue> issues)
        {
            var critical = issues.Count(x => x.Severity == "Critical");
            var major = issues.Count(x => x.Severity == "Major");
            var minor = issues.Count(x => x.Severity == "Minor");

            Console.WriteLine($"Found {issues.Count} issues:");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ⚠️  Critical: {critical}");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠️  Major: {major}");
            Console.ResetColor();
            Console.WriteLine($"  ⚠️  Minor: {minor}");
            Console.WriteLine();

            // Group by WCAG criterion
            var grouped = issues.GroupBy(x => x.WcagCriterion);
            foreach (var group in grouped.OrderBy(x => x.Key))
            {
                Console.WriteLine($"\n{group.Key} - {group.Count()} issues");
                foreach (var issue in group.Take(5))
                {
                    PrintIssueSummary(issue);
                }
                if (group.Count() > 5)
                {
                    Console.WriteLine($"  ... and {group.Count() - 5} more");
                }
            }
        }

        static void PrintIssueSummary(AccessibilityIssue issue)
        {
            Console.WriteLine($"  File: {issue.FilePath}:{issue.Line}:{issue.Column}");
            Console.WriteLine($"  Description: {issue.Description}");
            if (!string.IsNullOrEmpty(issue.SuggestedFix))
            {
                Console.WriteLine($"  Suggestion: {issue.SuggestedFix}");
            }
        }

        static async Task GenerateReport(List<AccessibilityIssue> issues, CliOptions options)
        {
            Console.WriteLine($"\nGenerating {options.ReportFormat} report...");
            // Report generation implementation
        }

        static CliOptions ParseArguments(string[] args)
        {
            var options = new CliOptions();

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i].ToLower())
                {
                    case "--scan":
                        if (i + 1 < args.Length) options.ScanPath = args[++i];
                        break;
                    case "--mode":
                        if (i + 1 < args.Length) options.Mode = args[++i];
                        break;
                    case "--wcag-level":
                        if (i + 1 < args.Length) options.WcagLevel = args[++i];
                        break;
                    case "--report":
                        options.GenerateReport = true;
                        break;
                    case "--report-format":
                        if (i + 1 < args.Length) options.ReportFormat = args[++i];
                        break;
                    case "--output":
                        if (i + 1 < args.Length) options.OutputPath = args[++i];
                        break;
                    case "--backup":
                        options.BackupFiles = true;
                        break;
                    case "--dry-run":
                        options.DryRun = true;
                        break;
                    case "--verbose":
                        options.Verbose = true;
                        break;
                }
            }

            return options;
        }

        static bool ValidateOptions(CliOptions options)
        {
            if (string.IsNullOrWhiteSpace(options.ScanPath))
            {
                Console.WriteLine("Error: --scan path is required");
                return false;
            }

            if (!Directory.Exists(options.ScanPath))
            {
                Console.WriteLine($"Error: Directory not found: {options.ScanPath}");
                return false;
            }

            if (!new[] { "analyze", "fix" }.Contains(options.Mode.ToLower()))
            {
                Console.WriteLine($"Error: Invalid mode '{options.Mode}'. Use 'analyze' or 'fix'");
                return false;
            }

            return true;
        }

        static void PrintUsage()
        {
            Console.WriteLine(@"
Usage: accessibility-agent [options]

Options:
  --scan <path>              Path to scan for accessibility issues (required)
  --mode <mode>              'analyze' (default) or 'fix'
  --wcag-level <level>       WCAG conformance level: A, AA (default), AAA
  --report                   Generate accessibility report
  --report-format <format>   json, html, csv (default: json)
  --output <path>            Output path for report
  --backup                   Backup files before fixing (default: true)
  --dry-run                  Show fixes without applying them
  --verbose                  Show detailed information

Examples:
  # Analyze for issues
  dotnet run -- --scan ./src --mode analyze --report

  # Fix issues with backup
  dotnet run -- --scan ./src --mode fix --backup

  # Generate HTML report
  dotnet run -- --scan ./src --report-format html --output a11y-report.html
");
        }

        static void ConfigureServices(IServiceCollection services, CliOptions options)
        {
            // Add configuration
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            services.AddSingleton(config);
            services.AddSingleton(options);

            // Register services
            services.AddScoped<IAccessibilityAnalyzer, AccessibilityAnalyzer>();
            services.AddScoped<IIssueDetector, IssueDetector>();
            services.AddScoped<ICodeTransformer, CodeTransformer>();
            services.AddScoped<ColorContrastChecker>();
            services.AddScoped<WcagRuleEngine>();
            services.AddScoped<FileProcessor>();
        }
    }

    /// <summary>
    /// CLI Options model for argument parsing
    /// </summary>
    public class CliOptions
    {
        public string ScanPath { get; set; } = "./src";
        public string Mode { get; set; } = "analyze";
        public string WcagLevel { get; set; } = "AA";
        public string ReportFormat { get; set; } = "json";
        public string OutputPath { get; set; } = "accessibility-report";
        public bool GenerateReport { get; set; }
        public bool BackupFiles { get; set; } = true;
        public bool DryRun { get; set; }
        public bool Verbose { get; set; }
    }
}
