using SQLite4Unity3d;
using UnityEngine;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;

public class DiaryDatabase
{
    private SQLiteConnection db;

    public DiaryDatabase()
    {
        string dbPath = Path.Combine(Application.persistentDataPath, "diary.db");
        db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
        db.CreateTable<DiaryLog>();

        Debug.Log("Diary database initialized at: " + dbPath);
    }

    public void AddDiary(string content)
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");

        var entry = new DiaryLog
        {
            Date = today,
            Content = content
        };

        db.Insert(entry);
        Debug.Log($"Diary saved: {today}");
    }

    public List<DiaryLog> GetAllDiaries()
    {
        return db.Table<DiaryLog>().OrderByDescending(d => d.Date).ToList();
    }

    public void Close()
    {
        db?.Close();
    }
}
