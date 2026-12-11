using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace HelldiversRandomizer;

public partial class MainWindow : Window
{
    private const string EmptyDraw = "Cochez les stratagèmes que vous possédez, puis lancez le tirage.";
    private const string AutosaveHint = "Les configurations sont enregistrées automatiquement sur cet ordinateur.";
    private static readonly CompareInfo FrenchSearch = CultureInfo.GetCultureInfo("fr-FR").CompareInfo;

    private readonly ProfileState _state;

    private Profile ActiveProfile => _state.Profiles[_state.ActiveProfile];

    public MainWindow()
    {
        InitializeComponent();

        _state = ProfileStore.Load(out var notice);
        if (_state.Profiles.Count == 0)
            _state.Profiles.Add(new Profile());

        _state.ActiveProfile = Math.Clamp(_state.ActiveProfile, 0, _state.Profiles.Count - 1);
        ProfileBox.ItemsSource = _state.Profiles;
        ProfileBox.SelectedIndex = _state.ActiveProfile;
        ShowProfile();
        SaveNotice.Text = notice ?? AutosaveHint;

        ProfileBox.SelectionChanged += ProfileBox_SelectionChanged;
        SearchBox.TextChanged += SearchBox_TextChanged;
    }

    private void ShowProfile()
    {
        var profile = ActiveProfile;
        var slotNumbers = Enumerable.Range(0, StratagemDraw.SlotCount);

        profile.Slots = slotNumbers
            .Select(index => StratagemDraw.NormalizeOption(profile.Slots.ElementAtOrDefault(index)))
            .ToList();

        SlotList.ItemsSource = slotNumbers.Select(index => new SlotSetting(profile, index, SettingsChanged)).ToArray();
        StratagemList.ItemsSource = StratagemCatalog.All.Select(item => new ArsenalEntry(item, profile.Owned)).ToArray();
        FilterArsenal();

        DeleteProfileButton.IsEnabled = _state.Profiles.Count > 1;
        UpdateOwnedCount();
        ShowDrawMessage(EmptyDraw);
    }

    private void ProfileBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProfileBox.SelectedIndex < 0)
            return;

        _state.ActiveProfile = ProfileBox.SelectedIndex;
        ShowProfile();
        SaveProfiles();
    }

    private void AddProfile_Click(object sender, RoutedEventArgs e)
    {
        var number = _state.Profiles.Count + 1;
        while (_state.Profiles.Any(profile => profile.Name == $"Configuration {number}"))
            number++;

        _state.Profiles.Add(new Profile { Name = $"Configuration {number}" });
        ProfileBox.SelectedIndex = _state.Profiles.Count - 1;
    }

    private void DeleteProfile_Click(object sender, RoutedEventArgs e)
    {
        var answer = MessageBox.Show(this, $"Supprimer « {ActiveProfile.Name} » ?",
            "Supprimer la configuration", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);

        if (answer != MessageBoxResult.Yes)
            return;

        var index = _state.ActiveProfile;
        _state.Profiles.RemoveAt(index);
        ProfileBox.SelectedIndex = Math.Min(index, _state.Profiles.Count - 1);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => FilterArsenal();

    private void FilterArsenal()
    {
        var text = SearchBox.Text.Trim();
        const CompareOptions options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

        StratagemList.Items.Filter = text.Length == 0 ? null : MatchesSearch;

        var hasResults = !StratagemList.Items.IsEmpty;
        ArsenalEmpty.Visibility = hasResults ? Visibility.Collapsed : Visibility.Visible;
        SelectVisibleButton.IsEnabled = hasResults;
        DeselectVisibleButton.IsEnabled = hasResults;

        bool MatchesSearch(object item)
        {
            var stratagem = ((ArsenalEntry)item).Stratagem;
            return FrenchSearch.IndexOf(stratagem.Name, text, options) >= 0
                || FrenchSearch.IndexOf(stratagem.Category, text, options) >= 0;
        }
    }

    private void Owned_Click(object sender, RoutedEventArgs e)
    {
        var checkBox = (CheckBox)sender;
        var entry = (ArsenalEntry)checkBox.DataContext;
        entry.IsOwned = checkBox.IsChecked == true;
        ArsenalChanged();
    }

    private void SelectVisible_Click(object sender, RoutedEventArgs e) => SetVisibleOwnership(true);
    private void DeselectVisible_Click(object sender, RoutedEventArgs e) => SetVisibleOwnership(false);

    private void SetVisibleOwnership(bool owned)
    {
        foreach (ArsenalEntry entry in StratagemList.Items)
            entry.IsOwned = owned;

        ArsenalChanged();
    }

    private void ArsenalChanged()
    {
        UpdateOwnedCount();
        SettingsChanged();
    }

    private void UpdateOwnedCount() =>
        OwnedCount.Text = $"{ActiveProfile.Owned.Count} / {StratagemCatalog.All.Count} cochés";

    private void SettingsChanged()
    {
        ShowDrawMessage(EmptyDraw);
        SaveProfiles();
    }

    private void SaveProfiles() => SaveNotice.Text = ProfileStore.Save(_state) ?? AutosaveHint;

    private void Draw_Click(object sender, RoutedEventArgs e)
    {
        var result = StratagemDraw.Draw(ActiveProfile.Owned, ActiveProfile.Slots);
        if (result is null)
        {
            ShowDrawMessage("Tirage impossible : ajoutez des stratagèmes à votre arsenal ou élargissez les catégories.");
            return;
        }

        DrawMessage.Visibility = Visibility.Collapsed;
        ResultList.ItemsSource = result.Select((item, index) => new MissionSlot(index + 1, item));
    }

    private void ShowDrawMessage(string message)
    {
        ResultList.ItemsSource = null;
        DrawMessage.Text = message;
        DrawMessage.Visibility = Visibility.Visible;
    }

    private sealed class ArsenalEntry(Stratagem stratagem, HashSet<string> owned) : INotifyPropertyChanged
    {
        public Stratagem Stratagem { get; } = stratagem;

        public bool IsOwned
        {
            get => owned.Contains(Stratagem.Id);
            set
            {
                var changed = value ? owned.Add(Stratagem.Id) : owned.Remove(Stratagem.Id);
                if (changed)
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsOwned)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    private sealed class SlotSetting(Profile profile, int index, Action onChanged)
    {
        public int Number => index + 1;
        public IReadOnlyList<string> Options => StratagemDraw.Options;

        public string Selected
        {
            get => profile.Slots[index];
            set
            {
                profile.Slots[index] = value;
                onChanged();
            }
        }
    }

    private sealed record MissionSlot(int Number, Stratagem Stratagem);
}
