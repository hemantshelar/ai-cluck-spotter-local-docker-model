using ChickenDetectionApp.Core.Entities;

namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Interface for processing and loading images
/// </summary>
public interface IImageProcessor
{
    /// <summary>
    /// Loads image metadata from a file path
    /// </summary>
    /// <param name="imagePath">Path to the image file</param>
    /// <returns>Image metadata</returns>
    Task<ImageMetadata> LoadImageMetadataAsync(string imagePath);
    
    /// <summary>
    /// Loads image data as byte array
    /// </summary>
    /// <param name="imagePath">Path to the image file</param>
    /// <returns>Image data as byte array</returns>
    Task<byte[]> LoadImageDataAsync(string imagePath);
    
    /// <summary>
    /// Validates if an image file is supported and valid
    /// </summary>
    /// <param name="imagePath">Path to the image file</param>
    /// <returns>True if valid, false otherwise</returns>
    Task<bool> ValidateImageAsync(string imagePath);
    
    /// <summary>
    /// Converts image to base64 string for GPT model consumption
    /// </summary>
    /// <param name="imageData">Image data as byte array</param>
    /// <returns>Base64 encoded image string</returns>
    string ConvertToBase64(byte[] imageData);
    
    /// <summary>
    /// Resizes image if needed for model requirements
    /// </summary>
    /// <param name="imageData">Original image data</param>
    /// <param name="maxWidth">Maximum width</param>
    /// <param name="maxHeight">Maximum height</param>
    /// <returns>Resized image data</returns>
    Task<byte[]> ResizeImageAsync(byte[] imageData, int maxWidth, int maxHeight);
}
