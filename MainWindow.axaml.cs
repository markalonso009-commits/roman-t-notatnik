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
        _notesFilePath = Path.Combine(ResolveProjectDirectory(), "notes.txt");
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

        AppendNotePlainText(_notesFilePath, title, content, DateTime.Now);

        TitleInput.Text = string.Empty;
        ContentInput.Text = string.Empty;
        LoadNotesFromDisk();
    }

    public static void AppendNotePlainText(string filePath, string title, string content, DateTime createdAt)
    {
        string normalizedBody = content.Replace("\r\n", "\n");
        string block = $"[{createdAt:dd.MM.yyyy HH:mm}] {title}\n{normalizedBody}\n------------------------\n";
        File.AppendAllText(filePath, block, Encoding.UTF8);
    }

    private void LoadNotesFromDisk()
    {
        _titles.Clear();

        if (File.Exists(_notesFilePath))
        {
            foreach (string line in File.ReadAllLines(_notesFilePath, Encoding.UTF8))
            {
                if (line.StartsWith("[", StringComparison.Ordinal) && line.Contains("] "))
                {
                    _titles.Add(line);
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
