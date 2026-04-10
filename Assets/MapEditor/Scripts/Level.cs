using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Level 
{
    public static Level current;

    public const int startWidth = 8;
    public const int startHeight = 100;
    public string name;
    public int[][][] grid;
    public int width;
    public int height;

    public Level()
    {
        width = startWidth;
        height = startHeight;
        name = "";

        CreateGrid();
    }

    public Level(Level example)
    {
        width = example.width;
        height = example.height;
        name = example.name;

        CreateGrid(example.grid);
    }

    public Level(string name)
    {
        width = startWidth;
        height = startHeight;
        this.name = name;

        CreateGrid();
    }
    
    void CreateGrid(int[][][] grid = null)
    {
        this.grid = new int[2][][];
        this.grid[0] = new int[height][];
        for (int i = 0; i < height; i++)
        {
            this.grid[0][i] = new int[width];
            for (int j = 0; j < width; j++)
            {
                if (grid == null)
                    this.grid[0][i][j] = 0;
                else
                    this.grid[0][i][j] = grid[0][i][j];
            }
        }
        
        this.grid[1] = new int[2 * height][];
        for (int i = 0; i < 2 * height; i++)
        {
            this.grid[1][i] = new int[2 * width];
            for (int j = 0; j < 2 * width; j++)
            {
                if (grid == null)
                    this.grid[1][i][j] = 0;
                else try
                {
                    this.grid[1][i][j] = grid[1][i][j];
                }
                catch
                {
                    Debug.Log(i + "\t" + j);
                    Debug.Log(this.grid[1][i][j]);
                    Debug.Log(grid[1][i][j]);
                }
            }
        }
    }

    public void AddRows()
    {
        int newHeight = height + startHeight / 2;
        int[][][] newGrid = new int[2][][];

        newGrid[0] = new int[newHeight][];
        for (int i = 0; i < height; i++)
        {
            newGrid[0][i] = new int[width];
            for (int j = 0; j < width; j++)
                newGrid[0][i][j] = grid[0][i][j];
        }
        for (int i = height; i < newHeight; i++)
        {
            newGrid[0][i] = new int[width];
            for (int j = 0; j < width; j++)
                newGrid[0][i][j] = 0;
        }

        newGrid[1] = new int[2 * newHeight][];
        for (int i = 0; i < 2 * height; i++)
        {
            newGrid[1][i] = new int[2 * width];
            for (int j = 0; j < 2 * width; j++)
            {
                newGrid[1][i][j] = grid[1][i][j];
            }
        }
        for (int i = 2 * height; i < 2 * newHeight; i++)
        {
            newGrid[1][i] = new int[2 * width];
            for (int j = 0; j < 2 * width; j++)
                newGrid[1][i][j] = 0;
        }

        grid = newGrid;
        height = newHeight;
    }
    
    public void RemoveRows()
    {
        bool empty = true;

        height++;
        int count = -1;
        while (empty)
        {
            count++;
            height--;
            //Debug.Log(height);
            if (height == 0)
            {
                break;
            }
            for (int i = 0; i < width; i++)
            {
                if (grid[0][height - 1][i] > 0 ||
                    grid[1][2 * height - 1][2 * i] > 0 || grid[1][2 * height - 2][2 * i] > 0 ||
                    grid[1][2 * height - 1][2 * i + 1] > 0 || grid[1][2 * height - 2][2 * i + 1] > 0)
                {
                    empty = false;
                    break;
                }
            }
        }

        int[][][] newGrid = new int[2][][];

        newGrid[0] = new int[height + 1][];
        for (int i = 0; i < height; i++)
        {
            newGrid[0][i] = new int[width];
            for (int j = 0; j < width; j++)
                newGrid[0][i][j] = grid[0][i][j];
        }
        newGrid[0][height] = new int[width];
        for (int j = 0; j < width; j++)
            newGrid[0][height][j] = 0;

        newGrid[1] = new int[2 * height + 2][];
        for (int i = 0; i < 2 * height; i++)
        {
            newGrid[1][i] = new int[2 * width];
            for (int j = 0; j < 2 * width; j++)
                newGrid[1][i][j] = grid[1][i][j];
        }
        newGrid[1][2 * height] = new int[2 * width];
        newGrid[1][2 * height + 1] = new int[2 * width];
        for (int j = 0; j < 2 * width; j++)
        {
            newGrid[1][2 * height][j] = 0;
            newGrid[1][2 * height + 1][j] = 0;
        }
        grid = newGrid;
        height++;
    }
}
