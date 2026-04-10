using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AccelerationFromInput : MonoBehaviour
{
    public float _forceCoeff = 0.01f;
    private AudioSource _audioSource;

    private void Start() {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (Input.GetMouseButton(0)){
            _audioSource.volume = 0.2f;
        } else _audioSource.volume = 0f;


        if ((Input.GetMouseButton(0)) && (other.CompareTag("Player")))
        {
            
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb == null) return;
            Vector3 force = _forceCoeff * (other.transform.position - transform.position).normalized;
            force.y = 0;
            rb.AddForce(force, ForceMode.VelocityChange);
        } 
    }
}
