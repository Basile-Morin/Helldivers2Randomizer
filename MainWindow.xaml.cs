using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Data;

namespace HelldiversRandomizer;

public partial class MainWindow : Window
{
    private static readonly string[] Categories = ["Arme de soutien", "Sac à dos", "Tourelle", "Aigle", "Barrage", "Divers"];
    private static readonly string[] SlotOptions = ["Toutes catégories", "Arme de soutien", "Sac à dos", "Tourelle", "Aigle", "Barrage", "Divers", "Sac à dos ou arme de soutien"];
    private readonly ObservableCollection<Stratagem> _stratagems = new();
    private readonly ObservableCollection<SlotSetting> _slots = new();
    private readonly ObservableCollection<Profile> _profiles = new();
    private readonly ICollectionView _stratagemView;
    private State _state = new();
    private bool _loading;
    private static readonly string SavePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HelldiversRandomizer", "profiles.json");

    public MainWindow()
    {
        InitializeComponent();
        foreach (var s in CreateCatalog()) _stratagems.Add(s);
        _stratagemView = CollectionViewSource.GetDefaultView(_stratagems);
        _stratagemView.Filter = FilterStratagem;
        StratagemList.ItemsSource = _stratagemView;
        SlotList.ItemsSource = _slots;
        LoadState();
        _loading = true;
        if (_state.Profiles.Count == 0) _state.Profiles.Add(new Profile { Name = "Ma configuration" });
        foreach (var p in _state.Profiles) _profiles.Add(p);
        ProfileBox.ItemsSource = _profiles;
        ProfileBox.DisplayMemberPath = "Name";
        ProfileBox.SelectedIndex = Math.Clamp(_state.ActiveProfile, 0, _profiles.Count - 1);
        ApplyProfile(_profiles[ProfileBox.SelectedIndex]);
        _loading = false;
        UpdateOwnedCount();
    }

