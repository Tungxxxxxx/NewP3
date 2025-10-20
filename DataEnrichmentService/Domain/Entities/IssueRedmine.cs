using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEnrichmentService.Domain.Entities
{
    public class IssueRedmine
    {
        public class FixedVersion
        {
            public int id { get; set; }
            public string? name { get; set; }
        }
        public class AssignedTo
        {
            public int? id { get; set; }
            public string? name { get; set; }
        }

        public class Author
        {
            public int? id { get; set; }
            public string? name { get; set; }
        }

        public class CustomField
        {
            public int? id { get; set; }
            public string? name { get; set; }
            public object? value { get; set; }
            public bool? multiple { get; set; }
        }

        public class Issue
        {
            public int id { get; set; }
            public Project? project { get; set; }
            public Tracker? tracker { get; set; }
            public Status? status { get; set; }
            public Priority? priority { get; set; }
            public FixedVersion? fixed_version { get; set; }
            public Author? author { get; set; }
            public AssignedTo? assigned_to { get; set; }
            public Parent? parent { get; set; }
            public string? subject { get; set; }
            public string? description { get; set; }
            public DateTime? start_date { get; set; }
            public DateTime? due_date { get; set; }
            public int done_ratio { get; set; }
            public bool is_private { get; set; }
            public object? estimated_hours { get; set; }
            public List<CustomField>? custom_fields { get; set; }
            public DateTime? created_on { get; set; }
            public DateTime? updated_on { get; set; }
            public object? closed_on { get; set; }
            public string e { get; set; } = "issue";
        }

        public class Parent
        {
            public int id { get; set; }
        }

        public class Priority
        {
            public int id { get; set; }
            public string? name { get; set; }
        }


        public class Project
        {
            public long id { get; set; }
            public string? name { get; set; }
        }

        public class Root
        {
            public List<Issue>? issues { get; set; }
            public int total_count { get; set; }
            public int offset { get; set; }
            public int limit { get; set; }
        }

        public class Status
        {
            public int id { get; set; }
            public string? name { get; set; }
        }

        public class Tracker
        {
            public int id { get; set; }
            public string? name { get; set; }
        }
        public class RootIssue
        {
            public Issue? issue { get; set; }
        }

    }
}
