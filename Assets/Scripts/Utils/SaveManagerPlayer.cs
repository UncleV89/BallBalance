using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class SaveManagerPlayer : MonoBehaviour
{
    private static GameProgress gameProgress;

    const string typeName = ".gpr";
    const string fileName = "GameProgress" + typeName;
    private static string path;

    public static string Path { get => path; private set => path = value; }

    void Awake()
    {
        path = Application.persistentDataPath;// + "/" + Application.productName;
        Load();
        if (gameProgress == null)
            gameProgress = new GameProgress();
        GameProgress.Current = gameProgress;
        if (GameProgress.Current.completedLevels == null)
            GameProgress.Current.completedLevels = new Dictionary<string, bool>();
    }
    
    public static void Save()
    {
        gameProgress = GameProgress.Current;
        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(path + "/" + fileName);
        bf.Serialize(file, gameProgress);
        file.Close();
    }

    public static GameProgress Load()
    {
        if (File.Exists(path + "/" + fileName))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(path + "/" + fileName, FileMode.Open);
            gameProgress = (GameProgress)bf.Deserialize(file);
            file.Close();
            return gameProgress;
        }
        else
            return null;
    }

    public static void Clear()
    {
        Log.Print("Clear");
        if (File.Exists(path + "/" + fileName))
            File.Delete(path + "/" + fileName);
    }
}
