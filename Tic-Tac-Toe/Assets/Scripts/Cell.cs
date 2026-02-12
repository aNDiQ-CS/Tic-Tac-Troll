using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    public int x, y;

    [SerializeField] private Button m_button;
    [SerializeField] private TMP_Text m_label;
    private CanvasGroup m_canvasGroup;

    private Board ownerBoard;

    public void Init(Board board, int x, int y)
    {
        ownerBoard = board;
        this.x = x;
        this.y = y;
        if (m_button == null) m_button = GetComponent<Button>();
        if (m_label == null) m_label = GetComponentInChildren<TMP_Text>();
        m_canvasGroup = GetComponent<CanvasGroup>();
        if (m_canvasGroup == null)
        {
            m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        m_button.onClick.RemoveAllListeners();
        m_button.onClick.AddListener(OnClick);
        SetMark(Board.CellState.Empty);
        SetHidden(false);
    }

    void OnClick()
    {
        ownerBoard.OnCellClicked(x, y);
    }

    public void SetMark(Board.CellState state)
    {
        if (m_label == null) return;
        switch (state)
        {
            case Board.CellState.Empty: m_label.text = ""; break;
            case Board.CellState.Player: m_label.text = "X"; break;
            case Board.CellState.Ai: m_label.text = "O"; break;
        }

        bool interact = (state == Board.CellState.Empty) && !IsHidden();
        if (m_button != null) m_button.interactable = interact;
        if (m_canvasGroup != null) m_canvasGroup.interactable = interact;
    }

    public void SetMark(int playerId)
    {
        SetMark((Board.CellState)playerId);
    }

    public void SetInteractable(bool v)
    {
        if (m_button != null) m_button.interactable = v;
        if (m_canvasGroup != null) m_canvasGroup.interactable = v;
    }

    public void SetHidden(bool hidden)
    {
        if (m_canvasGroup != null)
        {
            m_canvasGroup.alpha = hidden ? 0f : 1f;
            m_canvasGroup.blocksRaycasts = !hidden;
            m_canvasGroup.interactable = !hidden;
        }
    }

    public bool IsHidden()
    {
        return m_canvasGroup != null && m_canvasGroup.alpha == 0f;
    }
}
