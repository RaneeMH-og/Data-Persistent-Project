using System.IO;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public string CurrentPlayerName; // For cross-scene (Menu -> Game)
    public string HighScorePlayerName; // For cross-session (Save/Load)
    public int HighScore;

    private void Awake()
    {
        // Keep this object alive between scenes
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadData();
    }

    [System.Serializable]
    class SaveData
    {
        public string HighScorePlayerName;
        public int HighScore;
    }

    public void SaveDataToFile()
    {
        SaveData data = new SaveData();
        data.HighScore = HighScore;
        data.HighScorePlayerName = HighScorePlayerName;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadData()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            HighScore = data.HighScore;
            HighScorePlayerName = data.HighScorePlayerName;
        }
    }
}