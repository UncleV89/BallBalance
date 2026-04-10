using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EditorInput : MonoBehaviour
{
    public enum InputType { None = 0, Primary = 1, Secondary = 2 }

    public static RuntimePlatform platform;
    private static InputType currentState;
    public static bool invertState;
    private static int stateTimer = 0;

    //public static Vector2 screenPosition;
    public static Vector2 screenDelta;
    public static Vector3 worldPosition;
    public static Vector3 worldDelta;

    private static Vector3 lastWorldPos;
    private static Vector3 lastCamPos;

    public static bool zooming;
    public static Vector2[] zoomPositions = new Vector2[2];
    public static int zoomDelta;

    private static Camera cam;
    
    public static InputType CurrentState
    {
        get
        {
            InputType retState = currentState;
            if (invertState)
            {
                if (currentState == InputType.Primary)
                {
                    retState = InputType.Secondary;
                }
                else if (currentState == InputType.Secondary)
                {
                    retState = InputType.Primary;
                }
            }
            return retState;
        }
    }
    private void Awake()
    {
        platform = Application.platform;
        cam = Camera.main;
    }

    private void Update()
    {
        UpdateState();
        UpdateScreenDelta();
        UpdateWorldPosition();
        UpdateWorldDelta();
        UpdateZoom();
    }


    private void UpdateState()
    {
        if (++stateTimer < 0)
        {
            Debug.Log($"stateTimer: { stateTimer }");
            for (int i = 0; i < 1e9; i++) ;
            return;
        }

        InputType lastState = CurrentState;
        if (Input.touchCount == 2 || Input.GetButton("Fire2"))
        {
            currentState = InputType.Secondary;
        }
        else if ((Input.touchCount == 1 && CurrentState != InputType.Secondary)
            || Input.GetButton("Fire1"))
        {
            currentState = InputType.Primary;
        }
        else
        {
            currentState = InputType.None;
        }

        if (lastState == InputType.None && lastState != CurrentState && stateTimer > 0 //)  // for testing on unity remote
            && platform != RuntimePlatform.WindowsEditor)
        {
            stateTimer = -1;
            currentState = lastState;
        }
    }

    private void UpdateScreenDelta()
    {
        screenDelta = Vector2.zero;
        if (CurrentState != InputType.Secondary) return;

        if (platform == RuntimePlatform.WindowsEditor)
        {
            screenDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 100;
        }
        else
        {
            screenDelta = Input.GetTouch(0).deltaPosition;
        }
    }

    private void UpdateWorldPosition()
    {
        lastWorldPos = worldPosition;

        if (platform == RuntimePlatform.WindowsEditor)
        {
            worldPosition = cam.ScreenToWorldPoint(Input.mousePosition);
        }
        else
        {
            Vector2 touchPos = Input.GetTouch(0).position;
            Vector3 position = new Vector3(touchPos.x, touchPos.y, cam.nearClipPlane);
            worldPosition = cam.ScreenToWorldPoint(position);
        }
    }

    void UpdateWorldDelta()
    {
        Vector3 camDelta = cam.transform.position - lastCamPos;
        lastCamPos = cam.transform.position;

        worldDelta = worldPosition - lastWorldPos - camDelta;
    }

    private void UpdateZoom()
    {
        zooming = false;
        zoomDelta = 0;


        // if (platform != RuntimePlatform.WindowsEditor) // for testing on unity remote
        if (platform == RuntimePlatform.WindowsEditor)
        {
            zoomDelta = (int)Input.mouseScrollDelta.y;
            zooming = zoomDelta != 0;
            return;
        }

        if (CurrentState == InputType.Secondary)
        {
            float angle = Vector2.Angle(Input.GetTouch(0).deltaPosition, Input.GetTouch(1).deltaPosition);
            if (Mathf.Abs(angle) > 45)
            {
                zooming = true;
                zoomPositions[0] = Input.GetTouch(0).position;
                zoomPositions[1] = Input.GetTouch(1).position;
            }
        }
        else
        {
            zoomPositions[0] = zoomPositions[1] = Vector2.zero;
        }
    }
}
