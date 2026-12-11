using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace HelldiversRandomizer;

internal sealed class Profile
{
    public string Name { get; set; } = "Ma configuration";
    public HashSet<string> Owned { get; set; } = [];
    public List<string> Slots { get; set; } = [];
}

internal sealed class ProfileState
{
    public ObservableCollection<Profile> Profiles { get; set; } = [];
    public int ActiveProfile { get; set; }
}

internal static class ProfileStore
{
    private static readonly string SaveDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "HelldiversRandomizer");

    private static readonly string SavePath = Path.Combine(SaveDirectory, "profiles.json");
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static ProfileState Load(out string? notice)
    {
        notice = null;

        try
        {
            var state = JsonSerializer.Deserialize<ProfileState>(File.ReadAllText(SavePath)) ?? new ProfileState();
            foreach (var profile in state.Profiles)
                profile.Owned = StratagemCatalog.ResolveOwnedIds(profile.Owned);

            return state;
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return new ProfileState();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            notice = "Sauvegarde illisible. Une configuration vide a été chargée.";
            return new ProfileState();
        }
    }

    public static string? Save(ProfileState state)
    {
        try
        {
            Directory.CreateDirectory(SaveDirectory);
            File.WriteAllText(SavePath, JsonSerializer.Serialize(state, JsonOptions));
            return null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return "Impossible d’enregistrer les configurations sur cet ordinateur.";
        }
    }
}
