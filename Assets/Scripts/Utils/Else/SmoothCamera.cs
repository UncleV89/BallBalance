using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmoothCamera : MonoBehaviour
{
    [SerializeField] private Transform _target;
    public float smoothness = 0.5f;
    public Vector3 offset;

    public float x, y;

    private void Awake()
    {
        if (_target == null)
        {
            Debug.LogWarning("Target not set");
        }
        else
        {
            transform.position = _target.position + offset;
            //x = transform.position.x;
        }
    }

    void FixedUpdate()
    {
        enabled = _target != null;
        if (!enabled) return;

        float z = Vector3.Lerp(_target.position + offset, transform.position, smoothness).z;
        transform.position = new Vector3(x, y, z);
    }

    public void SetTarget(Transform target)
    {
        _target = target;
        transform.position = _target.position + offset;
        //x = transform.position.x;
    }
}
