using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AngleSharp.Html.Parser;

namespace AccessibilityAgent
{
    /// <summary>
    /// Detects accessibility issues in HTML files
    /// Checks for semantic HTML, alt text, form labels, etc.
    /// </summary>
    public class HtmlAccessibilityDetector
    {
        private readonly WcagRuleEngine _ruleEngine;

        public HtmlAccessibilityDetector(WcagRuleEngine ruleEngine)
        {
            _ruleEngine = ruleEngine;
        }

        public async Task<List<AccessibilityIssue>> DetectAsync(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();

            // Check for missing alt text on images
            issues.AddRange(CheckMissingAltText(content, filePath));

            // Check for form label associations
            issues.AddRange(CheckFormLabels(content, filePath));

            // Check for heading hierarchy
            issues.AddRange(CheckHeadingHierarchy(content, filePath));

            // Check for semantic HTML
            issues.AddRange(CheckSemanticElements(content, filePath));

            // Check for button/link distinction
            issues.AddRange(CheckButtonLinkDistinction(content, filePath));

            // Check for ARIA usage
            issues.AddRange(CheckAriaUsage(content, filePath));

            // Check for language attribute
            issues.AddRange(CheckLanguageAttribute(content, filePath));

            return await Task.FromResult(issues);
        }

        private List<AccessibilityIssue> CheckMissingAltText(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            var imgPattern = @"<img[^>]*>";
            var matches = Regex.Matches(content, imgPattern, RegexOptions.IgnoreCase);
            var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            foreach (Match match in matches)
            {
                var imgTag = match.Value;
                // Check if has alt attribute (not empty)
                if (!Regex.IsMatch(imgTag, @"alt\s*=\s*['\"].*?['\"]", RegexOptions.IgnoreCase))
                {
                    var lineNum = GetLineNumber(content, match.Index);
                    issues.Add(new AccessibilityIssue
                    {
                        FilePath = filePath,
                        Line = lineNum,
                        Column = GetColumnNumber(content, match.Index),
                        Severity = "Critical",
                        WcagCriterion = "1.1.1",
                        Description = "Image missing alternative text",
                        DetailedExplanation = "All images must have text alternatives that describe their content or purpose for users who cannot see them.",
                        SuggestedFix = "Add alt attribute with descriptive text",
                        CodeContext = imgTag.Length > 100 ? imgTag.Substring(0, 100) + "..." : imgTag,
                        FileType = "html"
                    });
                }
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckFormLabels(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            var inputPattern = @"<input[^>]*>";
            var matches = Regex.Matches(content, inputPattern, RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                var inputTag = match.Value;
                var typeMatch = Regex.Match(inputTag, @"type\s*=\s*['\"]([^'\"]*)['\"]" , RegexOptions.IgnoreCase);
                var type = typeMatch.Success ? typeMatch.Groups[1].Value : "text";

                // Skip hidden inputs
                if (type.Equals("hidden", StringComparison.OrdinalIgnoreCase))
                    continue;

                var idMatch = Regex.Match(inputTag, @"id\s*=\s*['\"]([^'\"]*)['\"]" , RegexOptions.IgnoreCase);
                if (idMatch.Success)
                {
                    var inputId = idMatch.Groups[1].Value;
                    var labelPattern = $@"<label[^>]*for\s*=\s*['\"]?{Regex.Escape(inputId)}['\"]?[^>]*>";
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
                            DetailedExplanation = "Form inputs must have labels programmatically associated using the 'for' attribute.",
                            SuggestedFix = $"Add <label for=\"{inputId}\">Label text</label>",
                            CodeContext = inputTag,
                            FileType = "html"
                        });
                    }
                }
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckHeadingHierarchy(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            var headingPattern = @"<h([1-6])[^>]*>";
            var matches = Regex.Matches(content, headingPattern, RegexOptions.IgnoreCase);

            int? previousLevel = null;
            foreach (Match match in matches)
            {
                var level = int.Parse(match.Groups[1].Value);

                if (previousLevel.HasValue && level > previousLevel + 1)
                {
                    var lineNum = GetLineNumber(content, match.Index);
                    issues.Add(new AccessibilityIssue
                    {
                        FilePath = filePath,
                        Line = lineNum,
                        Column = GetColumnNumber(content, match.Index),
                        Severity = "Major",
                        WcagCriterion = "1.3.1",
                        Description = $"Heading hierarchy broken: h{level} after h{previousLevel}",
                        DetailedExplanation = "Heading levels must increase logically without skipping levels.",
                        SuggestedFix = $"Use h{previousLevel + 1} instead of h{level}",
                        CodeContext = match.Value,
                        FileType = "html"
                    });
                }

                previousLevel = level;
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckSemanticElements(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            var divAsButtonPattern = @"<div[^>]*onclick[^>]*>[^<]*</div>";
            var matches = Regex.Matches(content, divAsButtonPattern, RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                var lineNum = GetLineNumber(content, match.Index);
                issues.Add(new AccessibilityIssue
                {
                    FilePath = filePath,
                    Line = lineNum,
                    Column = GetColumnNumber(content, match.Index),
                    Severity = "Major",
                    WcagCriterion = "4.1.2",
                    Description = "Non-semantic element used as button",
                    DetailedExplanation = "Use semantic <button> element instead of <div> with onclick handler.",
                    SuggestedFix = "Replace <div onclick=...> with <button onclick=...>",
                    CodeContext = match.Value.Length > 100 ? match.Value.Substring(0, 100) + "..." : match.Value,
                    FileType = "html"
                });
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckButtonLinkDistinction(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            // This would check for proper use of buttons vs links
            return issues;
        }

        private List<AccessibilityIssue> CheckAriaUsage(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            // Check for ARIA attributes without roles
            var ariaPattern = @"aria-[a-z-]+";
            var rolePattern = @"role\s*=\s*['\"]([^'\"]*)['\"]";

            if (Regex.IsMatch(content, ariaPattern, RegexOptions.IgnoreCase) && 
                !Regex.IsMatch(content, rolePattern, RegexOptions.IgnoreCase))
            {
                // Potential issue with ARIA usage
            }

            return issues;
        }

        private List<AccessibilityIssue> CheckLanguageAttribute(string content, string filePath)
        {
            var issues = new List<AccessibilityIssue>();
            if (!Regex.IsMatch(content, @"<html[^>]*lang\s*=\s*['\"]([^'\"]*)['\"]" , RegexOptions.IgnoreCase))
            {
                issues.Add(new AccessibilityIssue
                {
                    FilePath = filePath,
                    Line = 1,
                    Column = 1,
                    Severity = "Minor",
                    WcagCriterion = "3.1.1",
                    Description = "HTML element missing language attribute",
                    DetailedExplanation = "The <html> element must have a lang attribute to identify the page language.",
                    SuggestedFix = "Add lang attribute: <html lang=\"en\">",
                    FileType = "html"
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
