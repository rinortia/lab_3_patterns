public class GameSettings
{
    private static GameSettings _instance;
    
    public string PlayerName { get; set; }
    public int Volume { get; set; }
    
    private GameSettings()
    {
        PlayerName = "Player1";
        Volume = 50;
    }
    
    public static GameSettings GetInstance()
    {
        if (_instance == null)
        {
            _instance = new GameSettings();
        }
        return _instance;
    }
}
END 

cat > singleton/GameSettings.cs << 'END'
public class GameSettings
{
    private static GameSettings _instance;
    
    public string PlayerName { get; set; }
    public int Volume { get; set; }
    
    private GameSettings()
    {
        PlayerName = "Player1";
        Volume = 50;
    }
    
    public static GameSettings GetInstance()
    {
        if (_instance == null)
        {
            _instance = new GameSettings();
        }
        return _instance;
    }
}
