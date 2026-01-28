namespace AccessibilityAgent
{
    /// <summary>
    /// Represents a specific location in source code
    /// </summary>
    public class CodeLocation
    {
        public string FilePath { get; set; }
        public int LineNumber { get; set; }
        public int ColumnNumber { get; set; }
        public string LineContent { get; set; }
        public int StartOffset { get; set; }
        public int EndOffset { get; set; }

        public override string ToString()
        {
            return $"{FilePath}:{LineNumber}:{ColumnNumber}";
        }
    }

    /// <summary>
    /// Represents context around a code location
    /// </summary>
    public class CodeContext
    {
        public CodeLocation Location { get; set; }
        public string[] SurroundingLines { get; set; }
        public string HighlightedLine { get; set; }
        public int ContextLinesBefore { get; set; } = 2;
        public int ContextLinesAfter { get; set; } = 2;
    }
}
