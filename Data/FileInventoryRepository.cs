using System.Text.Json;
using Business;

namespace Data;

public sealed class FileInventoryRepository(string folderPath) : IInventoryRepository
{
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };
    public List<SparePart> LoadParts() => Load<SparePart>("spareparts.json");
    public void SaveParts(List<SparePart> parts) => Save("spareparts.json", parts);
    public List<StockChange> LoadChanges() => Load<StockChange>("stockchanges.json");
    public void SaveChanges(List<StockChange> changes) => Save("stockchanges.json", changes);

    private List<T> Load<T>(string fileName)
    {
        var path = Path.Combine(folderPath, fileName);
        if (!File.Exists(path)) return [];
        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path)) ?? [];
    }

    private void Save<T>(string fileName, List<T> records)
    {
        Directory.CreateDirectory(folderPath);
        File.WriteAllText(Path.Combine(folderPath, fileName), JsonSerializer.Serialize(records, _options));
    }
}
