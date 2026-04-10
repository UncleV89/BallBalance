using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame
{
    public class FinishBox : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && (!other.isTrigger))
            {
                Actions.OnLevelWon?.Invoke();
                Handheld.Vibrate();
                //gameObject.SetActive(false);
                //other.enabled = false;
            }
        }
    }
}