using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PillarStatic : Pillar
{
    private new Renderer renderer;

    private bool selected = false;

    private void Awake()
    {
        renderer = GetComponent<Renderer>();
    }

    public bool fullStatic = false; 
    protected override void PillarsMoving()
    {
        //if (_rb.isKinematic)
        //{
        //    Debug.DrawLine(transform.position + Vector3.up * 10, transform.position + Vector3.forward *0.5f+Vector3.up * 10);
        //}
        if (_rb.isKinematic) return;

        Vector3 pos = transform.position;
        Vector3 force = Vector3.zero;
        if (_startPos != pos)
        {
            force = (_startPos - pos) * _speed;
        }

        if (fullStatic && renderer.enabled && Vector3.Distance(_startPos, pos) < 0.01)
        {
            _rb.isKinematic = true;
        }

        if (force.sqrMagnitude > 1e-1)
        {
            _rb.AddForce(force * Time.fixedDeltaTime * 50);
        }
    }
}
