namespace PSCmdletExtensionsTest;

using System.Management.Automation;
using NamespacePrefixPlaceholder.PowerShell;
using Xunit;

public class PSCmdletExtensionsTests
{
    [Theory]
    [InlineData(0, 0, -1)]
    [InlineData(81920, 0, -1)]
    [InlineData(163840, 81920, 100)]
    [InlineData(50, 200, 25)]
    [InlineData(200, 200, 100)]
    public void GetProgress_ShouldReportValidPercentComplete(long position, long length, int expectedPercentComplete)
    {
        // Arrange
        var record = new ProgressRecord(0, "Downloading file", "Starting");
        using var stream = new InProgressStream(position, length);

        // Act
        var progress = PSCmdletExtensions.GetProgress(record, stream);

        // Assert
        Assert.Equal(expectedPercentComplete, progress.PercentComplete);
        Assert.Equal($"{position} of {length} bytes downloaded.", progress.StatusDescription);
    }

    /// <summary>
    /// A stream with a pending write: the position moves before the length is updated.
    /// </summary>
    private sealed class InProgressStream : MemoryStream
    {
        public InProgressStream(long position, long length)
        {
            Position = position;
            Length = length;
        }

        public override long Position { get; set; }
        public override long Length { get; }
    }
}
