using MENM_12_SCHEDULE.Models;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace MENM_12_SCHEDULE.Services
{
    public class ScheduleService
    {
        public RootSchedule? Schedule { get; private set; }

        public async Task LoadScheduleAsync() 
        {
            var filePath = "schedule.json";

            var jsonString = await File.ReadAllTextAsync(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            Schedule = JsonSerializer.Deserialize<RootSchedule>(jsonString, options);
        }
    }
}
