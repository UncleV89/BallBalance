using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PillarAnchor : MonoBehaviour
{
    [SerializeField] private float heightToDisable = -5;

    private void Awake()
    {
        enabled = GetComponent<Pillar>() == null;
    }

    private void Update()
    {
        if (transform.position.y <= heightToDisable)
        {
            gameObject.SetActive(false);
        }
    }
}
