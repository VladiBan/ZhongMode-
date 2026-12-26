using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ZhongMode
{
    public partial class MainWindow : Window
    {
        private readonly VocabularyService _vocabularyService = new();
        private readonly GlobalHotkeyManager _globalHotkeyManager = new();
        private readonly SelectedTextCaptureService _selectedTextCapture = new();
        private readonly Lazy<CedictDictionary> _dictionary = new(() =>
            new CedictDictionary(Path.Combine(AppContext.BaseDirectory, "data", "cedict_ts.u8")));
        private DictionaryEntry? _currentSearchResult = null;
        private GlobalLookupHotkey _selectedHotkey;
        private bool _hotkeyManagerInitialized;
        private string _currentTheme = "Dark";

        public MainWindow()
        {
            InitializeComponent();
            _selectedHotkey = HotkeySettingsStore.Load();
            LookupHotkeyComboBox.SelectedValue = _selectedHotkey.ToString();
            var savedTheme = ThemeSettingsStore.Load();
            ThemeComboBox.SelectedValue = savedTheme;
            ApplyTheme(savedTheme);
            SourceInitialized += MainWindow_SourceInitialized;
            Closed += (_, _) => _globalHotkeyManager.Dispose();
            ShowPage(AppPage.Home);
            LoadVocabularyList();
        }

        private void MainWindow_SourceInitialized(object? sender, EventArgs e)
        {
            _hotkeyManagerInitialized = true;
            if (_globalHotkeyManager.TryRegister(this, _selectedHotkey, ShowSelectedTextLookup))
            {
                HotkeyStatus.Text = $"Active shortcut: {GetHotkeyLabel(_selectedHotkey)}";
            }
            else
            {
                HotkeyStatus.Text = "Could not register this shortcut. Another application may already be using it; choose a different one.";
            }
        }


        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeComboBox.SelectedItem is not ComboBoxItem item)
                return;

            var theme = item.Tag?.ToString() == "Light" ? "Light" : "Dark";
            ApplyTheme(theme);
            ThemeSettingsStore.Save(theme);
        }

        private void ApplyTheme(string theme)
        {
            _currentTheme = theme == "Light" ? "Light" : "Dark";
            var light = _currentTheme == "Light";
            var lightColors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["F5F7FB"] = "FF18212B", ["D1D5E0"] = "FF354252", ["B5BDD0"] = "FF536174",
                ["A9B4C0"] = "FF536174", ["8B95A8"] = "FF687487", ["6B7A8E"] = "FF687487",
                ["5B6B7F"] = "FF758397", ["6ECFE6"] = "FF007D99", ["4DB8D9"] = "FF007D99",
                ["D26ECFE6"] = "D2007D99", ["E25EC8E0"] = "E2007D99", ["D6F4FF"] = "FF00566A",
                ["071319"] = "FF10212A", ["0A0C10"] = "FFF0F4F8", ["10141C"] = "FFE8EDF3",
                ["12151F"] = "FFFFFFFF", ["17202B"] = "FFE2EAF1", ["FF171D27"] = "FFFFFFFF",
                ["FF202A38"] = "FFE5ECF3", ["FF263747"] = "FFD5E3ED", ["213340"] = "FFCBDDE8",
                ["F01B232F"] = "F8FFFFFF", ["E8141B26"] = "F0F5F8FC", ["E0192230"] = "F0FFFFFF",
                ["D8141B25"] = "E8F4F7FA", ["E0263649"] = "E8E2EDF5", ["C81F2D3A"] = "D8D8E5EF",
                ["A5141B25"] = "A5FFFFFF", ["B41C2436"] = "B4EAF1F7", ["C8101620"] = "C8E7EDF3",
                ["D8151D2B"] = "D8F2F6FA", ["385B7A8E"] = "FF9BAEBE", ["456ECFE6"] = "45007D99",
                ["506ECFE6"] = "50007D99", ["536ECFE6"] = "53007D99", ["806ECFE6"] = "80007D99",
                ["70FFFFFF"] = "70007D99", ["B3D8F4FF"] = "B3007D99", ["30FFFFFF"] = "30001A2B",
                ["20FFFFFF"] = "20001A2B", ["15FFFFFF"] = "15001A2B", ["00FFFFFF"] = "00FFFFFF",
                ["000000"] = "000000",
            };

            foreach (var color in lightColors)
            {
                var hex = light && lightColors.TryGetValue(color.Key, out var lightHex) ? lightHex : color.Key;
                var brushKey = "Palette" + color.Key;
                var colorKey = "Color" + color.Key;
                var parsed = (Color)ColorConverter.ConvertFromString("#" + hex);
                Resources[brushKey] = new SolidColorBrush(parsed);
                Resources[colorKey] = parsed;
            }
        }

        private void LookupHotkeyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_hotkeyManagerInitialized ||
                LookupHotkeyComboBox.SelectedItem is not ComboBoxItem item ||
                !Enum.TryParse(item.Tag?.ToString(), out GlobalLookupHotkey hotkey) ||
                hotkey == _selectedHotkey)
            {
                return;
            }

            if (!_globalHotkeyManager.TryChange(hotkey))
            {
                LookupHotkeyComboBox.SelectedValue = _selectedHotkey.ToString();
                HotkeyStatus.Text = "That shortcut is unavailable. The previous shortcut remains active.";
                return;
            }

            _selectedHotkey = hotkey;
            HotkeyStatus.Text = HotkeySettingsStore.Save(hotkey)
                ? $"Active shortcut: {GetHotkeyLabel(hotkey)}"
                : $"Active shortcut: {GetHotkeyLabel(hotkey)}. The setting could not be saved.";
        }

        private void ShowSelectedTextLookup()
        {
            var capture = _selectedTextCapture.CaptureFromForegroundApplication();
            CedictDictionary? dictionary = null;
            var status = capture.Status;
            try
            {
                dictionary = _dictionary.Value;
            }
            catch (FileNotFoundException)
            {
                status = "CC-CEDICT data is missing. Run scripts/Download-CcCedict.ps1, then rebuild the app.";
            }

            var lookupWindow = new FloatingLookupWindow(
                capture.Text,
                status,
                dictionary,
                _vocabularyService,
                capture.AnchorPosition,
                _currentTheme);
            lookupWindow.Show();
            lookupWindow.Activate();
        }

        private static string GetHotkeyLabel(GlobalLookupHotkey hotkey) => hotkey switch
        {
            GlobalLookupHotkey.ControlAltL => "Ctrl + Alt + L",
            GlobalLookupHotkey.ControlShiftF8 => "Ctrl + Shift + F8",
            _ => "Ctrl + Shift + Space"
        };

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(AppPage.Home);
        }

        private void Dictionary_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(AppPage.Dictionary);
            DictionaryInput.Focus();
        }

        private void Vocabulary_Click(object sender, RoutedEventArgs e)
        {
            LoadVocabularyList();
            ShowPage(AppPage.Vocabulary);
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            ShowPlaceholder("Settings");
        }

        private void Lookup_Click(object sender, RoutedEventArgs e)
        {
            LookupWord();
        }

        private void DictionaryInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LookupWord();
                e.Handled = true;
            }
        }

        private void LookupWord()
        {
            var query = DictionaryInput.Text.Trim();
            if (query.Length == 0)
            {
                ResetLookup("Enter a Chinese word, Pinyin, or English meaning to search.");
                return;
            }

            IReadOnlyList<DictionarySearchResult> results;
            try
            {
                results = _dictionary.Value.Search(query);
            }
            catch (FileNotFoundException)
            {
                ResetLookup("CC-CEDICT data is missing. Run scripts/Download-CcCedict.ps1, then rebuild the app.");
                return;
            }

            if (results.Count == 0)
            {
                ResetLookup("No matching dictionary entry was found.");
                return;
            }

            var firstResult = results[0];
            var alternatives = results.Skip(1)
                .Select(result => new LookupResultItem(
                    result.Hanzi,
                    result.Pinyin,
                    result.Meaning,
                    _vocabularyService.WordExists(result.Hanzi)))
                .ToList();
            AlternativeResultsList.ItemsSource = alternatives;
            AlternativeResultsPanel.Visibility = alternatives.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            ResultWord.Text = firstResult.Hanzi;
            ResultPinyin.Text = firstResult.Pinyin;
            ResultMeaning.Text = firstResult.Meaning;
            var example = BeginnerExampleCatalog.FindForWord(firstResult.Hanzi);
            ResultExample.Text = example == null
                ? string.Empty
                : $"Example: {example.Sentence}\n{example.Pinyin}\n{example.Translation}";
            ResultExample.Visibility = example == null ? Visibility.Collapsed : Visibility.Visible;
            _currentSearchResult = new DictionaryEntry(
                firstResult.Hanzi,
                firstResult.Pinyin,
                firstResult.Meaning,
                example == null ? string.Empty : $"{example.Sentence} — {example.Translation}");
            LookupStatus.Text = $"Found {results.Count} matching entr{(results.Count == 1 ? "y" : "ies")}.";
            LookupStatus.Visibility = Visibility.Visible;

            var exists = _vocabularyService.WordExists(firstResult.Hanzi);
            SaveToVocabularyButton.IsEnabled = !exists;
            SaveToVocabularyButton.Content = exists ? "✓   Added to Vocabulary" : "✓   Save to Vocabulary";
        }

        private void SaveAlternativeResult_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.DataContext is not LookupResultItem result || result.CanSave == false)
                return;

            var example = BeginnerExampleCatalog.FindForWord(result.Hanzi);
            var exampleText = example == null ? string.Empty : $"{example.Sentence} — {example.Translation}";
            if (_vocabularyService.AddWord(result.Hanzi, result.Pinyin, result.Meaning, exampleText) ||
                _vocabularyService.WordExists(result.Hanzi))
            {
                button.Content = "✓ Saved";
                button.IsEnabled = false;
            }
        }

        private void AnalyzeSentence_Click(object sender, RoutedEventArgs e)
        {
            var sentence = SentenceInput.Text.Trim();
            SentenceBreakdownList.ItemsSource = null;
            SentencePinyin.Text = string.Empty;
            SentencePinyin.Visibility = Visibility.Collapsed;
            SentenceAnalysisStatus.Text = string.Empty;
            SentenceAnalysisStatus.Visibility = Visibility.Collapsed;

            if (sentence.Length == 0)
            {
                SentenceAnalysisStatus.Text = "Enter a Chinese sentence to analyze.";
                SentenceAnalysisStatus.Visibility = Visibility.Visible;
                return;
            }

            SentenceAnalysisResult analysis;
            try
            {
                analysis = _dictionary.Value.AnalyzeSentence(sentence);
            }
            catch (FileNotFoundException)
            {
                SentenceAnalysisStatus.Text = "CC-CEDICT data is missing. Run scripts/Download-CcCedict.ps1, then rebuild the app.";
                SentenceAnalysisStatus.Visibility = Visibility.Visible;
                return;
            }

            SentencePinyin.Text = $"Pinyin: {analysis.Pinyin}";
            SentencePinyin.Visibility = Visibility.Visible;
            var segments = analysis.Segments
                .Select(segment => segment.IsRecognized && _vocabularyService.WordExists(segment.Hanzi)
                    ? segment with { IsSaved = true }
                    : segment)
                .ToList();
            SentenceBreakdownList.ItemsSource = segments;

            var recognizedCount = segments.Count(segment => segment.IsRecognized);
            SentenceAnalysisStatus.Text = recognizedCount == 0
                ? "No dictionary words were recognized in this input."
                : $"Recognized {recognizedCount} word{(recognizedCount == 1 ? string.Empty : "s")}. Unknown characters are shown without a dictionary meaning.";
            SentenceAnalysisStatus.Visibility = Visibility.Visible;
        }

        private void SaveSentenceSegment_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.DataContext is not SentenceAnalysisSegment segment ||
                !segment.CanSave)
            {
                return;
            }

            var example = BeginnerExampleCatalog.FindForWord(segment.Hanzi);
            var exampleText = example == null ? string.Empty : $"{example.Sentence} — {example.Translation}";
            if (_vocabularyService.AddWord(segment.Hanzi, segment.Pinyin, segment.Meaning, exampleText) ||
                _vocabularyService.WordExists(segment.Hanzi))
            {
                button.Content = "✓ Saved";
                button.IsEnabled = false;
            }
        }

        private void ResetLookup(string status)
        {
            ResultWord.Text = string.Empty;
            ResultPinyin.Text = string.Empty;
            ResultMeaning.Text = string.Empty;
            ResultExample.Text = string.Empty;
            ResultExample.Visibility = Visibility.Collapsed;
            AlternativeResultsList.ItemsSource = null;
            AlternativeResultsPanel.Visibility = Visibility.Collapsed;
            _currentSearchResult = null;
            SaveToVocabularyButton.IsEnabled = false;
            SaveToVocabularyButton.Content = "✓   Save to Vocabulary";
            ShowLookupStatus(status);
        }

        private void SaveToVocabulary_Click(object sender, RoutedEventArgs e)
        {
            if (_currentSearchResult == null)
                return;

            var entry = (DictionaryEntry)_currentSearchResult;
            if (_vocabularyService.AddWord(entry.Hanzi, entry.Pinyin, entry.Meaning, entry.Example))
            {
                SaveToVocabularyButton.IsEnabled = false;
                SaveToVocabularyButton.Content = "✓   Added to Vocabulary";
                ShowLookupStatus($"'{entry.Hanzi}' added to your vocabulary!");
            }
            else
            {
                ShowLookupStatus($"'{entry.Hanzi}' is already in your vocabulary.");
                SaveToVocabularyButton.IsEnabled = false;
            }
        }

        private void RemoveVocabularyItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is string hanzi)
            {
                _vocabularyService.RemoveWord(hanzi);
                LoadVocabularyList();
            }
        }

        private void LoadVocabularyList()
        {
            var words = _vocabularyService.GetAllWords();
            if (words.Count == 0)
            {
                VocabularyEmptyMessage.Visibility = Visibility.Visible;
                VocabularyListBox.Visibility = Visibility.Collapsed;
            }
            else
            {
                VocabularyEmptyMessage.Visibility = Visibility.Collapsed;
                VocabularyListBox.Visibility = Visibility.Visible;
                VocabularyListBox.ItemsSource = words;
            }
        }

        private void ShowLookupStatus(string message)
        {
            LookupStatus.Text = message;
            LookupStatus.Visibility = Visibility.Visible;
        }

        private void ShowPlaceholder(string title)
        {
            PlaceholderTitle.Text = title;
            ShowPage(AppPage.Placeholder);
        }

        private void ShowPage(AppPage page)
        {
            HomePage.Visibility = page == AppPage.Home ? Visibility.Visible : Visibility.Collapsed;
            DictionaryPage.Visibility = page == AppPage.Dictionary ? Visibility.Visible : Visibility.Collapsed;
            VocabularyPage.Visibility = page == AppPage.Vocabulary ? Visibility.Visible : Visibility.Collapsed;
            PlaceholderPage.Visibility = page == AppPage.Placeholder ? Visibility.Visible : Visibility.Collapsed;

            SetNavigationState(HomeNavButton, page == AppPage.Home);
            SetNavigationState(DictionaryNavButton, page == AppPage.Dictionary);
            SetNavigationState(VocabularyNavButton, page == AppPage.Vocabulary);
            SetNavigationState(SettingsNavButton, page == AppPage.Placeholder && PlaceholderTitle.Text == "Settings");
        }

        private static void SetNavigationState(Button button, bool isActive)
        {
            button.Background = isActive ? new SolidColorBrush(Color.FromRgb(48, 47, 42)) : Brushes.Transparent;
            button.Foreground = isActive ? new SolidColorBrush(Color.FromRgb(230, 184, 92)) : new SolidColorBrush(Color.FromRgb(213, 214, 222));
        }

        private enum AppPage
        {
            Home,
            Dictionary,
            Vocabulary,
            Placeholder
        }

        public sealed record DictionaryEntry(string Hanzi, string Pinyin, string Meaning, string Example);

        public sealed record LookupResultItem(string Hanzi, string Pinyin, string Meaning, bool IsSaved)
        {
            public bool CanSave => !IsSaved;

            public string SaveButtonText => IsSaved ? "✓ Saved" : "Save word";
        }
    }
}