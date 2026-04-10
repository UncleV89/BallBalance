using System.Collections;
using System.Collections.Generic;
using UnityEngine;

abstract public class _Collect : MonoBehaviour
{
    public static int score;

    public LayerMask playerMask = 1 << 9;
    public float heightToDisable = -5;
    private float heightToDisableCollider = 2;
    /*public GameObject ---;*/

    new Collider collider;

    private void Awake()
    {
        collider = GetComponent<Collider>();
    }

    private void Update()
    {
        if (transform.position.y <= heightToDisable)
        {
            gameObject.SetActive(false);
        }

        if (transform.position.y <= heightToDisableCollider)
        {
            collider.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playerMask == (playerMask | (1 << other.gameObject.layer)))
        {
            //Instantiate(---, transform.position, transform.rotation);
            OnCollectAction();
            gameObject.SetActive(false);
        }  
    }

    abstract public void OnCollectAction();
}
