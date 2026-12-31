using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using OgConverter.Models;

namespace OgConverter.Services
{
    /// <summary>
    /// Keeps Recent activity between sessions in history.json, next to the settings. Holds file names, sizes and errors,
    /// never what was in the files: text read or copied by a job (<see cref="ConversionJob.ResultText"/>) and passwords
    /// are left out.
    /// </summary>
    public sealed class HistoryStore
    {
        public const int MaxEntries = 100;

        private readonly string _path;

        public HistoryStore(string path) => _path = path;

        /// <summary>%AppData%\OGConverter\history.json (~/.config/OGConverter on Linux).</summary>
        public static string DefaultPath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OGConverter", "history.json");

        /// <summary>One finished job as it is written to the file.</summary>
        private sealed record Entry
        {
            public string Source { get; init; } = "";
            public string Target { get; init; } = "";
            public string Format { get; init; } = "";
            public string OptionId { get; init; } = "";
            public string OptionTitle { get; init; } = "";
            public WheelMode Mode { get; init; }
            public DateTime Started { get; init; }
            public DateTime? Ended { get; init; }
            public bool Success { get; init; }
            public string? Error { get; init; }
            public long SizeBefore { get; init; }
            public long SizeAfter { get; init; }
        }

        /// <summary>The saved jobs, newest first. Empty when there are none or the file is damaged.</summary>
        public List<ConversionJob> Load()
        {
            try
            {
                if (!File.Exists(_path)) return new List<ConversionJob>();
                var entries = JsonSerializer.Deserialize<List<Entry?>>(File.ReadAllText(_path)) ?? new List<Entry?>();
                return entries.Where(e => !string.IsNullOrEmpty(e?.Source)).Take(MaxEntries).Select(e => new ConversionJob
                {
                    SourcePath = e!.Source,
                    TargetPath = e.Target ?? "",
                    TargetFormat = e.Format ?? "",
                    Option = new WheelItem { Id = e.OptionId ?? "", Title = e.OptionTitle ?? "", Mode = e.Mode },
                    StartTime = e.Started,
                    EndTime = e.Ended,
                    IsSuccess = e.Success,
                    ErrorMessage = e.Error,
                    OriginalSizeBytes = e.SizeBefore,
                    ConvertedSizeBytes = e.SizeAfter
                }).ToList();
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                return new List<ConversionJob>();
            }
        }

        /// <summary>Replaces the saved history with the finished jobs in <paramref name="jobs"/> (newest first).</summary>
        public void Save(IEnumerable<ConversionJob> jobs)
        {
            var entries = jobs.Where(j => !j.IsRunning).Take(MaxEntries).Select(j => new Entry
            {
                Source = j.SourcePath,
                Target = j.TargetPath,
                Format = j.TargetFormat,
                OptionId = j.Option.Id,
                OptionTitle = j.Option.Title,
                Mode = j.Option.Mode,
                Started = j.StartTime,
                Ended = j.EndTime,
                Success = j.IsSuccess,
                Error = j.ErrorMessage,
                SizeBefore = j.OriginalSizeBytes,
                SizeAfter = j.ConvertedSizeBytes
            }).ToList();
            if (entries.Count == 0)
            {
                Delete();
                return;
            }

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
                // Write-then-swap, like the settings: a crash can't leave half a file
                string tmp = _path + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(entries));
                File.Move(tmp, _path, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        /// <summary>Removes the saved history from the disk.</summary>
        public void Delete()
        {
            try { File.Delete(_path); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
