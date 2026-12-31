using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using OgConverter.Models;
using OgConverter.Services;

namespace OgConverter.Tests
{
    /// <summary>Pinned options and Repeat: order, what is remembered and what must not be, and settings that no longer fit.</summary>
    public static class FavoritesVerification
    {
        public static void Run(string tempDir)
        {
            Console.WriteLine("[31] Favorites and Repeat");
            var s = new AppSettings();
            string png = Path.Combine(tempDir, "fav.png"), jpg = Path.Combine(tempDir, "fav.jpg"), pdf = Path.Combine(tempDir, "fav.pdf");
            string Ids(string file, WheelMode mode) => string.Join(",", WheelFavorites.Arrange(file, mode, s).Select(i => i.Id));
            string Plain(string file, WheelMode mode) => string.Join(",", FormatRegistry.GetWheelItems(file, mode).Select(i => i.Id));
            WheelItem Item(string file, WheelMode mode, string id) => FormatRegistry.GetWheelItems(file, mode).First(i => i.Id == id);

            foreach (var mode in Enum.GetValues<WheelMode>())
            {
                if (Ids(png, mode) != Plain(png, mode)) throw new Exception("Without favorites the wheel must be unchanged");
            }
            if (WheelFavorites.Arrange(null, WheelMode.Convert, s).Count != 0) throw new Exception("No file, no options");

            // Pinned first, in pinning order; the rest as before; the same pin works for every file type that has it
            WheelFavorites.Toggle(Item(png, WheelMode.Convert, "pdf"), s);
            WheelFavorites.Toggle(Item(png, WheelMode.Convert, "webp"), s);
            string rest = string.Join(",", Plain(png, WheelMode.Convert).Split(',').Where(i => i is not ("pdf" or "webp")));
            if (Ids(png, WheelMode.Convert) != "pdf,webp," + rest) throw new Exception($"Pinned order: {Ids(png, WheelMode.Convert)}");
            if (!Ids(pdf, WheelMode.Convert).StartsWith("webp,", StringComparison.Ordinal)) throw new Exception("A pin should count for other file types too");
            if (WheelFavorites.Arrange(png, WheelMode.Convert, s).Count(i => i.IsFavorite) != 2) throw new Exception("Pinned options should be marked");
            WheelFavorites.Toggle(Item(png, WheelMode.Convert, "pdf"), s);
            if (!Ids(png, WheelMode.Convert).StartsWith("webp,", StringComparison.Ordinal)) throw new Exception("Unpinning failed");
            s.Favorites.Clear();

            // Repeat: a conversion shows up on the other wheels, where it isn't already
            WheelFavorites.Remember(png, Item(png, WheelMode.Convert, "webp"), null, s);
            if (Ids(png, WheelMode.Convert).Contains(WheelFavorites.RepeatId)) throw new Exception("Repeat would only double the WEBP slice");
            var repeat = WheelFavorites.Arrange(png, WheelMode.Tools, s).Last();
            if (repeat.Repeats?.Option.Id != "webp" || repeat.Repeats.Option.Mode != WheelMode.Convert) throw new Exception("Repeat should be last and run the conversion");
            if (Ids(pdf, WheelMode.Tools).Contains(WheelFavorites.RepeatId)) throw new Exception("Another kind of file has nothing to repeat");

            // With a dialog's settings it's useful on its own wheel too; a later change to the options must not leak in
            var options = new CompressionOptions { Format = "webp", Quality = 61 };
            WheelFavorites.Remember(png, Item(png, WheelMode.Tools, ConversionEngine.CompressToolId), new ToolParameters { Compression = options }, s);
            options.Quality = 5;
            s = JsonSerializer.Deserialize<AppSettings>(JsonSerializer.Serialize(s))!;
            foreach (var mode in Enum.GetValues<WheelMode>())
            {
                repeat = WheelFavorites.Arrange(jpg, mode, s).Last();
                if (repeat.Repeats?.Option.Id != ConversionEngine.CompressToolId || repeat.Repeats.Parameters?.Compression?.Quality != 61) throw new Exception($"Repeat Compress is missing on {mode}");
            }

            // Never remembered: what depends on the file, and passwords. The earlier choice stays.
            WheelFavorites.Remember(png, Item(png, WheelMode.Tools, "tool_crop"), new ToolParameters { Crop = new PixelRect(0, 0, 1, 1) }, s);
            WheelFavorites.Remember(png, Item(png, WheelMode.Actions, "act_copy_path"), null, s);
            WheelFavorites.Remember(png, Item(png, WheelMode.Actions, "act_zip"), new ToolParameters { Archive = new ArchiveOptions { Password = "hunter2" } }, s);
            WheelFavorites.Remember(png, Item(png, WheelMode.Actions, "act_protect"), new ToolParameters { Protection = new ProtectionOptions { Password = "hunter2" } }, s);
            if (WheelFavorites.Arrange(png, WheelMode.Convert, s).Last().Repeats?.Option.Id != ConversionEngine.CompressToolId) throw new Exception("Something was remembered that shouldn't be");
            if (JsonSerializer.Serialize(s).Contains("hunter2")) throw new Exception("A password reached the settings");

            // A choice this file doesn't offer (PNG to PNG) or an unknown one from another version: no Repeat
            WheelFavorites.Remember(jpg, Item(jpg, WheelMode.Convert, "png"), null, s);
            if (Ids(png, WheelMode.Tools).Contains(WheelFavorites.RepeatId)) throw new Exception("Repeat offered PNG for a PNG");
            s.Favorites.Add("Convert:gone");
            if (Ids(png, WheelMode.Convert) != Plain(png, WheelMode.Convert)) throw new Exception("An unknown favorite should be ignored");

            var all = WheelFavorites.AllOptions();
            if (all.Select(WheelFavorites.KeyOf).Distinct().Count() != all.Count || all.Count < 40) throw new Exception($"Settings list: {all.Count} options");
            Console.WriteLine($"     Order, Repeat and saved settings: OK ({all.Count} options can be pinned)");
        }
    }
}
