# Contributing to Accessibility Agent

We welcome contributions! This guide will help you get started.

## Code of Conduct

Be respectful and inclusive. Accessibility benefits everyone.

## How to Contribute

### 1. Fork & Clone

```bash
git clone https://github.com/yourusername/accessibility-agent.git
cd accessibility-agent
git checkout -b feature/your-feature
```

### 2. Make Your Changes

- Follow C# naming conventions (PascalCase for public members)
- Add meaningful comments for complex logic
- Keep methods focused and testable
- Update relevant documentation

### 3. Test Your Changes

```bash
dotnet test
dotnet run -- --scan ./test-files --mode analyze
```

### 4. Commit & Push

```bash
git add .
git commit -m "Add feature: Brief description"
git push origin feature/your-feature
```

### 5. Submit Pull Request

Create a PR with:
- Clear title and description
- Link to any related issues
- Before/after examples if applicable

## Development Areas

### High Priority

- [ ] Complete CSS color contrast detection
- [ ] VB.NET control accessibility checks
- [ ] JavaScript keyboard event validation
- [ ] Comprehensive test suite
- [ ] HTML report generation

### Medium Priority

- [ ] Focus order detection
- [ ] Touch target size validation
- [ ] ARIA role validation
- [ ] Error message detection
- [ ] Performance optimization

### Nice to Have

- [ ] IDE extensions (VS Code, Visual Studio)
- [ ] GitHub Actions workflow
- [ ] Web-based dashboard
- [ ] Configuration UI
- [ ] Multi-language support

## Adding a New Detector

1. **Create a detector class** in `Detectors/` folder:

```csharp
public class NewAccessibilityDetector
{
    public async Task<List<AccessibilityIssue>> DetectAsync(string content, string filePath)
    {
        var issues = new List<AccessibilityIssue>();
        // Detection logic here
        return await Task.FromResult(issues);
    }
}
```

2. **Register in IssueDetector.cs**:

```csharp
public async Task<List<AccessibilityIssue>> DetectIssuesAsync(string content, string filePath, string fileType)
{
    switch (fileType.ToLower())
    {
        case "newtype":
            issues = await _newDetector.DetectAsync(content, filePath);
            break;
    }
}
```

3. **Add tests** in `Tests/` folder

4. **Document** in `WCAG_MAPPING.md`

## Code Style

```csharp
// Use meaningful names
private bool HasAccessibleName(string element) { }

// Add XML documentation for public members
/// <summary>
/// Detects missing alt text on images
/// </summary>
public List<AccessibilityIssue> CheckMissingAltText(string html) { }

// Use async/await appropriately
public async Task<List<AccessibilityIssue>> DetectAsync(string content) { }
```

## Testing

```csharp
[TestFixture]
public class AccessibilityTests
{
    [Test]
    public void MissingAltText_ReturnsIssue()
    {
        var detector = new HtmlAccessibilityDetector();
        var issues = detector.DetectAsync("<img src='test.png'>");
        
        Assert.That(issues, Has.Count.GreaterThan(0));
        Assert.That(issues[0].WcagCriterion, Is.EqualTo("1.1.1"));
    }
}
```

## Documentation

Update relevant docs when:
- Adding new features
- Changing CLI arguments
- Implementing WCAG criteria
- Fixing critical bugs

## Questions?

- Check existing [Issues](https://github.com/joshivignesh/accessibility-agent/issues)
- Review [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- Ask in discussions

---

Thank you for making the web more accessible! ♥
