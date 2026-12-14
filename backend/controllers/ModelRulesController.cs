using Microsoft.AspNetCore.Mvc;

/// <summary>
/// REST controller for the rule files of each AI model.
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public class ModelRulesController : ControllerBase
{
    /// <summary>Files with this classification apply to every model.</summary>
    public const string TransversalClassification = "Transversal";

    /// <summary>ModelId assigned to a file once it becomes transversal.</summary>
    public const string TransversalModelId = "All Agents";

    private readonly IStorageService<AiModelRuleFile> _storageService;

    public ModelRulesController(IStorageService<AiModelRuleFile> storageService)
    {
        _storageService = storageService;
    }

    /// <summary>
    /// Retrieves all AI model rule files.
    /// </summary>
    /// <response code="200">Returns the list of all AI model rule files.</response>
    [HttpGet("files")]
    [EndpointSummary("List all rule files")]
    [EndpointDescription("Retrieves the full list of AI model rule files stored in the system.")]
    [ProducesResponseType(typeof(ApiResponse<List<AiModelRuleFile>>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<List<AiModelRuleFile>>> ListAll()
    {
        return new ApiResponse<List<AiModelRuleFile>>
        {
            Success = true,
            Message = "Items retrieved successfully.",
            Data = _storageService.List()
        };
    }

    /// <summary>
    /// Retrieves the files of a model plus the transversal files.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <response code="200">Returns the model files and the transversal files.</response>
    [HttpGet("models/{modelId}/files")]
    [EndpointSummary("List the rule files of a model")]
    [EndpointDescription("Retrieves the files specific to a model plus the transversal files that apply to every model.")]
    [ProducesResponseType(typeof(ApiResponse<List<AiModelRuleFile>>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<List<AiModelRuleFile>>> ListByModel(string modelId)
    {
        var items = _storageService.List()
            .Where(f => IsSameModel(f, modelId) || f.Classification == TransversalClassification)
            .ToList();

        return new ApiResponse<List<AiModelRuleFile>>
        {
            Success = true,
            Message = "Items retrieved successfully.",
            Data = items
        };
    }

    /// <summary>
    /// Retrieves a single rule file of a model.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="fileId">The file identifier.</param>
    /// <response code="200">Returns the rule file.</response>
    /// <response code="404">The specified rule file was not found for this model.</response>
    [HttpGet("models/{modelId}/files/{fileId}")]
    [EndpointSummary("Get a rule file")]
    [ProducesResponseType(typeof(ApiResponse<AiModelRuleFile>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<AiModelRuleFile>> Get(string modelId, string fileId)
    {
        var item = FindForModel(modelId, fileId);
        if (item is null)
        {
            return NotFound(NotFoundResponse(modelId, fileId));
        }

        return new ApiResponse<AiModelRuleFile> { Success = true, Message = "Item retrieved successfully.", Data = item };
    }

    /// <summary>
    /// Creates a new rule file for a model.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="request">The rule file to create.</param>
    /// <response code="200">The path was already registered by another model, so that file became transversal.</response>
    /// <response code="201">The item was created successfully.</response>
    /// <response code="400">The request payload is invalid or malformed.</response>
    /// <response code="409">The path is already registered for this model or as a transversal file.</response>
    [HttpPost("models/{modelId}/files")]
    [Consumes("application/json")]
    [EndpointSummary("Add a new rule file")]
    [EndpointDescription("Creates and stores a new rule file for the given model. The server generates the FileId. Paths are unique: if another model already registered the same path, that file becomes transversal instead of being duplicated.")]
    [ProducesResponseType(typeof(ApiResponse<AiModelRuleFile>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AiModelRuleFile>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public ActionResult<ApiResponse<AiModelRuleFile>> Add(string modelId, [FromBody] AiModelRuleFileRequest request)
    {
        var existing = FindByPath(request.Path);
        if (existing is not null)
        {
            if (existing.Classification == TransversalClassification || IsSameModel(existing, modelId))
            {
                return Conflict(DuplicatePathResponse(existing));
            }

            // Another model already checks this path: share it with every model instead of duplicating it
            existing.ModelId = TransversalModelId;
            existing.Classification = TransversalClassification;
            existing.UpdatedOn = DateTime.UtcNow;
            _storageService.Update(existing);

            return new ApiResponse<AiModelRuleFile>
            {
                Success = true,
                Message = $"{existing.Path} is now shared by all agents.",
                Data = existing
            };
        }

        var item = new AiModelRuleFile
        {
            FileId = Guid.NewGuid().ToString(),
            ModelId = modelId,
            Path = request.Path,
            Classification = request.Classification,
            Category = request.Category,
            Purpose = request.Purpose,
            CreatedOn = DateTime.UtcNow
        };

        _storageService.Add(item);

        var response = new ApiResponse<AiModelRuleFile> { Success = true, Message = "Item added successfully.", Data = item };
        return CreatedAtAction(nameof(Get), new { modelId, fileId = item.FileId }, response);
    }

    /// <summary>
    /// Updates an existing rule file of a model.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="fileId">The file identifier.</param>
    /// <param name="request">The new values of the rule file.</param>
    /// <response code="200">The item was updated successfully.</response>
    /// <response code="400">The request payload is invalid or malformed.</response>
    /// <response code="404">The specified rule file was not found for this model.</response>
    /// <response code="409">Another rule file is already registered with the new path.</response>
    [HttpPut("models/{modelId}/files/{fileId}")]
    [Consumes("application/json")]
    [EndpointSummary("Update a rule file")]
    [EndpointDescription("Updates the path, classification, category and purpose of an existing rule file.")]
    [ProducesResponseType(typeof(ApiResponse<AiModelRuleFile>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public ActionResult<ApiResponse<AiModelRuleFile>> Update(string modelId, string fileId, [FromBody] AiModelRuleFileRequest request)
    {
        var item = FindForModel(modelId, fileId);
        if (item is null)
        {
            return NotFound(NotFoundResponse(modelId, fileId));
        }

        var duplicate = FindByPath(request.Path);
        if (duplicate is not null && duplicate.FileId != item.FileId)
        {
            return Conflict(DuplicatePathResponse(duplicate));
        }

        item.Path = request.Path;
        item.Classification = request.Classification;
        item.Category = request.Category;
        item.Purpose = request.Purpose;
        item.UpdatedOn = DateTime.UtcNow;

        _storageService.Update(item);

        return new ApiResponse<AiModelRuleFile> { Success = true, Message = "Item updated successfully.", Data = item };
    }

    /// <summary>
    /// Deletes a rule file of a model.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="fileId">The file identifier.</param>
    /// <response code="204">The item was deleted successfully.</response>
    /// <response code="404">The specified rule file was not found for this model.</response>
    [HttpDelete("models/{modelId}/files/{fileId}")]
    [EndpointSummary("Delete a rule file")]
    [EndpointDescription("Removes a rule file from the system.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public IActionResult Delete(string modelId, string fileId)
    {
        var item = FindForModel(modelId, fileId);
        if (item is null)
        {
            return NotFound(NotFoundResponse(modelId, fileId));
        }

        _storageService.Delete(item);
        return NoContent();
    }

    private AiModelRuleFile? FindForModel(string modelId, string fileId)
    {
        var item = _storageService.Find(fileId);
        return item is not null && (IsSameModel(item, modelId) || item.Classification == TransversalClassification) ? item : null;
    }

    private AiModelRuleFile? FindByPath(string path) =>
        _storageService.List().FirstOrDefault(f => IsSamePath(f.Path, path));

    private static bool IsSamePath(string left, string right) =>
        string.Equals(left.Trim(), right.Trim(), StringComparison.OrdinalIgnoreCase);

    private static bool IsSameModel(AiModelRuleFile item, string modelId) =>
        string.Equals(item.ModelId, modelId, StringComparison.OrdinalIgnoreCase);

    private static ApiResponse NotFoundResponse(string modelId, string fileId) =>
        new() { Success = false, Message = $"File '{fileId}' not found for model '{modelId}'." };

    private static ApiResponse DuplicatePathResponse(AiModelRuleFile existing) =>
        new() { Success = false, Message = existing.Classification == TransversalClassification
            ? $"{existing.Path} is already shared by all agents."
            : $"{existing.Path} already exists for {existing.ModelId}." };
}
