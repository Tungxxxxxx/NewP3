using MongoDB.Driver;
using DataEnrichmentService.Domain.Entities;
using DataEnrichmentService.Domain.Interfaces;

namespace DataEnrichmentService.Infrastructure.Persistence;

public class MongoDbRepository : IEnrichmentRepository
{
    private readonly IMongoCollection<IssueRedmine.Issue> _issues;
    private readonly IMongoCollection<Project> _projects;

    public MongoDbRepository(IMongoDatabase database)
    {
        _issues = database.GetCollection<IssueRedmine.Issue>("issues");
        _projects = database.GetCollection<Project>("projects");
    }

    public async Task<IssueRedmine.Issue?> GetIssueByIdAsync(string issueId)
    {
        return await _issues.Find(i => i.id.ToString() == issueId).FirstOrDefaultAsync();
    }

    public async Task UpsertIssueAsync(IssueRedmine.Issue issue)
    {
        var filter = Builders<IssueRedmine.Issue>.Filter.Eq(i => i.id, issue.id);
        var options = new ReplaceOptions { IsUpsert = true };
        await _issues.ReplaceOneAsync(filter, issue, options);
    }

    public async Task AddChildToIssueAsync(string parentId, string childId)
    {
        var filter = Builders<IssueRedmine.Issue>.Filter.Eq(i => i.id.ToString(), parentId);
        var update = Builders<IssueRedmine.Issue>.Update.AddToSet(i => i.Children, childId);
        await _issues.UpdateOneAsync(filter, update);
    }

    // Tương tự cho Project
    public async Task<Project?> GetProjectByIdAsync(string projectId)
    {
        return await _projects.Find(p => p.ProjectId == projectId).FirstOrDefaultAsync();
    }

    public async Task UpsertProjectAsync(Project project)
    {
        var filter = Builders<Project>.Filter.Eq(p => p.ProjectId, project.ProjectId);
        var options = new ReplaceOptions { IsUpsert = true };
        await _projects.ReplaceOneAsync(filter, project, options);
    }

    public async Task AddChildToProjectAsync(string parentId, string childId)
    {
        var filter = Builders<Project>.Filter.Eq(p => p.ProjectId, parentId);
        var update = Builders<Project>.Update.AddToSet(p => p.Children, childId);
        await _projects.UpdateOneAsync(filter, update);
    }

    public async Task AddIssueToProjectAsync(string projectId, string issueId)
    {
        var filter = Builders<Project>.Filter.Eq(p => p.ProjectId, projectId);
        var update = Builders<Project>.Update.AddToSet(p => p.Issues, issueId);
        await _projects.UpdateOneAsync(filter, update);
    }
}