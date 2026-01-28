using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AccessibilityAgent
{
    /// <summary>
    /// Validates color contrast according to WCAG 2.2 standards
    /// </summary>
    public class ColorContrastChecker
    {
        // WCAG 2.2 contrast ratios
        public const double CONTRAST_NORMAL_AA = 4.5;
        public const double CONTRAST_LARGE_AA = 3.0;
        public const double CONTRAST_UI_AA = 3.0;
        public const double CONTRAST_NORMAL_AAA = 7.0;
        public const double CONTRAST_LARGE_AAA = 4.5;

        /// <summary>
        /// Calculate relative luminance of a color
        /// Based on WCAG 2.0 formula
        /// </summary>
        public double GetRelativeLuminance(string hexColor)
        {
            if (!IsValidHexColor(hexColor))
                return 0;

            var rgb = HexToRgb(hexColor);
            var r = GetSRGBValue(rgb.R);
            var g = GetSRGBValue(rgb.G);
            var b = GetSRGBValue(rgb.B);

            return 0.2126 * r + 0.7152 * g + 0.0722 * b;
        }

        /// <summary>
        /// Calculate contrast ratio between two colors
        /// Returns value between 1 and 21
        /// </summary>
        public double GetContrastRatio(string color1, string color2)
        {
            var lum1 = GetRelativeLuminance(color1);
            var lum2 = GetRelativeLuminance(color2);

            var lighter = Math.Max(lum1, lum2);
            var darker = Math.Min(lum1, lum2);

            return (lighter + 0.05) / (darker + 0.05);
        }

        /// <summary>
        /// Check if contrast ratio meets WCAG AA standard
        /// </summary>
        public bool MeetsWcagAA(double contrastRatio, bool isLargeText = false)
        {
            var required = isLargeText ? CONTRAST_LARGE_AA : CONTRAST_NORMAL_AA;
            return contrastRatio >= required;
        }

        /// <summary>
        /// Check if contrast ratio meets WCAG AAA standard
        /// </summary>
        public bool MeetsWcagAAA(double contrastRatio, bool isLargeText = false)
        {
            var required = isLargeText ? CONTRAST_LARGE_AAA : CONTRAST_NORMAL_AAA;
            return contrastRatio >= required;
        }

        /// <summary>
        /// Extract colors from CSS content
        /// </summary>
        public List<(string property, string color)> ExtractColorsFromCss(string cssContent)
        {
            var colors = new List<(string, string)>();
            var colorPatterns = new[]
            {
                @"color\s*:\s*(#[0-9a-fA-F]{3,8}|rgb[a]?\([^)]+\)|[a-z]+)",
                @"background-color\s*:\s*(#[0-9a-fA-F]{3,8}|rgb[a]?\([^)]+\)|[a-z]+)",
                @"border-color\s*:\s*(#[0-9a-fA-F]{3,8}|rgb[a]?\([^)]+\)|[a-z]+)"
            };

            foreach (var pattern in colorPatterns)
            {
                var matches = Regex.Matches(cssContent, pattern, RegexOptions.IgnoreCase);
                foreach (Match match in matches)
                {
                    if (match.Groups.Count > 1)
                    {
                        colors.Add((match.Groups[0].Value, match.Groups[1].Value));
                    }
                }
            }

            return colors;
        }

        /// <summary>
        /// Check if text size qualifies as "large" per WCAG
        /// </summary>
        public bool IsLargeText(string fontSize, string fontWeight)
        {
            var size = ParseFontSize(fontSize);
            var weight = ParseFontWeight(fontWeight);

            // Large: >= 18pt OR >= 14pt bold
            if (size >= 18) return true;
            if (size >= 14 && weight >= 700) return true;
            return false;
        }

        private bool IsValidHexColor(string color)
        {
            return Regex.IsMatch(color, @"^#[0-9a-fA-F]{3}$|^#[0-9a-fA-F]{6}$|^#[0-9a-fA-F]{8}$");
        }

        private (byte R, byte G, byte B) HexToRgb(string hex)
        {
            hex = hex.TrimStart('#');
            if (hex.Length == 3)
            {
                hex = string.Concat(hex.Select(c => new string(c, 2)));
            }

            var r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            var g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            var b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);

            return (r, g, b);
        }

        private double GetSRGBValue(byte colorComponent)
        {
            var value = colorComponent / 255.0;
            return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        private double ParseFontSize(string fontSize)
        {
            if (string.IsNullOrEmpty(fontSize)) return 14;
            var match = Regex.Match(fontSize, @"(\d+)");
            return match.Success ? int.Parse(match.Groups[1].Value) : 14;
        }

        private int ParseFontWeight(string fontWeight)
        {
            if (string.IsNullOrEmpty(fontWeight)) return 400;
            return fontWeight.ToLower() switch
            {
                "bold" => 700,
                "normal" => 400,
                "lighter" => 300,
                _ => int.TryParse(fontWeight, out var weight) ? weight : 400
            };
        }
    }
}
