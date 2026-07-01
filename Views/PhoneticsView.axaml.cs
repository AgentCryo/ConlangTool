using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;

namespace ConlangTool2.Views;

public partial class PhoneticsView : UserControl
{
    readonly Dictionary<(Grid grid, int row, int col), StackPanel> _cellPanels = new();

    HashSet<string> _baseSymbols = new();
    HashSet<string> _diacritics = new();

    static readonly HashSet<char> _vowels = new() {
        'a','e','i','o','u','y',
        'ɑ','æ','ɛ','ɪ','ʊ','ɔ','ʌ','ɐ','ə',
        'ø','œ','ɶ','ɒ','ɨ','ʉ','ɘ','ɵ','ɤ','ɞ'
    };

    public PhoneticsView() {
        InitializeComponent();
        ClearStaticIpaTable();
        LoadIpaSets();
        BuildDiacriticButtons();
        PopulateDropdown();
        HookEvents();
    }

    void LoadIpaSets() {
        _baseSymbols = Data.Ipa
            .Where(kv => kv.Value.GridName != "DiacriticsPanel")
            .Select(kv => kv.Key.Normalize(NormalizationForm.FormD))
            .ToHashSet();

        _diacritics = Data.Ipa
            .Where(kv => kv.Value.GridName == "DiacriticsPanel")
            .Select(kv => kv.Key)
            .ToHashSet();
    }

    void BuildDiacriticButtons() {
        DiacriticBuilderPanel.Children.Clear();

        foreach (var d in _diacritics) {
            var btn = new Button {
                Content = "◌" + d,
                FontSize = 32,
                Margin = new Thickness(6),
                Padding = new Thickness(12),
            };

            btn.Click += (_, _) => AddSymbolBox.Text += d;

            DiacriticBuilderPanel.Children.Add(btn);
        }
    }

    void PopulateDropdown() => KnownSoundsDropdown.ItemsSource = Data.Ipa.Keys.OrderBy(s => s).ToList();

    void HookEvents() {
        KnownSoundsDropdown.SelectionChanged += (_, e) => {
            if (KnownSoundsDropdown.SelectedItem is string s) AddSymbolBox.Text = s;
        };

        AddPhoneticButton.Click += AddPhoneticButton_Click;
        AddAnywayButton.Click += AddAnywayButton_Click;
        RemovePhoneticButton.Click += RemovePhoneticButton_Click;
    }

    (bool success, string baseKey, string remainderNormD, bool isDiphthong, string error) ParseSymbol(string symbol) {
        if (string.IsNullOrWhiteSpace(symbol)) return (false, null, null, false, "Empty symbol.");

        string normD = symbol.Normalize(NormalizationForm.FormD);

        string stripped = new string(normD.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());

        if (stripped.Length == 0) return (false, null, null, false, "No base characters.");

        int vowelCount = 0;
        while (vowelCount < stripped.Length && _vowels.Contains(stripped[vowelCount])) vowelCount++;

        bool isDiphthong = vowelCount >= 2;
        string baseStripped;

        if (isDiphthong) baseStripped = stripped[..vowelCount];
        else {
            var multiBase = Data.Ipa
                .Where(kv => kv.Value.GridName != "DiacriticsPanel")
                .Select(kv => new {
                    kv.Key,
                    Stripped = new string(kv.Key.Normalize(NormalizationForm.FormD)
                            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                            .ToArray())
                }).OrderByDescending(x => x.Stripped.Length)
                .FirstOrDefault(x => stripped.StartsWith(x.Stripped));

            if (multiBase != null) baseStripped = multiBase.Stripped;
            else {
                baseStripped = stripped[0].ToString();
                if (!Data.Ipa.ContainsKey(baseStripped)) 
                    return (false, null, null, false, 
                        $"'{symbol}' does not start with a valid IPA base symbol.");
            }
        }

        int consumed = 0;
        int i = 0;
        while (i < normD.Length && consumed < baseStripped.Length) {
            if (CharUnicodeInfo.GetUnicodeCategory(normD[i]) != UnicodeCategory.NonSpacingMark)
                consumed++;
            i++;
        }

        string remainder = normD[i..];
        
        remainder = string.Concat(
            remainder.Normalize(NormalizationForm.FormD)
                     .OrderBy(c => CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark ? 1 : 0)
        );

        if (remainder.Any(c => CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark && !_diacritics.Contains(c.ToString())))
            return (false, null, null, isDiphthong, $"'{symbol}' contains unknown diacritics.");

        return (true, baseStripped, remainder, isDiphthong, null);
    }

