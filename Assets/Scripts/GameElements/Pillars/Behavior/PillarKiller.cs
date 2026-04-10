using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyGame;

public class PillarKiller : MonoBehaviour
{
    public LayerMask playerMask;

    private void OnTriggerEnter(Collider other)
    {
        //if (playerMask == (playerMask | (1 << other.gameObject.layer)))
        //{
        //    Destroy(other.gameObject);
        //}
        Actions.OnDeath?.Invoke();
    }
}
