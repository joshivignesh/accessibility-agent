# Installation & Setup Guide

## Prerequisites

- **.NET SDK 8.0** or higher ([Download](https://dotnet.microsoft.com/download))
- **Git** for cloning the repository
- A code editor (VS Code, Visual Studio, etc.)

## Installation Steps

### 1. Clone the Repository

```bash
git clone https://github.com/joshivignesh/accessibility-agent.git
cd accessibility-agent
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Build the Project

```bash
dotnet build
```

### 4. Run Initial Test

```bash
dotnet run -- --help
```

You should see the help message with available commands.

## Configuration

Edit `appsettings.json` to customize:

```json
{
  "AccessibilitySettings": {
    "WcagLevel": "AA",              # Target WCAG level (A, AA, AAA)
    "MinimumContrastRatio": 4.5,    # Color contrast requirement
    "MinimumTouchTargetSize": 44,   # Touch target size in pixels
    "CheckReactProps": true,        # Enable React-specific checks
    "CheckSemanticHtml": true,      # Check for semantic HTML
    "CheckFormLabels": true,        # Check form field labels
    "CheckColorContrast": true,     # Check color contrast
    "CheckKeyboardNav": true,       # Check keyboard accessibility
    "AutoFixEnabled": true,         # Enable auto-fixing
    "BackupFiles": true,            # Backup before modifying
    "MaxFileSizeKb": 1000           # Skip very large files
  }
}
```

## Project Structure

```
accessibility-agent/
├── Core/                          # Core analysis logic
│   ├── AccessibilityAnalyzer.cs   # Main orchestrator
│   ├── IssueDetector.cs           # Routes to specialized detectors
│   └── CodeTransformer.cs         # Applies fixes
│
├── Detectors/                     # Specialized issue detectors
│   ├── HtmlAccessibilityDetector.cs
│   ├── ReactAccessibilityDetector.cs
│   ├── CssAccessibilityDetector.cs
│   └── JavaScriptDetector.cs
│
├── Fixers/                        # Will contain fix implementations
│   └── (Auto-fix implementations)
│
├── Models/                        # Data models
│   ├── AccessibilityIssue.cs
│   └── CodeLocation.cs
│
├── Utilities/                     # Helper classes
│   ├── ColorContrastChecker.cs
│   ├── WcagRuleEngine.cs
│   └── FileProcessor.cs
│
├── Program.cs                     # CLI entry point
├── appsettings.json               # Configuration
├── AccessibilityAgent.csproj      # Project file
└── README.md                      # Main documentation
```

## Running the Agent

### Analyze a Directory

```bash
# Basic analysis
dotnet run -- --scan ./src --mode analyze

# With detailed report
dotnet run -- --scan ./src --mode analyze --report --verbose

# Generate JSON report
dotnet run -- --scan ./src --report-format json --output a11y-report.json
```

### Fix Issues

```bash
# Preview fixes (dry-run)
dotnet run -- --scan ./src --mode fix --dry-run

# Apply fixes with backup
dotnet run -- --scan ./src --mode fix --backup

# Fix without backup (use with caution)
dotnet run -- --scan ./src --mode fix
```

## Next Steps

1. **Configure Accessibility Rules** - Edit `WcagRuleEngine.cs` to add/modify rules
2. **Extend Detectors** - Add more specialized detectors for specific patterns
3. **Implement Fixers** - Create automated fix implementations
4. **Add Tests** - Build comprehensive test suite
5. **CI/CD Integration** - Set up GitHub Actions workflow

## Troubleshooting

### Build Fails

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Permission Issues

On Unix/Linux:
```bash
chmod +x ./run.sh
./run.sh
```

### File Read Errors

Ensure the scan directory path exists and you have read permissions:
```bash
ls -la ./src  # Check directory exists
```

## Support

For issues or questions:
1. Check existing [GitHub Issues](https://github.com/joshivignesh/accessibility-agent/issues)
2. Review the [README.md](README.md)
3. Consult [WCAG 2.2 Guidelines](https://www.w3.org/TR/WCAG22/)

---

**Happy Accessibility Scanning!** 🙋
