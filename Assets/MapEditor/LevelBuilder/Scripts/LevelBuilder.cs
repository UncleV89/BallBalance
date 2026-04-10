using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelBuilder : MonoBehaviour
{
    private static LevelBuilder singlenton;

    public const string tepmName = "tempLevel";
    public const string objectParentName = "ObjectParent";

    public int baseSceneIndex;
    public bool playOnStart = false;
    public ObjectOptimizer.OptimizerWithData[] optimizersWithData;
    
    public LevelBuildBundle buildBundle;
    private BuildComponent[] buildComponents;

    [Tooltip("Right click on .lvl file in assets -> Copy Path")]
    public string levelFilePath;
    public static string levelName;

    public Vector2 offset = new Vector2(0.84f, 0.84f);
    public float maxHeight = 20;
    public float minHeight = 15;
    public static Transform parent;
    public static Vector2Int mapSize;

    private void Awake()
    {
        if (singlenton != null)
            Debug.LogWarning(singlenton + " is already singlenton.");
        else
            singlenton = this;

        parent = transform;
        if (transform.parent == null)
        {
            DontDestroyOnLoad(gameObject);
        }

        LevelBuildBundle.current = buildBundle;
    }

    private void Start()
    {
        if (playOnStart)
        {
            if (transform.childCount == 0)
            {
                Debug.LogWarning("You probably forgot to create a level!");
                return;
            }

            InitializeLevelOptimizer(GameObject.Find(objectParentName).transform);
            InitializePillarLifter();
        }
    }

    [ContextMenu("Build level")]
    public void BuildFromFile()
    {
        buildComponents = buildBundle.buildComponents;
        Level level = SaveManagerEditor.LoadFromFile(levelFilePath.Replace("AssetsAssets", "Assets"));
        if (level == null)
        {
            Debug.LogError("Can't find " + levelFilePath);
            return;
        }
        BuildLevel(level, true);
    }

    private void BuildForPlay()
    {
        Clear();

        buildComponents = buildBundle.buildComponents;
        LevelBuildBundle.current = buildBundle;

        List<Level> levels = SaveManagerEditor.Load();
        if (levels == null)
        {
            Debug.Log("No levels yet");
            return;
        }

        Level found = levels.Find(level => level.name == levelName);
        if (found == null)
        {
            Debug.Log("Level with name " + levelName + " not found.");
            return;
        }

        Transform objectParent;
        BuildLevel(found, out objectParent, false);

        InitializeLevelOptimizer(objectParent);
        InitializePillarLifter();
    }

    public void BuildForPlay(Level level)
    {
        Clear();

        buildComponents = buildBundle.buildComponents;
        LevelBuildBundle.current = buildBundle;

        Transform objectParent;
        BuildLevel(level, out objectParent, false);

        InitializeLevelOptimizer(objectParent);
        InitializePillarLifter();
    }

    [ContextMenu("Clear level")]
    public void Clear()
    {
        while (transform.childCount > 0)
            DestroyImmediate(transform.GetChild(0).gameObject);
    }

    public static void PlayFromLevelEditor()
    {
        SceneManager.LoadScene(singlenton.baseSceneIndex);

        levelName = Level.current.name = tepmName;        
        SaveManagerEditor.Save();
        singlenton.Invoke("BuildForPlay", 0.1f);
    }

    // LoadLevel not used anymore
    public static void PlayFromMenu(string name)
    {
        SceneManager.LoadScene(singlenton.baseSceneIndex);
        levelName = name;
        singlenton.Invoke("BuildForPlay", 0.1f);
    }

    private void BuildLevel(Level example, bool rendererState)
    {
        Transform nothing;
        BuildLevel(example, out nothing, rendererState);
    }
    private void BuildLevel(Level example, out Transform objectParent, bool rendererState)
    {
        mapSize = new Vector2Int(example.width, example.height);

        BuildPillars(example, rendererState);
        BuildObjectsExcludePillars(example, out objectParent);
    }

    private void BuildPillars(Level example, bool rendererState)
    {
        for (int y = 0; y < example.height; y++)
        {
            for (int x = 0; x < example.width; x++)
            {
                Vector3 position = new Vector3(x * offset.x, 0, y * offset.y);
                GameObject prefab = buildComponents[example.grid[0][y][x]].prefabPlayable;
                GameObject pillar = Instantiate(prefab, position, Quaternion.identity, transform);

                Renderer renderer = pillar.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.enabled = rendererState;
                }
            }
        }
    }

    private void BuildObjectsExcludePillars(Level example, out Transform objectParent)
    {
        GameObject objParent = new GameObject();
        objParent.name = objectParentName;
        CollectDropper.objectParent = objectParent = objParent.transform;
        for (int y = 0; y < 2 * example.height; y++)
        {
            for (int x = 0; x < 2 * example.width; x++)
            {
                float xPos = (x - 0.5f) * offset.x * 0.5f;
                float yPos = Random.Range(minHeight, maxHeight);
                float zPos = (y - 0.5f) * offset.y * 0.5f;
                Vector3 position = new Vector3(xPos, yPos, zPos);
                GameObject prefab = buildComponents[example.grid[1][y][x]].prefabPlayable;
                GameObject obj = Instantiate(prefab, position, Quaternion.identity, objectParent);
                Rigidbody rb = obj.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                }
            }
        }
    }

    private void InitializeLevelOptimizer(Transform objectParent)
    {
        LevelOptimizer[] found = Helper.GetComponentsInScene<LevelOptimizer>();
        if (found.Length != 1)
        {
            if (found.Length == 0)
            {
                Debug.LogError("No level optimizers!");
            }
            else
            {
                Debug.LogError("More than 1 level optimiers!: " + found.Length);
            }
            return;
        }

        LevelOptimizer levelOptimizer = found[0];
        if (levelOptimizer != null)
        {
            ObjectOptimizer[] objOptimizers = Helper.GetComponentsInScene<ObjectOptimizer>();
            if (objOptimizers.Length != 2)
            {
                if (found.Length < 2)
                {
                    Debug.LogError("Less then 2 object optimizers!");
                }
                else
                {
                    Debug.LogError("More than 2 object optimizers!: " + objOptimizers.Length);
                }
            }
            optimizersWithData[0].optimizer = objOptimizers[0];
            optimizersWithData[1].optimizer = objOptimizers[1];

            optimizersWithData[0].objectsParent = transform;
            optimizersWithData[1].objectsParent = objectParent;

            levelOptimizer.Optimizers = optimizersWithData;
            levelOptimizer.gameObject.SetActive(true);
        }
    }

    private void InitializePillarLifter()
    {
        PillarLifter[] found = Helper.GetComponentsInScene<PillarLifter>();
        if (found.Length != 1)
        {
            if (found.Length == 0)
            {
                Debug.LogError("No pillar lifter!");
            }
            else
            {
                Debug.LogError("More than 1 pillar lifters!: " + found.Length);
            }
            return;
        }
        
        PillarLifter pillarLifter = found[0];
        if (pillarLifter != null)
        {
            pillarLifter.pillarsParent = transform;
            pillarLifter.Initialize();
        }
    }

    public static void DestroyItself()
    {
        if (singlenton != null)
        {
            Destroy(singlenton.gameObject);
        }
    }
}
