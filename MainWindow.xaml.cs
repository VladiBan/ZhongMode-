using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ZhongMode
{
    public partial class MainWindow : Window
    {
        private static readonly IReadOnlyDictionary<string, DictionaryEntry> SampleEntries =
            new Dictionary<string, DictionaryEntry>
            {
                ["你好"] = new("你好", "Nǐ hǎo", "Hello", "你好！很高兴认识你。"),
                ["谢谢"] = new("谢谢", "Xièxie", "Thank you", "谢谢你的帮助。"),
                ["学习"] = new("学习", "Xuéxí", "To study; to learn", "我喜欢学习中文。"),
                ["中国"] = new("中国", "Zhōngguó", "China", "我想去中国旅行。")
            };

        public MainWindow()
        {
            InitializeComponent();
            ShowPage(AppPage.Home);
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
            ShowPlaceholder("Vocabulary");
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
                ShowLookupStatus("Enter a Chinese word or phrase to search.");
                return;
            }

            if (!SampleEntries.TryGetValue(query, out var entry))
            {
                ResultWord.Text = query;
                ResultPinyin.Text = string.Empty;
                ResultMeaning.Text = "No sample entry found.";
                ResultExample.Text = string.Empty;
                ShowLookupStatus("Try one of the sample words listed above.");
                return;
            }

            ResultWord.Text = entry.Hanzi;
            ResultPinyin.Text = entry.Pinyin;
            ResultMeaning.Text = entry.Meaning;
            ResultExample.Text = $"Example: {entry.Example}";
            LookupStatus.Visibility = Visibility.Collapsed;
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
            PlaceholderPage.Visibility = page == AppPage.Placeholder ? Visibility.Visible : Visibility.Collapsed;

            SetNavigationState(HomeNavButton, page == AppPage.Home);
            SetNavigationState(DictionaryNavButton, page == AppPage.Dictionary);
            SetNavigationState(VocabularyNavButton, page == AppPage.Placeholder && PlaceholderTitle.Text == "Vocabulary");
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
            Placeholder
        }

        private sealed record DictionaryEntry(string Hanzi, string Pinyin, string Meaning, string Example);
    }
}
