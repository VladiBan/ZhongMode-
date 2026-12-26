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
        private readonly Lazy<CedictDictionary> _dictionary = new(() =>
            new CedictDictionary(Path.Combine(AppContext.BaseDirectory, "data", "cedict_ts.u8")));
        private DictionaryEntry? _currentSearchResult = null;

        public MainWindow()
        {
            InitializeComponent();
            ShowPage(AppPage.Home);
            LoadVocabularyList();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(AppPage.Home);
        }

        private void Dictionary_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(AppPage.Dictionary);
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
            ResultWord.Text = firstResult.Hanzi;
            ResultPinyin.Text = firstResult.Pinyin;
            ResultMeaning.Text = results.Count == 1
                ? firstResult.Meaning
                : string.Join(Environment.NewLine, results.Select(result =>
                    $"{result.Hanzi} [{result.Pinyin}]: {result.Meaning}"));
            ResultExample.Text = string.Empty;
            ResultExample.Visibility = Visibility.Collapsed;
            _currentSearchResult = new DictionaryEntry(
                firstResult.Hanzi,
                firstResult.Pinyin,
                firstResult.Meaning,
                string.Empty);
            LookupStatus.Visibility = Visibility.Collapsed;

            var exists = _vocabularyService.WordExists(firstResult.Hanzi);
            SaveToVocabularyButton.IsEnabled = !exists;
            SaveToVocabularyButton.Content = exists ? "✓   Added to Vocabulary" : "✓   Save to Vocabulary";
        }

        private void ResetLookup(string status)
        {
            ResultWord.Text = string.Empty;
            ResultPinyin.Text = string.Empty;
            ResultMeaning.Text = string.Empty;
            ResultExample.Text = string.Empty;
            ResultExample.Visibility = Visibility.Collapsed;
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
    }
}