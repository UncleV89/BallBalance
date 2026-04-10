using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LevelOptimizerSettings))]
public class PillarLifter : MonoBehaviour
{
    private static PillarLifter singlenton;

    public Transform pillarsParent;
    
    [HideInInspector] public float checkRadiousOffset = 1;
    [HideInInspector] public float ellipsRadious = 5;
    [HideInInspector] public Vector2 ellipsShape = new Vector2(0.75f, 1);
    [HideInInspector] public Vector2 ellipsOffset = new Vector2(0, 1);
    [HideInInspector] public float forwardCoefficient = 0.5f;

    [SerializeField] Transform target;
    [SerializeField] private float heightOutRadious = -1;
    [SerializeField] private int width = 8;
    [SerializeField] private ObjectOptimizerPlayer pillarOptimizer;
    private bool isTargetAlive = true;

    private Pillar[][] pillars;
    private bool[][] pillarsActive;
    private int[] pillarCount;

    private Vector3 lastTargetPos;
    private int rowIndex = -1;

    private void Awake()
    {
        if (singlenton != null)
        {
            Debug.LogWarning(singlenton + " is already singlenton.");
        }
        else
        {
            singlenton = this;
        }
    }
    
    private void FixedUpdate()
    {
        if (target != null)
        {
            lastTargetPos = target.position;
        }
        else
        {
            if (isTargetAlive)
            {
                isTargetAlive = false;
                for (int i = pillarOptimizer.FirstInactive - 1; i < pillarsActive.Length; i++)
                {
                    CalculateRowHeight(i, lastTargetPos);
                }
            }
            ellipsRadious -= Time.fixedDeltaTime;

            CalculatePillarsHeight(lastTargetPos);
        }
    }

    public static void CalculateTheRow(int index)
    {
        if (singlenton == null) return;

        singlenton.CalculateRowHeight(index, singlenton.target.position);
    }

    public void Initialize()
    {
        pillarCount = new int[pillarsParent.childCount / width - 1];
        pillars = new Pillar[pillarsParent.childCount / width - 1][];
        pillarsActive = new bool[pillarsParent.childCount / width - 1][];
        for (int y = 0; y < pillarsParent.childCount / width - 1; y++)
        {
            pillarCount[y] = (1 << 8) - 1;
            pillars[y] = new Pillar[width];
            pillarsActive[y] = new bool[width];
            for (int x = 0; x < width; x++)
            {
                pillars[y][x] = pillarsParent.GetChild(y * width + x).GetComponent<Pillar>();
                pillarsActive[y][x] = false;
            }
        }
    }

    private void CalculatePillarsHeight(Vector3 targetPos)
    {
        int i = 0;
        
        for (; !pillarOptimizer.RowsActive[i] && i < pillars.Length; i++) ;

        rowIndex++;
        if (rowIndex >= pillarOptimizer.FirstInactive) rowIndex = i;
        //for (; pillarOptimizer.RowsActive[i] && i < pillars.Length; i++)
        if (pillarOptimizer.RowsActive[rowIndex] && rowIndex < pillarOptimizer.FirstInactive - 1)
        {
            if (pillarCount[rowIndex] == 0)
            {
                pillarOptimizer.RowsActive[rowIndex] = false;
            }
            CalculateRowHeight(rowIndex, targetPos);
        }
    }
    
    private void CalculateRowHeight(int i, Vector3 targetPos)
    {
        for (int x = 0; x < width; x++)
        {
            CalculatePillarHeight(new Vector2Int(x, i), targetPos);
        }
    }

    private void CalculatePillarHeight(Vector2Int coordinate, Vector3 targetPos)
    {
        int x = coordinate.x, y = coordinate.y;

        if (pillars == null) return;
        
        if (pillars[y][x] == null)
        {
            pillarCount[y] &= ~(1 << x); 
            return;
        }

        Pillar pillar = pillars[y][x];
        bool pillarActive = pillarsActive[y][x];

        Vector3 pillarPosition = pillar.transform.position;
        Vector3 offset = pillarPosition - targetPos;
        float posX = (offset.x - ellipsOffset.x) / ellipsShape.x;
        float posZ = (offset.z - ellipsOffset.y) / ellipsShape.y;
        float distance = Mathf.Sqrt(posX * posX + posZ * posZ);
        bool inRadious = distance <= ellipsRadious;

        /*if (distance < ellipsRadious - checkRadiousOffset)
        {
            return;
        }*/

        float height;
        bool forward = offset.z > forwardCoefficient * offset.x * offset.x;
        forward &= target != null;
        // Other realization of checkong forward
        /*
         *  bool forward = Vector2.Angle(new Vector2(offset.x, offset.z), Vector2.up) < 45;
         *  bool forward = offset.z > 0;
         */

        if (!inRadious && !forward) 
        {
            Rigidbody rb = pillar.GetComponent<Rigidbody>();
            Destroy(pillar);
            rb.useGravity = true;
            rb.linearDamping = 1f;
        }
        else
        {
            if (inRadious || (forward && pillarActive))
            {
                height = pillarPosition.y;
            }
            else
            {
                height = heightOutRadious;
            }

            pillar.enabled = inRadious || (forward && pillarActive);            
            pillar.transform.position = new Vector3(pillarPosition.x, height, pillarPosition.z);
        }


        if (!(forward && pillarActive))
        {
            pillarsActive[y][x] = inRadious;
        }

        if (!pillarActive && pillarsActive[y][x])
        {
            CollectDropper.Drop(x, y);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Draw check border
        Gizmos.color = new Color(0, 0, 0.5f);
        Vector3 lastPos = lastTargetPos;
        for (float angle = -1.5f; angle <= 0.51f; angle += 0.01f)
        {
            float x = ((ellipsRadious - checkRadiousOffset) * Mathf.Cos(angle * Mathf.PI) * ellipsShape.x + ellipsOffset.x);
            float z = ((ellipsRadious - checkRadiousOffset) * Mathf.Sin(angle * Mathf.PI) * ellipsShape.y + ellipsOffset.y);
            Vector3 newPos = lastTargetPos + new Vector3(x, 0, z);
            Gizmos.DrawLine(lastPos, newPos);
            lastPos = newPos;
        }

        // Draw ellips radious
        Gizmos.color = new Color(0,0,1);
        for (float angle = -1.5f; angle <= 0.51f; angle += 0.01f)
        {
            float x = (ellipsRadious * Mathf.Cos(angle * Mathf.PI) * ellipsShape.x + ellipsOffset.x);
            float z = (ellipsRadious * Mathf.Sin(angle * Mathf.PI) * ellipsShape.y + ellipsOffset.y);
            Vector3 newPos = lastTargetPos + new Vector3(x, 0, z);
            Gizmos.DrawLine(lastPos, newPos);
            lastPos = newPos;
        }
        
        // Draw forward checking parabola
        Gizmos.color = new Color(0.5f, 0.5f, 1f);
        Vector3[] lastPoss = new Vector3[2];
        lastPoss[0] = lastPoss[1] = lastPos;
        for (float x = 0; x <= 10; x += 0.05f)
        {
            Vector3[] newPoss = new Vector3[2];
            newPoss[0] = lastTargetPos + new Vector3(x, 0, forwardCoefficient * x * x);
            newPoss[1] = lastTargetPos + new Vector3(-x, 0, forwardCoefficient * x * x);
            Gizmos.DrawLine(lastPoss[0], newPoss[0]);
            Gizmos.DrawLine(lastPoss[1], newPoss[1]);
            lastPoss[0] = newPoss[0];
            lastPoss[1] = newPoss[1];
        }
    }
}
