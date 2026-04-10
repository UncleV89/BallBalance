using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WindowGrid : MonoBehaviour, IActionHandler
{
    public static List<WindowGrid> windowGrids = new List<WindowGrid>();

    private int currentPrefabIndex;
    public BuildComponentUIBehavior currentPrefab;
    public GameObject grid;
    public GameObject back;


    public Sprite selectedTile;
    public Sprite unselectedTile;
    Image prefabIcon;
    Image tile;

    public int CurrentPrefabIndex {
        get => currentPrefabIndex;
        set
        {
            currentPrefabIndex = value;
            prefabIcon.sprite = LevelEditor.buildComponents[currentPrefabIndex].icon;
            grid.SetActive(false);
            back.SetActive(false);
        }
    }

    private void Awake()
    {
        windowGrids.Add(this);
        tile = GetComponent<Image>();
        prefabIcon = transform.GetChild(0).GetComponent<Image>();
    }

    private void Start()
    {
        if (grid.transform.childCount > 0)
        {
            currentPrefab = grid.GetComponentInChildren<BuildComponentUIBehavior>();
            CurrentPrefabIndex = currentPrefab.component.index;
        }
        
        foreach (BuildComponentUIBehavior component in grid.GetComponentsInChildren<BuildComponentUIBehavior>())
        {
            component.windowGrid = this;
        }
    }

    private void OnDestroy()
    {
        windowGrids.Remove(this);
    }

    public void SelectWindowGrid()
    {
        if (transform.childCount == 0)
        {
            return;
        }

        foreach (WindowGrid windowGrid in windowGrids)
        {
            windowGrid.tile.sprite = unselectedTile;
        }
        tile.sprite = selectedTile;
        currentPrefab.SelectTile();
    }

    public BuildComponentUIBehavior FindPrefabByIndex(int index)
    {
        foreach (BuildComponentUIBehavior component in grid.GetComponentsInChildren<BuildComponentUIBehavior>())
        {
            if (component.component.index == index)
            {
                return component;
            }
        }
        return null;
    }

    void IActionHandler.ActionButton()
    {
        LevelEditor.CurrentPrefabIndex = CurrentPrefabIndex;
        SelectWindowGrid();
    }


    void IActionHandler.ActionSwiper(Vector2 normalizedPos)
    {
        grid.SetActive(true);
        back.SetActive(true);
    }
}
