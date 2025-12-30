using FixMySims.Core.Models;
using FixMySims.Core.Services;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace FixMySims.Tests.Core.Services;

public class DuplicateDetectorTests
{
    [Fact]
    public void FindDuplicates_ReturnsOnlyDuplicates()
    {
        // Arrange
        var files = new List<ModFile>
        {
            new ModFile { Path = "A", Hash = "123" },
            new ModFile { Path = "B", Hash = "123" },
            new ModFile { Path = "C", Hash = "456" }
        };
        var detector = new DuplicateDetector();

        // Act
        var result = detector.FindDuplicates(files);

        // Assert
        Assert.Single(result);
        Assert.Equal("123", result.First().Key);
        Assert.Equal(2, result.First().Value.Count);
    }
}

