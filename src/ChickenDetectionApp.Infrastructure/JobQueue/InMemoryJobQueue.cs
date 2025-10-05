using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace ChickenDetectionApp.Infrastructure.JobQueue;

/// <summary>
/// In-memory job queue implementation for processing jobs
/// </summary>
public class InMemoryJobQueue : IJobQueue
{
    private readonly ConcurrentQueue<ProcessingJob> _jobQueue = new();
    private readonly ConcurrentDictionary<string, ProcessingJob> _jobs = new();
    private readonly ILogger<InMemoryJobQueue> _logger;

    public InMemoryJobQueue(ILogger<InMemoryJobQueue> logger)
    {
        _logger = logger;
    }

    public async Task EnqueueJobAsync(ProcessingJob job)
    {
        _logger.LogInformation("Enqueueing job: {JobId} for image: {ImagePath}", job.Id, job.ImagePath);

        try
        {
            // Add to dictionary for tracking
            _jobs.TryAdd(job.Id, job);
            
            // Add to queue for processing
            _jobQueue.Enqueue(job);
            
            _logger.LogDebug("Job {JobId} enqueued successfully", job.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enqueueing job: {JobId}", job.Id);
            throw;
        }

        await Task.CompletedTask;
    }

    public async Task<ProcessingJob?> DequeueJobAsync()
    {
        try
        {
            if (_jobQueue.TryDequeue(out var job))
            {
                _logger.LogDebug("Dequeued job: {JobId}", job.Id);
                return job;
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error dequeuing job");
            return null;
        }
        finally
        {
            await Task.CompletedTask;
        }
    }

    public async Task<int> GetQueueCountAsync()
    {
        try
        {
            var count = _jobQueue.Count;
            _logger.LogDebug("Current queue count: {Count}", count);
            return count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting queue count");
            return 0;
        }
        finally
        {
            await Task.CompletedTask;
        }
    }

    public async Task<List<ProcessingJob>> GetAllJobsAsync()
    {
        try
        {
            var jobs = _jobs.Values.ToList();
            _logger.LogDebug("Retrieved {Count} jobs from queue", jobs.Count);
            return jobs;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all jobs");
            return new List<ProcessingJob>();
        }
        finally
        {
            await Task.CompletedTask;
        }
    }

    public async Task RemoveJobAsync(string jobId)
    {
        _logger.LogInformation("Removing job: {JobId}", jobId);

        try
        {
            if (_jobs.TryRemove(jobId, out var job))
            {
                _logger.LogDebug("Job {JobId} removed successfully", jobId);
            }
            else
            {
                _logger.LogWarning("Job {JobId} not found for removal", jobId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing job: {JobId}", jobId);
        }
        finally
        {
            await Task.CompletedTask;
        }
    }

    public async Task ClearQueueAsync()
    {
        _logger.LogInformation("Clearing job queue");

        try
        {
            // Clear the queue
            while (_jobQueue.TryDequeue(out _)) { }
            
            // Clear the dictionary
            _jobs.Clear();
            
            _logger.LogInformation("Job queue cleared successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing job queue");
        }
        finally
        {
            await Task.CompletedTask;
        }
    }

    public async Task<List<ProcessingJob>> GetJobsByStatusAsync(DetectionStatus status)
    {
        try
        {
            var jobs = _jobs.Values.Where(j => j.Status == status).ToList();
            _logger.LogDebug("Retrieved {Count} jobs with status: {Status}", jobs.Count, status);
            return jobs;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting jobs by status: {Status}", status);
            return new List<ProcessingJob>();
        }
        finally
        {
            await Task.CompletedTask;
        }
    }
}
