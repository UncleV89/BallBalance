using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class SaveManagerLevels : MonoBehaviour
{
    public static Level[] levels;

    const string directoryName = "Levels";
    const string typeName = ".lv1";
    const string fileName = "GameProgress" + typeName;
    private static string path;

    public static string Path { get
        {
            if (path == null) path = Application.persistentDataPath + "/" + directoryName;
            return path;
        }
        private set => path = value; }

    void Awake()
    {
        Path = Application.persistentDataPath + "/" + directoryName;
        Debug.Log("P " + Path);
    }

    public static void SaveLevel(Level level)
    {
        CreateDirectoryForLevels();
        BinaryFormatter bf = new BinaryFormatter();
        Debug.Log(Path + "/" + level.name + typeName);
        FileStream file = File.Create(Path + "/" + level.name + typeName);
        bf.Serialize(file, level);
        file.Close();
    }

    /*public static Level[] Load()
    {
        if (File.Exists(path + "/" + fileName))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(path + "/" + fileName, FileMode.Open);
            levels = (Level[])bf.Deserialize(file);
            file.Close();
        }
        else
        {
            levels = new Level[0];
        }
        return levels;
    }*/

    public static Level LoadLevel(string path)
    {
        if (File.Exists(path))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(path, FileMode.Open);
            var level = (Level)bf.Deserialize(file);
            file.Close();
            return level;
        }
        else
        {
            return null;
        }
    }

    /*public static void Clear()
    {
        Log.Print("Clear");
        if (File.Exists(path + "/" + fileName))
            File.Delete(path + "/" + fileName);
    }*/

    [ContextMenu("CreateDirectory")]
    public static void CreateDirectoryForLevels()
    {        
        var info = Directory.CreateDirectory(path);
        Debug.Log($"Info:\t{info} \nPath:\t{ path }");
    }
    
    [ContextMenu("GetLevels")]
    public static Level[] GetLevels()
    {
        var levlePaths = Directory.GetFiles(path, "*" + typeName);
        var levels = new Level[levlePaths.Length];
        int count = 0;
        foreach (string levelPath in levlePaths)
        {
            levels[count++] = LoadLevel(levelPath);
        }
        return levels;
    }

    public static Level[] GetLevels(string path, List<string> fileNames)
    {
        var levels = new Level[fileNames.Count];
        int count = 0;
        foreach (string fileName in fileNames)
        {
            levels[count++] = LoadLevel(path + "/" + fileName);
        }
        return levels;
    }

    [ContextMenu("MoveLevels")]
    public void MoveLevels()
    {
        var savedLevels = SaveManagerEditor.Load();
        foreach (Level level in savedLevels)
        {
            Debug.Log($"{ path } : { level.name }");
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Create(path + "/" + level.name + typeName);
            bf.Serialize(file, level);
            file.Close();
        }
    }
}
