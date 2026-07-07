using AIResumeBuilder.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AIResumeBuilder.Services
{
    public class PdfService
    {
        public byte[] GenerateResumePdf(Resume resume)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            IDocument document;

            switch (resume.TemplateName)
            {
                case "Professional":
                    document = CreateProfessionalTemplate(resume);
                    break;
                case "Creative":
                    document = CreateCreativeTemplate(resume);
                    break;
                case "Minimal":
                    document = CreateMinimalTemplate(resume);
                    break;
                case "Tech":
                    document = CreateTechTemplate(resume);
                    break;
                case "Executive":
                    document = CreateExecutiveTemplate(resume);
                    break;
                case "Modern":
                default:
                    document = CreateModernTemplate(resume);
                    break;
            }

            return document.GeneratePdf();
        }

        // 1. MODERN TEMPLATE (Two-Column Indigo Layout)
        private IDocument CreateModernTemplate(Resume resume)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9.5f).FontColor("#1e293b"));

                    page.Content().Column(col =>
                    {
                        // Header
                        col.Item().PaddingBottom(12).Row(row =>
                        {
                            row.RelativeItem().Column(titleCol =>
                            {
                                titleCol.Item().Text(resume.FullName).FontSize(24).Bold().FontColor("#0f172a");
                                titleCol.Item().Text(resume.JobTitle.ToUpper()).FontSize(11).Bold().LetterSpacing(0.05f).FontColor("#4f46e5");
                            });
                        });

                        // Contact info
                        col.Item().BorderBottom(1.5f).BorderColor("#e2e8f0").PaddingBottom(10).Row(row =>
                        {
                            var contacts = GetContactList(resume);
                            row.RelativeItem().Text(string.Join("   |   ", contacts)).FontSize(8.5f).FontColor("#64748b");
                        });

                        col.Item().PaddingTop(16);

                        // Two Column Grid
                        col.Item().Row(mainRow =>
                        {
                            // Left Column (Experience, Projects, Summary)
                            mainRow.RelativeItem(2).PaddingRight(20).Column(leftCol =>
                            {
                                RenderSummary(leftCol, resume);
                                RenderExperience(leftCol, resume, "#4f46e5");
                                RenderProjects(leftCol, resume, "#4f46e5");
                            });

                            // Right Column (Skills, Education)
                            mainRow.RelativeItem(1).Column(rightCol =>
                            {
                                RenderSkillsList(rightCol, resume, "#4f46e5");
                                RenderEducation(rightCol, resume, "#4f46e5");
                            });
                        });
                    });

                    RenderFooter(page);
                });
            });
        }

        // 2. PROFESSIONAL TEMPLATE (Centered Navy Classic Layout)
        private IDocument CreateProfessionalTemplate(Resume resume)
        {
            var accentColor = "#1e3a8a"; // Navy
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9.5f).FontColor("#1e293b"));

                    page.Content().Column(col =>
                    {
                        // Centered Header
                        col.Item().AlignCenter().Column(headerCol =>
                        {
                            headerCol.Item().Text(resume.FullName).FontSize(26).Bold().FontColor(accentColor).AlignCenter();
                            headerCol.Item().PaddingTop(2).Text(resume.JobTitle.ToUpper()).FontSize(11).Bold().LetterSpacing(0.1f).FontColor("#475569").AlignCenter();
                        });

                        // Contact Info Bar (Centered)
                        col.Item().PaddingTop(8).BorderBottom(1.5f).BorderColor(accentColor).PaddingBottom(8).AlignCenter().Row(row =>
                        {
                            var contacts = GetContactList(resume);
                            row.RelativeItem().Text(string.Join("  •  ", contacts)).FontSize(8.5f).FontColor("#475569").AlignCenter();
                        });

                        col.Item().PaddingTop(14);

                        // Full width Single Column sections
                        var summary = !string.IsNullOrEmpty(resume.AiGeneratedSummary) ? resume.AiGeneratedSummary : resume.Summary;
                        if (!string.IsNullOrEmpty(summary))
                        {
                            col.Item().Text("PROFESSIONAL SUMMARY").FontSize(11).Bold().FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(1).BorderColor("#cbd5e1");
                            col.Item().PaddingTop(6).PaddingBottom(12).Text(summary).LineHeight(1.3f);
                        }

                        // Experience
                        if (resume.Experiences.Any())
                        {
                            col.Item().Text("WORK EXPERIENCE").FontSize(11).Bold().FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(1).BorderColor("#cbd5e1");
                            foreach (var e in resume.Experiences)
                            {
                                col.Item().PaddingTop(6).Column(item =>
                                {
                                    item.Item().Row(r =>
                                    {
                                        r.RelativeItem().Text($"{e.Position} — {e.Company}").Bold().FontSize(10);
                                        r.AutoItem().Text($"{e.StartDate} - {(e.IsCurrentJob ? "Present" : e.EndDate)}").FontColor("#64748b").FontSize(8.5f);
                                    });
                                    if (!string.IsNullOrEmpty(e.Description))
                                        item.Item().PaddingTop(3).PaddingBottom(8).Text(e.Description).FontColor("#475569");
                                });
                            }
                        }

                        // Education
                        if (resume.Educations.Any())
                        {
                            col.Item().PaddingTop(8).Text("EDUCATION").FontSize(11).Bold().FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(1).BorderColor("#cbd5e1");
                            foreach (var edu in resume.Educations)
                            {
                                col.Item().PaddingTop(6).Row(r =>
                                {
                                    r.RelativeItem().Text($"{edu.Degree} in {edu.FieldOfStudy} from {edu.Institution}").Bold().FontSize(9.5f);
                                    r.AutoItem().Text($"{edu.StartYear} - {edu.EndYear}").FontColor("#64748b").FontSize(8.5f);
                                });
                            }
                        }

                        // Skills (Inline row flow)
                        if (resume.Skills.Any())
                        {
                            col.Item().PaddingTop(12).Text("CORE COMPETENCIES & SKILLS").FontSize(11).Bold().FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(1).BorderColor("#cbd5e1");
                            col.Item().PaddingTop(8).Text(string.Join(", ", resume.Skills.Select(s => s.Name))).FontSize(9.5f);
                        }

                        // Projects
                        if (resume.Projects.Any())
                        {
                            col.Item().PaddingTop(12).Text("ACADEMIC & PROFESSIONAL PROJECTS").FontSize(11).Bold().FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(1).BorderColor("#cbd5e1");
                            foreach (var p in resume.Projects)
                            {
                                col.Item().PaddingTop(6).Column(item =>
                                {
                                    item.Item().Text($"{p.Name} ({p.TechStack})").Bold().FontSize(9.5f);
                                    if (!string.IsNullOrEmpty(p.Description))
                                        item.Item().PaddingTop(2).PaddingBottom(4).Text(p.Description).FontColor("#475569");
                                });
                            }
                        }
                    });

                    RenderFooter(page);
                });
            });
        }

        // 3. CREATIVE TEMPLATE (Clean Sidebar Highlight Layout)
        private IDocument CreateCreativeTemplate(Resume resume)
        {
            var sidebarColor = "#f3e8ff"; // Soft Purple background
            var primaryAccent = "#7c3aed"; // Vibrant purple accent

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0); // Zero margin because sidebar is full height
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9.5f).FontColor("#1e293b"));

                    page.Content().Row(row =>
                    {
                        // Left Colored Sidebar Panel
                        row.RelativeItem(1).Background(sidebarColor).Padding(24).Column(sidebar =>
                        {
                            // Initials header block
                            sidebar.Item().AlignCenter().PaddingBottom(16).Width(60).Height(40).Background(primaryAccent)
                                .AlignCenter().AlignMiddle().Text(resume.FullName.Length > 0 ? resume.FullName[0].ToString().ToUpper() : "?")
                                .FontSize(20).Bold().FontColor("#ffffff");

                            sidebar.Item().PaddingBottom(16).Column(contactCol =>
                            {
                                contactCol.Item().Text("CONTACT").Bold().FontSize(11).FontColor(primaryAccent);
                                contactCol.Item().PaddingTop(2).BorderBottom(1).BorderColor(primaryAccent);
                                
                                if (!string.IsNullOrEmpty(resume.Email))
                                    contactCol.Item().PaddingTop(8).Text($"✉ {resume.Email}").FontSize(8.5f);
                                if (!string.IsNullOrEmpty(resume.Phone))
                                    contactCol.Item().PaddingTop(4).Text($"📞 {resume.Phone}").FontSize(8.5f);
                                if (!string.IsNullOrEmpty(resume.Location))
                                    contactCol.Item().PaddingTop(4).Text($"📍 {resume.Location}").FontSize(8.5f);
                            });

                            // Education
                            if (resume.Educations.Any())
                            {
                                sidebar.Item().PaddingBottom(16).Column(eduCol =>
                                {
                                    eduCol.Item().Text("EDUCATION").Bold().FontSize(11).FontColor(primaryAccent);
                                    eduCol.Item().PaddingTop(2).BorderBottom(1).BorderColor(primaryAccent);
                                    foreach (var edu in resume.Educations)
                                    {
                                        eduCol.Item().PaddingTop(8).Column(item =>
                                        {
                                            item.Item().Text(edu.Degree).Bold().FontSize(9);
                                            item.Item().Text(edu.Institution).Italic().FontSize(8);
                                            item.Item().Text($"{edu.StartYear} - {edu.EndYear}").FontColor("#64748b").FontSize(8);
                                        });
                                    }
                                });
                            }

                            // Skills (Rendered as clean column entries)
                            if (resume.Skills.Any())
                            {
                                sidebar.Item().Column(skillsCol =>
                                {
                                    skillsCol.Item().Text("SKILLS").Bold().FontSize(11).FontColor(primaryAccent);
                                    skillsCol.Item().PaddingTop(2).BorderBottom(1).BorderColor(primaryAccent);
                                    
                                    skillsCol.Item().PaddingTop(8).Column(sCol =>
                                    {
                                        foreach (var skill in resume.Skills)
                                        {
                                            sCol.Item().PaddingBottom(4).Text($"• {skill.Name}").FontSize(9);
                                        }
                                    });
                                });
                            }
                        });

                        // Right Main Content Panel
                        row.RelativeItem(2).Padding(24).PaddingTop(36).Column(main =>
                        {
                            main.Item().Text(resume.FullName).FontSize(26).Bold().FontColor(primaryAccent);
                            main.Item().Text(resume.JobTitle.ToUpper()).FontSize(12).Bold().LetterSpacing(0.05f).FontColor("#4b5563");
                            main.Item().PaddingTop(16);

                            RenderSummary(main, resume);
                            RenderExperience(main, resume, primaryAccent);
                            RenderProjects(main, resume, primaryAccent);
                        });
                    });
                });
            });
        }

        // 4. MINIMAL TEMPLATE (Distraction-Free Charcoal Classic)
        private IDocument CreateMinimalTemplate(Resume resume)
        {
            var accentColor = "#111827"; // Dark Charcoal
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9.5f).FontColor("#374151"));

                    page.Content().Column(col =>
                    {
                        col.Item().Text(resume.FullName).FontSize(24).Bold().FontColor(accentColor);
                        col.Item().Text(resume.JobTitle).FontSize(12).FontColor("#4b5563");

                        // Flat Contact info
                        col.Item().PaddingTop(4).PaddingBottom(12).Row(row =>
                        {
                            var contacts = GetContactList(resume);
                            row.RelativeItem().Text(string.Join("  |  ", contacts)).FontSize(8.5f).FontColor("#6b7280");
                        });

                        col.Item().PaddingTop(8);

                        // Summary
                        var summary = !string.IsNullOrEmpty(resume.AiGeneratedSummary) ? resume.AiGeneratedSummary : resume.Summary;
                        if (!string.IsNullOrEmpty(summary))
                        {
                            col.Item().Text("Summary").Bold().FontSize(10.5f).FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(0.5f).BorderColor("#d1d5db");
                            col.Item().PaddingTop(4).PaddingBottom(12).Text(summary).LineHeight(1.3f);
                        }

                        // Experience
                        if (resume.Experiences.Any())
                        {
                            col.Item().Text("Experience").Bold().FontSize(10.5f).FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(0.5f).BorderColor("#d1d5db");
                            foreach (var e in resume.Experiences)
                            {
                                col.Item().PaddingTop(6).Column(item =>
                                {
                                    item.Item().Row(r =>
                                    {
                                        r.RelativeItem().Text($"{e.Position} at {e.Company}").Bold().FontSize(9.5f);
                                        r.AutoItem().Text($"{e.StartDate} - {(e.IsCurrentJob ? "Present" : e.EndDate)}").FontSize(8.5f);
                                    });
                                    if (!string.IsNullOrEmpty(e.Description))
                                        item.Item().PaddingTop(2).PaddingBottom(6).Text(e.Description).FontSize(9);
                                });
                            }
                        }

                        // Education
                        if (resume.Educations.Any())
                        {
                            col.Item().PaddingTop(8).Text("Education").Bold().FontSize(10.5f).FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(0.5f).BorderColor("#d1d5db");
                            foreach (var edu in resume.Educations)
                            {
                                col.Item().PaddingTop(6).Row(r =>
                                {
                                    r.RelativeItem().Text($"{edu.Degree} inside {edu.FieldOfStudy} ({edu.Institution})").FontSize(9.5f);
                                    r.AutoItem().Text($"{edu.StartYear} - {edu.EndYear}").FontSize(8.5f);
                                });
                            }
                        }

                        // Skills
                        if (resume.Skills.Any())
                        {
                            col.Item().PaddingTop(8).Text("Skills").Bold().FontSize(10.5f).FontColor(accentColor);
                            col.Item().PaddingTop(2).BorderBottom(0.5f).BorderColor("#d1d5db");
                            col.Item().PaddingTop(6).Text(string.Join(" • ", resume.Skills.Select(s => s.Name))).FontSize(9.5f);
                        }
                    });

                    RenderFooter(page);
                });
            });
        }

        // 5. TECH TEMPLATE (Teal Monospace Vibe)
        private IDocument CreateTechTemplate(Resume resume)
        {
            var accentColor = "#0f766e"; // Teal
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.DefaultTextStyle(x => x.FontFamily("Courier New").FontSize(9.5f).FontColor("#0f172a"));

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"> {resume.FullName}").FontSize(22).Bold().FontColor(accentColor);
                        col.Item().Text($"$ locate --role \"{resume.JobTitle}\"").FontSize(11).Bold().FontColor("#475569");
                        
                        col.Item().PaddingTop(4).BorderBottom(1).BorderColor(accentColor).PaddingBottom(6).Row(row =>
                        {
                            var contacts = GetContactList(resume);
                            row.RelativeItem().Text(string.Join(" // ", contacts)).FontSize(8.5f).FontColor("#64748b");
                        });

                        col.Item().PaddingTop(16);

                        col.Item().Row(mainRow =>
                        {
                            mainRow.RelativeItem(2).PaddingRight(16).Column(leftCol =>
                            {
                                // Experience
                                if (resume.Experiences.Any())
                                {
                                    leftCol.Item().Text("# EXPERIENCE").Bold().FontSize(11).FontColor(accentColor);
                                    foreach (var e in resume.Experiences)
                                    {
                                        leftCol.Item().PaddingTop(6).Column(item =>
                                        {
                                            item.Item().Text($"* {e.Position} @ {e.Company} ({e.StartDate} - {(e.IsCurrentJob ? "Present" : e.EndDate)})").Bold().FontSize(9.5f);
                                            if (!string.IsNullOrEmpty(e.Description))
                                                item.Item().PaddingLeft(10).Text(e.Description).FontColor("#334155");
                                        });
                                    }
                                }

                                // Projects
                                if (resume.Projects.Any())
                                {
                                    leftCol.Item().PaddingTop(12).Text("# REPOS & PROJECTS").Bold().FontSize(11).FontColor(accentColor);
                                    foreach (var p in resume.Projects)
                                    {
                                        leftCol.Item().PaddingTop(6).Column(item =>
                                        {
                                            item.Item().Text($"* {p.Name} [{p.TechStack}]").Bold().FontSize(9.5f);
                                            if (!string.IsNullOrEmpty(p.Description))
                                                item.Item().PaddingLeft(10).Text(p.Description).FontColor("#334155");
                                        });
                                    }
                                }
                            });

                            mainRow.RelativeItem(1).Column(rightCol =>
                            {
                                // Skills
                                if (resume.Skills.Any())
                                {
                                    rightCol.Item().Text("# SKILLS").Bold().FontSize(11).FontColor(accentColor);
                                    foreach (var skill in resume.Skills)
                                    {
                                        rightCol.Item().PaddingTop(4).Text($"[x] {skill.Name} ({skill.Level})");
                                    }
                                    rightCol.Item().PaddingBottom(12);
                                }

                                // Education
                                if (resume.Educations.Any())
                                {
                                    rightCol.Item().Text("# EDUCATION").Bold().FontSize(11).FontColor(accentColor);
                                    foreach (var edu in resume.Educations)
                                    {
                                        rightCol.Item().PaddingTop(6).Column(item =>
                                        {
                                            item.Item().Text(edu.Degree).Bold().FontSize(9);
                                            item.Item().Text(edu.Institution).FontSize(8);
                                        });
                                    }
                                }
                            });
                        });
                    });

                    RenderFooter(page);
                });
            });
        }

        // 6. EXECUTIVE TEMPLATE (Charcoal & Gold Classic)
        private IDocument CreateExecutiveTemplate(Resume resume)
        {
            var goldAccent = "#9a3412"; // Deep rust/gold accent
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(42);
                    page.DefaultTextStyle(x => x.FontFamily("Times New Roman").FontSize(10).FontColor("#1c1917"));

                    page.Content().Column(col =>
                    {
                        col.Item().AlignCenter().Text(resume.FullName.ToUpper()).FontSize(24).Bold().FontColor("#1c1917");
                        col.Item().AlignCenter().Text(resume.JobTitle.ToUpper()).FontSize(11).LetterSpacing(0.12f).FontColor(goldAccent);

                        col.Item().PaddingTop(4).BorderBottom(1).BorderColor(goldAccent).PaddingBottom(6).AlignCenter().Row(row =>
                        {
                            var contacts = GetContactList(resume);
                            row.RelativeItem().Text(string.Join("   |   ", contacts)).FontSize(8.5f).FontColor("#57534e").AlignCenter();
                        });

                        col.Item().PaddingTop(16);

                        // Summary
                        var summary = !string.IsNullOrEmpty(resume.AiGeneratedSummary) ? resume.AiGeneratedSummary : resume.Summary;
                        if (!string.IsNullOrEmpty(summary))
                        {
                            col.Item().Text("EXECUTIVE BRIEF").Bold().FontSize(11).FontColor(goldAccent);
                            col.Item().PaddingTop(2).BorderBottom(0.5f).BorderColor("#78716c");
                            col.Item().PaddingTop(4).PaddingBottom(12).Text(summary).LineHeight(1.3f).Italic();
                        }

                        // Experience
                        if (resume.Experiences.Any())
                        {
                            col.Item().Text("PROFESSIONAL HISTORY").Bold().FontSize(11).FontColor(goldAccent);
                            col.Item().PaddingTop(2).BorderBottom(0.5f).BorderColor("#78716c");
                            foreach (var e in resume.Experiences)
                            {
                                col.Item().PaddingTop(6).Column(item =>
                                {
                                    item.Item().Row(r =>
                                    {
                                        r.RelativeItem().Text($"{e.Position} — {e.Company}").Bold().FontSize(10.5f);
                                        r.AutoItem().Text($"{e.StartDate} - {(e.IsCurrentJob ? "Present" : e.EndDate)}").FontSize(9);
                                    });
                                    if (!string.IsNullOrEmpty(e.Description))
                                        item.Item().PaddingTop(3).PaddingBottom(8).Text(e.Description).FontColor("#44403c");
                                });
                            }
                        }

                        // Education
                        if (resume.Educations.Any())
                        {
                            col.Item().PaddingTop(8).Text("HIGHER EDUCATION").Bold().FontSize(11).FontColor(goldAccent);
                            col.Item().PaddingTop(2).BorderBottom(0.5f).BorderColor("#78716c");
                            foreach (var edu in resume.Educations)
                            {
                                col.Item().PaddingTop(6).Row(r =>
                                {
                                    r.RelativeItem().Text($"{edu.Degree} in {edu.FieldOfStudy} from {edu.Institution}").Bold().FontSize(9.5f);
                                    r.AutoItem().Text($"{edu.StartYear} - {edu.EndYear}").FontSize(9);
                                });
                            }
                        }
                    });

                    RenderFooter(page);
                });
            });
        }

        // =============================================
        // Common Rendering Helper Methods
        // =============================================
        private List<string> GetContactList(Resume resume)
        {
            var contacts = new List<string>();
            if (!string.IsNullOrEmpty(resume.Email)) contacts.Add(resume.Email);
            if (!string.IsNullOrEmpty(resume.Phone)) contacts.Add(resume.Phone);
            if (!string.IsNullOrEmpty(resume.Location)) contacts.Add(resume.Location);
            if (!string.IsNullOrEmpty(resume.LinkedIn)) contacts.Add("LinkedIn");
            if (!string.IsNullOrEmpty(resume.GitHub)) contacts.Add("GitHub");
            return contacts;
        }

        private void RenderSummary(ColumnDescriptor leftCol, Resume resume)
        {
            var summary = !string.IsNullOrEmpty(resume.AiGeneratedSummary) ? resume.AiGeneratedSummary : resume.Summary;
            if (!string.IsNullOrEmpty(summary))
            {
                leftCol.Item().Text("PROFESSIONAL SUMMARY").FontSize(11).Bold().FontColor("#0f172a");
                leftCol.Item().PaddingTop(3).BorderBottom(1).BorderColor("#e2e8f0");
                leftCol.Item().PaddingTop(6).PaddingBottom(14).Text(summary).LineHeight(1.4f).FontColor("#334155");
            }
        }

        private void RenderExperience(ColumnDescriptor leftCol, Resume resume, string accentColor)
        {
            if (resume.Experiences.Any())
            {
                leftCol.Item().Text("WORK EXPERIENCE").FontSize(11).Bold().FontColor("#0f172a");
                leftCol.Item().PaddingTop(3).BorderBottom(1).BorderColor("#e2e8f0");

                foreach (var e in resume.Experiences)
                {
                    leftCol.Item().PaddingTop(8).Column(item =>
                    {
                        item.Item().Row(meta =>
                        {
                            meta.RelativeItem().Text(e.Position).Bold().FontSize(10).FontColor("#0f172a");
                            meta.AutoItem().Text($"{e.StartDate} - {(e.IsCurrentJob ? "Present" : e.EndDate)}").FontColor("#64748b").FontSize(8.5f);
                        });

                        item.Item().Text(e.Company).Bold().FontColor(accentColor).FontSize(9);

                        if (!string.IsNullOrEmpty(e.Description))
                        {
                            item.Item().PaddingTop(3).PaddingBottom(8).Text(e.Description).LineHeight(1.3f).FontColor("#475569");
                        }
                    });
                }
                leftCol.Item().PaddingBottom(6);
            }
        }

        private void RenderProjects(ColumnDescriptor leftCol, Resume resume, string accentColor)
        {
            if (resume.Projects.Any())
            {
                leftCol.Item().Text("PROJECTS").FontSize(11).Bold().FontColor("#0f172a");
                leftCol.Item().PaddingTop(3).BorderBottom(1).BorderColor("#e2e8f0");

                foreach (var p in resume.Projects)
                {
                    leftCol.Item().PaddingTop(8).Column(item =>
                    {
                        item.Item().Text(p.Name).Bold().FontSize(10).FontColor("#0f172a");
                        if (!string.IsNullOrEmpty(p.TechStack))
                            item.Item().Text($"Technologies: {p.TechStack}").Italic().FontColor(accentColor).FontSize(8.5f);
                        if (!string.IsNullOrEmpty(p.Description))
                            item.Item().PaddingTop(3).PaddingBottom(8).Text(p.Description).LineHeight(1.3f).FontColor("#475569");
                    });
                }
            }
        }

        private void RenderSkillsList(ColumnDescriptor rightCol, Resume resume, string accentColor)
        {
            if (resume.Skills.Any())
            {
                rightCol.Item().Text("TECHNICAL SKILLS").FontSize(11).Bold().FontColor("#0f172a");
                rightCol.Item().PaddingTop(3).BorderBottom(1).BorderColor("#e2e8f0");
                rightCol.Item().PaddingTop(8).PaddingBottom(14).Column(skillsList =>
                {
                    foreach (var skill in resume.Skills)
                    {
                        skillsList.Item().PaddingBottom(4).Row(sRow =>
                        {
                            sRow.AutoItem().Text("•  ").Bold().FontColor(accentColor);
                            sRow.RelativeItem().Text(skill.Name).FontSize(9.5f);
                        });
                    }
                });
            }
        }

        private void RenderEducation(ColumnDescriptor rightCol, Resume resume, string accentColor)
        {
            if (resume.Educations.Any())
            {
                rightCol.Item().Text("EDUCATION").FontSize(11).Bold().FontColor("#0f172a");
                rightCol.Item().PaddingTop(3).BorderBottom(1).BorderColor("#e2e8f0");

                foreach (var edu in resume.Educations)
                {
                    rightCol.Item().PaddingTop(8).Column(item =>
                    {
                        item.Item().Text(edu.Degree).Bold().FontSize(9.5f);
                        item.Item().Text(edu.FieldOfStudy).FontColor("#475569");
                        item.Item().Text(edu.Institution).Italic().FontSize(8.5f);
                        item.Item().Text($"{edu.StartYear} - {edu.EndYear}").FontColor("#64748b").FontSize(8.5f);
                        if (!string.IsNullOrEmpty(edu.GPA))
                            item.Item().Text($"GPA: {edu.GPA}").FontColor("#64748b").FontSize(8.5f);
                    });
                }
            }
        }

        private void RenderFooter(PageDescriptor page)
        {
            page.Footer().AlignCenter().Text(text =>
            {
                text.Span("Created via AI Resume Builder  •  ").FontColor("#94a3b8").FontSize(7.5f);
                text.Span(DateTime.Now.ToString("MMMM yyyy")).FontColor("#94a3b8").FontSize(7.5f);
            });
        }
    }
}
