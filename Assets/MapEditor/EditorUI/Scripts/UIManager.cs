using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager singlenton;

    [Header("Common section")]
    [SerializeField]
    GameObject back;

    [Header("Path section")]
    [SerializeField]
    Text path;

    [Header("Save section")]
    [SerializeField]
    GameObject save;
    [SerializeField]
    InputField newName;
    [SerializeField]
    Button[] saveBtns;

    [Header("Load section")]
    [SerializeField]
    GameObject load;
    [SerializeField]
    Transform contentLoad;
    [SerializeField]
    GameObject levelInContentLoad;

    private void Awake()
    {
        if (singlenton != null)
            Debug.LogWarning(singlenton + " is already singlenton.");
        else
            singlenton = this;

        SetPath();
    }

    /* Button actions */
    public void CheckName()
    {
        if (Level.current.name.Length > 0)
            newName.text = Level.current.name;
    }

    public void SetNewName()
    {
        Level.current.name = newName.text;
        foreach (Button saveBtn in saveBtns)
        {
            saveBtn.interactable = Level.current.name.Length > 0;
        }
    }

    public void SaveLevel()
    {
        SaveManagerEditor.Save();
        Log.Print(Level.current.name + " saved");
    }

    public void SaveLevelAsFile()
    {
        SaveLevel();
        SaveManagerLevels.SaveLevel(Level.current);
        Log.Print(Level.current.name + " saved as file");
    }

    public void LoadLevelsToContentLoad()
    {
        Transform[] children = contentLoad.GetComponentsInChildren<Transform>();
        for (int i = 1; i < children.Length; i++)
            Destroy(children[i].gameObject);

        SaveManagerEditor.Load();

        if (SaveManagerEditor.savedLevels == null)
        {
            SaveManagerEditor.savedLevels = new List<Level>();
            Log.Print("No levels yet");
            return;
        }

        Log.Print("Loaded level count: " + SaveManagerEditor.savedLevels.Count);

        
        float unitHeight = 100;
        contentLoad.GetComponent<RectTransform>().sizeDelta = new Vector2(0, SaveManagerEditor.savedLevels.Count * unitHeight);


        float count = 0;
        foreach (Level level in SaveManagerEditor.savedLevels)
        {
            GameObject obj = Instantiate(levelInContentLoad, contentLoad);
            obj.name = count.ToString();
            obj.GetComponentInChildren<Text>().text = level.name;
            count++;
        }

    }

    /*-Button-actions-*/

    public static void LoadLevelToEditor(int index)
    {
        singlenton.load.SetActive(false);
        singlenton.back.SetActive(false);
        Level.current = new Level(SaveManagerEditor.savedLevels[index]);
        LevelEditor.UpdateGrid();
        LevelEditorHistory.ResetHistory();
        Log.Print(Level.current.name + " loaded.");
    }

    private void SetPath()
    {
        path.text = Application.persistentDataPath;
    }
}
