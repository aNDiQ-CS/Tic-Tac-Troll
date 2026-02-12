using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Board")]
    [SerializeField] private Board m_boardComponent; 

    [Header("Prefabs & UI")]
    [SerializeField] private GameObject m_cellPrefab;
    [SerializeField] private RectTransform m_gridParent;
    [SerializeField] private TMP_Text m_statusText;
    [SerializeField] private Button m_restartButton;

    [Header("Settings")]
    [SerializeField] private int m_boardSize = 5;
    [SerializeField] private int m_playerActiveSize = 3;
    [SerializeField] private int m_winLength = 3;
    [SerializeField] private int m_aiMovesPerTurn = 1;
    [SerializeField] private int m_aiOuterEveryNthMove = 3; 

    private AiController m_aiController;
    private bool m_canPlace = true;
    private bool m_gameOver = false;
    private int m_aiSuccessfulPlacements = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        if (m_boardComponent == null)
        {
            Debug.LogError("GameManager: m_boardComponent is null");
            return;
        }

        m_boardComponent.Init(m_boardSize, m_winLength, m_playerActiveSize, m_cellPrefab, m_gridParent);
        m_aiController = new AiController(m_boardComponent);
        if (m_restartButton != null) m_restartButton.onClick.AddListener(Restart);
        UpdateStatus("Ваш ход");
    }

    public void PlayerAttemptPlace(int x, int y, Board origin)
    {
        if (!m_canPlace) return;
        if (m_gameOver) return;
        if (origin != m_boardComponent) return;
        if (!m_boardComponent.IsCellInPlayerArea(x, y)) return;

        bool placed = m_boardComponent.PlaceMark(x, y, (int)Board.CellState.Player);
        if (!placed) return;

        if (m_boardComponent.CheckWin((int)Board.CellState.Player))
        {
            GameOver("Влад, ты как умудрился выиграть?");
            return;
        }

        UpdateStatus("Ход ИИ...");
        StartCoroutine(AiTurnCoroutine());
    }

    private IEnumerator AiTurnCoroutine()
    {
        m_canPlace = false;
        yield return new WaitForSeconds(Random.Range(0.3f, 1.5f));

        for (int i = 0; i < m_aiMovesPerTurn; i++)
        {
            bool aiPlaced = m_aiController.MakeSingleMove(m_aiSuccessfulPlacements, m_aiOuterEveryNthMove);
            if (aiPlaced) m_aiSuccessfulPlacements++;

            if (m_boardComponent.CheckWin((int)Board.CellState.Ai))
            {
                GameOver("Skill Issue!");
                yield break;
            }

            if (IsPlayerAreaFull())
            {
                GameOver("Ничья!");
                yield break;
            }
            
        }

        UpdateStatus("Ваш ход");
        m_canPlace = true;
    }

    private bool IsPlayerAreaFull()
    {
        for (int x = 0; x < m_boardComponent.size; x++)
            for (int y = 0; y < m_boardComponent.size; y++)
                if (m_boardComponent.IsCellInPlayerArea(x, y) && m_boardComponent.GetCell(x, y) == 0) return false;
        return true;
    }

    private void GameOver(string text)
    {
        m_gameOver = true;
        UpdateStatus(text);
    }

    private void UpdateStatus(string text)
    {
        if (m_statusText != null) m_statusText.text = text;
    }

    public void Restart()
    {
        if (!m_canPlace && !m_gameOver) return;
        m_canPlace = true;
        m_gameOver = false;
        m_aiSuccessfulPlacements = 0;
        m_boardComponent.ResetBoard();
        m_aiController = new AiController(m_boardComponent);
        UpdateStatus("Ваш ход");
    }
}
 