using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectDropper : MonoBehaviour
{
    public static Transform objectParent;
    public static int width = 16;

    private void Awake()
    {
        if (objectParent == null)
        {
            objectParent = GameObject.Find(LevelBuilder.objectParentName).transform;
        }
    }

    public static void Drop(int x, int y)
    {
        for (int i = 0; i < 4; i++)
        {
            /* Activates following:
             *  (2 * x)     (2 * y)
             *  (2 * x + 1) (2 * y)
             *  (2 * x)     (2 * y + 1)
             *  (2 * x + 1) (2 * y + 1)
             */
            Activate((x << 1) + (i & 1), (y << 1) + (i >> 1));
        }
    }

    public static void DisableRow(int y)
    {
        for (int i = 0; i < 2; i++)
        {
            for (int x = 0; x < width; x++)
            {
                SetActive(x, 2 * y + i, false);
            }
        }
    }

    private static void Activate(int x, int y)
    {
        int index = y * width + x;
        GameObject collect = objectParent.GetChild(index).gameObject;
        Rigidbody rb = collect.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
        }
    }

    private static void SetActive(int x, int y, bool active)
    {
        int index = y * width + x;
        GameObject collect = objectParent.GetChild(index).gameObject;
        collect.SetActive(active);
    }
}
