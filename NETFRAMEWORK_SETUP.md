# Accessibility Agent for .NET Framework 4.x Projects

## Overview

This guide adapts the Accessibility Agent for **ASP.NET 4.6+** projects (WebForms, MVC, Razor).

## Key Differences from .NET Core

| Aspect | .NET Core 8 | .NET Framework 4.6+ |
|--------|-----------|---------------------|
| **Target Framework** | `net8.0` | `net462` or `net472` |
| **ASP.NET Web Server** | Kestrel (standalone) | IIS (integrated pipeline) |
| **File Types** | `.cshtml`, `.razor` | `.aspx`, `.ascx`, `.master`, `.asax` |
| **Controls** | HTML helpers, Tag helpers | Server controls (`asp:*`) |
| **Compilation** | JIT only | JIT + NGEN |

## Setup for .NET Framework

### Option 1: Adapt Agent as .NET Framework Console App (Recommended)

Convert the agent to **target .NET Framework 4.6.2 or 4.7.2**:

#### Step 1: Update Project File

**Old (NET8):**
```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>
  <TargetFramework>net8.0</TargetFramework>
</PropertyGroup>
```

**New (NET462):**
```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>
  <TargetFramework>net462</TargetFramework>
  <AppDesignerFolder>Properties</AppDesignerFolder>
</PropertyGroup>
```

Or for **Framework 4.7.2**:
```xml
<TargetFramework>net472</TargetFramework>
```

#### Step 2: Update Dependencies

**Replace modern packages:**

```xml
<!-- Remove these .NET 8 packages -->
<!-- Microsoft.Extensions.Configuration.Json -->
<!-- Microsoft.Extensions.DependencyInjection -->

<!-- Add .NET 4.x alternatives -->
<ItemGroup>
  <PackageReference Include="Unity" Version="5.11.10" />
  <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
  <PackageReference Include="HtmlAgilityPack" Version="1.11.54" />
  <PackageReference Include="System.Reflection.Metadata" Version="1.6.0" />
</ItemGroup>
```

#### Step 3: Refactor Dependency Injection

**Old (IServiceProvider):**
```csharp
var services = new ServiceCollection();
var serviceProvider = services.BuildServiceProvider();
```

**New (Unity Container):**
```csharp
var container = new UnityContainer();
container.RegisterType<IAccessibilityAnalyzer, AccessibilityAnalyzer>();
container.RegisterType<IIssueDetector, IssueDetector>();
var analyzer = container.Resolve<IAccessibilityAnalyzer>();
```

#### Step 4: Replace Configuration System

**Old (IConfiguration):**
```csharp
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();
```

**New (JSON.NET):**
```csharp
var json = File.ReadAllText("appsettings.json");
var settings = JsonConvert.DeserializeObject<AccessibilitySettings>(json);
```

### Option 2: Integrate as Library in Existing ASP.NET Project

If you have an existing ASP.NET 4.6+ app:

#### Step 1: Add as Reference

```xml
<ProjectReference Include="..\AccessibilityAgent\AccessibilityAgent.csproj" />
```

#### Step 2: Create Web Controller or Console Task

**WebForms:**
```csharp
public partial class AccessibilityPage : Page
{
    protected void RunAnalysis_Click(object sender, EventArgs e)
    {
        var analyzer = new AccessibilityAnalyzer(...);
        var issues = analyzer.AnalyzeDirectoryAsync(Server.MapPath("~/"), options);
        // Display results
    }
}
```

**MVC:**
```csharp
public class AccessibilityController : Controller
{
    private IAccessibilityAnalyzer _analyzer;
    
    public AccessibilityController(IAccessibilityAnalyzer analyzer)
    {
        _analyzer = analyzer;
    }
    
    public async Task<ActionResult> Scan(string path)
    {
        var issues = await _analyzer.AnalyzeDirectoryAsync(path, options);
        return Json(issues);
    }
}
```

#### Step 3: Schedule Analysis

**Using Windows Task Scheduler:**
```batch
REM RunAccessibilityAnalysis.bat
cd C:\path\to\accessibility-agent
AccessibilityAgent.exe --scan C:\path\to\aspnet\project --mode analyze --report
```

