namespace ChickenDetectionApp.Core.Entities;

/// <summary>
/// Represents metadata about an image file
/// </summary>
public class ImageMetadata
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileExtension { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
    public string Format { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public string? Checksum { get; set; }
    public bool IsValid { get; set; }
    public string? ValidationError { get; set; }
}
