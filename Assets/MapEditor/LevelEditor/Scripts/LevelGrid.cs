using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelGrid : MonoBehaviour
{
    private static LevelGrid singlenton;

    //[SerializeField] public int setLayer;
    public int layer;

    private CameraSwiper camSwiper;
    private CameraScaler camScaler;

    public float pillarsOffset;
    public float prefabHeight;
    public Vector2Int mapOffset;

    private bool swipingVertical;
    private bool swipingHorizontal;
    private bool blocked;

    public float holdtimeToPick = 0.5f;
    private float holdtime;

    private bool paintingRect;
    private Vector2Int startRect;
    private Vector2Int endRect;

    private Tile[][] tileGrid;

    public static Tile[][] TileGrid
    { get => singlenton.tileGrid; set => singlenton.tileGrid = value; }

    public static int Layer
    { get => singlenton.layer; /*set => singlenton.layer = value;*/ }

    public static float PillarsOffset
    { get => singlenton.pillarsOffset; set => singlenton.pillarsOffset = value; }

    public static float PrefabHeight
    { get => singlenton.prefabHeight; set => singlenton.prefabHeight = value; }

    public static Vector2Int MapOffset
    { get => singlenton.mapOffset; set => singlenton.mapOffset = value; }
    
    public static void Initialize()
    {
        singlenton.camSwiper = Camera.main.GetComponent<CameraSwiper>();
        singlenton.camScaler = Camera.main.GetComponent<CameraScaler>();

        Tile.Initialize();
    }

    private void OnEnable()
    {
        if (singlenton != null)
            Debug.LogWarning(singlenton + " is already singlenton.");
        else
            singlenton = this;
    }

    private void OnDisable()
    {
        singlenton = null;
    }

    private void Start()
    {
        Level found = SaveManagerEditor.savedLevels.Find(level => level.name == LevelBuilder.tepmName);
        if (found != null)
        {
            int index = SaveManagerEditor.savedLevels.IndexOf(found);
            UIManager.LoadLevelToEditor(index);
        }
    }

    void Update()
    {
        if (TileGrid.Length != Level.current.height * (1 + Layer))
        {
            UpdateGrid();
        }

        if (paintingRect || EditorInput.CurrentState == EditorInput.InputType.Secondary)
        {
            HideRect(startRect, endRect);
        }
        
        if (EditorInput.CurrentState == EditorInput.InputType.None &&
            (paintingRect || swipingVertical || blocked || swipingHorizontal))
        {
            OnButtonsRealesed();
        }

        if (blocked) return;        

        if (EditorInput.zooming)
        {
            camScaler.SetTouchesOffset(EditorInput.zoomPositions[0], EditorInput.zoomPositions[1]);
            camScaler.Zoom(EditorInput.zoomDelta);
            swipingVertical = swipingHorizontal = true;
            return;
        }
        camScaler.ResetTouchesOffset();
 
        if (EditorInput.CurrentState == EditorInput.InputType.Primary)
        {
            if ((IsPointerOverUIObject(0) || IsPointerOverUIObject(-1)) && !paintingRect)
            {
                blocked = true;
                return;
            }

            if (startRect == endRect)
            {
                holdtime += Time.deltaTime;
                if (holdtime > holdtimeToPick)
                {
                    int x = startRect.x;
                    int y = startRect.y;
                    LevelEditor.ChoosePrefabIndex(TileGrid[y][x].GetCurrentPrefabIndex());

                    holdtime = 0;
                    HideRect(startRect, endRect);
                    paintingRect = false;
                    blocked = true;
                    return;
                }
            }
            else
            {
                holdtime = 0;
                camSwiper.Follow(EditorInput.worldPosition);
            }

            Vector2Int currentPos = WorldPointToMapCell(EditorInput.worldPosition);

            if ((0 <= currentPos.y && currentPos.y < Level.current.height * (1 + Layer)) &&
                (0 <= currentPos.x && currentPos.x < Level.current.width * (1 + Layer)) || paintingRect)
            {
                int x = Mathf.Clamp(currentPos.x, 0, Level.current.width * (1 + Layer) - 1);
                int y = Mathf.Clamp(currentPos.y, 0, Level.current.height * (1 + Layer) - 1);
                if (!paintingRect)
                {
                    startRect = new Vector2Int(x, y);
                    int gridIndex = Level.current.grid[Layer][y][x];
                    LevelEditor.zeroPrefabIndex = gridIndex == LevelEditor.CurrentPrefabIndex;

                    paintingRect = true;
                }
                endRect = new Vector2Int(x, y);
                ShowRect(startRect, endRect);
            }
        }
        
        if (EditorInput.CurrentState == EditorInput.InputType.Secondary)
        {
            Vector3 inputVec = EditorInput.screenDelta;
            float x = inputVec.x;
            float y = inputVec.y;

            if (Mathf.Abs(y) > Mathf.Abs(x))
            {
                camSwiper.Swipe(EditorInput.worldDelta);
                swipingVertical = true;

                HideRect(startRect, endRect);
                paintingRect = false;
            }
            else if (!swipingHorizontal && Mathf.Abs(x) > 0.1f * Screen.height)
            {
                if (x < 0)
                {
                    LevelEditorHistory.UndoStep();
                }
                else
                {
                    LevelEditor.SwitchPrefabIndex();
                }
                swipingHorizontal = true;
            }
            return;
        }

        // add rows
        for (int i = 0; i < Level.current.width * (1 + Layer); i++)
        {
            if (Level.current.grid[Layer][Level.current.height * (1 + Layer) - 1][i] > 0)
            {
                Level.current.AddRows();
                LevelEditorHistory.MutateLastStep();
                break;
            }
        }
    }

    void OnButtonsRealesed()
    {
        if (paintingRect)
        {
            PaintRect(startRect, endRect);
            LevelEditorHistory.NewStep();
            LevelOptimizer.ResetObjects();
        }

        LevelEditor.zeroPrefabIndex = false;
        
        paintingRect = false;
        swipingVertical = false;
        blocked = false;
        swipingHorizontal = false;

        holdtime = 0;
    }

    // Rect
    void PaintRect(Vector2Int coor1, Vector2Int coor2)
    {
        int xs = (int)Mathf.Min(coor1.x, coor2.x);
        int xe = (int)Mathf.Max(coor1.x, coor2.x);
        int ys = (int)Mathf.Min(coor1.y, coor2.y);
        int ye = (int)Mathf.Max(coor1.y, coor2.y);

        for (int y = ys; y <= ye; y++)
        {
            for (int x = xs; x <= xe; x++)
            {
                if ((0 <= y && y < Level.current.height * (1 + Layer)) && (0 <= x && x < Level.current.width * (1 + Layer)))
                {
                    TileGrid[y][x].PaintPrefabIndex(LevelEditor.CurrentPrefabIndex);
                }
            }
        }
    }

    void ShowRect(Vector2Int coor1, Vector2Int coor2)
    {
        int xs = (int)Mathf.Min(coor1.x, coor2.x);
        int xe = (int)Mathf.Max(coor1.x, coor2.x);
        int ys = (int)Mathf.Min(coor1.y, coor2.y);
        int ye = (int)Mathf.Max(coor1.y, coor2.y);

        for (int y = ys; y <= ye; y++)
        {
            for (int x = xs; x <= xe; x++)
            {
                if ((0 <= y && y < Level.current.height * (1 + Layer)) && (0 <= x && x < Level.current.width * (1 + Layer)))
                {
                    TileGrid[y][x].ShowPrefabIndex(LevelEditor.CurrentPrefabIndex);
                }
            }
        }
    }

    void HideRect(Vector2Int coor1, Vector2Int coor2)
    {
        int xs = (int)Mathf.Min(coor1.x, coor2.x);
        int xe = (int)Mathf.Max(coor1.x, coor2.x);
        int ys = (int)Mathf.Min(coor1.y, coor2.y);
        int ye = (int)Mathf.Max(coor1.y, coor2.y);

        for (int y = ys; y <= ye; y++)
        {
            for (int x = xs; x <= xe; x++)
            {
                if ((0 <= y && y < Level.current.height * (1 + Layer)) && (0 <= x && x < Level.current.width * (1 + Layer)))
                {
                    TileGrid[y][x].HidePrefabIndex();
                }
            }
        }
    }

    //When Touching UI
    private bool IsPointerOverUIObject(int touchIndex = 0)
    {
        PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);

        if (Input.touchCount > 0 && touchIndex >= 0)
        {
            eventDataCurrentPosition.position = Input.GetTouch(touchIndex).position;
        }
        else 
        {
            eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        }
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0;
    }

    public Vector2Int WorldPointToMapCell(Vector3 position)
    {
        int x = Mathf.RoundToInt((position.x + 0.5f) / PillarsOffset - 0.5f * Layer);
        int y = Mathf.RoundToInt(position.z / PillarsOffset - 0.5f * Layer);
        return new Vector2Int(x, y) - MapOffset;
    }


    public static void ClearGrid()
    {
        if (TileGrid == null)
            return;

        for (int y = 0; y < TileGrid.Length; y++)
        {
            if (TileGrid[y] == null)
            {
                break;
            }

            for (int x = 0; x < TileGrid[y].Length; x++)
            {
                TileGrid[y][x].ClearTile();
            }
        }
        TileGrid = null;
    }

    public static void UpdateGrid()
    {
        ClearGrid();

        /*Tile[][] tileGrid = singlenton.tileGrid;
        int layer = singlenton.layer;
        Transform transform = singlenton.transform;
        float pillarsOffset = singlenton.pillarsOffset;
        Vector2Int mapOffset = singlenton.mapOffset;
        float prefabHeight = singlenton.prefabHeight;
        */
        
        TileGrid = new Tile[Level.current.height * (1 + Layer)][];
        for (int y = 0; y < Level.current.height * (1 + Layer); y++)
        {
            TileGrid[y] = new Tile[Level.current.width * (1 + Layer)];
            for (int x = 0; x < Level.current.width * (1 + Layer); x++)
            {
                float xOffset = PillarsOffset * (x + MapOffset.x - 0.5f);
                float yOffset = PillarsOffset * (y + MapOffset.y + 0.5f * Layer);
                Vector3 pos = singlenton.transform.position + new Vector3(xOffset, PrefabHeight, yOffset);
                TileGrid[y][x] = new Tile(new Vector2Int(x, y), pos, Layer, singlenton.transform);
            }
        }
        
        LevelOptimizer.Initialize();
    }


}
