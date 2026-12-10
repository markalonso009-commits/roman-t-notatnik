using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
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
        _notesFilePath = Path.Combine(ResolveProjectDirectory(), "notes.json");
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

        AppendNoteJson(_notesFilePath, title, content, DateTime.Now);

        TitleInput.Text = string.Empty;
        ContentInput.Text = string.Empty;
        LoadNotesFromDisk();
    }

    public static void AppendNoteJson(string filePath, string title, string content, DateTime createdAt)
    {
        JsonArray array = new();
        if (File.Exists(filePath))
        {
            string existing = File.ReadAllText(filePath);
            if (!string.IsNullOrWhiteSpace(existing))
            {
                array = JsonNode.Parse(existing) as JsonArray ?? new JsonArray();
            }
        }

        JsonObject note = new()
        {
            ["title"] = title,
            ["content"] = content,
            ["createdAt"] = createdAt.ToString("O")
        };
        array.Add(note);

        string json = array.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    private void LoadNotesFromDisk()
    {
        _titles.Clear();

        if (File.Exists(_notesFilePath))
        {
            string existing = File.ReadAllText(_notesFilePath);
            if (!string.IsNullOrWhiteSpace(existing) && JsonNode.Parse(existing) is JsonArray array)
            {
                foreach (JsonNode? item in array)
                {
                    string title = item?["title"]?.GetValue<string>() ?? "(bez tytułu)";
                    _titles.Add(title);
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
