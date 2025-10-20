namespace DataForP3.Models.Dtos
{
    public class ProjectRedmine
    {
        public class CustomField
        {
            public int id { get; set; }
            public string? name { get; set; }
            public object? value { get; set; }
            public bool? multiple { get; set; }
        }

        public class Parent
        {
            public int id { get; set; }
            public string? name { get; set; }
        }

        public class Project
        {
            public int id { get; set; }
            public string? name { get; set; }
            public string? identifier { get; set; }
            public string? description { get; set; }
            public int status { get; set; }
            public bool? is_public { get; set; }
            public bool? inherit_members { get; set; }
            public List<CustomField>? custom_fields { get; set; }
            public DateTime? created_on { get; set; }
            public DateTime? updated_on { get; set; }
            public Parent? parent { get; set; }
            public string e { get; set; } = "project";
        }

        public class Root
        {
            public List<Project>? projects { get; set; }
            public int total_count { get; set; }
            public int offset { get; set; }
            public int limit { get; set; }
        }
    }
}