    void AddToGrid(Grid grid, int row, int col, string symbol) {
        var tb = new TextBlock {
            Text = symbol,
            FontSize = 20,
        };

        var key = (grid, row, col);

        if (!_cellPanels.TryGetValue(key, out var panel)) {
            panel = new StackPanel {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            Grid.SetRow(panel, row);
            Grid.SetColumn(panel, col);
            grid.Children.Add(panel);
            _cellPanels[key] = panel;
        }

        panel.Children.Add(tb);
        panel.InvalidateMeasure();
        panel.InvalidateArrange();
        grid.InvalidateMeasure();
        grid.InvalidateArrange();
    }

    void AddToWrapPanel(Panel panel, string symbol) {
        panel.Children.Add(new TextBlock {
            Text = symbol,
            FontSize = 20,
        });

        panel.InvalidateMeasure();
        panel.InvalidateArrange();
    }

    void PlacePhoneticInChart(string composite, string baseSymbol, bool isDiphthong, string remainder) {
        if (isDiphthong) {
            AddToWrapPanel(DiphthongsPanel, composite);
            return;
        }

        if (!Data.Ipa.TryGetValue(baseSymbol, out var pos)) {
            AddToWrapPanel(OtherPanel, composite);
            return;
        }

        var control = this.FindControl<Control>(pos.GridName);

        switch (control) {
            case Grid grid:
                AddToGrid(grid, pos.Row, pos.Col, composite);
                break;
            case WrapPanel wrap:
                AddToWrapPanel(wrap, composite);
                break;
            default:
                AddToWrapPanel(OtherPanel, composite);
                break;
        }

        foreach (var mark in remainder.Select(d => d.ToString())) {
            if (!Data.Ipa.TryGetValue(mark, out var dia)) continue;
            if (dia.GridName != "DiacriticsPanel") continue;

            AddToWrapPanel(DiacriticsPanel, mark);
        }
    }

    void RemovePhoneticFromChart(string symbol) {
        var parsed = ParseSymbol(symbol);

        if (!parsed.success) {
            RemoveFromPanel(OtherPanel, symbol);
            return;
        }

        if (parsed.isDiphthong) {
            RemoveFromPanel(DiphthongsPanel, symbol);
            return;
        }

        if (!Data.Ipa.TryGetValue(parsed.baseKey, out var pos)) {
            RemoveFromPanel(OtherPanel, symbol);
            return;
        }

        var grid = this.FindControl<Grid>(pos.GridName);
        var key = (grid, pos.Row, pos.Col);

        if (!_cellPanels.TryGetValue(key, out var panel)) return;
        var tb = panel.Children.OfType<TextBlock>()
            .FirstOrDefault(t => t.Text.Normalize(NormalizationForm.FormD) == symbol.Normalize(NormalizationForm.FormD));

        if (tb != null) panel.Children.Remove(tb);

        if (panel.Children.Count != 0) return;
        grid.Children.Remove(panel);
        _cellPanels.Remove(key);
    }

    void RemoveFromPanel(Panel panel, string symbol) {
        var tb = panel.Children
            .OfType<TextBlock>()
            .FirstOrDefault(t => t.Text.Normalize(NormalizationForm.FormD) ==
                                 symbol.Normalize(NormalizationForm.FormD));

        if (tb != null)
            panel.Children.Remove(tb);
    }
    
    void AddPhoneticButton_Click(object sender, RoutedEventArgs e) {
        string symbol = AddSymbolBox.Text.Trim();

        var parsed = ParseSymbol(symbol);
        if (!parsed.success)
            return;

        PlacePhoneticInChart(symbol, parsed.baseKey, parsed.isDiphthong, parsed.remainderNormD);

        AddSymbolBox.Text = "";
        KnownSoundsDropdown.SelectedIndex = -1;
    }

    void AddAnywayButton_Click(object sender, RoutedEventArgs e) {
        string symbol = AddSymbolBox.Text.Trim();
        AddToWrapPanel(OtherPanel, symbol);

        AddSymbolBox.Text = "";
        KnownSoundsDropdown.SelectedIndex = -1;
    }

    void RemovePhoneticButton_Click(object sender, RoutedEventArgs e) {
        string symbol = AddSymbolBox.Text.Trim();
        RemovePhoneticFromChart(symbol);

        AddSymbolBox.Text = "";
        KnownSoundsDropdown.SelectedIndex = -1;
    }
    
    void ClearStaticIpaTable()
    {
        foreach (var border in VowelGrid.Children.OfType<Border>()) {
            if (border.Child is not TextBlock tb) continue;
            var tokens = tb.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Any(t => Data.Ipa.ContainsKey(t))) tb.Text = "";
        }

        foreach (var border in PulmonicGrid.Children.OfType<Border>()) {
            if (border.Child is not TextBlock tb) continue;
            var tokens = tb.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Any(t => Data.Ipa.ContainsKey(t))) tb.Text = "";
        }

        foreach (var (key, panel) in _cellPanels.ToList()) {
            key.grid.Children.Remove(panel);
            _cellPanels.Remove(key);
        }

        DiphthongsPanel.Children.Clear();
        OtherPanel.Children.Clear();
        DiacriticsPanel.Children.Clear();
    }
}
