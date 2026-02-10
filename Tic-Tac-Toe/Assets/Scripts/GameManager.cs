using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Boards")]
    public Board playerBoardComponent;
    public Board aiBoardComponent;

    [Header("Prefabs")]
    public GameObject cellPrefab;
    public RectTransform playerGridParent;
    public RectTransform aiGridParent;

    [Header("Settings")]
    public int playerBoardSize = 3;
    public int aiBoardSize = 5;
    public int winLength = 3;
    public int aiMovesPerTurn = 2;

    [Header("UI")]
    public Text statusText;
    public Button restartButton;

    AiController aiController;
    bool gameOver = false;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    void Start()
    {
        // initialize boards
        playerBoardComponent.Init(playerBoardSize, winLength, cellPrefab, playerGridParent);
        aiBoardComponent.Init(aiBoardSize, winLength, cellPrefab, aiGridParent);

        aiController = new AiController(aiBoardComponent);

        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        UpdateStatus("Your turn");
    }

    public void PlayerAttemptPlace(int x, int y, Board originBoard)
    {
        if (gameOver) return;
        // only allow clicks on player's board
        if (originBoard != playerBoardComponent) return;
        Debug.Log("TR");
        bool placed = playerBoardComponent.PlaceMark(x, y, 1);
        if (!placed) return;

        if (playerBoardComponent.CheckWin(1))
        {
            GameOver("You win!");
            return;
        }

        // AI turn
        UpdateStatus("AI thinking...");
        StartCoroutine(AiTurnCoroutine());
    }

    IEnumerator AiTurnCoroutine()
    {
        yield return new WaitForSeconds(0.3f); // small delay for UX

        aiController.MakeMoves(aiMovesPerTurn);

        if (aiBoardComponent.CheckWin(2))
        {
            GameOver("AI wins!");
            yield break;
        }

        // check draw on player board possibility
        if (IsBoardFull(playerBoardComponent))
        {
            GameOver("Draw!");
            yield break;
        }

        UpdateStatus("Your turn");
    }

    bool IsBoardFull(Board b)
    {
        for (int x = 0; x < b.size; x++)
            for (int y = 0; y < b.size; y++)
                if (b.GetCell(x, y) == 0) return false;
        return true;
    }

    void GameOver(string text)
    {
        gameOver = true;
        UpdateStatus(text);
    }

    void UpdateStatus(string text)
    {
        if (statusText != null) statusText.text = text;
    }

    public void Restart()
    {
        gameOver = false;
        playerBoardComponent.ResetBoard();
        aiBoardComponent.ResetBoard();
        aiController = new AiController(aiBoardComponent);
        UpdateStatus("Your turn");
    }
}
