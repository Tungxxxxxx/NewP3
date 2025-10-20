using DataEnrichmentService.Domain.Entities;
using DataEnrichmentService.Domain.Interfaces;
using System.Text.Json;

namespace DataEnrichmentService.Application.Services;

public class EnrichmentService : IEnrichmentService
{
    private readonly IEnrichmentRepository _repository;

    public EnrichmentService(IEnrichmentRepository repository)
    {
        _repository = repository;
    }

    public async Task EnrichAndSaveAsync(string messageValue)  // messageValue là JSON từ Kafka
    {
        // Parse JSON (giả định message là Issue hoặc Project; bạn có thể add type field để phân biệt)
        var rawData = JsonSerializer.Deserialize<Dictionary<string, object>>(messageValue);
        if (rawData == null) return;

        if (rawData.ContainsKey("issueId"))  // Giả định là Issue
        {
            var issue = new Issue
            {
                IssueId = rawData["issueId"].ToString() ?? string.Empty,
                Title = rawData["title"]?.ToString() ?? string.Empty,
                ParentIssueId = rawData["parentIssueId"]?.ToString(),
                ProjectId = rawData["projectId"].ToString() ?? string.Empty
            };

            // Enrich: Nếu có parent issue, thêm child vào parent
            if (!string.IsNullOrEmpty(issue.ParentIssueId))
            {
                var parent = await _repository.GetIssueByIdAsync(issue.ParentIssueId);
                if (parent != null)
                {
                    await _repository.AddChildToIssueAsync(issue.ParentIssueId, issue.IssueId);
                }
            }

            // Enrich: Thêm issue vào project
            var project = await _repository.GetProjectByIdAsync(issue.ProjectId);
            if (project != null)
            {
                await _repository.AddIssueToProjectAsync(issue.ProjectId, issue.IssueId);
            }
            else
            {
                // Nếu project chưa tồn tại, tạo placeholder (hoặc chờ message project)
                await _repository.UpsertProjectAsync(new Project { ProjectId = issue.ProjectId });
                await _repository.AddIssueToProjectAsync(issue.ProjectId, issue.IssueId);
            }

            // Lưu issue
            await _repository.UpsertIssueAsync(issue);
        }
        else if (rawData.ContainsKey("projectId"))  // Giả định là Project
        {
            var project = new Project
            {
                ProjectId = rawData["projectId"].ToString() ?? string.Empty,
                Name = rawData["name"]?.ToString() ?? string.Empty,
                ParentProjectId = rawData["parentProjectId"]?.ToString()
            };

            // Enrich: Nếu có parent project, thêm child vào parent
            if (!string.IsNullOrEmpty(project.ParentProjectId))
            {
                var parent = await _repository.GetProjectByIdAsync(project.ParentProjectId);
                if (parent != null)
                {
                    await _repository.AddChildToProjectAsync(project.ParentProjectId, project.ProjectId);
                }
            }

            // Lưu project
            await _repository.UpsertProjectAsync(project);
        }
    }
}

public interface IEnrichmentService
{
    Task EnrichAndSaveAsync(string messageValue);
}