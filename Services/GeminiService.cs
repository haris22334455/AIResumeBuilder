using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using AIResumeBuilder.Models;

namespace AIResumeBuilder.Services
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public GeminiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GeminiApiKey"] ?? "";
        }

        public async Task<string> GenerateSummaryAsync(Resume resume)
        {
            var prompt = $@"You are a professional resume writer. Write a compelling 3-4 sentence professional summary for a resume.

Person Details:
- Name: {resume.FullName}
- Job Title: {resume.JobTitle}
- Skills: {string.Join(", ", resume.Skills.Select(s => s.Name))}
- Experience: {string.Join(", ", resume.Experiences.Select(e => $"{e.Position} at {e.Company}"))}
- Education: {string.Join(", ", resume.Educations.Select(e => $"{e.Degree} in {e.FieldOfStudy} from {e.Institution}"))}

Write ONLY the professional summary paragraph. No intro, no labels, just the summary text.";

            return await CallGeminiAsync(prompt);
        }

        public async Task<(int Score, string Analysis)> GetAtsScoreAsync(Resume resume)
        {
            var prompt = $@"You are an ATS (Applicant Tracking System) expert. Analyze this resume and give an ATS score from 0-100.

Resume Data:
- Name: {resume.FullName}
- Job Title: {resume.JobTitle}
- Summary: {resume.AiGeneratedSummary}
- Skills: {string.Join(", ", resume.Skills.Select(s => s.Name))}
- Experience: {string.Join("; ", resume.Experiences.Select(e => $"{e.Position} at {e.Company}: {e.Description}"))}
- Education: {string.Join("; ", resume.Educations.Select(e => $"{e.Degree} from {e.Institution}"))}
- Projects: {string.Join("; ", resume.Projects.Select(p => $"{p.Name}: {p.Description}"))}

Respond in EXACTLY this format:
SCORE: [number between 0-100]
ANALYSIS: [2-3 sentences about strengths and what to improve]";

            var response = await CallGeminiAsync(prompt);

            try
            {
                var lines = response.Split('\n');
                var scoreLine = lines.FirstOrDefault(l => l.StartsWith("SCORE:"));
                var analysisLine = lines.FirstOrDefault(l => l.StartsWith("ANALYSIS:"));

                int score = 70;
                string analysis = "Your resume looks good!";

                if (scoreLine != null && int.TryParse(scoreLine.Replace("SCORE:", "").Trim(), out int parsedScore))
                    score = Math.Clamp(parsedScore, 0, 100);

                if (analysisLine != null)
                    analysis = analysisLine.Replace("ANALYSIS:", "").Trim();

                return (score, analysis);
            }
            catch
            {
                return (70, response);
            }
        }

        public async Task<List<string>> SuggestSkillsAsync(Resume resume)
        {
            var prompt = $@"Based on this person's job title '{resume.JobTitle}' and current skills ({string.Join(", ", resume.Skills.Select(s => s.Name))}), suggest 8 additional skills they should add to their resume to be more competitive.

Return ONLY a comma-separated list of skill names. No explanation, no numbering, just: skill1, skill2, skill3...";

            var response = await CallGeminiAsync(prompt);
            return response.Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).Take(8).ToList();
        }

        private async Task<string> CallGeminiAsync(string prompt)
        {
            try
            {
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.7,
                        maxOutputTokens = 1024
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}?key={_apiKey}", content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return $"API Error ({response.StatusCode}): {responseString}";
                }

                using var doc = JsonDocument.Parse(responseString);
                var root = doc.RootElement;

                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.GetArrayLength() > 0)
                {
                    var firstCandidate = candidates[0];
                    if (firstCandidate.TryGetProperty("content", out var contentEl) &&
                        contentEl.TryGetProperty("parts", out var parts) &&
                        parts.GetArrayLength() > 0)
                    {
                        var text = parts[0].GetProperty("text").GetString();
                        return text ?? "Empty response from AI.";
                    }
                }

                return $"Unexpected response format: {responseString[..Math.Min(200, responseString.Length)]}";
            }
            catch (Exception ex)
            {
                return $"AI service error: {ex.Message}";
            }
        }
    }
}
