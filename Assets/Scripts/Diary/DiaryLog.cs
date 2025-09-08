using SQLite4Unity3d;

public class DiaryLog
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Date { get; set; } // yyyy-MM-dd
    public string Content { get; set; }
}

