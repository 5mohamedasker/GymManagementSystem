using GymManagementSystem.Data.Contexts;
using GymManagementSystem.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.Data.DataSeeding
{
    public static class GymManagementSystemDataSeeding
    {
        public static async Task SeedAsync(GymManagementSystemDbContext context, string folderBath, CancellationToken ct =default)
        {
            try
            {
                if (!context.Plans.Any())
                {
                    var plans = LoadDataFromJsonFile<Plan>(folderBath, "plans.json");
                    context.Plans.AddRange(plans);
                    await context.SaveChangesAsync(ct);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        private static IEnumerable<T> LoadDataFromJsonFile<T>(string folderpath, string fileName)
        {
            var filePath = Path.Combine(folderpath, fileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed File Not Found: {filePath} ");
            }
            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };

            return JsonSerializer.Deserialize<IEnumerable<T>>(data, options) ?? [];
        }
    }
}
