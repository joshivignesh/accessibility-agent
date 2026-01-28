using System;
using System.Collections.Generic;

namespace AccessibilityAgent
{
    /// <summary>
    /// Represents an accessibility issue found in code
    /// Maps to WCAG 2.2 success criteria
    /// </summary>
    public class AccessibilityIssue
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FilePath { get; set; }
        public int Line { get; set; }
        public int Column { get; set; }
        public string Severity { get; set; } // Critical, Major, Minor
        public string WcagCriterion { get; set; } // e.g., "1.4.3", "2.1.1"
        public string Description { get; set; }
        public string DetailedExplanation { get; set; }
        public string SuggestedFix { get; set; }
        public string CodeContext { get; set; } // The problematic code snippet
        public List<string> AffectedElements { get; set; } = new();
        public DateTime DetectedAt { get; set; } = DateTime.UtcNow;
        public bool IsFixed { get; set; }
        public string FileType { get; set; } // html, jsx, css, js, vb, etc.
    }

    /// <summary>
    /// Fix suggestion for an accessibility issue
    /// </summary>
    public class FixSuggestion
    {
        public string OriginalCode { get; set; }
        public string FixedCode { get; set; }
        public string Explanation { get; set; }
        public int Confidence { get; set; } // 0-100
        public List<string> PreviewLines { get; set; } = new();
    }

    /// <summary>
    /// Result of analyzing and/or fixing a codebase
    /// </summary>
    public class AccessibilityAnalysisResult
    {
        public List<AccessibilityIssue> Issues { get; set; } = new();
        public int TotalFilesScanned { get; set; }
        public int TotalIssuesFound { get; set; }
        public Dictionary<string, int> IssuesByWcagCriterion { get; set; } = new();
        public Dictionary<string, int> IssuesBySeverity { get; set; } = new();
        public double CompliancePercentage { get; set; }
        public TimeSpan ScanDuration { get; set; }
        public DateTime ScannedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Result of fix operation
    /// </summary>
    public class FixOperationResult
    {
        public int Fixed { get; set; }
        public int Failed { get; set; }
        public int Skipped { get; set; }
        public List<AccessibilityIssue> Issues { get; set; } = new();
        public List<string> FilesModified { get; set; } = new();
        public List<string> Errors { get; set; } = new();
    }
}
