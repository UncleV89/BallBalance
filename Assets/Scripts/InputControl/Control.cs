using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyGame;

// Attached to Camera
public class Control : MonoBehaviour
{
    public static GameObject controller;
    [SerializeField] private GameObject _touchObj;
    [SerializeField] private float _zOffset;
    [SerializeField] private float _yOffsetUp;
    [SerializeField] private float _yOffsetDown;
    [SerializeField] private Transform _ballPointFocus;

    private Camera cam;
    private Vector3 _touchPlaneNormal;

    public static bool IsOn { get; set; } = true;

    void OnEnable()
    {
        Actions.OnLevelFailed += OnLevelFailHandler;
        Actions.OnLevelWon += OnLevelWonHandler;
    }

    void OnDisable()
    {
        Actions.OnLevelFailed -= OnLevelFailHandler;
        Actions.OnLevelWon -= OnLevelWonHandler;
    }

    private void Awake()
    {
        // This will work faster if its necessary instead FindWithTag for each pillar
        if (controller == null)
            controller = _touchObj;

        cam = Camera.main;

        if (_ballPointFocus == null)
        {
            Debug.LogError("Ball point is not set");
        }
        _touchPlaneNormal = transform.position - _ballPointFocus.position;
    }

    void Update()
    {
        if (!IsOn) return;

        Plane touchPlane = new Plane(_touchPlaneNormal, _ballPointFocus.position);
        Plane planeUp = new Plane(Vector3.up, _ballPointFocus.position + Vector3.up * _yOffsetUp);
        Plane planeDown = new Plane(Vector3.up, _ballPointFocus.position - Vector3.up * _yOffsetDown);
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        float distToTouchPlane;

        if(touchPlane.Raycast(ray, out distToTouchPlane))
        {
            //Vector3 clickPos = _ray.GetPoint(_distToPlane);
            Vector3 clickPos = new Vector3(ray.GetPoint(distToTouchPlane).x, ray.GetPoint(distToTouchPlane).y, ray.GetPoint(distToTouchPlane).z);
            float distToPlane;
            //Debug.Log("BP: " + _ballPointFocus.position + " CP: " + clickPos);
            if ((clickPos.y > _ballPointFocus.position.y + _yOffsetUp) && (planeUp.Raycast(ray, out distToPlane)))
            {
                clickPos = new Vector3(ray.GetPoint(distToPlane).x, ray.GetPoint(distToPlane).y, ray.GetPoint(distToPlane).z);
            }
            else 
            if ((clickPos.y < _ballPointFocus.position.y - _yOffsetDown) && (planeDown.Raycast(ray, out distToPlane)))
            {
                clickPos = new Vector3(ray.GetPoint(distToPlane).x, ray.GetPoint(distToPlane).y, ray.GetPoint(distToPlane).z);
            }
            Vector3 projection = new Vector3(clickPos.x, 0, clickPos.z + _zOffset);
            _touchObj.transform.position = projection;
        }
    }
    public void OnLevelWonHandler()
    {
        IsOn = false;
    }

    public void OnLevelFailHandler()
    {
        IsOn = false;
    }
}
