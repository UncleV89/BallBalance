using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelEditor : MonoBehaviour
{
    private static LevelEditor singlenton;

    [Header("Prefabs")]
    [Tooltip("You may change colors and images that will affect images. " +
        "The files.lvl saves just indexes of prefab that LevelBuilder will" +
        "use for building.")]
    private LevelBuildBundle buildBundle;
    public static BuildComponent[] buildComponents;
    [SerializeField] RectTransform[] prefabGrids;
    
    [HideInInspector]
    public static bool zeroPrefabIndex;
    private int currentPrefabIndex = 1;
    private int lastPrefabIndex = 1;

    public static int CurrentPrefabIndex {
        get => zeroPrefabIndex ? 0 : singlenton.currentPrefabIndex;
        set
        {
            if (singlenton.currentPrefabIndex != value)
            {
                singlenton.lastPrefabIndex = singlenton.currentPrefabIndex;
                singlenton.currentPrefabIndex = value;
            }
        }
    }

    private void Awake()
    {
        if (singlenton != null)
            Debug.LogWarning(singlenton + " is already singlenton.");
        else
            singlenton = this;
        buildBundle = LevelBuildBundle.current;
        buildComponents = buildBundle.buildComponents;
        
        CreateButtonsInPrefabGrids();
    }    

    private void Start()
    {
        Level.current = new Level();
        ResetGrid();
        prefabGrids[0].GetComponentInChildren<BuildComponentUIBehavior>().SendIndexToLevelEditor();
    }

    public static void UpdateGrid()
    {      
        LevelGrid.UpdateGrid();
    }
    
    public void ClearGrid()
    {
        Level.current = new Level();
        UpdateGrid();
    }

    public static void SwitchPrefabIndex()
    {
        ChoosePrefabIndex(singlenton.lastPrefabIndex);
    }

    public static void ChoosePrefabIndex(int index)
    {
        int type = (int)buildComponents[index].type;
        WindowGrid grid = singlenton.GetComponentsInChildren<WindowGrid>()[type];
        BuildComponentUIBehavior behavior = grid.FindPrefabByIndex(index);
        behavior.SendIndexToLevelEditor();
    }

    private void CreateButtonsInPrefabGrids()
    {
        int count = 0;
        foreach (BuildComponent buildComponent in buildComponents)
        {
            if (count == 0)
            {
                count = 1;
                continue;
            }
            GameObject obj = Instantiate(buildBundle.buttonExample, prefabGrids[(int)buildComponent.type]);
            obj.GetComponent<BuildComponentUIBehavior>().Initialize(buildComponent);
            obj.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = buildComponent.icon;
            buildComponent.index = count++;
        }

    }

    /* Button actions */
    public void ResetGrid()
    {
        Level.current = new Level(Level.current.name);
        UpdateGrid();
    }
}
