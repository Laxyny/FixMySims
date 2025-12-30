using FixMySims.Core.Models;
using FixMySims.Core.Services;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace FixMySims.Tests.Core.Services;

public class DepthValidatorTests
{
    [Fact]
    public void FindDepthIssues_DetectsDeepScript()
    {
        // Arrange
        var root = Path.Combine("C:", "Mods");
        var file = new ModFile { 
            Path = Path.Combine(root, "Folder", "Deep", "Script.ts4script"), 
            Type = ModFileType.Script 
        };
        var validator = new DepthValidator();

        // Act
        var issues = validator.FindDepthIssues(new[] { file }, root);

        // Assert
        Assert.Single(issues);
        Assert.False(issues.First().IsInAllowedDepth);
    }
    
    [Fact]
    public void FindDepthIssues_AllowsShallowScript()
    {
        // Arrange
        var root = Path.Combine("C:", "Mods");
        var file = new ModFile { 
            Path = Path.Combine(root, "Folder", "Script.ts4script"), 
            Type = ModFileType.Script 
        };
        var validator = new DepthValidator();

        // Act
        var issues = validator.FindDepthIssues(new[] { file }, root);

        // Assert
        Assert.Empty(issues);
    }
}

