using SQLite4Unity3d;

public class MeditationLog
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Date { get; set; } // yyyy-MM-dd
}

