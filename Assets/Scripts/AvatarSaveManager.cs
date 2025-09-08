using UnityEngine;
using SQLite4Unity3d;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class AvatarSaveManager : MonoBehaviour
{
    private SQLiteConnection db;

    void Awake()
    {
        string dbPath = Path.Combine(Application.persistentDataPath, "avatar_save.db");
        db = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
        db.CreateTable<AvatarRecord>();

        Debug.Log("Avatar database initialized at: " + dbPath);
    }

    public string SaveAvatarUrl(string url)
    {
        string code = GenerateUniqueCode(6);

        db.Insert(new AvatarRecord
        {
            Code = code,
            Url = url
        });

        Debug.Log($"Avatar saved with code: {code} and URL: {url}");

        AvatarStateManager.CurrentAvatarURL = url;
        AvatarStateManager.Save();
        return code;
    }

    public string GetAvatarUrlByCode(string code)
    {
        AvatarRecord record = db.Find<AvatarRecord>(code.ToUpper());
        return record?.Url;
    }

    void OnDestroy()
    {
        db.Close();
    }

    private string GenerateUniqueCode(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        System.Random rand = new System.Random();
        return new string(Enumerable.Repeat(chars, length).Select(s => s[rand.Next(s.Length)]).ToArray());
    }
}

