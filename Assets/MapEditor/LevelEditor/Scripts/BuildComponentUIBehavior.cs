using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuildComponentUIBehavior : MonoBehaviour
{
    private static List<BuildComponentUIBehavior> behaviors = new List<BuildComponentUIBehavior>();

    public BuildComponent component;
    public WindowGrid windowGrid;

    private Image image;
    
    public void Initialize(BuildComponent component)
    {
        for (int i = 0; i < behaviors.Count; i++)
        {
            if (behaviors[i] == null)
            {
                behaviors.RemoveAt(i--);
            }
        }

        this.component = component;
        behaviors.Add(this);
        image = GetComponent<Image>();
    }

    public void SendIndexToLevelEditor()
    {
        LevelEditor.CurrentPrefabIndex = component.index;
        windowGrid.currentPrefab = this;
        windowGrid.CurrentPrefabIndex = component.index;
        windowGrid.SelectWindowGrid();
        SelectTile();
    }

    public void SelectTile()
    {
        foreach (BuildComponentUIBehavior behavior in behaviors)
        {
            behavior.image.sprite = windowGrid.unselectedTile;
        }
        image.sprite = windowGrid.selectedTile;
    }
}
