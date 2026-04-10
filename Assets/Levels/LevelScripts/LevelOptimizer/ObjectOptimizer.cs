using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectOptimizer : MonoBehaviour
{
    protected int yOffset;
    protected float objectOffset;
    protected float visibleDistance;

    protected GameObject[][] objects;
    protected bool[] rowsActive;

    protected bool isInitialized = false;

    public bool[] RowsActive { get => rowsActive; }

    public virtual void Initialize(GameObject[][] objects, int yOffset, float objectOffset, float visibleDistance)
    {
        isInitialized = true;
        SetObjects(objects);
        this.yOffset = yOffset;
        this.objectOffset = objectOffset;
        this.visibleDistance = visibleDistance;

        rowsActive = new bool[objects.Length];

        for (int i = 0; i < rowsActive.Length; i++)
        {
            rowsActive[i] = true;
        }
    }

    public void SetVisibleDistance(float visibleDistance)
    {
        this.visibleDistance = visibleDistance;
    }

    public void SetObjects(GameObject[][] objects)
    {
        this.objects = objects;
    }

    public virtual void OptimizeFor(Vector3 position)
    {
        if  (!isInitialized) return;
        for (int i = 0; i < rowsActive.Length; i++)
        {
            float rowPosition = (i + yOffset) * objectOffset;
            float distance = Mathf.Abs(position.z - rowPosition);
            SetRowActive(i, distance <= visibleDistance);
        }
    }

    protected virtual void SetRowActive(int index, bool active)
    {
        if (rowsActive[index] == active) return;

        for (int i = 0; i < objects[index].Length; i++)
        {
            objects[index][i].SetActive(active && objects[index][i].tag != "EmptyTile");
        }

        rowsActive[index] = active;
    }

    [System.Serializable]
    public class OptimizerWithData
    {
        public ObjectOptimizer optimizer;
        public Transform objectsParent;
        public float objectsOffset;
        public int startZOffset;
        public int width;
    }
}