    private static List<Stratagem> CreateCatalog() =>
    [
        new("Mitrailleuse MG-43", "Arme de soutien", "⌁"), new("Mitrailleuse lourde MG-206", "Arme de soutien", "⌁"),
        new("Mitrailleuse Gatling", "Arme de soutien", "⌁"), new("Fusil anti-matériel", "Arme de soutien", "⌁"),
        new("Mitrailleuse Stalwart", "Arme de soutien", "⌁"), new("Lance-flammes", "Arme de soutien", "♨"),
        new("Canon automatique", "Arme de soutien", "⌁"), new("Fusil sans recul", "Arme de soutien", "⌁"),
        new("Lance-roquettes Airburst", "Arme de soutien", "⌁"), new("Railgun", "Arme de soutien", "⌁"),
        new("Lance-éclairs", "Arme de soutien", "ϟ"), new("Canon Quasar", "Arme de soutien", "ϟ"),
        new("Canon laser", "Arme de soutien", "ϟ"), new("Lanceur commando", "Arme de soutien", "⌁"),
        new("Fusil à plasma", "Arme de soutien", "⌁"), new("Fusil à rayon", "Arme de soutien", "ϟ"),
        new("Mitrailleuse à arc", "Arme de soutien", "ϟ"), new("Lanceur de missiles anti-aériens", "Arme de soutien", "⌁"),
        new("Lanceur antichar EAT-17", "Arme de soutien", "⌁"), new("Lanceur antichar commando", "Arme de soutien", "⌁"),
        new("Sac à dos générateur de bouclier", "Sac à dos", "⬡"), new("Relais générateur de bouclier", "Sac à dos", "⬡"),
        new("Sac à dos de ravitaillement", "Sac à dos", "▤"), new("Sac à dos avec drone rover", "Sac à dos", "◉"),
        new("Sac à dos avec drone Garde-chien", "Sac à dos", "◉"), new("Sac à dos avec drone Garde-chien Rover", "Sac à dos", "◉"),
        new("Sac à dos avec drone Garde-chien K-9", "Sac à dos", "◉"), new("Sac à dos avec drone Garde-chien AX/AR-23", "Sac à dos", "◉"),
        new("Sac à dos avec drone Garde-chien AX/FLAM-75", "Sac à dos", "◉"), new("Sac à dos propulseur", "Sac à dos", "⇧"),
        new("Sac à dos bouclier balistique", "Sac à dos", "⬡"), new("Sac à dos réacteur", "Sac à dos", "⇧"),
        new("Mitrailleuse Gatling (tourelle)", "Tourelle", "⚙"), new("Tourelle mitrailleuse", "Tourelle", "⚙"),
        new("Tourelle canon automatique", "Tourelle", "⚙"), new("Tourelle lance-roquettes", "Tourelle", "⚙"),
        new("Tourelle mortier", "Tourelle", "⚙"), new("Tourelle mortier EMS", "Tourelle", "⚙"),
        new("Tourelle laser", "Tourelle", "⚙"), new("Tourelle lance-flammes", "Tourelle", "⚙"),
        new("Tourelle mitrailleuse lourde", "Tourelle", "⚙"), new("Mine antipersonnel", "Tourelle", "✳"),
        new("Mine incendiaire", "Tourelle", "✳"), new("Mine antichar", "Tourelle", "✳"), new("Mine à gaz", "Tourelle", "✳"),
        new("Frappe aérienne Eagle", "Aigle", "✈"), new("Frappe aérienne Eagle (napalm)", "Aigle", "✈"),
        new("Frappe aérienne Eagle (mitraillage)", "Aigle", "✈"), new("Bombe Eagle de 500 kg", "Aigle", "✈"),
        new("Frappe Eagle au napalm", "Aigle", "✈"), new("Frappe Eagle fumigène", "Aigle", "✈"),
        new("Frappe Eagle au gaz", "Aigle", "✈"), new("Bombe à fragmentation Eagle", "Aigle", "✈"),
        new("Barrage orbital Gatling", "Barrage", "☄"), new("Frappe orbitale de précision", "Barrage", "☄"),
        new("Barrage orbital HE", "Barrage", "☄"), new("Barrage orbital HE 120 mm", "Barrage", "☄"),
        new("Barrage orbital HE 380 mm", "Barrage", "☄"), new("Barrage orbital laser", "Barrage", "☄"),
        new("Barrage orbital de fumée", "Barrage", "☄"), new("Barrage orbital EMS", "Barrage", "☄"),
        new("Frappe orbitale au gaz", "Barrage", "☄"), new("Frappe orbitale au napalm", "Barrage", "☄"),
        new("Frappe orbitale à l'arc", "Barrage", "☄"), new("Largage de ravitaillement", "Divers", "▣"),
        new("Balise de fumée", "Divers", "◌"), new("Frappes de fumée Eagle", "Divers", "✈"),
        new("Frappe orbitale EMS", "Divers", "☄"), new("Frappe orbitale électromagnétique", "Divers", "ϟ"),
        new("Emplacement de canon HMG", "Divers", "⌖"), new("Exosquelette Patriot", "Divers", "▰"),
        new("Exosquelette Emancipator", "Divers", "▰"), new("Tourelle Tesla", "Divers", "ϟ"),
        new("Balise de réapprovisionnement", "Divers", "▤"), new("Arme de soutien : Vigoureux", "Arme de soutien", "⌁")
    ];

    private bool FilterStratagem(object item) => item is Stratagem s &&
        (string.IsNullOrWhiteSpace(SearchBox?.Text) || s.Name.Contains(SearchBox.Text, StringComparison.OrdinalIgnoreCase) || s.Category.Contains(SearchBox.Text, StringComparison.OrdinalIgnoreCase));

    private void ApplyProfile(Profile profile)
    {
        _loading = true;
        foreach (var s in _stratagems) s.IsOwned = profile.Owned.Contains(s.Name);
        _slots.Clear();
        for (int i = 0; i < 4; i++) _slots.Add(new SlotSetting(i + 1, profile.Slots.ElementAtOrDefault(i) ?? "Toutes catégories", SlotOptions));
        _loading = false;
        UpdateOwnedCount();
    }

