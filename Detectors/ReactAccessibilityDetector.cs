using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AccessibilityAgent
{
    /// <summary>
    /// Detects accessibility issues in React/JSX components
    /// Checks for missing props, ARIA attributes, etc.
    /// </summary>
    public class ReactAccessibilityDetector
    {
        private readonly WcagRuleEngine _ruleEngine;

        public ReactAccessibilityDetector(WcagRuleEngine ruleEngine)
        {
            _ruleEngine = ruleEngine;
        }

        public async Task<List<AccessibilityIssue>> DetectAsync(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();

            // Check for missing alt props on images
            issues.AddRange(CheckMissingAltProps(content, filePath));

            // Check for missing aria-label on icon buttons
            issues.AddRange(CheckMissingAriaLabels(content, filePath));

            // Check for onClick handlers on non-button elements
            issues.AddRange(CheckOnClickHandlers(content, filePath));

            // Check for proper form labels
            issues.AddRange(CheckFormFieldLabels(content, filePath));

            // Check for accessible name on buttons
            issues.AddRange(CheckButtonAccessibleName(content, filePath));

            return await Task.FromResult(issues);
        }

        private List<AccessibilityIssue> CheckMissingAltProps(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            var imgPattern = @"<img[^>]*/>|<Image[^>]*/>";
            var matches = Regex.Matches(content, imgPattern, RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                var imgTag = match.Value;
                if (!Regex.IsMatch(imgTag, @"alt\s*=\s*['\"].*?['\"]|alt\s*=\s*\{.*?\}", RegexOptions.IgnoreCase))
                {
                    var lineNum = GetLineNumber(content, match.Index);
                    issues.Add(new AccessibilityIssue
                    {
                        FilePath = filePath,
                        Line = lineNum,
                        Column = GetColumnNumber(content, match.Index),
                        Severity = "Critical",
                        WcagCriterion = "1.1.1",
                        Description = "Image component missing alt prop",
                        DetailedExplanation = "All Image components must have an alt prop with descriptive text.",
                        SuggestedFix = "Add alt prop: alt=\"Descriptive text\"",
                        CodeContext = imgTag,
                        FileType = "react"
                    });
                }
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckMissingAriaLabels(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            // Check for button with only icon and no aria-label
            var iconButtonPattern = @"<button[^>]*>[^<]*<(Icon|svg)[^>]*>[^<]*</\1>[^<]*</button>";
            var matches = Regex.Matches(content, iconButtonPattern, RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                var buttonTag = match.Value;
                if (!Regex.IsMatch(buttonTag, @"aria-label\s*=\s*['\"].*?['\"]|aria-label\s*=\s*\{.*?\}", RegexOptions.IgnoreCase))
                {
                    var lineNum = GetLineNumber(content, match.Index);
                    issues.Add(new AccessibilityIssue
                    {
                        FilePath = filePath,
                        Line = lineNum,
                        Column = GetColumnNumber(content, match.Index),
                        Severity = "Major",
                        WcagCriterion = "4.1.2",
                        Description = "Icon button missing aria-label",
                        DetailedExplanation = "Buttons with only icons must have aria-label to describe their purpose.",
                        SuggestedFix = "Add aria-label=\"Button description\"",
                        CodeContext = buttonTag.Length > 150 ? buttonTag.Substring(0, 150) + "..." : buttonTag,
                        FileType = "react"
                    });
                }
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckOnClickHandlers(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            var divWithOnClickPattern = @"<div[^>]*onClick[^>]*>";
            var matches = Regex.Matches(content, divWithOnClickPattern, RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                var lineNum = GetLineNumber(content, match.Index);
                issues.Add(new AccessibilityIssue
                {
                    FilePath = filePath,
                    Line = lineNum,
                    Column = GetColumnNumber(content, match.Index),
                    Severity = "Major",
                    WcagCriterion = "2.1.1",
                    Description = "Non-button element with onClick handler",
                    DetailedExplanation = "Interactive elements should use semantic <button> instead of <div> with onClick.",
                    SuggestedFix = "Use <button> element instead of <div> for click handlers",
                    CodeContext = match.Value,
                    FileType = "react"
                });
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckFormFieldLabels(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            var inputPattern = @"<input[^>]*/>";
            var matches = Regex.Matches(content, inputPattern, RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                var inputTag = match.Value;
                var idMatch = Regex.Match(inputTag, @"id\s*=\s*['\"]([^'\"]*)['\"]" );

                if (idMatch.Success)
                {
                    var inputId = idMatch.Groups[1].Value;
                    var labelPattern = $@"<label[^>]*htmlFor\s*=\s*['\"]?{Regex.Escape(inputId)}['\"]?";
                    if (!Regex.IsMatch(content, labelPattern, RegexOptions.IgnoreCase))
                    {
                        var lineNum = GetLineNumber(content, match.Index);
                        issues.Add(new AccessibilityIssue
                        {
                            FilePath = filePath,
                            Line = lineNum,
                            Column = GetColumnNumber(content, match.Index),
                            Severity = "Major",
                            WcagCriterion = "3.3.2",
                            Description = "Form input missing associated label",
                            DetailedExplanation = "Form inputs must have <label> with htmlFor prop linked to input id.",
                            SuggestedFix = $"Add <label htmlFor=\"{inputId}\">Label text</label>",
                            CodeContext = inputTag,
                            FileType = "react"
                        });
                    }
                }
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckButtonAccessibleName(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            // Check for buttons without text content or aria-label
            var emptyButtonPattern = @"<button[^>]*>\s*</button>|<button[^>]*/>";
            var matches = Regex.Matches(content, emptyButtonPattern, RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                var buttonTag = match.Value;
                if (!Regex.IsMatch(buttonTag, @"aria-label\s*=|title\s*="))
                {
                    var lineNum = GetLineNumber(content, match.Index);
                    issues.Add(new AccessibilityIssue
                    {
                        FilePath = filePath,
                        Line = lineNum,
                        Column = GetColumnNumber(content, match.Index),
                        Severity = "Critical",
                        WcagCriterion = "4.1.2",
                        Description = "Button missing accessible name",
                        DetailedExplanation = "All buttons must have a text label or aria-label.",
                        SuggestedFix = "Add text content or aria-label prop to button",
                        CodeContext = buttonTag,
                        FileType = "react"
                    });
                }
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
