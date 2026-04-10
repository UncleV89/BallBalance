using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PillarElevated : MonoBehaviour
{
    [SerializeField] float _yValue = 0;

    private void Start()
    {
        Pillar p = GetComponent<Pillar>();
        if (p == null)
        {
            Vector3 pos = transform.position;
            pos.y = _yValue;
            transform.position = pos;
        }
        else p.SetYPosition(_yValue);
    }
}
