using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using OgConverter.Models;
using OgConverter.Services;

namespace OgConverter
{
    /// <summary>Pinned wheel options: Settings › Favorites, and right-click in "Try it here".</summary>
    public partial class MainWindow
    {
        private List<WheelItem>? _pinnableOptions;
        private bool _fillingFavorites;

        private void SetupFavorites()
        {
            _overlay.Settings = _settingsService.Current;
            RebuildFavorites();
        }

        /// <summary>Saves a change to the pins and shows it everywhere.</summary>
        internal void OnFavoritesChanged()
        {
            _settingsService.SaveSettings(_settingsService.Current);
            RebuildFavorites();
            RefreshPlaygroundWheel();
        }

        /// <summary>For the snapshot renderer, which shows sample pins.</summary>
        internal AppSettings SettingsForTests => _settingsService.Current;

        internal void RebuildFavorites()
        {
            var settings = _settingsService.Current;
            _pinnableOptions ??= WheelFavorites.AllOptions();
            var pinned = _pinnableOptions.Where(i => WheelFavorites.IsPinned(i, settings))
                .OrderBy(i => i.Mode).ThenBy(i => settings.Favorites.IndexOf(WheelFavorites.KeyOf(i))).ToList();

            FavoritesList.Children.Clear();
            for (int i = 0; i < pinned.Count; i++)
            {
                bool first = i == 0 || pinned[i - 1].Mode != pinned[i].Mode;
                bool last = i == pinned.Count - 1 || pinned[i + 1].Mode != pinned[i].Mode;
                FavoritesList.Children.Add(BuildFavoriteRow(pinned[i], first ? null : pinned[i - 1], last ? null : pinned[i + 1]));
            }
            NoFavoritesText.Visibility = pinned.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            _fillingFavorites = true;
            AddFavoriteCombo.Items.Clear();
            AddFavoriteCombo.Items.Add(new ComboBoxItem { Content = "Add a favorite\u2026", IsEnabled = false });
            foreach (var option in _pinnableOptions.Except(pinned))
            {
                AddFavoriteCombo.Items.Add(new ComboBoxItem { Content = $"{option.Mode}  \u00B7  {option.Title}", Tag = option });
            }
            AddFavoriteCombo.SelectedIndex = 0;
            _fillingFavorites = false;
        }

        /// <summary>One pinned option, with buttons to trade places with its neighbors on the same wheel and to unpin it.</summary>
        private UIElement BuildFavoriteRow(WheelItem option, WheelItem? above, WheelItem? below)
        {
            var row = new Grid { Margin = new Thickness(0, 2, 0, 2) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(32) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var icon = new TextBlock { Text = option.IconGlyph, Style = (Style)FindResource("Icon"), HorizontalAlignment = HorizontalAlignment.Left };
            icon.SetResourceReference(TextBlock.ForegroundProperty, $"Mode{option.Mode}Brush");
            row.Children.Add(icon);

            var text = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            text.Children.Add(new TextBlock { Text = option.Title, FontWeight = FontWeights.SemiBold });
            text.Children.Add(new TextBlock { Text = $"{option.Mode} wheel", Style = (Style)FindResource("Caption"), Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
            Grid.SetColumn(text, 1);
            row.Children.Add(text);

            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            void Add(string glyph, string what, bool enabled, System.Action run)
            {
                var button = new Button
                {
                    Style = (Style)FindResource("IconButton"), Content = glyph, Width = 28, Height = 28, FontSize = 11, ToolTip = what,
                    IsEnabled = enabled, Opacity = enabled ? 1 : 0.3
                };
                AutomationProperties.SetName(button, $"{what}: {option.Title}, {option.Mode} wheel");
                button.Click += (_, _) => { run(); OnFavoritesChanged(); };
                buttons.Children.Add(button);
            }
            Add("\uE70E", "Move up", above != null, () => SwapFavorites(option, above!));
            Add("\uE70D", "Move down", below != null, () => SwapFavorites(option, below!));
            Add("\uE711", "Unpin", true, () => WheelFavorites.Toggle(option, _settingsService.Current));
            Grid.SetColumn(buttons, 2);
            row.Children.Add(buttons);
            return row;
        }

        private void SwapFavorites(WheelItem a, WheelItem b)
        {
            var list = _settingsService.Current.Favorites;
            int i = list.IndexOf(WheelFavorites.KeyOf(a)), j = list.IndexOf(WheelFavorites.KeyOf(b));
            (list[i], list[j]) = (list[j], list[i]);
        }

        private void OnAddFavoriteSelected(object sender, SelectionChangedEventArgs e)
        {
            if (_fillingFavorites || AddFavoriteCombo.SelectedItem is not ComboBoxItem { Tag: WheelItem option }) return;
            WheelFavorites.Toggle(option, _settingsService.Current);
            // After the combo box has closed: rebuilding its items from inside its own event confuses it
            Dispatcher.BeginInvoke(OnFavoritesChanged);
        }

        // ------------------------------------------------------------------ Try it here

        private WheelMode _playgroundMode = WheelMode.Convert;

        private void OnPlaygroundModeChanged(object sender, RoutedEventArgs e)
        {
            if (PlaygroundWheel == null || sender is not RadioButton { CommandParameter: WheelMode mode }) return;
            _playgroundMode = mode;
            RefreshPlaygroundWheel();
        }

        /// <summary>Shows the loaded file's options on the chosen wheel, arranged like the real one.</summary>
        private void RefreshPlaygroundWheel()
        {
            if (string.IsNullOrEmpty(_playgroundLoadedFile)) return;
            var items = WheelFavorites.Arrange(_playgroundLoadedFile, _playgroundMode, _settingsService.Current);
            PlaygroundWheel.Items = items;
            PlaygroundWheel.CurrentMode = _playgroundMode;
            PlaygroundWheel.HoveredIndex = -1;
            PlaygroundWheel.SetFile(_playgroundLoadedFile, items.Count == 0 ? "No options for this file" : "Click an option");
            PlaygroundInstructions.Text = "Click to run it. Right-click to pin it to the start of the wheel.";
        }
    }
}
