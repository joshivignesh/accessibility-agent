# Quick Start Guide

## 5-Minute Setup

### Step 1: Build
```bash
git clone https://github.com/joshivignesh/accessibility-agent.git
cd accessibility-agent
dotnet build
```

### Step 2: Scan Your Code
```bash
# Analyze without changes
dotnet run -- --scan ./your-project --mode analyze --report
```

### Step 3: View Results
```bash
# Check the report
cat a11y-report.json
```

### Step 4: Fix Issues
```bash
# Preview fixes (dry-run)
dotnet run -- --scan ./your-project --mode fix --dry-run

# Apply fixes
dotnet run -- --scan ./your-project --mode fix --backup
```

## Common Commands

```bash
# Analyze current directory
dotnet run -- --scan . --mode analyze --verbose

# Generate HTML report
dotnet run -- --scan ./src --report-format html --output report.html

# Fix specific file types
dotnet run -- --scan ./src --file-types "*.jsx,*.css" --mode fix

# Check WCAG AAA compliance
dotnet run -- --scan ./src --wcag-level AAA --mode analyze
```

## What Gets Checked?

### ✅ Automatically Detected

- Missing alt text on images
- Form fields without labels
- Broken heading hierarchy
- Non-semantic HTML structure
- Missing focus indicators (CSS)
- Icon buttons without aria-labels
- Color contrast issues (basic)
- Missing language attribute

### 🔄 Partially Supported

- Complex color contrast scenarios
- Focus order validation
- ARIA usage patterns
- Touch target sizes

## Understanding the Report

```json
{
  "totalIssuesFound": 42,
  "issues": [
    {
      "wcagCriterion": "1.1.1",        # WCAG criterion code
      "severity": "Critical",           # Critical/Major/Minor
      "filePath": "src/index.jsx",      # File location
      "line": 45,                       # Line number
      "description": "Image missing alt text",
      "suggestedFix": "Add alt='...'"   # How to fix
    }
  ],
  "compliancePercentage": 87.5         # Overall compliance score
}
```

## File Types Supported

| Type | Extensions | Detects |
|------|-----------|----------|
| HTML | .html, .cshtml | Alt text, semantic HTML, form labels |
| React | .jsx, .tsx | Props, aria-labels, keyboard support |
| CSS | .css, .scss | Focus styles, font sizing |
| JS | .js, .ts | Event handlers, keyboard support |
| VB.NET | .vb, .aspx | (In development) |

## Next Steps

1. **Review Issues** - Check high-severity items first
2. **Understand Fixes** - Read the suggested fixes
3. **Apply Changes** - Use --mode fix to auto-apply
4. **Test** - Run with screen readers/keyboard only
5. **Iterate** - Re-scan to verify fixes

## Example Walkthrough

### Scenario: React App with Accessibility Issues

```bash
# 1. Scan the app
$ dotnet run -- --scan ./my-app/src --mode analyze --report

Found 23 issues:
  🔴 Critical: 5
  🟠 Major: 12  
  🟡 Minor: 6

# 2. Review most critical
$ cat a11y-report.json | grep -A 5 Critical

# 3. Dry-run fixes
$ dotnet run -- --scan ./my-app/src --mode fix --dry-run

[DRY-RUN] Would fix 18 issues in App.jsx
[DRY-RUN] Would fix 3 issues in Button.jsx

# 4. Apply fixes
$ dotnet run -- --scan ./my-app/src --mode fix --backup

✓ Fixed 18 issues in App.jsx
✓ Fixed 3 issues in Button.jsx
✓ Fixed 2 issues in Form.jsx

# 5. Re-scan to verify
$ dotnet run -- --scan ./my-app/src --mode analyze

Found 2 issues (was 23) ✓
Compliance: 92% (was 45%)
```

## Tips & Tricks

### Exclude Files
Edit `appsettings.json` to skip node_modules, vendor, etc.

### Check Specific Criteria
Modify `WcagRuleEngine.cs` to focus on specific WCAG standards

### Extend Detectors
Add more checks by creating new detector classes

### Integrate with CI/CD
Add to GitHub Actions to check every commit

## Troubleshooting

**Q: No files found**
- Check path: `dotnet run -- --scan . --mode analyze --verbose`
- Verify file extensions are supported

**Q: Fixes aren't working**
- Try dry-run first: `--dry-run` flag
- Check file permissions
- Review `appsettings.json` settings

**Q: Too many false positives**
- Some issues need manual review
- Adjust detection rules in source code
- Report issues for improvement

---

**Ready to make your code accessible?** 🎉
