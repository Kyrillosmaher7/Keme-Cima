
using EyeScenceApp.Application.Commen;
using EyeScenceApp.Application.DTOs.DigitalContent;

using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EyeScenceApp.API.Controllers
{
    [ApiController]
    [Route("api/admin/digital-content-indexing")]
   // [Authorize(Roles = "Admin")]
    public class DigitalContentIndexingController : ControllerBase
    {
        private const int CheckpointId = 1;

        private readonly ApplicationDbContext _dbContext;
        private readonly IDigitalContentIndexingJobQueue _jobQueue;

        public DigitalContentIndexingController(
            ApplicationDbContext dbContext,
            IDigitalContentIndexingJobQueue jobQueue)
        {
            _dbContext = dbContext;
            _jobQueue = jobQueue;
        }

        /// <summary>
        /// Queues the initial digital content indexing job.
        /// </summary>
        [HttpPost("start")]
        public IActionResult StartIndexing()
        {
            if (!_jobQueue.TryQueueIndexing())
            {
                return Conflict(new
                {
                    message = "An indexing job is already queued or running."
                });
            }

            return AcceptedAtAction(
                nameof(GetStatus),
                routeValues: null,
                value: new
                {
                    message = "Digital content indexing has been queued."
                });
        }

        /// <summary>
        /// Gets the current digital content indexing status.
        /// </summary>
        [HttpGet("status")]
        public async Task<ActionResult<DigitalContentIndexingStatusDto>>
            GetStatus(CancellationToken cancellationToken)
        {
            var checkpoint = await _dbContext
                .DigitalContentIndexingCheckpoints
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x => x.Id == CheckpointId,
                    cancellationToken);

            if (checkpoint == null)
                return NotFound(new { message = "Indexing checkpoint not found." });

            var response = new DigitalContentIndexingStatusDto
            {
                TotalIndexed = checkpoint.TotalIndexed,
                LastProcessedId = checkpoint.LastProcessedId,
                Status = checkpoint.Status.ToString(),
                StartedAt = checkpoint.StartedAt,
                UpdatedAt = checkpoint.UpdatedAt,
                CompletedAt = checkpoint.CompletedAt,
                LastError = checkpoint.LastError
            };

            return Ok(response);
        }

        /// <summary>
        /// Marks an interrupted indexing job as failed so it can be resumed.
        /// Call only after confirming that the previous worker is no longer active.
        /// </summary>
        [HttpPost("recover")]
        public async Task<IActionResult> RecoverInterruptedIndexing(
            CancellationToken cancellationToken)
        {
            if (_jobQueue.IsQueuedOrRunning)
            {
                return Conflict(new
                {
                    message = "Cannot recover while an indexing job is queued or running."
                });
            }

            var updatedAt = DateTime.UtcNow;

            var affectedRows = await _dbContext
                .DigitalContentIndexingCheckpoints
                .Where(x => x.Id == CheckpointId &&
                            x.Status == IndexingStatus.Running)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, IndexingStatus.Failed)
                    .SetProperty(
                        x => x.LastError,
                        "Indexing was interrupted by an application shutdown or unexpected termination.")
                    .SetProperty(x => x.UpdatedAt, updatedAt),
                    cancellationToken);

            if (affectedRows == 0)
            {
                return Conflict(new
                {
                    message = "There is no interrupted indexing job to recover."
                });
            }

            return Ok(new
            {
                message = "Interrupted indexing job recovered. You can now start indexing again."
            });
        }
    }
}
