using ClincsystemApi.Contexts;
using ClincsystemApi.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClincsystemApi.DataSeeding
{
    public class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string filesPath, ILogger logger, CancellationToken ct = default)
        {
            if (!await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filesPath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation("Seeded {Count} clinics", clinics.Count);
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }

        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed file not found: {filePath}");

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
