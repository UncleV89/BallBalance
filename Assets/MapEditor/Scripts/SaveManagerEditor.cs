using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class SaveManagerEditor : MonoBehaviour
{
    //static SaveManager singlenton;
    public static List<Level> savedLevels;

    const string typeName = ".lvl";
    const string fileName = "savedLevels" + typeName;
    private static string path;

    public static string Path { get => path; private set => path = value; }

    void Awake()
    {
        /*if (singlenton != null)
            Debug.LogWarning(singlenton + " is already singlenton.");
        else
            singlenton = this;*/

        path = Application.persistentDataPath + "/" + Application.productName;

        Load();
        if (savedLevels == null)
            savedLevels = new List<Level>();

        Level.current = new Level();
    }

    /*private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            Debug.LogError("Clearing");
            Clear();
            Debug.Log("Cleared");
        }
    }*/

    public static void Save()
    {
        Load();

        if (savedLevels == null)
            savedLevels = new List<Level>();

        if (Level.current != null)
        {
            Level.current.RemoveRows();
            // If list has level with name such as current level, then
            // current level will be saved as previous level with the name
            Level found = savedLevels.Find(level => level.name == Level.current.name);
            if (found != null)
            {
                savedLevels.Remove(found);
            }
            savedLevels.Add(Level.current);
        }

        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(Application.persistentDataPath + "/" + fileName);
        bf.Serialize(file, savedLevels);
        file.Close();
    }

    public static void SaveAsFile(Level level)
    {
        if (level == null)
        {
            Debug.LogError("Empty level! Can't save as file!");
            return;
        }

        level.RemoveRows();

        string path;
        if (Application.platform == RuntimePlatform.WindowsPlayer ||
            Application.platform == RuntimePlatform.WindowsEditor)
        {
            path = Application.dataPath + "/Levels/LevelFiles/" + level.name + typeName;
        }
        else
        {
            path = Application.persistentDataPath + "/" + level.name + typeName;
        }

        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(path);
        bf.Serialize(file, level);
        file.Close();
    }

    public static List<Level> Load()
    {
        if (File.Exists(Application.persistentDataPath + fileName))
        {
            // Fixes old path
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + fileName, FileMode.Open);
            savedLevels = (List<Level>)bf.Deserialize(file);
            file.Close();
            File.Delete(Application.persistentDataPath + fileName);

            file = File.Create(Application.persistentDataPath + "/" + fileName);
            bf.Serialize(file, savedLevels);
            file.Close();
        }

        if (File.Exists(Application.persistentDataPath + "/" + fileName))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + "/" + fileName, FileMode.Open);
            savedLevels = (List<Level>)bf.Deserialize(file);
            file.Close();
            return savedLevels;
        }
        else
            return null;
    }

    public static Level LoadFromFile(string filePath)
    {
        if (File.Exists(Application.dataPath + "/" + filePath))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.dataPath + "/" + filePath, FileMode.Open);
            Level level = (Level)bf.Deserialize(file);
            file.Close();
            return level;
        }
        else
        {
            Debug.Log(Application.dataPath + "/" + filePath + " not found!");
            return null;
        }
    }

    public static void Clear()
    {
        Log.Print("Clear");
        if (File.Exists(Application.persistentDataPath + "/" + fileName))
            File.Delete(Application.persistentDataPath + "/" + fileName);
    }

}
