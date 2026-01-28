using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AccessibilityAgent
{
    /// <summary>
    /// Handles file discovery and processing
    /// </summary>
    public class FileProcessor
    {
        private readonly List<string> _supportedExtensions = new()
        {
            ".html", ".cshtml", ".razor",  // HTML
            ".jsx", ".tsx",                // React
            ".js", ".ts",                  // JavaScript
            ".css", ".scss", ".less",     // Styles
            ".vb", ".aspx"                 // VB.NET
        };

        private readonly List<string> _excludePatterns = new()
        {
            "node_modules",
            ".git",
            "dist",
            "build",
            "bin",
            "obj",
            ".min.js",
            ".min.css",
            "vendor"
        };

        /// <summary>
        /// Get all supported files in a directory
        /// </summary>
        public async Task<List<string>> GetFilesAsync(string directoryPath)
        {
            var files = new List<string>();

            try
            {
                var enumerationOptions = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };
                var allFiles = Directory.EnumerateFiles(directoryPath, "*", enumerationOptions);

                foreach (var file in allFiles)
                {
                    if (ShouldProcessFile(file))
                    {
                        files.Add(file);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"Error reading files from {directoryPath}: {ex.Message}", ex);
            }

            return await Task.FromResult(files);
        }

        /// <summary>
        /// Determine if file should be processed
        /// </summary>
        private bool ShouldProcessFile(string filePath)
        {
            // Check extension
            var extension = Path.GetExtension(filePath).ToLower();
            if (!_supportedExtensions.Contains(extension))
                return false;

            // Check exclude patterns
            var relativePath = filePath.Replace("\\", "/");
            foreach (var pattern in _excludePatterns)
            {
                if (Regex.IsMatch(relativePath, $"(^|/){Regex.Escape(pattern)}($|/)", RegexOptions.IgnoreCase))
                    return false;

                if (filePath.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Get file type for accessibility analysis
        /// </summary>
        public string GetFileType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();
            return extension switch
            {
                ".html" or ".cshtml" or ".razor" => "html",
                ".jsx" or ".tsx" => "react",
                ".js" or ".ts" => "javascript",
                ".css" or ".scss" or ".less" => "css",
                ".vb" or ".aspx" => "vbnet",
                _ => "unknown"
            };
        }

        /// <summary>
        /// Read file content asynchronously
        /// </summary>
        public async Task<string> ReadFileAsync(string filePath)
        {
            try
            {
                return await File.ReadAllTextAsync(filePath);
            }
            catch (Exception ex)
            {
                throw new IOException($"Error reading file {filePath}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Write file content asynchronously
        /// </summary>
        public async Task WriteFileAsync(string filePath, string content, bool backup = true)
        {
            try
            {
                if (backup && File.Exists(filePath))
                {
                    var backupPath = $"{filePath}.bak";
                    File.Copy(filePath, backupPath, overwrite: true);
                }

                await File.WriteAllTextAsync(filePath, content);
            }
            catch (Exception ex)
            {
                throw new IOException($"Error writing file {filePath}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get number of lines in file
        /// </summary>
        public int GetLineCount(string content)
        {
            if (string.IsNullOrEmpty(content))
                return 0;
            return content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None).Length;
        }

        /// <summary>
        /// Get line content from text
        /// </summary>
        public string GetLine(string content, int lineNumber)
        {
            var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            if (lineNumber > 0 && lineNumber <= lines.Length)
                return lines[lineNumber - 1];
            return string.Empty;
        }
    }
}
