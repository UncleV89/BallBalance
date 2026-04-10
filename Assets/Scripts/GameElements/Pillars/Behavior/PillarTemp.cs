using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PillarTemp : MonoBehaviour
{
    public LayerMask playerMask;
    public float timeToDeath = 3;

    private void OnTriggerEnter(Collider other)
    {
        if (playerMask == (playerMask | (1 << other.gameObject.layer)))
        {
            //DestroyPillar();
            Invoke("DestroyPillar", timeToDeath);
        }
    }

    private void DestroyPillar()
    {
        Destroy(GetComponent<Pillar>());
        Destroy(this);
    }
}
