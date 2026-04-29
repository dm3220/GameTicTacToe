using UnityEngine;

public class TurnIndicatorUI : MonoBehaviour
{
    [SerializeField] private GameObject playerOneTurnPanel;
    [SerializeField] private GameObject playerTwoTurnPanel;

    public void ShowTurn(Mark currentPlayer)
    {
        playerOneTurnPanel?.SetActive(currentPlayer == Mark.X);
        playerTwoTurnPanel?.SetActive(currentPlayer == Mark.O);
    }
}
