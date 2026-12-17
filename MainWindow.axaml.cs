using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly string _notesFilePath;
    private readonly List<string> _titles = new();
    private readonly List<(string Timestamp, string Title, string Body)> _entries = new();

    public MainWindow()
    {
        InitializeComponent();
        _notesFilePath = Path.Combine(ResolveProjectDirectory(), "notatki.md");
        NotesList.SelectionChanged += OnNoteSelectionChanged;
        LoadNotesFromDisk();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string title = TitleInput.Text?.Trim() ?? string.Empty;
        string content = ContentInput.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(content))
        {
            return;
        }

        try
        {
            string updatedContent = BuildPrependedMarkdown(_notesFilePath, title, content, DateTime.Now);
            File.WriteAllText(_notesFilePath, updatedContent, new UTF8Encoding(false));
            StatusText.Text = "Zapisano";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
            return;
        }

        TitleInput.Text = string.Empty;
        ContentInput.Text = string.Empty;
        NotesList.SelectedIndex = -1;
        LoadNotesFromDisk();
    }

    private void OnNoteSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        int index = NotesList.SelectedIndex;
        if (index < 0 || index >= _entries.Count)
        {
            return;
        }

        var selected = _entries[index];
        TitleInput.Text = selected.Title;
        ContentInput.Text = selected.Body;
        StatusText.Text = $"Wczytano podgląd z {selected.Timestamp}";
    }

    public static string BuildPrependedMarkdown(string filePath, string title, string content, DateTime createdAt)
    {
        string cleanTitle = title.Replace("\r", " ").Replace("\n", " ").Trim();
        if (string.IsNullOrEmpty(cleanTitle))
        {
            cleanTitle = "(bez tytułu)";
        }

        string normalizedBody = content.Replace("\r\n", "\n").TrimEnd('\n');
        string entry = $"## {createdAt:yyyy-MM-dd HH:mm} — {cleanTitle}\n{normalizedBody}";

        string existing = File.Exists(filePath)
            ? File.ReadAllText(filePath, Encoding.UTF8).Replace("\r\n", "\n").Trim('\n')
            : string.Empty;

        return string.IsNullOrEmpty(existing)
            ? entry + "\n"
            : $"{entry}\n\n{existing}\n";
    }

    private void LoadNotesFromDisk()
    {
        _titles.Clear();
        _entries.Clear();

        if (File.Exists(_notesFilePath))
        {
            string? currentTimestamp = null;
            string? currentTitle = null;
            List<string> bodyLines = new();

            void FlushCurrent()
            {
                if (currentTimestamp is not null && currentTitle is not null)
                {
                    string body = string.Join(Environment.NewLine, bodyLines).TrimEnd();
                    _entries.Add((currentTimestamp, currentTitle, body));
                    _titles.Add($"{currentTimestamp} — {currentTitle}");
                }
            }

            foreach (string line in File.ReadAllLines(_notesFilePath, Encoding.UTF8))
            {
                if (TryParseHeader(line, out string timestamp, out string title))
                {
                    FlushCurrent();
                    currentTimestamp = timestamp;
                    currentTitle = title;
                    bodyLines.Clear();
                }
                else if (currentTimestamp is not null)
                {
                    bodyLines.Add(line);
                }
            }

            FlushCurrent();
        }

        NotesList.ItemsSource = _titles.ToArray();
    }

    private static bool TryParseHeader(string line, out string timestamp, out string title)
    {
        timestamp = string.Empty;
        title = string.Empty;

        if (!line.StartsWith("## ", StringComparison.Ordinal) || line.Length < 22)
        {
            return false;
        }

        string candidateDate = line.Substring(3, 16);
        if (!DateTime.TryParseExact(candidateDate, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            return false;
        }

        if (string.CompareOrdinal(line, 19, " — ", 0, 3) != 0)
        {
            return false;
        }

        timestamp = candidateDate;
        title = line.Substring(22);
        return true;
    }

    private static string ResolveProjectDirectory()
    {
        string current = Directory.GetCurrentDirectory();
        if (File.Exists(Path.Combine(current, "notatnik.csproj")))
        {
            return current;
        }

        DirectoryInfo? dir = new(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "notatnik.csproj")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        return current;
    }
}
