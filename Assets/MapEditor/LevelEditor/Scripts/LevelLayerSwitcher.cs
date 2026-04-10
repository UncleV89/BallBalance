using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelLayerSwitcher : MonoBehaviour
{
    private GameObject[] layers = new GameObject[2];
    private int currentLayer = 0;

    private void Awake()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            layers[i] = transform.GetChild(i).gameObject;
        }

        int index = LevelEditor.CurrentPrefabIndex;
        int layerIndex = LevelEditor.buildComponents[index].layer;
        SelectLayer(layerIndex);
        currentLayer = layerIndex;

        int count = 0;
        foreach (GameObject layer in layers)
        {
            layer.GetComponent<LevelGrid>().layer = count;
            layer.GetComponent<LevelEditorHistory>().layer = count;
            count++;
        }
    }

    private void Update()
    {
        int index = LevelEditor.CurrentPrefabIndex;
        int layerIndex = LevelEditor.buildComponents[index].layer;
        if (currentLayer != layerIndex)
        {
            SelectLayer(layerIndex);
        }
    }

    private void SelectLayer(int index)
    {
        if (index < 0)
        {
            return;
        }
        currentLayer = index;

        layers[1].SetActive(false);
        foreach (MonoBehaviour components in layers[0].GetComponents<MonoBehaviour>())
        {
            components.enabled = index == 0;
        }
        layers[1].SetActive(index == 1);

        //layers[index].GetComponent<LevelGrid>().UpdateGrid();
        LevelGrid.Initialize();
        LevelGrid.UpdateGrid();
    }
}