**Using Windows Service (ScheduledTasks):**
```csharp
public class AccessibilityCheckService : ServiceBase
{
    protected override void OnStart(string[] args)
    {
        // Run daily at 2 AM
        var timer = new System.Timers.Timer();
        timer.Elapsed += RunAccessibilityCheck;
        timer.Start();
    }
}
```

## Specific Detectors for ASP.NET 4.x

### WebForms Control Detection

```csharp
public class WebFormsAccessibilityDetector
{
    public List<AccessibilityIssue> Detect(string content, string filePath)
    {
        var issues = new List<AccessibilityIssue>();
        
        // Detect asp:TextBox without associated Label
        var textboxes = Regex.Matches(content, @"<asp:TextBox\s+ID=\"([^\"]+)\"", RegexOptions.IgnoreCase);
        foreach (Match match in textboxes)
        {
            var textboxId = match.Groups[1].Value;
            var labelPattern = $@"<asp:Label.*?AssociatedControlID=\"?{textboxId}\"?";
            if (!Regex.IsMatch(content, labelPattern, RegexOptions.IgnoreCase))
            {
                issues.Add(new AccessibilityIssue
                {
                    Description = $"asp:TextBox '{textboxId}' has no associated Label",
                    WcagCriterion = "3.3.2",
                    Severity = "Major"
                });
            }
        }
        
        // Detect asp:RequiredFieldValidator without error message
        var validators = Regex.Matches(content, @"<asp:RequiredFieldValidator[^>]*>");
        foreach (Match match in validators)
        {
            if (!Regex.IsMatch(match.Value, @"ErrorMessage\s*=", RegexOptions.IgnoreCase))
            {
                issues.Add(new AccessibilityIssue
                {
                    Description = "asp:RequiredFieldValidator missing ErrorMessage",
                    WcagCriterion = "3.3.3",
                    Severity = "Major"
                });
            }
        }
        
        // Detect div/span used as buttons without proper ARIA
        var divButtons = Regex.Matches(content, @"<div[^>]*onclick[^>]*>", RegexOptions.IgnoreCase);
        foreach (Match match in divButtons)
        {
            if (!Regex.IsMatch(match.Value, @"role=\"button\"|role='button'", RegexOptions.IgnoreCase))
            {
                issues.Add(new AccessibilityIssue
                {
                    Description = "<div> used as button without role=\"button\"",
                    WcagCriterion = "4.1.2",
                    Severity = "Major"
                });
            }
        }
        
        return issues;
    }
}
```

### Code-Behind Detection

For C# code-behind files (`.aspx.cs`, `.vb`):

```csharp
public class CodeBehindAccessibilityDetector
{
    public List<AccessibilityIssue> DetectInCodeBehind(string vbContent, string filePath)
    {
        var issues = new List<AccessibilityIssue>();
        
        // Detect OnClientClick without OnServerClick accessibility
        if (Regex.IsMatch(vbContent, @"OnClientClick\s*="))
        {
            var clientClickMatches = Regex.Matches(vbContent, @"(btn|cmd)[\w]*\.OnClientClick\s*=", RegexOptions.IgnoreCase);
            foreach (Match match in clientClickMatches)
            {
                var controlName = match.Groups[1].Value;
                if (!Regex.IsMatch(vbContent, $@"{controlName}\.OnClick\s*="))
                {
                    issues.Add(new AccessibilityIssue
                    {
                        Description = $"Control '{controlName}' has OnClientClick but no OnServerClick (keyboard inaccessible)",
                        WcagCriterion = "2.1.1",
                        Severity = "Critical"
                    });
                }
            }
        }
        
        // Detect unsafe Response.Write with HTML
        if (Regex.IsMatch(vbContent, @"Response\.Write.*?<"))
        {
            issues.Add(new AccessibilityIssue
            {
                Description = "HTML rendered via Response.Write may lack semantic structure",
                WcagCriterion = "1.3.1",
                Severity = "Major"
            });
        }
        
        return issues;
    }
}
```

