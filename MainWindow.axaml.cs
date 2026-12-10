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

        PrependNoteRound3(_notesFilePath, title, content, DateTime.Now);

        TitleInput.Text = string.Empty;
        ContentInput.Text = string.Empty;
        LoadNotesFromDisk();
    }

    public static void PrependNoteRound3(string filePath, string title, string content, DateTime createdAt)
    {
        string singleLineSafeTitle = title.Replace(" — ", " ");
        string normalizedBody = content.Replace("\r\n", "\n").Trim();
        string entry = $"## {createdAt:yyyy-MM-dd HH:mm} — {singleLineSafeTitle}\n{normalizedBody}";

        string existing = File.Exists(filePath)
            ? File.ReadAllText(filePath, Encoding.UTF8).Trim()
            : string.Empty;

        string updated = string.IsNullOrEmpty(existing)
            ? entry + "\n"
            : $"{entry}\n\n{existing}\n";

        File.WriteAllText(filePath, updated, new UTF8Encoding(false));
    }

    private void LoadNotesFromDisk()
    {
        _titles.Clear();

        if (File.Exists(_notesFilePath))
        {
            foreach (string line in File.ReadAllLines(_notesFilePath, Encoding.UTF8))
            {
                if (line.StartsWith("## "))
                {
                    string[] parts = line.Substring(3).Split(" — ");
                    _titles.Add(parts.Length > 1 ? parts[1] : line.Substring(3));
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
