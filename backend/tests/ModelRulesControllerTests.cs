using System;
using System.Collections.Generic;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ModelRulesControllerTests
{
    private readonly ModelRulesController _controller;

    public ModelRulesControllerTests()
    {
        // Each test gets its own in-memory database so state does not leak between tests
        var options = new DbContextOptionsBuilder<StorageDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var storageService = new StorageService<AiModelRuleFile>(new StorageDbContext(options));
        _controller = new ModelRulesController(storageService);
    }

    private static AiModelRuleFileRequest Request(string path, string classification = "Específico", string purpose = "Purpose") =>
        new() { Path = path, Classification = classification, Category = "Category", Purpose = purpose };

    private AiModelRuleFile AddFile(string modelId, AiModelRuleFileRequest request)
    {
        var created = (CreatedAtActionResult)_controller.Add(modelId, request).Result!;
        return ((ApiResponse<AiModelRuleFile>)created.Value!).Data!;
    }

    [Fact]
    public void Add_WhenCalledWithValidRequest_Returns201WithGeneratedIdAndRouteModel()
    {
        // Act
        var result = _controller.Add("gemini", Request("GEMINI.md"));

        // Assert
        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(ModelRulesController.Get));
        var response = created.Value.Should().BeOfType<ApiResponse<AiModelRuleFile>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.FileId.Should().NotBeNullOrEmpty();
        response.Data.ModelId.Should().Be("gemini");
        response.Data.Path.Should().Be("GEMINI.md");
        response.Data.CreatedOn.Should().NotBeNull();
    }

    [Fact]
    public void Add_WhenPathAlreadyExistsForSameModel_Returns409()
    {
        AddFile("gemini", Request("GEMINI.md"));

        var result = _controller.Add("gemini", Request("gemini.MD"));

        result.Result.Should().BeOfType<ConflictObjectResult>();
        _controller.ListAll().Value!.Data.Should().HaveCount(1);
    }

    [Fact]
    public void Add_WhenPathAlreadyExistsForAnotherModel_MakesItTransversalWithoutDuplicating()
    {
        var original = AddFile("gemini", Request("AGENTS.md"));

        var result = _controller.Add("claude", Request("AGENTS.MD"));

        var promoted = result.Value!.Data!;
        promoted.FileId.Should().Be(original.FileId);
        promoted.ModelId.Should().Be(ModelRulesController.TransversalModelId);
        promoted.Classification.Should().Be(ModelRulesController.TransversalClassification);
        _controller.ListAll().Value!.Data.Should().ContainSingle();
        _controller.ListByModel("gemini").Value!.Data.Should().ContainSingle(f => f.FileId == original.FileId);
        _controller.ListByModel("claude").Value!.Data.Should().ContainSingle(f => f.FileId == original.FileId);
        _controller.Get("claude", original.FileId).Value!.Data.Should().NotBeNull();
    }

    [Fact]
    public void Add_WhenPathAlreadyTransversal_Returns409()
    {
        AddFile("gemini", Request("AGENTS.md"));
        _controller.Add("claude", Request("AGENTS.md"));

        var result = _controller.Add("gpt", Request("AGENTS.md"));

        result.Result.Should().BeOfType<ConflictObjectResult>();
        _controller.ListAll().Value!.Data.Should().ContainSingle();
    }

    [Fact]
    public void Update_WhenNewPathBelongsToAnotherFile_Returns409()
    {
        AddFile("gemini", Request("GEMINI.md"));
        var claude = AddFile("claude", Request("CLAUDE.md"));

        var result = _controller.Update("claude", claude.FileId, Request("GEMINI.md"));

        result.Result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public void Get_WhenFileExists_ReturnsIt()
    {
        var file = AddFile("gemini", Request("GEMINI.md"));

        var result = _controller.Get("gemini", file.FileId);

        result.Value!.Data.Should().BeEquivalentTo(file);
    }

    [Fact]
    public void Get_WhenFileBelongsToAnotherModel_Returns404()
    {
        var file = AddFile("gemini", Request("GEMINI.md"));

        var result = _controller.Get("claude", file.FileId);

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void ListByModel_ReturnsModelFilesPlusTransversalFiles()
    {
        AddFile("gemini", Request("GEMINI.md"));
        AddFile("claude", Request("CLAUDE.md"));
        AddFile("all", Request("AGENTS.md", ModelRulesController.TransversalClassification));

        var result = _controller.ListByModel("gemini");

        result.Value!.Data!.Select(f => f.Path).Should().BeEquivalentTo(new[] { "GEMINI.md", "AGENTS.md" });
    }

    [Fact]
    public void ListAll_ReturnsEveryFile()
    {
        AddFile("gemini", Request("GEMINI.md"));
        AddFile("claude", Request("CLAUDE.md"));

        var result = _controller.ListAll();

        result.Value!.Success.Should().BeTrue();
        result.Value.Data.Should().HaveCount(2);
    }

    [Fact]
    public void Update_WhenFileExists_UpdatesFieldsAndKeepsIds()
    {
        var file = AddFile("gemini", Request("GEMINI.md"));

        var result = _controller.Update("gemini", file.FileId, Request("GEMINI-v2.md", purpose: "Updated"));

        var updated = result.Value!.Data!;
        updated.FileId.Should().Be(file.FileId);
        updated.ModelId.Should().Be("gemini");
        updated.Path.Should().Be("GEMINI-v2.md");
        updated.Purpose.Should().Be("Updated");
        updated.UpdatedOn.Should().NotBeNull();
    }

    [Fact]
    public void Update_WhenFileDoesNotExist_Returns404()
    {
        var result = _controller.Update("gemini", "missing", Request("GEMINI.md"));

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void Delete_WhenFileExists_Returns204AndRemovesIt()
    {
        var file = AddFile("gemini", Request("GEMINI.md"));

        var result = _controller.Delete("gemini", file.FileId);

        result.Should().BeOfType<NoContentResult>();
        _controller.ListAll().Value!.Data.Should().BeEmpty();
    }

    [Fact]
    public void Delete_WhenFileDoesNotExist_Returns404()
    {
        var result = _controller.Delete("gemini", "missing");

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void Scenario_ListAddListAddThirdUpdateSecondAndVerify()
    {
        // 1. Initial list is empty
        _controller.ListAll().Value!.Data.Should().BeEmpty();

        // 2. Add two rules and verify they are listed
        var first = AddFile("gpt-4", Request("/rules/rule1.txt"));
        var second = AddFile("claude-3", Request("/rules/rule2.txt"));
        _controller.ListAll().Value!.Data.Should().HaveCount(2);

        // 3. Add third rule
        AddFile("gemini-1.5", Request("/rules/rule3.txt"));

        // 4. Update the second rule
        _controller.Update("claude-3", second.FileId, Request("/rules/rule2-v2.txt", "System", "Updated instructions"));

        // 5. Verify the second rule was edited and the others untouched
        var finalList = _controller.ListAll().Value!.Data!;
        finalList.Should().HaveCount(3);
        finalList.Should().ContainSingle(r => r.FileId == second.FileId && r.Path == "/rules/rule2-v2.txt" && r.Purpose == "Updated instructions");
        finalList.Should().ContainSingle(r => r.FileId == first.FileId && r.Path == "/rules/rule1.txt");
    }
}
