using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScaler : MonoBehaviour
{
    [HideInInspector] public float scale = 1;

    [SerializeField] float maxCamSize = 50;
    float minCamSize = 5;

    [SerializeField] LevelOptimizer[] optimizers;

    Camera cam;

    float startOffset;
    float startCamSize;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Start()
    { 
        startCamSize = Level.current.width * LevelGrid.PillarsOffset / Screen.width * Screen.height * 0.5f;
        cam.orthographicSize = startCamSize;
        minCamSize = startCamSize;
    }

    private void Update()
    {
        foreach (LevelOptimizer optimizer in optimizers)
        {
            if (optimizer.gameObject.activeSelf)
            {
                optimizer.VisibleDistance = cam.orthographicSize + 1;
            }
        }
    }

    public void SetTouchesOffset(Vector2 touchPos1, Vector2 touchPos2)
    {
        scale = cam.orthographicSize / startCamSize;
        touchPos1 *= scale;
        touchPos2 *= scale;
        if (startOffset == 0)
        {
            startOffset = Vector2.Distance(touchPos1, touchPos2);
        }
        else
        {
            float newOffset = Vector2.Distance(touchPos1, touchPos2);
            float scale = startOffset / newOffset;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize * scale, minCamSize, maxCamSize);
        }
    }

    public void ResetTouchesOffset()
    {
        startOffset = 0;
    }
    

    public void Zoom(int delta)
    {
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - delta, minCamSize, maxCamSize);
    }
        
    public void ZoomIn()
    {
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - 1, minCamSize, maxCamSize);
    }

    public void ZoomOut()
    {
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize + 1, minCamSize, maxCamSize);
    }
}
