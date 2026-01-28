using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace AccessibilityAgent
{
    /// <summary>
    /// Main accessibility analyzer implementation
    /// Orchestrates issue detection and code transformation
    /// </summary>
    public class AccessibilityAnalyzer : IAccessibilityAnalyzer
    {
        private readonly IIssueDetector _detector;
        private readonly ICodeTransformer _transformer;
        private readonly FileProcessor _fileProcessor;
        private readonly WcagRuleEngine _ruleEngine;
        private readonly IConfiguration _configuration;
        private AccessibilityAnalysisResult _lastAnalysisResult;

        public AccessibilityAnalyzer(
            IIssueDetector detector,
            ICodeTransformer transformer,
            FileProcessor fileProcessor,
            WcagRuleEngine ruleEngine,
            IConfiguration configuration)
        {
            _detector = detector;
            _transformer = transformer;
            _fileProcessor = fileProcessor;
            _ruleEngine = ruleEngine;
            _configuration = configuration;
        }

        public async Task<List<AccessibilityIssue>> AnalyzeDirectoryAsync(string path, CliOptions options)
        {
            var stopwatch = Stopwatch.StartNew();
            var allIssues = new List<AccessibilityIssue>();
            var result = new AccessibilityAnalysisResult();

            try
            {
                var files = await _fileProcessor.GetFilesAsync(path);
                Console.WriteLine($"Found {files.Count} files to analyze\n");

                foreach (var file in files)
                {
                    if (options.Verbose)
                        Console.WriteLine($"Analyzing: {file}");

                    var issues = await AnalyzeFileAsync(file, options);
                    allIssues.AddRange(issues);
                    result.TotalFilesScanned++;
                }

                stopwatch.Stop();
                result.TotalIssuesFound = allIssues.Count;
                result.Issues = allIssues;
                result.ScanDuration = stopwatch.Elapsed;
                result.CompliancePercentage = CalculateCompliancePercentage(allIssues);

                // Group issues
                GroupIssues(result, allIssues);

                _lastAnalysisResult = result;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error analyzing directory: {ex.Message}", ex);
            }

            return allIssues;
        }

        public async Task<List<AccessibilityIssue>> AnalyzeFileAsync(string filePath, CliOptions options)
        {
            try
            {
                var content = await _fileProcessor.ReadFileAsync(filePath);
                var fileType = _fileProcessor.GetFileType(filePath);
                var issues = await _detector.DetectIssuesAsync(content, filePath, fileType);

                return issues;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error analyzing file {filePath}: {ex.Message}", ex);
            }
        }

        public async Task<FixOperationResult> FixAccessibilityIssuesAsync(string path, CliOptions options)
        {
            var result = new FixOperationResult();

            try
            {
                var files = await _fileProcessor.GetFilesAsync(path);
                Console.WriteLine($"Found {files.Count} files to process\n");

                foreach (var file in files)
                {
                    var fixResult = await FixFileAsync(file, options);
                    result.Fixed += fixResult.Fixed;
                    result.Failed += fixResult.Failed;
                    result.Skipped += fixResult.Skipped;
                    result.Issues.AddRange(fixResult.Issues);
                    result.Errors.AddRange(fixResult.Errors);
                    result.FilesModified.AddRange(fixResult.FilesModified);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error fixing directory: {ex.Message}", ex);
            }

            return result;
        }

        public async Task<FixOperationResult> FixFileAsync(string filePath, CliOptions options)
        {
            var result = new FixOperationResult();

            try
            {
                if (options.Verbose)
                    Console.WriteLine($"Processing: {filePath}");

                var content = await _fileProcessor.ReadFileAsync(filePath);
                var fileType = _fileProcessor.GetFileType(filePath);

                // Detect issues
                var issues = await _detector.DetectIssuesAsync(content, filePath, fileType);
                result.Issues = issues;

                if (issues.Count == 0)
                {
                    result.Skipped = 1;
                    return result;
                }

                // Apply fixes
                var (fixedContent, fixedIssues) = await _transformer.TransformAsync(content, filePath, issues);

                // Write file if not dry-run
                if (!options.DryRun)
                {
                    await _fileProcessor.WriteFileAsync(filePath, fixedContent, options.BackupFiles);
                    result.FilesModified.Add(filePath);
                    Console.WriteLine($"  ✓ Fixed {fixedIssues.Count} issues in {Path.GetFileName(filePath)}");
                }
                else
                {
                    Console.WriteLine($"  [DRY-RUN] Would fix {fixedIssues.Count} issues in {Path.GetFileName(filePath)}");
                }

                result.Fixed = fixedIssues.Count;
                result.Failed = issues.Count - fixedIssues.Count;
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Error processing {filePath}: {ex.Message}");
                result.Failed++;
            }

            return result;
        }

        public AccessibilityAnalysisResult GetAnalysisReport()
        {
            return _lastAnalysisResult ?? new AccessibilityAnalysisResult();
        }

        private double CalculateCompliancePercentage(List<AccessibilityIssue> issues)
        {
            if (issues.Count == 0)
                return 100.0;

            // Simple calculation: percentage of critical issues
            var criticalCount = issues.Count(x => x.Severity == "Critical");
            return 100.0 - (criticalCount * 10.0); // Each critical issue reduces score by 10%
        }

        private void GroupIssues(AccessibilityAnalysisResult result, List<AccessibilityIssue> issues)
        {
            foreach (var issue in issues)
            {
                // Group by WCAG criterion
                if (!result.IssuesByWcagCriterion.ContainsKey(issue.WcagCriterion))
                    result.IssuesByWcagCriterion[issue.WcagCriterion] = 0;
                result.IssuesByWcagCriterion[issue.WcagCriterion]++;

                // Group by severity
                if (!result.IssuesBySeverity.ContainsKey(issue.Severity))
                    result.IssuesBySeverity[issue.Severity] = 0;
                result.IssuesBySeverity[issue.Severity]++;
            }
        }
    }
}
