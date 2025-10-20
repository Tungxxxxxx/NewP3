using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataEnrichmentService.Domain.Entities;

namespace DataEnrichmentService.Domain.Interfaces
{
    public interface IEnrichmentRepository
    {
        Task<IssueRedmine?> GetIssueByIdAsync(string issueId);
        Task UpsertIssueAsync(IssueRedmine issue);
        Task AddChildToIssueAsync(string parentId, string childId);

        Task<Project?> GetProjectByIdAsync(string projectId);
        Task UpsertProjectAsync(Project project);
        Task AddChildToProjectAsync(string parentId, string childId);
        Task AddIssueToProjectAsync(string projectId, string issueId);
    }
}
