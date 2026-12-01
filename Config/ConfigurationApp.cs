using System.Text.Json;
using System.Text.Json.Serialization;

namespace GestNotesCS.Config;

public enum ModePersistence
{
    Memory,
    Database
}

public sealed class ParametresApplication
{
    public ModePersistence Persistence { get; init; } = ModePersistence.Memory;
    public string ConnectionString { get; init; } = "";
}

public static class ConfigurationApp
{
    private static readonly Lazy<ParametresApplication> _parametres = new(Charger);

    public static ParametresApplication Parametres => _parametres.Value;

    private static ParametresApplication Charger()
    {
        string chemin = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(chemin))
            return new ParametresApplication();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,

            Converters = { new JsonStringEnumConverter() }
        };
        return JsonSerializer.Deserialize<ParametresApplication>(File.ReadAllText(chemin), options)
               ?? new ParametresApplication();
    }
}