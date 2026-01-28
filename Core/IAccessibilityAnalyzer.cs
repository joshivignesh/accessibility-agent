using System.Collections.Generic;
using System.Threading.Tasks;

namespace AccessibilityAgent
{
    /// <summary>
    /// Main interface for accessibility analysis and fixing
    /// </summary>
    public interface IAccessibilityAnalyzer
    {
        /// <summary>
        /// Analyze a directory for accessibility issues
        /// </summary>
        Task<List<AccessibilityIssue>> AnalyzeDirectoryAsync(string path, CliOptions options);

        /// <summary>
        /// Analyze a single file for accessibility issues
        /// </summary>
        Task<List<AccessibilityIssue>> AnalyzeFileAsync(string filePath, CliOptions options);

        /// <summary>
        /// Fix accessibility issues in a directory
        /// </summary>
        Task<FixOperationResult> FixAccessibilityIssuesAsync(string path, CliOptions options);

        /// <summary>
        /// Fix accessibility issues in a single file
        /// </summary>
        Task<FixOperationResult> FixFileAsync(string filePath, CliOptions options);

        /// <summary>
        /// Get accessibility analysis report
        /// </summary>
        AccessibilityAnalysisResult GetAnalysisReport();
    }

    /// <summary>
    /// Interface for detecting specific accessibility issues
    /// </summary>
    public interface IIssueDetector
    {
        /// <summary>
        /// Detect accessibility issues in code content
        /// </summary>
        Task<List<AccessibilityIssue>> DetectIssuesAsync(string content, string filePath, string fileType);
    }

    /// <summary>
    /// Interface for transforming code to fix accessibility issues
    /// </summary>
    public interface ICodeTransformer
    {
        /// <summary>
        /// Apply fixes to code content
        /// </summary>
        Task<(string fixedContent, List<AccessibilityIssue> fixedIssues)> TransformAsync(string content, string filePath, List<AccessibilityIssue> issues);
    }
}
