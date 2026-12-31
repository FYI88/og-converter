using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OgConverter.Models;

namespace OgConverter.Services
{
    /// <summary>
    /// Makes the wheel the user's own: pinned options come first, and a Repeat option runs the last choice for the same
    /// kind of file again, with the same settings and no dialog. Works on top of <see cref="FormatRegistry"/>, which
    /// decides what a file can do at all.
    /// </summary>
    public static class WheelFavorites
    {
        /// <summary>Wheel id of the Repeat option; <see cref="WheelItem.Repeats"/> holds what it runs.</summary>
        public const string RepeatId = "repeat_last";

        /// <summary>Tools whose dialog depends on the file itself (an area, times, pages, a password): never repeated.</summary>
        private static readonly HashSet<string> NotRepeatable = new()
        {
            "gdoc_open", "tool_crop", "tool_trim", ImageSequenceService.ToolId, "tool_pdf_split", "tool_pdf_merge", "tool_pdf_protect", "tool_pdf_unlock"
        };

        /// <summary>The options for a file the way the user arranged them: pinned first, in pinning order, and Repeat last.</summary>
        public static List<WheelItem> Arrange(string? filePath, WheelMode mode, AppSettings settings)
        {
            var items = FormatRegistry.GetWheelItems(filePath, mode);
            if (items.Count == 0) return items;

            foreach (var item in items) item.IsFavorite = IsPinned(item, settings);
            // Stable sort: everything not pinned keeps its usual order
            var arranged = items.OrderBy(i => i.IsFavorite ? settings.Favorites.IndexOf(KeyOf(i)) : int.MaxValue).ToList();
            if (RepeatFor(filePath!, mode, settings) is { } repeat) arranged.Add(repeat);
            return arranged;
        }

        /// <summary>"Convert:pdf": how a pinned option is saved. The same option of any file type is one favorite.</summary>
        public static string KeyOf(WheelItem item) => $"{item.Mode}:{item.Id}";

        public static bool IsPinned(WheelItem item, AppSettings settings) => settings.Favorites.Contains(KeyOf(item));

        /// <summary>Pins the option (after the others) or takes it off again. Repeat can't be pinned.</summary>
        public static void Toggle(WheelItem item, AppSettings settings)
        {
            if (item.Repeats != null) return;
            string key = KeyOf(item);
            if (!settings.Favorites.Remove(key)) settings.Favorites.Add(key);
        }

        /// <summary>Remembers a choice for Repeat, unless it can't be repeated or holds a password.</summary>
        public static void Remember(string filePath, WheelItem option, ToolParameters? parameters, AppSettings settings)
        {
            // Actions are instant and have their own slice; only making an archive is worth repeating
            if (option.Mode == WheelMode.Actions && option.Id != "act_zip") return;
            if (NotRepeatable.Contains(option.Id) || parameters?.MergeInputs.Count > 0 || !string.IsNullOrEmpty(parameters?.Archive?.Password)) return;

            settings.LastChoices[KindOf(filePath)] = new RememberedChoice
            {
                OptionId = option.Id,
                Mode = option.Mode,
                Compression = parameters?.Compression?.Clone(),
                Archive = parameters?.Archive?.Clone()
            };
        }

        /// <summary>
        /// The Repeat option, or null when there is nothing to repeat: no earlier choice for this kind of file, one this
        /// file doesn't offer, or one that already has its own slice on this wheel and opens no dialog.
        /// </summary>
        private static WheelItem? RepeatFor(string filePath, WheelMode mode, AppSettings settings)
        {
            if (!settings.LastChoices.TryGetValue(KindOf(filePath), out var last) || last == null) return null;
            bool hasSettings = last.Compression != null || last.Archive != null;
            if (last.Mode == mode && !hasSettings) return null;
            // These open a dialog; without saved settings Repeat would have to guess
            if (last.OptionId is ConversionEngine.CompressToolId or "act_zip" && !hasSettings) return null;

            var option = FormatRegistry.GetWheelItems(filePath, last.Mode).Find(i => i.Id == last.OptionId);
            if (option == null) return null;
            return new WheelItem
            {
                Id = RepeatId,
                Title = "Repeat",
                Description = option.Title + " again" + (hasSettings ? ", with the same settings" : ""),
                IconGlyph = "\uE8EE",
                Mode = mode,
                Repeats = new RepeatedChoice(option, hasSettings ? new ToolParameters { Compression = last.Compression?.Clone(), Archive = last.Archive?.Clone() } : null)
            };
        }

        /// <summary>Files that share a last choice: the kinds Compress tells apart, so its saved settings always fit.</summary>
        private static string KindOf(string path) =>
            Directory.Exists(path) ? "Folder" : FormatRegistry.DetectCategory(path) + "/" + (CompressionService.KindOf(path)?.ToString() ?? "None");

        /// <summary>Every option that can be pinned from Settings, each once, wheel by wheel.</summary>
        public static List<WheelItem> AllOptions()
        {
            string[] samples = { "a.png", "a.jpg", "a.gif", "a.mp4", "a.mkv", "a.mp3", "a.wav", "a.pdf", "a.docx", "a.odt", "a.md", "a.html", "a.txt", "a.xlsx", "a.csv", "a.pptx", "a.odp", "a.zip", "a.7z", "a.bin" };
            return Enum.GetValues<WheelMode>()
                .SelectMany(mode => samples.SelectMany(s => FormatRegistry.GetWheelItems(s, mode)))
                .GroupBy(KeyOf).Select(g => g.First()).ToList();
        }
    }
}
