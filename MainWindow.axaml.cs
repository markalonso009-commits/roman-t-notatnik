using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly string _notesFilePath;
    private readonly List<string> _titles = new();

    public MainWindow()
    {
        InitializeComponent();
        _notesFilePath = Path.Combine(ResolveProjectDirectory(), "notatki.md");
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

        SaveNoteMetaPrompt(_notesFilePath, title, content, DateTime.Now, Guid.NewGuid().ToString("N")[..8]);

        TitleInput.Text = string.Empty;
        ContentInput.Text = string.Empty;
        LoadNotesFromDisk();
    }

    public static void SaveNoteMetaPrompt(string filePath, string title, string content, DateTime createdAt, string shortId)
    {
        string cleanTitle = string.IsNullOrWhiteSpace(title) ? "Bez tytułu" : title.Trim();
        string normalizedBody = content.Replace("\r\n", "\n").Trim();

        StringBuilder sb = new();
        sb.AppendLine($"### {cleanTitle}");
        sb.AppendLine($"- **ID:** `{shortId}`");
        sb.AppendLine($"- **Utworzono:** {createdAt:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"- **Liczba znaków:** {normalizedBody.Length}");
        sb.AppendLine();
        sb.AppendLine(normalizedBody);
        sb.AppendLine();
        sb.Append("---");

        string existing = File.Exists(filePath)
            ? File.ReadAllText(filePath, Encoding.UTF8).Replace("\r\n", "\n").Trim()
            : string.Empty;

        string updated = string.IsNullOrEmpty(existing)
            ? sb.ToString() + "\n"
            : $"{sb}\n\n{existing}\n";

        File.WriteAllText(filePath, updated, new UTF8Encoding(false));
    }

    private void LoadNotesFromDisk()
    {
        _titles.Clear();

        if (File.Exists(_notesFilePath))
        {
            foreach (string line in File.ReadAllLines(_notesFilePath, Encoding.UTF8))
            {
                if (line.StartsWith("### ", StringComparison.Ordinal))
                {
                    _titles.Add(line.Substring(4));
                }
            }
        }

        NotesList.ItemsSource = _titles.ToArray();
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
