using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AccessibilityAgent
{
    /// <summary>
    /// Transforms code to fix accessibility issues
    /// </summary>
    public class CodeTransformer : ICodeTransformer
    {
        public async Task<(string fixedContent, List<AccessibilityIssue> fixedIssues)> TransformAsync(
            string content,
            string filePath,
            List<AccessibilityIssue> issues)
        {
            var fixedContent = content;
            var fixedIssues = new List<AccessibilityIssue>();

            // Group issues by type for batch processing
            var issuesByWcag = issues.GroupBy(x => x.WcagCriterion);

            foreach (var group in issuesByWcag)
            {
                foreach (var issue in group)
                {
                    var (newContent, wasFixed) = ApplyFix(fixedContent, issue, filePath);
                    if (wasFixed)
                    {
                        fixedContent = newContent;
                        fixedIssues.Add(issue);
                    }
                }
            }

            return await Task.FromResult((fixedContent, fixedIssues));
        }

        private (string content, bool fixed) ApplyFix(string content, AccessibilityIssue issue, string filePath)
        {
            try
            {
                return issue.WcagCriterion switch
                {
                    "1.1.1" => FixMissingAltText(content, issue),
                    "3.3.2" => FixMissingFormLabel(content, issue),
                    "1.3.1" => FixHeadingHierarchy(content, issue),
                    "4.1.2" => FixAccessibleName(content, issue),
                    "2.4.7" => FixFocusIndicator(content, issue),
                    "2.1.1" => FixKeyboardAccess(content, issue),
                    _ => (content, false)
                };
            }
            catch (Exception)
            {
                return (content, false);
            }
        }

        private (string content, bool fixed) FixMissingAltText(string content, AccessibilityIssue issue)
        {
            var lineNum = issue.Line;
            var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            if (lineNum > 0 && lineNum <= lines.Length)
            {
                var line = lines[lineNum - 1];
                var altPattern = @"<img([^>]*)>";
                var newLine = Regex.Replace(line, altPattern, m =>
                {
                    var attrs = m.Groups[1].Value;
                    if (!Regex.IsMatch(attrs, @"alt\s*=", RegexOptions.IgnoreCase))
                    {
                        return $"<img{attrs} alt=\"[Add descriptive text here]\">";
                    }
                    return m.Value;
                }, RegexOptions.IgnoreCase);

                if (newLine != line)
                {
                    lines[lineNum - 1] = newLine;
                    return (string.Join("\n", lines), true);
                }
            }

            return (content, false);
        }

        private (string content, bool fixed) FixMissingFormLabel(string content, AccessibilityIssue issue)
        {
            // Extract input id from the code context
            var idMatch = Regex.Match(issue.CodeContext, @"id\s*=\s*['\"]([^'\"]*)['\"]" );
            if (idMatch.Success)
            {
                var inputId = idMatch.Groups[1].Value;
                var labelTag = $"<label for=\"{inputId}\">Label text</label>\n";
                var lineNum = issue.Line;
                var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                if (lineNum > 0 && lineNum <= lines.Length)
                {
                    Array.Resize(ref lines, lines.Length + 1);
                    for (int i = lines.Length - 1; i > lineNum; i--)
                    {
                        lines[i] = lines[i - 1];
                    }
                    lines[lineNum] = labelTag;
                    return (string.Join("\n", lines), true);
                }
            }

            return (content, false);
        }

        private (string content, bool fixed) FixHeadingHierarchy(string content, AccessibilityIssue issue)
        {
            // Would implement heading level adjustment
            return (content, false);
        }

        private (string content, bool fixed) FixAccessibleName(string content, AccessibilityIssue issue)
        {
            var lineNum = issue.Line;
            var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            if (lineNum > 0 && lineNum <= lines.Length)
            {
                var line = lines[lineNum - 1];
                if (Regex.IsMatch(line, @"<button[^>]*>\s*</button>", RegexOptions.IgnoreCase))
                {
                    var newLine = Regex.Replace(line, @"<button([^>]*)>\s*</button>",
                        m => $"<button{m.Groups[1].Value} aria-label=\"[Add button label]\"></button>",
                        RegexOptions.IgnoreCase);

                    if (newLine != line)
                    {
                        lines[lineNum - 1] = newLine;
                        return (string.Join("\n", lines), true);
                    }
                }
            }

            return (content, false);
        }

        private (string content, bool fixed) FixFocusIndicator(string content, AccessibilityIssue issue)
        {
            // Would add focus styles if missing
            return (content, false);
        }

        private (string content, bool fixed) FixKeyboardAccess(string content, AccessibilityIssue issue)
        {
            // Would convert div onclick to button
            return (content, false);
        }
    }
}
