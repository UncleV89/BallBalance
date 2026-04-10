using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile
{
    public int layer;
    private static LevelBuildBundle buildBundle;

    Vector2Int coordinate;
    Vector3 prefabPos;
    Transform parent;

    GameObject[] prefabs;
    GameObject child;
    GameObject shown;

    int currentPrefabIndex;

    public static void Initialize()
    {
        buildBundle = LevelBuildBundle.current;
    }

    public Tile(Vector2Int coordinate, Vector3 prefabPos, int layer,Transform parent = null)
    {
        this.coordinate = coordinate;
        this.prefabPos = prefabPos;
        this.parent = parent;
        this.layer = layer;
        
        prefabs = new GameObject[buildBundle.buildComponents.Length];
        for (int i = 0; i < buildBundle.buildComponents.Length; i++)
        {
            prefabs[i] = buildBundle.buildComponents[i].prefab;
        }
        int prefabIndex = 0;
        
        prefabIndex = Level.current.grid[layer][coordinate.y][coordinate.x];

        PaintPrefabIndex(prefabIndex);
    }
    
    public int GetCurrentPrefabIndex()
    {
        return currentPrefabIndex;
    }

    public void ShowPrefabIndex(int prefabIndex)
    {
        if (prefabIndex == currentPrefabIndex) return;

        HidePrefabIndex();
        child.SetActive(false);

        shown = GameObject.Instantiate(prefabs[prefabIndex], prefabPos, Quaternion.identity/*, parent*/);
    }

    public void HidePrefabIndex()
    {
        if (child != null)
            child.SetActive(true);
        if (shown != null)
            GameObject.DestroyImmediate(shown);
    }

    public void PaintPrefabIndex(int prefabIndex)
    {
        int index = parent.childCount;
        if (child != null)
            index = child.transform.GetSiblingIndex();
        HidePrefabIndex();
        ClearTile();

        child = GameObject.Instantiate(prefabs[prefabIndex], prefabPos, Quaternion.identity, parent);
        child.transform.SetSiblingIndex(index);
        Level.current.grid[layer][coordinate.y][coordinate.x] = prefabIndex;
        currentPrefabIndex = prefabIndex;
    }

    public void ClearTile()
    {
        if (child != null)
            GameObject.DestroyImmediate(child);
    }
}
