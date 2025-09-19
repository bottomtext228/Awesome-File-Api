using backend.Dtos;
using backend.Interfaces;
using backend.Results;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// Controller for handling archive stuff
    /// </summary>
    [ApiController]
    [Route("api/archive")]
    public class ArchiveController : ControllerBase
    {
        private readonly IArchiveService _archiveService;
        public ArchiveController(IArchiveService archiveService)
        {
            _archiveService = archiveService;
        }

        /// <summary>
        /// Returns a list with names of all files 
        /// </summary>
        /// <returns>List with names.</returns>
        /// <response code="200">Returned a list with names</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetAllFiles()
        {
            var files = _archiveService.GetAllFiles();

            return Ok(files);
        }

        /// <summary>
        /// Creates a new task to archive files whose names are specified and returns its ID.
        /// </summary>
        /// <param name="fileNames">List with file names</param>
        /// <param name="cancellationToken"></param>
        /// <returns>An ID of the created task.</returns>
        /// <response code="200">Successfully created a new archive task</response>
        /// <response code="400">Bad request.</response>
        /// <response code="404">Some files are not found.</response>
        [HttpPost]
        [ProducesResponseType(typeof(CreateArchiveTaskResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateArchiveTask([FromBody] List<string> fileNames, CancellationToken cancellationToken)
        {
            var result = await _archiveService.CreateArchiveTaskAsync(fileNames, cancellationToken);

            return result.Map<IActionResult>(
                onSuccess: value => Ok(new CreateArchiveTaskResponse { Id = value }),
                onFailure: error => error.Type switch
                {
                    ErrorType.NotFound => NotFound(error.Message),
                    _ => BadRequest(error.Message)
                }
            );
        }

        /// <summary>
        /// Gets status of the specified archive task.
        /// </summary>
        /// <param name="id">ID of the archive task.</param>
        /// <returns>Status of the specified archive task.</returns>
        /// <response code="200">Returned status.</response>
        /// <response code="400">Bad request.</response>
        /// <response code="404">Archive task not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GetArchiveTaskStatusResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetArchiveTaskStatus(Guid id)
        {
            var result = _archiveService.GetArchiveTaskStatus(id);

            return result.Map<IActionResult>(
               onSuccess: value => Ok(new GetArchiveTaskStatusResponse { Status = value }),
               onFailure: error => NotFound(error.Message)
           );
        }

        /// <summary>
        /// Downloads an archive with the specified ID.
        /// </summary>
        /// <param name="id">ID of the archive task.</param>
        /// <returns>The file stream of the archive.</returns>
        /// <response code="200">Returned file stream of the archive.</response>
        /// <response code="400">Bad request or archive is not ready.</response>
        /// <response code="404">Archive task or archive file not found.</response>
        [HttpGet("download/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Download(Guid id)
        {
            var result = _archiveService.GetArchiveStreamAsync(id);

            return result.Map<IActionResult>(
                onSuccess: stream => File(stream, "application/zip"),
                onFailure: error => error.Type switch
                {
                    ErrorType.NotFound => NotFound(error.Message),
                    _ => BadRequest(error.Message)
                }
            );
        }
    }
}