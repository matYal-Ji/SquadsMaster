using System.Text.Json;
using SquadsMaster.Models;

namespace SquadsMaster.Services
{
    public class ParticipantFileService
    {
        public async Task<List<Dictionary<string, string>>> ParseAsync(
            IFormFile file, List<ParticipantField> fields)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            using var stream = file.OpenReadStream();

            return ext switch
            {
                ".csv" => await ParseCsvAsync(stream, fields),
                ".json" => await ParseJsonAsync(stream),
                _ => throw new NotSupportedException($"'{ext}' is not supported. Use .csv or .json.")
            };
        }

        // ── CSV ───────────────────────────────────────────────────────────────

        private static async Task<List<Dictionary<string, string>>> ParseCsvAsync(
            Stream stream, List<ParticipantField> fields)
        {
            using var reader = new StreamReader(stream);
            var result = new List<Dictionary<string, string>>();

            var headerLine = await reader.ReadLineAsync();
            if (headerLine is null) return result;

            var headers = SplitCsvLine(headerLine);

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var values = SplitCsvLine(line);
                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < headers.Count; i++)
                {
                    var key = ResolveKey(headers[i], fields);
                    row[key] = i < values.Count ? values[i] : string.Empty;
                }

                result.Add(row);
            }

            return result;
        }

        // Handles quoted fields that contain commas
        private static List<string> SplitCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = new System.Text.StringBuilder();

            foreach (char c in line)
            {
                if (c == '"') { inQuotes = !inQuotes; continue; }
                if (c == ',' && !inQuotes) { result.Add(current.ToString().Trim()); current.Clear(); continue; }
                current.Append(c);
            }
            result.Add(current.ToString().Trim());
            return result;
        }

        // ── JSON ──────────────────────────────────────────────────────────────

        private static async Task<List<Dictionary<string, string>>> ParseJsonAsync(Stream stream)
        {
            var parsed = await JsonSerializer.DeserializeAsync<List<Dictionary<string, string>>>(
                stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return parsed ?? [];
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static string ResolveKey(string header, List<ParticipantField> fields)
        {
            var field = fields.FirstOrDefault(f =>
                string.Equals(f.Label, header, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(f.Key, header, StringComparison.OrdinalIgnoreCase));

            return field?.Key ?? header.ToLower().Replace(" ", "_");
        }
    }
}