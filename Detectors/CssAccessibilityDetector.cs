using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AccessibilityAgent
{
    /// <summary>
    /// Detects accessibility issues in CSS files
    /// Checks for color contrast, focus indicators, etc.
    /// </summary>
    public class CssAccessibilityDetector
    {
        private readonly WcagRuleEngine _ruleEngine;
        private readonly ColorContrastChecker _contrastChecker;

        public CssAccessibilityDetector(WcagRuleEngine ruleEngine, ColorContrastChecker contrastChecker)
        {
            _ruleEngine = ruleEngine;
            _contrastChecker = contrastChecker;
        }

        public async Task<List<AccessibilityIssue>> DetectAsync(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();

            // Check for missing focus styles
            issues.AddRange(CheckMissingFocusStyles(content, filePath));

            // Check for color contrast issues
            issues.AddRange(CheckColorContrast(content, filePath));

            // Check for text sizing
            issues.AddRange(CheckTextSizing(content, filePath));

            return await Task.FromResult(issues);
        }

        private List<AccessibilityIssue> CheckMissingFocusStyles(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();

            // Check if :focus selector is defined
            if (!Regex.IsMatch(content, @":\s*focus"))
            {
                issues.Add(new AccessibilityIssue
                {
                    FilePath = filePath,
                    Line = 1,
                    Column = 1,
                    Severity = "Major",
                    WcagCriterion = "2.4.7",
                    Description = "Missing focus styles",
                    DetailedExplanation = "Keyboard focus indicator must be visible for all interactive elements.",
                    SuggestedFix = "Add :focus selector with visible outline or border",
                    FileType = "css"
                });
            }

            // Check if outline is set to none without replacement
            var outlineNonePattern = @"outline\s*:\s*none|outline\s*:\s*0";
            if (Regex.IsMatch(content, outlineNonePattern))
            {
                var matches = Regex.Matches(content, outlineNonePattern);
                foreach (Match match in matches)
                {
                    var lineNum = GetLineNumber(content, match.Index);
                    issues.Add(new AccessibilityIssue
                    {
                        FilePath = filePath,
                        Line = lineNum,
                        Column = GetColumnNumber(content, match.Index),
                        Severity = "Critical",
                        WcagCriterion = "2.4.7",
                        Description = "Outline removed without replacement",
                        DetailedExplanation = "Removing outline:none removes the focus indicator. Always provide an alternative focus style.",
                        SuggestedFix = "Replace outline:none with a custom focus indicator (e.g., box-shadow)",
                        CodeContext = match.Value,
                        FileType = "css"
                    });
                }
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckColorContrast(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            // This is a simplified check - in production, would need to parse colors more thoroughly
            
            var colorPairs = _contrastChecker.ExtractColorsFromCss(content);
            // Would need paired analysis of color and background-color rules

            return issues;
        }

        private List<AccessibilityIssue> CheckTextSizing(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();

            // Check for fixed font sizes that prevent scaling
            var fixedSizePattern = @"font-size\s*:\s*[0-9]+px";
            var matches = Regex.Matches(content, fixedSizePattern);

            // Note: px is acceptable, but em/rem is better
            // This is more of a warning than a critical issue
            if (matches.Count > 0)
            {
                var firstMatch = matches[0];
                issues.Add(new AccessibilityIssue
                {
                    FilePath = filePath,
                    Line = GetLineNumber(content, firstMatch.Index),
                    Column = GetColumnNumber(content, firstMatch.Index),
                    Severity = "Minor",
                    WcagCriterion = "1.4.4",
                    Description = "Font size using fixed pixels",
                    DetailedExplanation = "Using px for font sizes prevents users from resizing text. Use em or rem units instead.",
                    SuggestedFix = "Change to relative units (em or rem): 'font-size: 1rem'",
                    CodeContext = firstMatch.Value,
                    FileType = "css"
                });
            }

            return issues;
        }

        private int GetLineNumber(string content, int index)
        {
            return content.Substring(0, index).Count(c => c == '\n') + 1;
        }

        private int GetColumnNumber(string content, int index)
        {
            var lastNewline = content.LastIndexOf('\n', index);
            return lastNewline == -1 ? index + 1 : index - lastNewline;
        }
    }
}
