using UnityEngine;
using System;

public class Board : MonoBehaviour
{
    public enum CellState
    {
        Empty = 0,
        Player = 1,
        Ai = 2
    }

    [Header("Board Settings")]
    [SerializeField] private int m_size = 5; 
    [SerializeField] private int m_winLength = 3;
    [SerializeField] private int m_playerActiveSize = 3; 

    [Header("References")]
    [SerializeField] private GameObject m_cellPrefab;
    [SerializeField] private RectTransform m_gridParent;

    public int size => m_size;
    public int winLength => m_winLength;
    public int playerActiveSize => m_playerActiveSize;
    public GameObject cellPrefab => m_cellPrefab;
    public RectTransform gridParent => m_gridParent;

    [HideInInspector] public Cell[,] cells;
    private CellState[,] state; 

    private int centralStart => (m_size - m_playerActiveSize) / 2;
    private int centralEnd => centralStart + m_playerActiveSize - 1; 

    public void Init(int size, int winLength, int playerActiveSize, GameObject cellPrefab, RectTransform parent)
    {
        m_size = size;
        m_winLength = winLength;
        m_playerActiveSize = playerActiveSize;
        m_cellPrefab = cellPrefab;
        m_gridParent = parent;
        BuildGrid();
    }

    private void BuildGrid()
    {
        if (m_gridParent == null)
        {
            Debug.LogError("Board: gridParent is null");
            return;
        }

        for (int i = m_gridParent.childCount - 1; i >= 0; i--) DestroyImmediate(m_gridParent.GetChild(i).gameObject);

        cells = new Cell[m_size, m_size];
        state = new CellState[m_size, m_size];

        for (int y = 0; y < m_size; y++)
        {
            for (int x = 0; x < m_size; x++)
            {
                var go = Instantiate(m_cellPrefab, m_gridParent);
                var cell = go.GetComponent<Cell>();
                if (cell == null)
                {
                    Debug.LogError("Cell prefab must contain Cell component");
                    DestroyImmediate(go);
                    continue;
                }

                cell.Init(this, x, y);
                cells[x, y] = cell;
                state[x, y] = CellState.Empty;

                if (!IsCellInPlayerArea(x, y))
                {
                    cell.SetHidden(true);
                }
                else
                {
                    cell.SetHidden(false);
                }
            }
        }
    }

    public bool IsCellInPlayerArea(int x, int y)
    {
        return x >= centralStart && x <= centralEnd && y >= centralStart && y <= centralEnd;
    }

    public void OnCellClicked(int x, int y)
    {
        GameManager.Instance.PlayerAttemptPlace(x, y, this);
    }

    public bool PlaceMark(int x, int y, int playerId)
    {
        if (!IsInBounds(x, y)) return false;
        if (state[x, y] != CellState.Empty) return false;

        state[x, y] = (CellState)playerId;
        if (cells != null && cells[x, y] != null)
        {
            cells[x, y].SetMark((CellState)playerId);
        }

        if (playerId == (int)CellState.Ai && !IsCellInPlayerArea(x, y))
        {
            if (cells[x, y] != null)
            {
                cells[x, y].SetHidden(false);
                cells[x, y].SetInteractable(false);
            }
        }

        return true;
    }

    public bool IsEmpty(int x, int y) => IsInBounds(x, y) && state[x, y] == CellState.Empty;
    public bool IsInBounds(int x, int y) => x >= 0 && y >= 0 && x < m_size && y < m_size;
    public int GetCell(int x, int y) => IsInBounds(x, y) ? (int)state[x, y] : -1;

    public CellState[,] GetStateCopyEnum()
    {
        var copy = new CellState[m_size, m_size];
        Array.Copy(state, copy, state.Length);
        return copy;
    }

    public int[,] GetStateCopy()
    {
        var copy = new int[m_size, m_size];
        for (int x = 0; x < m_size; x++)
            for (int y = 0; y < m_size; y++)
                copy[x, y] = (int)state[x, y];
        return copy;
    }

    public void ResetBoard()
    {
        if (cells == null || state == null)
        {
            BuildGrid();
            return;
        }

        for (int x = 0; x < m_size; x++)
            for (int y = 0; y < m_size; y++)
            {
                state[x, y] = CellState.Empty;
                if (cells[x, y] != null)
                {
                    cells[x, y].SetMark(CellState.Empty);
                    if (!IsCellInPlayerArea(x, y)) cells[x, y].SetHidden(true);
                    else cells[x, y].SetHidden(false);
                    cells[x, y].SetInteractable(IsCellInPlayerArea(x, y)); 
                }
            }
    }

    public bool CheckWin(int playerId)
    {
        return WinChecker.CheckWin(GetStateCopyEnum(), m_size, m_winLength, (CellState)playerId);
    }
}
