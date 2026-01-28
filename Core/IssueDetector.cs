using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AccessibilityAgent
{
    /// <summary>
    /// Main issue detector that routes to appropriate specialized detectors
    /// </summary>
    public class IssueDetector : IIssueDetector
    {
        private readonly HtmlAccessibilityDetector _htmlDetector;
        private readonly ReactAccessibilityDetector _reactDetector;
        private readonly CssAccessibilityDetector _cssDetector;
        private readonly WcagRuleEngine _ruleEngine;

        public IssueDetector(
            HtmlAccessibilityDetector htmlDetector,
            ReactAccessibilityDetector reactDetector,
            CssAccessibilityDetector cssDetector,
            WcagRuleEngine ruleEngine)
        {
            _htmlDetector = htmlDetector;
            _reactDetector = reactDetector;
            _cssDetector = cssDetector;
            _ruleEngine = ruleEngine;
        }

        public async Task<List<AccessibilityIssue>> DetectIssuesAsync(string content, string filePath, string fileType)
        {
            var issues = new List<AccessibilityIssue>();

            try
            {
                switch (fileType.ToLower())
                {
                    case "html":
                        issues = await _htmlDetector.DetectAsync(content, filePath);
                        break;
                    case "react":
                        issues = await _reactDetector.DetectAsync(content, filePath);
                        break;
                    case "css":
                        issues = await _cssDetector.DetectAsync(content, filePath);
                        break;
                    case "javascript":
                    case "vbnet":
                        // Additional detectors can be added here
                        break;
                    default:
                        // Unknown file type
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error detecting issues in {filePath}: {ex.Message}");
            }

            return issues;
        }
    }
}