    private void ProfileBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_loading || ProfileBox.SelectedItem is not Profile p) return;
        ApplyProfile(p);
        _state.ActiveProfile = ProfileBox.SelectedIndex;
        SaveState();
        ResultList.ItemsSource = null;
        StatusText.Text = "Configuration chargée. Sélectionnez vos stratagèmes et lancez le tirage.";
    }

    private void Owned_Changed(object sender, RoutedEventArgs e)
    {
        if (_loading || ProfileBox.SelectedItem is not Profile p) return;
        p.Owned = _stratagems.Where(s => s.IsOwned).Select(s => s.Name).ToList();
        UpdateOwnedCount(); SaveState();
    }

    private void UpdateOwnedCount() => OwnedCountText.Text = $"{_stratagems.Count(s => s.IsOwned)} stratagème(s) possédé(s) activé(s)";

    private void SetAllOwned(bool owned)
    {
        if (ProfileBox.SelectedItem is not Profile profile) return;
        _loading = true;
        foreach (var stratagem in _stratagems) stratagem.IsOwned = owned;
        profile.Owned = owned ? _stratagems.Select(s => s.Name).ToList() : [];
        _loading = false;
        UpdateOwnedCount();
        SaveState();
    }

    private void SelectAll_Click(object sender, RoutedEventArgs e) => SetAllOwned(true);
    private void DeselectAll_Click(object sender, RoutedEventArgs e) => SetAllOwned(false);

    private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) => _stratagemView?.Refresh();

    private void Draw_Click(object sender, RoutedEventArgs e)
    {
        if (ProfileBox.SelectedItem is not Profile p) return;
        p.Slots = _slots.Select(s => s.Selected).ToList(); SaveState();
        var slots = _slots.OrderBy(s => _stratagems.Count(item => item.IsOwned && Matches(s.Selected, item.Category))).ToList();
        var selected = new List<Stratagem>();
        bool Assign(int index)
        {
            if (index == slots.Count) return true;
            var candidates = _stratagems.Where(item => item.IsOwned && Matches(slots[index].Selected, item.Category) && !selected.Contains(item)).OrderBy(_ => Random.Shared.Next()).ToList();
            foreach (var candidate in candidates)
            {
                selected.Add(candidate);
                if (Assign(index + 1)) return true;
                selected.RemoveAt(selected.Count - 1);
            }
            return false;
        }
        if (!Assign(0))
        {
            MessageBox.Show("Il n'existe pas quatre stratagèmes distincts correspondant à ces catégories dans votre arsenal. Vérifiez vos choix.", "Tirage impossible", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        ResultList.ItemsSource = selected;
        StatusText.Text = "Tirage effectué : quatre stratagèmes distincts, selon vos catégories.";
    }

    private static bool Matches(string option, string category) => option switch
    {
        "Toutes catégories" => true,
        "Sac à dos ou arme de soutien" => category is "Sac à dos" or "Arme de soutien",
        _ => option == category
    };

    private void AddProfile_Click(object sender, RoutedEventArgs e)
    {
        var name = $"Configuration {_profiles.Count + 1}";
        var p = new Profile { Name = name };
        _profiles.Add(p); ProfileBox.SelectedItem = p; SaveState();
    }
    private void DeleteProfile_Click(object sender, RoutedEventArgs e)
    {
        if (_profiles.Count <= 1 || ProfileBox.SelectedItem is not Profile p) return;
        _profiles.Remove(p); ProfileBox.SelectedIndex = 0; SaveState();
    }
    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (ProfileBox.SelectedItem is Profile p) p.Slots = _slots.Select(s => s.Selected).ToList();
        SaveState();
    }
    private void LoadState()
    {
        try { if (File.Exists(SavePath)) _state = JsonSerializer.Deserialize<State>(File.ReadAllText(SavePath)) ?? new State(); }
        catch { _state = new State(); }
    }
    private void SaveState()
    {
        if (_loading) return;
        try
        {
            if (ProfileBox.SelectedItem is Profile p) { p.Owned = _stratagems.Where(s => s.IsOwned).Select(s => s.Name).ToList(); p.Slots = _slots.Select(s => s.Selected).ToList(); _state.ActiveProfile = ProfileBox.SelectedIndex; }
            _state.Profiles = _profiles.ToList();
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
            File.WriteAllText(SavePath, JsonSerializer.Serialize(_state, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (IOException) { StatusText.Text = "Impossible d'enregistrer les configurations sur le disque."; }
    }

    public sealed class Stratagem(string name, string category, string icon) : INotifyPropertyChanged
    {
        private bool _owned;
        public string Name { get; } = name;
        public string Category { get; } = category;
        public string Icon { get; } = icon;
        public bool IsOwned { get => _owned; set { if (_owned == value) return; _owned = value; PropertyChanged?.Invoke(this, new(nameof(IsOwned))); } }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
    public sealed class SlotSetting(int number, string selected, string[] options) : INotifyPropertyChanged
    {
        private string _selected = selected;
        public int Number { get; } = number;
        public string[] Options { get; } = options;
        public string Selected { get => _selected; set { if (_selected == value) return; _selected = value; PropertyChanged?.Invoke(this, new(nameof(Selected))); } }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
    public sealed class Profile { public string Name { get; set; } = ""; public List<string> Owned { get; set; } = []; public List<string> Slots { get; set; } = []; }
    public sealed class State { public List<Profile> Profiles { get; set; } = []; public int ActiveProfile { get; set; } }
}
