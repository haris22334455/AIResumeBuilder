using System.ComponentModel.DataAnnotations;

namespace AIResumeBuilder.Models
{
    public class Resume
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Location { get; set; } = "";
        public string LinkedIn { get; set; } = "";
        public string GitHub { get; set; } = "";
        public string JobTitle { get; set; } = "";
        public string Summary { get; set; } = "";
        public string AiGeneratedSummary { get; set; } = "";
        public int AtsScore { get; set; }
        public string AtsAnalysis { get; set; } = "";
        public string TemplateName { get; set; } = "Modern";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Education> Educations { get; set; } = new();
        public List<Experience> Experiences { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();
        public List<Project> Projects { get; set; } = new();
    }

    public class Education
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public string Degree { get; set; } = "";
        public string Institution { get; set; } = "";
        public string FieldOfStudy { get; set; } = "";
        public string StartYear { get; set; } = "";
        public string EndYear { get; set; } = "";
        public string GPA { get; set; } = "";
    }

    public class Experience
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public string Company { get; set; } = "";
        public string Position { get; set; } = "";
        public string StartDate { get; set; } = "";
        public string EndDate { get; set; } = "";
        public bool IsCurrentJob { get; set; }
        public string Description { get; set; } = "";
    }

    public class Skill
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "Technical"; // Technical, Soft, Language
        public string Level { get; set; } = "Intermediate"; // Beginner, Intermediate, Expert
    }

    public class Project
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string TechStack { get; set; } = "";
        public string Link { get; set; } = "";
    }
}
