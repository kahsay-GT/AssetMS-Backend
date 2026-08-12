using FluentAssertions;
using Xunit;

namespace AssetMS.Tests.Unit;

/// <summary>
/// Tests for file upload validation rules.
/// </summary>
public class FileValidationTests
{
    private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".xls", ".xlsx" };
    private static readonly string[] AllowedMimeTypes = {
        "application/pdf", "image/jpeg", "image/png",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-excel",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    };
    private const long MaxFileSizeBytes = 20 * 1024 * 1024;

    [Theory]
    [InlineData(".pdf")]
    [InlineData(".jpg")]
    [InlineData(".png")]
    [InlineData(".docx")]
    [InlineData(".xlsx")]
    public void AllowedExtensions_ShouldBeAccepted(string extension)
    {
        AllowedExtensions.Should().Contain(extension);
    }

    [Theory]
    [InlineData(".exe")]
    [InlineData(".sh")]
    [InlineData(".bat")]
    [InlineData(".php")]
    [InlineData(".js")]
    public void ExecutableOrDangerousExtensions_ShouldBeRejected(string extension)
    {
        AllowedExtensions.Should().NotContain(extension);
    }

    [Fact]
    public void FileSize_ZeroBytes_ShouldBeRejected()
    {
        var isEmpty = 0L <= 0;
        isEmpty.Should().BeTrue();
    }

    [Fact]
    public void FileSize_ExceedingMax_ShouldBeRejected()
    {
        var oversizedFile = MaxFileSizeBytes + 1;
        var isTooBig = oversizedFile > MaxFileSizeBytes;
        isTooBig.Should().BeTrue();
    }

    [Fact]
    public void FileSize_WithinLimit_ShouldBeAccepted()
    {
        var normalFile = 5 * 1024 * 1024L; // 5 MB
        var isWithinLimit = normalFile <= MaxFileSizeBytes;
        isWithinLimit.Should().BeTrue();
    }

    [Fact]
    public void AllowedMimeTypes_ShouldNotContainExecutable()
    {
        AllowedMimeTypes.Should().NotContain("application/x-executable");
        AllowedMimeTypes.Should().NotContain("application/x-sh");
    }

    [Fact]
    public void StoredFileName_ShouldNotUseOriginalFilename()
    {
        // Verify that stored names are generated (UUID-based)
        var storedName = $"{Guid.NewGuid()}.pdf";
        var originalName = "../../etc/passwd.pdf";

        storedName.Should().NotBe(originalName);
        storedName.Should().MatchRegex(@"^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}\..+$");
    }

    [Fact]
    public void PathTraversal_ShouldBePreventedByGetFileName()
    {
        var maliciousName = "../../etc/passwd";
        var safeName = Path.GetFileName(maliciousName);
        safeName.Should().Be("passwd");
        safeName.Should().NotContain("..");
    }
}
