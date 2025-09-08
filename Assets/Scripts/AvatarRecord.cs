using SQLite4Unity3d;
public class AvatarRecord
{
    [PrimaryKey]
    public string Code { get; set; }

    public string Url { get; set; }
}
