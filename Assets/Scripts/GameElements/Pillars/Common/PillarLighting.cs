using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PillarLighting : MonoBehaviour
{
    public GameObject[] _pillars;
    public GameObject _controller;
    public Color _col;
    public AnimationCurve _colorCurve = AnimationCurve.Linear(0, 0, 5, 1);
    public float _lerp;

    private Material[] _cachedMaterials;

    void Start()
    {
        _pillars = GameObject.FindGameObjectsWithTag("Pillar");
        _cachedMaterials = new Material[_pillars.Length];
        for (int i = 0; i < _pillars.Length; i++)
        {
            MeshRenderer mr = _pillars[i].GetComponent<MeshRenderer>();
            if (mr != null && mr.materials.Length > 1)
            {
                _cachedMaterials[i] = mr.materials[1];
            }
        }
    }

    void Update()
    {
        if (!Input.GetMouseButton(0)) return;

        for (int i = 0; i < _pillars.Length; i++)
        {
            if (_cachedMaterials[i] == null) continue;
            float _distance = Vector3.Distance(_pillars[i].transform.position, _controller.transform.position);
            _cachedMaterials[i].SetColor("_EmissionColor", Color.Lerp(_col, Color.black, _colorCurve.Evaluate(_distance)));
        }
    }
}

