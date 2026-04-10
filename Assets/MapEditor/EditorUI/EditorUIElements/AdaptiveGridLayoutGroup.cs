using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class AdaptiveGridLayoutGroup : MonoBehaviour
{
    public float yOffset;
    public int rowSize;

    private RectTransform rectTransform;
    private int lastChildCount;
    private int lastRowCount;

    private void Awake()
    {
        rectTransform = transform as RectTransform;
    }

    private void Start()
    {
        UpdateLastValues();
    }

    private void Update()
    {
        Adapt();
    }

    private void OnGUI()
    {
        Adapt();
    }


    private void Adapt()
    {
        if (lastChildCount == transform.childCount)
        {
            return;
        }

        int childOffsetY = (transform.childCount + rowSize - 1) / rowSize - lastRowCount;
        rectTransform.sizeDelta += new Vector2(0, childOffsetY * yOffset);

        UpdateLastValues();
    }

    private void UpdateLastValues()
    {
        lastChildCount = transform.childCount;
        lastRowCount = (lastChildCount + rowSize - 1) / rowSize;
    }
}
