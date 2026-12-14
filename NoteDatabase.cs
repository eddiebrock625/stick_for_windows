using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

public class Note
{
    public int Id { get; set; }
    public string Content { get; set; }
    public string Color { get; set; }
    public int FontSize { get; set; }
}

public static class NoteDatabase
{
    private static readonly string DatabaseFile = "notes.db";
    private static readonly string ConnectionString = $"Data Source={DatabaseFile};Version=3;";

    // 初始化数据库（如果不存在则创建）
    public static void InitializeDatabase()
    {
        if (!File.Exists(DatabaseFile))
        {
            SQLiteConnection.CreateFile(DatabaseFile);
        }

        using (var connection = new SQLiteConnection(ConnectionString))
        {
            connection.Open();
            string sql = @"CREATE TABLE IF NOT EXISTS Notes (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Content TEXT,
                            Color TEXT,
                            FontSize INTEGER)";
            SQLiteCommand command = new SQLiteCommand(sql, connection);
            command.ExecuteNonQuery();
        }
    }

    public static void UpdateNoteTimestamp(int noteId)
    {
        using (var connection = new SQLiteConnection(ConnectionString))
        {
            connection.Open();
            string sql = "UPDATE Notes SET CreatedAt = @createdAt WHERE Id = @id";
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", noteId);
                command.Parameters.AddWithValue("@createdAt", DateTime.Now);
                command.ExecuteNonQuery();
            }
        }
    }

    
    
    // 添加新便签
    public static void AddNote(string content, string color, int fontSize)
    {
        using (var connection = new SQLiteConnection(ConnectionString))
        {
            connection.Open();
            string sql = "INSERT INTO Notes (Content, Color, FontSize) VALUES (@content, @color, @fontSize)";
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@content", content);
                command.Parameters.AddWithValue("@color", color);
                command.Parameters.AddWithValue("@fontSize", fontSize);
                command.ExecuteNonQuery();
            }
        }
    }

    // 获取所有便签
    public static List<Note> GetAllNotes()
    {
        List<Note> notes = new List<Note>();
        using (var connection = new SQLiteConnection(ConnectionString))
        {
            connection.Open();
            string sql = "SELECT * FROM Notes";
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    notes.Add(new Note
                    {
                        Id = reader.GetInt32(0),
                        Content = reader.GetString(1),
                        Color = reader.GetString(2),
                        FontSize = reader.GetInt32(3)
                    });
                }
            }
        }
        return notes;
    }
}
