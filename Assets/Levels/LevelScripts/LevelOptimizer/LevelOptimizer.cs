using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelOptimizer : MonoBehaviour
{
    private static LevelOptimizer singlenton;

    [SerializeField] private bool initializeOnStart;
    [SerializeField] private Transform target;
    [SerializeField] private float discreteStep = 0.84f;

    [HideInInspector] public float visibleDistance = 10;
    [HideInInspector] public Vector3 visiblePositionOffset;

    public ObjectOptimizer.OptimizerWithData[] Optimizers;

    private int discretePositionZ;

    public float VisibleDistance
    {
        get => visibleDistance;

        set
        {
            if (visibleDistance != value)
            {
                foreach (ObjectOptimizer.OptimizerWithData data in Optimizers)
                {
                    data.optimizer.SetVisibleDistance(value);
                    OptimizeFor(target.position);
                }

                visibleDistance = value;
            }
        }
    }

    private void Start()
    {
        if (initializeOnStart)
        {
            Initialize();
            OptimizeFor(target.position);
        }
    }

    private void OnEnable()
    {
        if (singlenton != null)
            Debug.LogWarning(singlenton + " is already singlenton.");
        else
            singlenton = this;

        OptimizeFor(target.position);
    }

    private void OnDisable()
    {
        singlenton = null;
    }

    private void FixedUpdate()
    {
        enabled = target != null;
        if (!enabled) return;

        int newDiscretePositionZ = GetDiscretePositionZ(target.position);
        if (newDiscretePositionZ != discretePositionZ)
        {
            OptimizeFor(target.position);
            discretePositionZ = newDiscretePositionZ;
        }
    }

    public static void Initialize()
    {
        foreach (ObjectOptimizer.OptimizerWithData data in singlenton.Optimizers)
        {
            Transform parent = data.objectsParent;
            GameObject[][] objects = new GameObject[parent.childCount / data.width][];
            for (int y = 0; y < parent.childCount / data.width; y++)
            {
                objects[y] = new GameObject[data.width];
                for (int x = 0; x < data.width; x++)
                {
                    objects[y][x] = parent.GetChild(y * data.width + x).gameObject;
                }
            }

            data.optimizer.Initialize(objects, data.startZOffset, data.objectsOffset, singlenton.VisibleDistance);
        }
    }

    public static void ResetObjects()
    {
        foreach (ObjectOptimizer.OptimizerWithData data in singlenton.Optimizers)
        {
            Transform parent = data.objectsParent;
            GameObject[][] objects = new GameObject[parent.childCount / data.width][];
            for (int y = 0; y < parent.childCount / data.width; y++)
            {
                objects[y] = new GameObject[data.width];
                for (int x = 0; x < data.width; x++)
                {
                    objects[y][x] = parent.GetChild(y * data.width + x).gameObject;
                }
            }

            data.optimizer.SetObjects(objects);
        }

    }

    private int GetDiscretePositionZ(Vector3 position)
    {
        return Mathf.RoundToInt(position.z / discreteStep);
    }

    private void OptimizeFor(Vector3 position)
    {
        foreach (ObjectOptimizer.OptimizerWithData data in Optimizers)
        {
            data.optimizer.OptimizeFor(position + visiblePositionOffset);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (target == null)
            return;
        Gizmos.color = Color.blue;
        Vector3 position = new Vector3(transform.position.x, 0, target.position.z) + visiblePositionOffset;
        Vector3 scale = new Vector3(8 * 0.84f, 1, 2 * visibleDistance);
        Gizmos.DrawWireCube(position, scale);
    }
}
