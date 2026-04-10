using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelEditorHistory : MonoBehaviour
{
    private static LevelEditorHistory singlenton;

    [HideInInspector] public int layer;

    [SerializeField] int saveLimit = 10;

    private static List<int[][]> history = new List<int[][]>();

    static int count;
    static int[][] lastStep;
    
    private void OnEnable()
    {
        if (singlenton != null)
            Debug.LogWarning(singlenton + " is already singlenton.");
        else
            singlenton = this;

        InitializeHistory();
    }

    private void OnDisable()
    {
        singlenton = null;
    }

    static void InitializeHistory()
    {
        lastStep = new int[(singlenton.layer + 1) * Level.current.height][];
        for (int i = 0; i < (singlenton.layer + 1) * Level.current.height; i++)
        {
            lastStep[i] = new int[(singlenton.layer + 1) * Level.current.width];
            for (int j = 0; j < (singlenton.layer + 1) * Level.current.width; j++)
            {
                lastStep[i][j] = Level.current.grid[singlenton.layer][i][j];
            }
        }
        history.Add(lastStep);
    }

    public static void ResetHistory()
    {
        history.Clear();
        InitializeHistory();
    }
    public void NewStep_()
    {
        NewStep();
    }
    public static void NewStep()
    {
        if (history.Count > singlenton.saveLimit)
        {
            history.RemoveAt(0);
        }


        int index = history.Count - 1;

        count = 0;
        lastStep = new int[(singlenton.layer + 1) * Level.current.height][];
        for (int i = 0; i < (singlenton.layer + 1) * Level.current.height; i++)
        {
            lastStep[i] = new int[(singlenton.layer + 1) * Level.current.width];
            for (int j = 0; j < (singlenton.layer + 1) * Level.current.width; j++)
            {
                if (index >= 0 && i < history[index].Length && history[index][i][j] != Level.current.grid[singlenton.layer][i][j])
                    count++;
                lastStep[i][j] = Level.current.grid[singlenton.layer][i][j];
            }
        }

        if (count > 0)
        {
            history.Add(lastStep);
        }
    }
    public static void UndoStep()
    {
        if (history.Count <= 1) return;

        int index = history.Count - 1;
        history.RemoveAt(index--);
        
        Level.current.height = history[index].Length / (1 + singlenton.layer);
        Level.current.width = history[index][0].Length / (1 + singlenton.layer);
        Level.current.grid[singlenton.layer] = new int[history[index].Length][];
        for (int i = 0; i < history[index].Length; i++)
        {
            Level.current.grid[singlenton.layer][i] = new int[history[index][i].Length];
            for (int j = 0; j < history[index][i].Length; j++)
            {
                Level.current.grid[singlenton.layer][i][j] = history[index][i][j];
            }
        }
        LevelGrid.UpdateGrid();
    }
    public static void MutateLastStep()
    {
        lastStep = new int[(singlenton.layer + 1) * Level.current.height][];
        for (int i = 0; i < (singlenton.layer + 1) * Level.current.height; i++)
        {
            lastStep[i] = new int[(singlenton.layer + 1) * Level.current.width];
            for (int j = 0; j < (singlenton.layer + 1) * Level.current.width; j++)
            {
                lastStep[i][j] = Level.current.grid[singlenton.layer][i][j];
            }
        }
        history[history.Count - 1] = lastStep;
    }
    /*void RedoStep()
    {

    }*/
}
