using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Cell : MonoBehaviour
{
    public int x, y;
    public Button button;
    public TMP_Text label; // или Image, если используете иконки

    Board ownerBoard;

    public void Init(Board board, int x, int y)
    {        
        ownerBoard = board;        
        this.x = x;
        this.y = y;
        if (button == null) button = GetComponent<Button>();
        if (label == null) label = GetComponentInChildren<TMP_Text>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);
        SetMark(0);
    }

    public void OnClick()
    {
        ownerBoard.OnCellClicked(x, y);
    }

    public void SetMark(int playerId)
    {
        // playerId: 0 empty, 1 player, 2 ai
        Debug.Log(label);
        if (label == null) return;
        Debug.LogWarning(playerId);

        switch (playerId)
        {
            case 0: label.text = ""; break;
            case 1: label.text = "X"; break;
            case 2: label.text = "O"; break;
        }
        // optionally disable interactability when occupied
        button.interactable = (playerId == 0);
    }
}
