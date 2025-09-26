using System.Collections.Concurrent;
using System.Text.Json;
using System.Text;

namespace ArmPos.Core.Queue;

public class OutboxEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Type { get; set; } = "invoice";
    public string Payload { get; set; } = string.Empty;
    public DateTime EnqueuedAt { get; set; } = DateTime.UtcNow;
    public int Attempts { get; set; }
    public string LastError { get; set; } = string.Empty;
}

public class OutboxStore
{
    readonly string _path;
    readonly ConcurrentDictionary<string, OutboxEntry> _entries = new();

    public OutboxStore(string path)
    {
        _path = path;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        if (File.Exists(_path))
        {
            var json = File.ReadAllText(_path, Encoding.UTF8);
            var list = JsonSerializer.Deserialize<List<OutboxEntry>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? new();
            foreach (var e in list) _entries[e.Id] = e;
        }
    }

    public IEnumerable<OutboxEntry> All() => _entries.Values.OrderBy(e => e.EnqueuedAt);

    public void Enqueue(OutboxEntry e)
    {
        _entries[e.Id] = e;
        Persist();
    }

    public void Remove(string id)
    {
        _entries.TryRemove(id, out _);
        Persist();
    }

    public void Update(OutboxEntry e)
    {
        _entries[e.Id] = e;
        Persist();
    }

    void Persist()
    {
        var json = JsonSerializer.Serialize(_entries.Values.ToList(), new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true});
        File.WriteAllText(_path, json, Encoding.UTF8);
    }
}
