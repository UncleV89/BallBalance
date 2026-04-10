using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwiper : MonoBehaviour
{
    [SerializeField] float colorSmooth = 0.5f;
    [SerializeField] Color colorReady;
    [SerializeField] Color colorNotReady;
    
    [SerializeField] float followSpeed = 1;
    [SerializeField] Vector2 reductionSpeed = new Vector2(1, 1);

    [Range(0,1)]
    [SerializeField] float drag = 0.1f;
    Vector3 velocity;
       
    [SerializeField] float smooth = 0.5f;
    Vector3 lastCamPos;

    [SerializeField] float speedToPaint = 0.2f;
    [HideInInspector] public bool swiping;

    Camera cam;
    CameraScaler camScaler;

    float maxZ;
    float minZ = 0;

    private Vector2 lastSwipePosition = Vector2.zero;

    public bool Swiping { get => swiping; }

    private void Awake()
    {
        camScaler = GetComponent<CameraScaler>();
        cam = GetComponent<Camera>();
    }

    private void Start ()
    { 
        minZ = LevelGrid.PillarsOffset * LevelGrid.MapOffset.y / 2;
    }

    private void FixedUpdate()
    {
        // physic moving
        if (EditorInput.CurrentState == EditorInput.InputType.None)
        {
            transform.position += velocity * Time.fixedDeltaTime;
        }
        velocity *= (1-drag);

        // clamped position
        maxZ = (LevelGrid.PillarsOffset * Level.current.height + 
            LevelGrid.PillarsOffset * (int)(LevelGrid.MapOffset.y / 2)) * (1 + LevelGrid.Layer);
        float z = 0;
        if (transform.position.z > maxZ)
        {
            z = (transform.position.z - maxZ);
        }
        else if (transform.position.z < minZ)
        {
            z = (transform.position.z - minZ);
        }
        transform.position -= new Vector3(0, 0, z  *reductionSpeed.y) * Time.deltaTime;

        // smooth bg
        swiping = velocity.magnitude > speedToPaint;
        if (swiping)
        {
            cam.backgroundColor = Color.Lerp(colorNotReady, cam.backgroundColor, colorSmooth);
        }
        else
        {
            cam.backgroundColor = Color.Lerp(colorReady, cam.backgroundColor, colorSmooth); 
        }

        // smooth moving
        if (EditorInput.CurrentState == EditorInput.InputType.None)
        {
            transform.position = Vector3.Lerp(transform.position, lastCamPos, smooth);
        }
        lastCamPos = transform.position;
    }
    
    public void Swipe(Vector3 offset)
    {
        velocity = new Vector3(0, 0, -offset.z / Time.deltaTime);
        transform.position -= new Vector3(0, 0, offset.z);
    }

    public void Follow(Vector3 worldPos)
    {
        float offset = worldPos.z - transform.position.z - cam.orthographicSize / 8;
        float sign = Mathf.Sign(offset);
        float abs = Mathf.Exp(Mathf.Abs(offset) / cam.orthographicSize + 1.5f) - 8;
        if (offset < -5 * cam.orthographicSize / 8 || offset > 5 * cam.orthographicSize / 8)
        {
            velocity = Vector3.forward * sign * abs * followSpeed;
            transform.position += velocity * Time.deltaTime;
        }
    }
}
