using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessibilityAgent
{
    /// <summary>
    /// Evaluates WCAG 2.2 rules and determines severity
    /// </summary>
    public class WcagRuleEngine
    {
        private readonly Dictionary<string, WcagRule> _rules;

        public WcagRuleEngine()
        {
            _rules = InitializeWcagRules();
        }

        /// <summary>
        /// Get rule details by criterion
        /// </summary>
        public WcagRule GetRule(string criterion)
        {
            return _rules.ContainsKey(criterion) ? _rules[criterion] : null;
        }

        /// <summary>
        /// Get severity for a WCAG criterion
        /// </summary>
        public string GetSeverity(string criterion, string wcagLevel = "AA")
        {
            var rule = GetRule(criterion);
            if (rule == null) return "Minor";

            // WCAG Level AA violations
            if (wcagLevel == "AA")
            {
                return rule.IsLevelA ? "Critical" : "Major";
            }

            // WCAG Level AAA violations
            if (wcagLevel == "AAA")
            {
                return rule.IsLevelA ? "Critical" : rule.IsLevelAA ? "Major" : "Minor";
            }

            return "Minor";
        }

        private Dictionary<string, WcagRule> InitializeWcagRules()
        {
            return new Dictionary<string, WcagRule>
            {
                // Perceivable (1.x)
                { "1.1.1", new WcagRule { Criterion = "1.1.1", Title = "Non-text Content", IsLevelA = true, Description = "All non-text content must have text alternatives" } },
                { "1.4.3", new WcagRule { Criterion = "1.4.3", Title = "Contrast (Minimum)", IsLevelAA = true, Description = "Text must have 4.5:1 contrast ratio (normal), 3:1 for large text" } },
                { "1.3.1", new WcagRule { Criterion = "1.3.1", Title = "Info and Relationships", IsLevelA = true, Description = "Information must be conveyed through semantic structure" } },

                // Operable (2.x)
                { "2.1.1", new WcagRule { Criterion = "2.1.1", Title = "Keyboard", IsLevelA = true, Description = "All functionality must be available from keyboard" } },
                { "2.4.3", new WcagRule { Criterion = "2.4.3", Title = "Focus Order", IsLevelA = true, Description = "Focus order must be logical and meaningful" } },
                { "2.4.7", new WcagRule { Criterion = "2.4.7", Title = "Focus Visible", IsLevelAA = true, Description = "Keyboard focus indicator must be visible" } },
                { "2.5.1", new WcagRule { Criterion = "2.5.1", Title = "Pointer Gestures", IsLevelA = true, Description = "Functionality must be available without complex gestures" } },
                { "2.5.5", new WcagRule { Criterion = "2.5.5", Title = "Target Size", IsLevelAAA = true, Description = "Interactive targets must be at least 44x44 CSS pixels" } },

                // Understandable (3.x)
                { "3.3.1", new WcagRule { Criterion = "3.3.1", Title = "Error Identification", IsLevelA = true, Description = "Form errors must be clearly identified" } },
                { "3.3.2", new WcagRule { Criterion = "3.3.2", Title = "Labels or Instructions", IsLevelA = true, Description = "Form fields must have labels or instructions" } },
                { "3.3.3", new WcagRule { Criterion = "3.3.3", Title = "Error Suggestion", IsLevelAA = true, Description = "Error messages should suggest corrections" } },

                // Robust (4.x)
                { "4.1.2", new WcagRule { Criterion = "4.1.2", Title = "Name, Role, Value", IsLevelA = true, Description = "Components must have accessible name, role, and value" } },
                { "4.1.3", new WcagRule { Criterion = "4.1.3", Title = "Status Messages", IsLevelAA = true, Description = "Status messages must be announced to assistive technologies" } }
            };
        }
    }

    public class WcagRule
    {
        public string Criterion { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsLevelA { get; set; }
        public bool IsLevelAA { get; set; }
        public bool IsLevelAAA { get; set; }
    }
}
