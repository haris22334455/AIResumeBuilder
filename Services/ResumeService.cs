using AIResumeBuilder.Data;
using AIResumeBuilder.Models;
using Microsoft.EntityFrameworkCore;

namespace AIResumeBuilder.Services
{
    public class ResumeService
    {
        private readonly AppDbContext _context;

        public ResumeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Resume>> GetAllResumesAsync()
        {
            return await _context.Resumes
                .Include(r => r.Educations)
                .Include(r => r.Experiences)
                .Include(r => r.Skills)
                .Include(r => r.Projects)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Resume?> GetResumeByIdAsync(int id)
        {
            return await _context.Resumes
                .Include(r => r.Educations)
                .Include(r => r.Experiences)
                .Include(r => r.Skills)
                .Include(r => r.Projects)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Resume> CreateResumeAsync(Resume resume)
        {
            resume.CreatedAt = DateTime.Now;
            _context.Resumes.Add(resume);
            await _context.SaveChangesAsync();
            return resume;
        }

        public async Task UpdateResumeAsync(Resume resume)
        {
            var existing = await _context.Resumes
                .Include(r => r.Educations)
                .Include(r => r.Experiences)
                .Include(r => r.Skills)
                .Include(r => r.Projects)
                .FirstOrDefaultAsync(r => r.Id == resume.Id);

            if (existing == null) return;

            // 1. Update basic properties
            _context.Entry(existing).CurrentValues.SetValues(resume);

            // 2. Synchronize Educations
            var eduIds = resume.Educations.Select(e => e.Id).ToList();
            var deletedEdus = existing.Educations.Where(e => !eduIds.Contains(e.Id)).ToList();
            _context.Educations.RemoveRange(deletedEdus);

            foreach (var edu in resume.Educations)
            {
                if (edu.Id == 0)
                {
                    existing.Educations.Add(edu);
                }
                else
                {
                    var existingEdu = existing.Educations.FirstOrDefault(e => e.Id == edu.Id);
                    if (existingEdu != null)
                    {
                        _context.Entry(existingEdu).CurrentValues.SetValues(edu);
                    }
                }
            }

            // 3. Synchronize Experiences
            var expIds = resume.Experiences.Select(e => e.Id).ToList();
            var deletedExps = existing.Experiences.Where(e => !expIds.Contains(e.Id)).ToList();
            _context.Experiences.RemoveRange(deletedExps);

            foreach (var exp in resume.Experiences)
            {
                if (exp.Id == 0)
                {
                    existing.Experiences.Add(exp);
                }
                else
                {
                    var existingExp = existing.Experiences.FirstOrDefault(e => e.Id == exp.Id);
                    if (existingExp != null)
                    {
                        _context.Entry(existingExp).CurrentValues.SetValues(exp);
                    }
                }
            }

            // 4. Synchronize Skills
            var skillIds = resume.Skills.Select(s => s.Id).ToList();
            var deletedSkills = existing.Skills.Where(s => !skillIds.Contains(s.Id)).ToList();
            _context.Skills.RemoveRange(deletedSkills);

            foreach (var skill in resume.Skills)
            {
                if (skill.Id == 0)
                {
                    existing.Skills.Add(skill);
                }
                else
                {
                    var existingSkill = existing.Skills.FirstOrDefault(s => s.Id == skill.Id);
                    if (existingSkill != null)
                    {
                        _context.Entry(existingSkill).CurrentValues.SetValues(skill);
                    }
                }
            }

            // 5. Synchronize Projects
            var projIds = resume.Projects.Select(p => p.Id).ToList();
            var deletedProjs = existing.Projects.Where(p => !projIds.Contains(p.Id)).ToList();
            _context.Projects.RemoveRange(deletedProjs);

            foreach (var proj in resume.Projects)
            {
                if (proj.Id == 0)
                {
                    existing.Projects.Add(proj);
                }
                else
                {
                    var existingProj = existing.Projects.FirstOrDefault(p => p.Id == proj.Id);
                    if (existingProj != null)
                    {
                        _context.Entry(existingProj).CurrentValues.SetValues(proj);
                    }
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteResumeAsync(int id)
        {
            var resume = await _context.Resumes.FindAsync(id);
            if (resume != null)
            {
                _context.Resumes.Remove(resume);
                await _context.SaveChangesAsync();
            }
        }
    }
}
