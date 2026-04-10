using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PillarSlowFalling : Pillar
{
    [SerializeField] private float fallingScale = 0.5f;

    protected override void PillarsMoving()
    {
        Vector3 pos = transform.position;
        Vector3 force = Vector3.zero;
        if ((Input.GetMouseButton(0)) && (_distance <= 2.5f))
        {
            Vector3 _curvePos = new Vector3(pos.x, _curve.Evaluate(_distance), pos.z);
            force = (_curvePos - pos) * _speed;
        }
        else if (_startPos != pos)
        {
            force = (_startPos - pos) * _speed;
        }

        if (force.sqrMagnitude > 1e-1)
        {
            float scale = force.y < 0 ? fallingScale : 1;
            _rb.AddForce(force * Time.fixedDeltaTime * 50 * scale);
        }
    }

}
