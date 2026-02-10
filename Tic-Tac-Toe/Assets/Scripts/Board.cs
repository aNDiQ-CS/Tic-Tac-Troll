using UnityEngine;
using System;

public class Board : MonoBehaviour
{
    public int size = 3;
    public int winLength = 3;
    public GameObject cellPrefab; // UI Button prefab
    public RectTransform gridParent; // parent where cells will be instantiated
    public float cellSpacing = 5f;

    Cell[,] cells;
    int[,] state; // 0 empty, 1 player, 2 ai

    public void Init(int size, int winLength, GameObject cellPrefab, RectTransform parent)
    {
        this.size = size;
        this.winLength = winLength;
        this.cellPrefab = cellPrefab;
        this.gridParent = parent;
        BuildGrid();
    }

    void BuildGrid()
    {
        // Clear old children
        for (int i = gridParent.childCount - 1; i >= 0; i--) DestroyImmediate(gridParent.GetChild(i).gameObject);

        cells = new Cell[size, size];
        state = new int[size, size];
        
        // Setup GridLayoutGroup on parent recommended in inspector
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                var go = Instantiate(cellPrefab, gridParent);
                var cell = go.GetComponent<Cell>();
                cell.Init(this, x, y);
                cells[x, y] = cell;
                state[x, y] = 0;
            }
        }
    }

    // Called by Cell when click
    public void OnCellClicked(int x, int y)
    {
        GameManager.Instance.PlayerAttemptPlace(x, y, this);
    }

    // Place mark on this board
    public bool PlaceMark(int x, int y, int playerId)
    {
        if (!IsInBounds(x, y)) return false;        
        if (state[x, y] != 0) return false;
        state[x, y] = playerId;        
        cells[x, y].SetMark(playerId);
        return true;
    }

    public bool IsEmpty(int x, int y) => IsInBounds(x, y) && state[x, y] == 0;
    public bool IsInBounds(int x, int y) => x >= 0 && y >= 0 && x < size && y < size;
    public int GetCell(int x, int y) => IsInBounds(x, y) ? state[x, y] : -1;
    public int[,] GetStateCopy()
    {
        var copy = new int[size, size];
        Array.Copy(state, copy, state.Length);
        return copy;
    }

    public void ResetBoard()
    {
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                state[x, y] = 0;
                if (cells != null && cells[x, y] != null) cells[x, y].SetMark(0);
            }
    }

    // Public winner check (abstraction)
    public bool CheckWin(int playerId)
    {
        return WinChecker.CheckWin(state, size, winLength, playerId);
    }
}
