using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Drawing;
using System.Drawing.Imaging;

namespace ChickenDetectionApp.Infrastructure.ImageProcessing;

/// <summary>
/// Image processor using System.Drawing for image operations
/// </summary>
public class OpenCvImageProcessor : IImageProcessor
{
    private readonly ILogger<OpenCvImageProcessor> _logger;
    private readonly string[] _supportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff" };

    public OpenCvImageProcessor(ILogger<OpenCvImageProcessor> logger)
    {
        _logger = logger;
    }

    public async Task<ImageMetadata> LoadImageMetadataAsync(string imagePath)
    {
        _logger.LogDebug("Loading image metadata for: {ImagePath}", imagePath);

        try
        {
            var fileInfo = new FileInfo(imagePath);
            
            using var image = Image.FromFile(imagePath);
            
            var metadata = new ImageMetadata
            {
                FileName = fileInfo.Name,
                FilePath = imagePath,
                FileSizeBytes = fileInfo.Length,
                FileExtension = fileInfo.Extension.ToLowerInvariant(),
                Width = image.Width,
                Height = image.Height,
                Format = image.PixelFormat.ToString(),
                CreatedAt = fileInfo.CreationTimeUtc,
                ModifiedAt = fileInfo.LastWriteTimeUtc,
                IsValid = true
            };

            _logger.LogDebug("Loaded metadata for image: {Width}x{Height}, Size: {Size} bytes", 
                metadata.Width, metadata.Height, metadata.FileSizeBytes);

            return metadata;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading image metadata: {ImagePath}", imagePath);
            
            return new ImageMetadata
            {
                FileName = Path.GetFileName(imagePath),
                FilePath = imagePath,
                IsValid = false,
                ValidationError = ex.Message
            };
        }
    }

    public async Task<byte[]> LoadImageDataAsync(string imagePath)
    {
        _logger.LogDebug("Loading image data for: {ImagePath}", imagePath);

        try
        {
            var imageData = await File.ReadAllBytesAsync(imagePath);
            _logger.LogDebug("Loaded image data, size: {Size} bytes", imageData.Length);
            return imageData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading image data: {ImagePath}", imagePath);
            throw;
        }
    }

    public async Task<bool> ValidateImageAsync(string imagePath)
    {
        _logger.LogDebug("Validating image: {ImagePath}", imagePath);

        try
        {
            // Check if file exists
            if (!File.Exists(imagePath))
            {
                _logger.LogWarning("Image file does not exist: {ImagePath}", imagePath);
                return false;
            }

            // Check file extension
            var extension = Path.GetExtension(imagePath).ToLowerInvariant();
            if (!_supportedExtensions.Contains(extension))
            {
                _logger.LogWarning("Unsupported file extension: {Extension}", extension);
                return false;
            }

            // Try to load the image
            using var image = Image.FromFile(imagePath);
            
            // Check image dimensions
            if (image.Width <= 0 || image.Height <= 0)
            {
                _logger.LogWarning("Invalid image dimensions: {Width}x{Height}", image.Width, image.Height);
                return false;
            }

            // Check file size (max 50MB)
            var fileInfo = new FileInfo(imagePath);
            if (fileInfo.Length > 50 * 1024 * 1024) // 50MB
            {
                _logger.LogWarning("Image file too large: {Size} bytes", fileInfo.Length);
                return false;
            }

            _logger.LogDebug("Image validation successful: {Width}x{Height}, Size: {Size} bytes", 
                image.Width, image.Height, fileInfo.Length);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating image: {ImagePath}", imagePath);
            return false;
        }
    }

    public string ConvertToBase64(byte[] imageData)
    {
        _logger.LogDebug("Converting image data to base64, size: {Size} bytes", imageData.Length);
        
        try
        {
            var base64String = Convert.ToBase64String(imageData);
            _logger.LogDebug("Converted to base64, length: {Length} characters", base64String.Length);
            return base64String;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting image to base64");
            throw;
        }
    }

    public async Task<byte[]> ResizeImageAsync(byte[] imageData, int maxWidth, int maxHeight)
    {
        _logger.LogDebug("Resizing image to max dimensions: {MaxWidth}x{MaxHeight}", maxWidth, maxHeight);

        try
        {
            using var originalImage = Image.FromStream(new MemoryStream(imageData));
            
            // Calculate new dimensions maintaining aspect ratio
            var (newWidth, newHeight) = CalculateResizeDimensions(
                originalImage.Width, originalImage.Height, maxWidth, maxHeight);

            // If no resize needed, return original
            if (newWidth == originalImage.Width && newHeight == originalImage.Height)
            {
                _logger.LogDebug("No resize needed, returning original image");
                return imageData;
            }

            using var resizedImage = new Bitmap(newWidth, newHeight);
            using var graphics = Graphics.FromImage(resizedImage);
            
            // Set high quality interpolation
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

            graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);

            using var memoryStream = new MemoryStream();
            resizedImage.Save(memoryStream, ImageFormat.Jpeg);
            
            var resizedData = memoryStream.ToArray();
            _logger.LogDebug("Image resized from {OriginalWidth}x{OriginalHeight} to {NewWidth}x{NewHeight}, " +
                           "size: {OriginalSize} -> {NewSize} bytes", 
                originalImage.Width, originalImage.Height, newWidth, newHeight, 
                imageData.Length, resizedData.Length);

            return resizedData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resizing image");
            throw;
        }
    }

    private static (int width, int height) CalculateResizeDimensions(int originalWidth, int originalHeight, 
        int maxWidth, int maxHeight)
    {
        // If image is already smaller than max dimensions, return original
        if (originalWidth <= maxWidth && originalHeight <= maxHeight)
        {
            return (originalWidth, originalHeight);
        }

        // Calculate aspect ratios
        var widthRatio = (double)maxWidth / originalWidth;
        var heightRatio = (double)maxHeight / originalHeight;
        
        // Use the smaller ratio to ensure both dimensions fit within limits
        var ratio = Math.Min(widthRatio, heightRatio);
        
        var newWidth = (int)(originalWidth * ratio);
        var newHeight = (int)(originalHeight * ratio);
        
        return (newWidth, newHeight);
    }
}
