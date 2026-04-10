using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Randomizer : MonoBehaviour
{
    [Header("Случайное смещение по Y")]
    [SerializeField] private bool _randomizeYPosition = true;
    public float Ypos = 0.1f;

    [Header("Случайный поворот (кратный 90°)")]
    [SerializeField] private bool _randomizeRotation = true;

    public void Start()
    {
        if (_randomizeYPosition)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + Random.Range(-Ypos, Ypos), transform.position.z);
        }

        if (_randomizeRotation)
        {
            float randomY = Mathf.Round(Random.Range(0f, 360f) / 90f) * 90f;
            transform.eulerAngles = new Vector3(0, randomY, 0);
        }

        Destroy(this);
    }
}
