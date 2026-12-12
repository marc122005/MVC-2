using GymMangement.Contexts;
using GymMangement.Models;
using System.Text.Json;

namespace GymMangement.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync( GymDBContext context , string seedPath, CancellationToken ct)
        {
            try
            {
                if (!context.Plans.Any())
                {
                    var plans = LoadDataFromJson<Plans>("plans.json", seedPath);

                    context.Plans.AddRange(plans);
                    await context.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                Console.WriteLine($"An error occurred while seeding data: {ex}");
            }


        }

        private static IEnumerable<T> LoadDataFromJson<T>(string fileName, string FolderPath)
        {
            var filePath = Path.Combine(FolderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file '{filePath}' was not found.");
            }
            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData , options) ?? [];

        }
    }
}
