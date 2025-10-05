using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Interface for managing processing job queue
/// </summary>
public interface IJobQueue
{
    /// <summary>
    /// Adds a job to the queue
    /// </summary>
    /// <param name="job">Processing job</param>
    Task EnqueueJobAsync(ProcessingJob job);
    
    /// <summary>
    /// Gets the next job from the queue
    /// </summary>
    /// <returns>Next processing job or null if empty</returns>
    Task<ProcessingJob?> DequeueJobAsync();
    
    /// <summary>
    /// Gets the number of jobs in the queue
    /// </summary>
    /// <returns>Number of pending jobs</returns>
    Task<int> GetQueueCountAsync();
    
    /// <summary>
    /// Gets all jobs in the queue
    /// </summary>
    /// <returns>List of all jobs</returns>
    Task<List<ProcessingJob>> GetAllJobsAsync();
    
    /// <summary>
    /// Removes a job from the queue
    /// </summary>
    /// <param name="jobId">Job ID to remove</param>
    Task RemoveJobAsync(string jobId);
    
    /// <summary>
    /// Clears all jobs from the queue
    /// </summary>
    Task ClearQueueAsync();
    
    /// <summary>
    /// Gets jobs by status
    /// </summary>
    /// <param name="status">Job status to filter by</param>
    /// <returns>List of jobs with the specified status</returns>
    Task<List<ProcessingJob>> GetJobsByStatusAsync(DetectionStatus status);
}