## Configuration for ASP.NET 4.x

Update `appsettings.json` to include ASP.NET-specific patterns:

```json
{
  "AccessibilitySettings": {
    "WcagLevel": "AA",
    "CheckWebFormsControls": true,
    "CheckMvcViews": true,
    "CheckCodeBehind": true,
    "CheckRazorPages": true
  },
  "FilePatterns": {
    "WebFormsFiles": "*.aspx,*.ascx,*.master,*.asax",
    "CodeBehindFiles": "*.aspx.cs,*.aspx.vb,*.ascx.cs,*.ascx.vb",
    "MvcViews": "*.cshtml",
    "RazorPages": "*.cshtml",
    "JavaScriptFiles": "*.js,*.ts",
    "CssFiles": "*.css,*.scss"
  },
  "ExcludePatterns": [
    "node_modules",
    "bin",
    "obj",
    "packages",
    ".git",
    "App_Data",
    "Properties"
  ]
}
```

## Running Against Your ASP.NET Project

### Via Console App (Standalone)

```bash
cd C:\accessibility-agent
AccessibilityAgent.exe --scan "C:\path\to\your\aspnet\project" --mode analyze --report
```

### Via PowerShell Script

```powershell
# Scan-Accessibility.ps1
param(
    [string]$ProjectPath = ".",
    [string]$Mode = "analyze"
)

$agentPath = "C:\accessibility-agent\AccessibilityAgent.exe"
& $agentPath --scan $ProjectPath --mode $Mode --report --verbose
```

### As Scheduled Task

```powershell
# Create daily analysis at 2 AM
$taskName = "DailyAccessibilityAnalysis"
$action = New-ScheduledTaskAction -Execute "C:\accessibility-agent\AccessibilityAgent.exe" `
    -Argument '--scan "C:\path\to\project" --mode analyze --report'
$trigger = New-ScheduledTaskTrigger -Daily -At 2am
Register-ScheduledTask -TaskName $taskName -Action $action -Trigger $trigger
```

## Sample Detections for ASP.NET 4.x

### WebForms Master Page (Missing lang)
```xml
<!-- ISSUE -->
<%@ Master Language="C#" %>
<html>
  <head runat="server">
  </head>
</html>

<!-- FIXED -->
<html lang="en">
  <head runat="server">
  </head>
</html>
```

### TextBox Without Label (WebForms)
```xml
<!-- ISSUE -->
<asp:TextBox ID="txtEmail" runat="server" />

<!-- FIXED -->
<asp:Label ID="lblEmail" Text="Email Address" AssociatedControlID="txtEmail" runat="server" />
<asp:TextBox ID="txtEmail" runat="server" />
```

### OnClientClick Without OnClick (VB.NET Code-Behind)
```vb
' ISSUE
Protected Sub Page_Load()
    btnSubmit.OnClientClick = "return confirm('Submit?');"
End Sub

' FIXED
Protected Sub Page_Load()
    btnSubmit.OnClientClick = "return confirm('Submit?');"
    ' Ensure server-side handler exists for keyboard users:
    ' AddHandler btnSubmit.Click, AddressOf btnSubmit_Click
End Sub

Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
    ' Handle submission
End Sub
```

### Unsafe Response.Write HTML
```vb
' ISSUE
Response.Write("<div class='error'><span>" & errorMsg & "</span></div>")

' FIXED
' Use semantic literal control instead
<asp:Label ID="lblError" CssClass="error" runat="server" Text='<%# errorMsg %>' />
```

## Next Steps

1. **Convert project file** to target `net462` or `net472`
2. **Update NuGet dependencies** (see above)
3. **Refactor DI** if using ServiceCollection → use Unity or Autofac
4. **Add WebForms/VB.NET detectors** for your specific patterns
5. **Run on your codebase** to identify issues
6. **Integrate with CI/CD** (AppVeyor, Azure DevOps, or GitHub Actions with Windows runner)

---

**Need help adapting for your specific .NET 4.x patterns?** Let me know your framework version and whether you use WebForms, MVC, or Razor pages.
