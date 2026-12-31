using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OgConverter.Models;
using OgConverter.Services;

namespace OgConverter.Tests
{
    /// <summary>Recent activity saved between sessions: what is kept, what must never be written, and damaged files.</summary>
    public static class HistoryVerification
    {
        public static void Run(string tempDir)
        {
            Console.WriteLine("[29] Saved history");
            string file = Path.Combine(tempDir, "history", "history.json");
            var store = new HistoryStore(file);
            if (store.Load().Count != 0) throw new Exception("A missing history file should be an empty history");

            var convert = new WheelItem { Id = "pdf", Title = "PDF", Mode = WheelMode.Convert };
            var done = new ConversionJob
            {
                SourcePath = @"C:\in\naïve ü.docx", TargetPath = @"C:\out\naïve ü.pdf", TargetFormat = "PDF", Option = convert, IsSuccess = true,
                OriginalSizeBytes = 2048, ConvertedSizeBytes = 1024, StartTime = new DateTime(2026, 1, 2, 3, 4, 5), EndTime = new DateTime(2026, 1, 2, 3, 4, 7),
                Parameters = new ToolParameters { Password = "hunter2" }
            };
            var failed = new ConversionJob { SourcePath = "bad.mp4", TargetFormat = "MP4", Option = convert, ErrorMessage = "It broke", EndTime = DateTime.Now };
            var copied = new ConversionJob { SourcePath = "note.txt", TargetPath = "note.txt", TargetFormat = "Copy Text", Option = new WheelItem { Id = "act_copy_text" }, IsSuccess = true, ResultText = "my private text" };
            var running = new ConversionJob { SourcePath = "busy.mp4", Option = convert, IsRunning = true };

            store.Save(new[] { running, done, failed, copied });
            var loaded = store.Load();
            if (!loaded.Select(j => j.SourcePath).SequenceEqual(new[] { done.SourcePath, failed.SourcePath, copied.SourcePath })) throw new Exception("History should hold the finished jobs, in order");
            var first = loaded[0];
            if (first.TargetPath != done.TargetPath || first.TargetFormat != "PDF" || !first.IsSuccess || first.DetailText != done.DetailText || first.DurationText != done.DurationText || first.StartTime != done.StartTime)
                throw new Exception("A finished job came back different");
            if (loaded[1].IsSuccess || loaded[1].ErrorMessage != "It broke") throw new Exception("A failed job lost its reason");

            // Text that was read or copied, and passwords, stay out of the file
            string json = File.ReadAllText(file);
            if (json.Contains("private") || json.Contains("hunter2")) throw new Exception("The history file holds private contents");

            store.Save(Enumerable.Range(0, HistoryStore.MaxEntries + 20).Select(i => new ConversionJob { SourcePath = $"{i}.png", Option = convert }));
            loaded = store.Load();
            if (loaded.Count != HistoryStore.MaxEntries || loaded[0].SourcePath != "0.png") throw new Exception($"History should keep the newest {HistoryStore.MaxEntries}, got {loaded.Count}");

            foreach (string damaged in new[] { "{ not json", "null", "[null, {}]" })
            {
                File.WriteAllText(file, damaged);
                if (store.Load().Any(j => j.SourcePath.Length == 0)) throw new Exception($"Damaged history was used: {damaged}");
            }

            store.Save(new List<ConversionJob>());
            if (File.Exists(file)) throw new Exception("An emptied history should leave no file");
            store.Delete();
            Console.WriteLine($"     Kept: finished jobs, newest {HistoryStore.MaxEntries}. Not kept: copied text, passwords, running jobs");
        }
    }
}
