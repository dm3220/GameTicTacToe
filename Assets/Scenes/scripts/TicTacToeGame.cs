using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Buttons;
using System;

public class TicTacToeGame : MonoBehaviour
{
    [SerializeField] GameObject onewin;
    [SerializeField] GameObject twowin;
    [SerializeField] GameObject Draw;
    [SerializeField] GameObject player1;
    [SerializeField] GameObject player2;
    [SerializeField] GameObject MenuButton;

    [SerializeField] Sprite Xsprite;
    [SerializeField] Sprite Osprite;
    [SerializeField] Sprite RestartSprite;

    [SerializeField] private Image[] cellImages;
    [SerializeField] private Button[] cellButtons;

    [SerializeField] private string OnlineScene;
    [SerializeField] private string OfflineScene;
    [SerializeField] private AudioManager audioManager;

    private Mark[] cells = new Mark[9];
    private Mark currentPlayer = Mark.X;
    private bool gameOver = false;
    private int[] winLine = new int[3];
    private AI bot;
    private Coroutine PauseCor;
    private bool pause;

    private void Start()
    {
        bot = new AI();
    }

    private IEnumerator BotMoveDelay()
    {
        yield return new WaitForSeconds(1f);
        BotTurn();
        PauseCor = null;
    }

    private void AnimateCell(Transform target)
    {
        target.DOKill();
        target.localScale = Vector3.zero;
        target.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
    }

    public void EffectButtons(Button button)
    {
        Sequence s = DOTween.Sequence();
        s.Append(button.transform.DOScale(0.9f,0.3f));
        s.Append(button.transform.DOScale(1f, 0.3f));
    }

    private void CheckInWin()
    {
        gameOver = true;
        (currentPlayer == Mark.X ? onewin : twowin).SetActive(true);
        MenuButton.SetActive(true);
        foreach (int i in winLine)
        {
            Image WinImg = cellButtons[i].image;
            WinImg.DOKill();
            WinImg.type = Image.Type.Filled;
            WinImg.fillMethod = Image.FillMethod.Radial360;
            WinImg.fillOrigin = 0;
            WinImg.fillAmount = 0f;
            WinImg.color = new Color(0f, 1f, 0f, 0.8f);
            WinImg.DOFillAmount(1f, 0.8f).SetEase(Ease.OutCubic);
        }
        audioManager?.PlayWin();
        return;
    }

    public void OnCellClicked(int index)
    {
        if (gameOver) return;
        if (cells[index] != Mark.Empty) return;

        EffectButtons(cellButtons[index]);
        cellButtons[index].image.color = new Color(0f, 140f / 255f, 170f / 255f);
        cells[index] = currentPlayer;
        cellImages[index].sprite = (currentPlayer == Mark.X) ? Xsprite : Osprite;
        Color c = cellImages[index].color;
        c.a = 1f;
        cellImages[index].color = c;
        Transform t = cellImages[index].transform;
        AnimateCell(t);
        cellButtons[index].interactable = false;
        if (CheckWin(currentPlayer))
        {
            CheckInWin();
            return;
        }
        UpdateTurnUI();
        if (IsDraw())
        {
            gameOver = true;
            MenuButton?.SetActive(true);
            Draw.SetActive(true);
            audioManager?.PlayDraw();
            return;
        }

        audioManager.PlayPlaceMark();

        if (!gameOver && currentPlayer == Mark.O && playWithBot)
        {
            BlockButton(true);
            PauseCor = StartCoroutine(BotMoveDelay());
        }
    }

    private void BotTurn()
    {
        int move = bot.GetMove(cells);

        if (gameOver) return;
        if (move == -1) return;
        if (cells[move] != Mark.Empty) return;

        cells[move] = Mark.O;
        cellImages[move].sprite = Osprite;
        Color c = cellImages[move].color;
        c.a = 1f;
        cellImages[move].color = c;
        Transform t = cellImages[move].transform;
        AnimateCell(t);
        cellButtons[move].interactable = false;

        if (CheckWin(Mark.O))
        {
            CheckInWin();
            return;
        }

        if (IsDraw())
        {
            gameOver = true;
            MenuButton?.SetActive(true);
            Draw.SetActive(true);
            audioManager?.PlayDraw();
            return;
        }
        audioManager?.PlayPlaceMark();
        UpdateTurnUI();
        if (!gameOver) BlockButton(false);
    }

    private bool CheckWin (Mark player)
    {
        int[,] lines = {
          {0,1,2},   // 0
          {3,4,5},   // 1
          {6,7,8},   // 2
          {0,3,6},   // 3
          {1,4,7},   // 4
          {2,5,8},   // 5
          {0,4,8},   // 6
          {2,4,6}    // 7
        };
        
        for (int i = 0; i < lines.GetLength(0); i++)
        {
            int a = lines[i, 0];
            int b = lines[i, 1];
            int c = lines[i, 2];
            if (player == cells[a] && player == cells[b] && player == cells[c])
            {   
                winLine[0] = a;
                winLine[1] = b;
                winLine[2] = c;
                return true;
            }
        }
        return false;
    }

    private void BlockButton(bool t)
    {
        if (t)
        {
            for (int i = 0;i < cellButtons.Length; i++) 
            { 
                cellButtons[i].interactable = false;
                cellButtons[i].image.color = new Color(0f, 140f / 255f, 170f / 255f);
            }
        }
        else
        {
            for (int i = 0; i < cellButtons.Length; i++)
                if (cells[i] == Mark.Empty) 
                { 
                    cellButtons[i].interactable = true;
                    cellButtons[i].image.color = new Color(1f, 1f, 1f);
                }
        }
    }
    private bool IsDraw()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] == Mark.Empty)
                return false;
        }
        return true;
    }

    public void IsPause()
    {
        if (gameOver) return;
        if (pause) 
        {
            if (PauseCor != null) StopCoroutine(PauseCor);
            PauseCor = null;
            BlockButton(true);
            return;
        }
        if (currentPlayer == Mark.O && playWithBot == true && PauseCor == null) PauseCor = StartCoroutine(BotMoveDelay());
        else BlockButton(false);
    }

    public void SetPause(bool condition)
    {
        pause = condition;
    }
    private void UpdateTurnUI()
    {
        if (currentPlayer == Mark.X) 
        { 
            currentPlayer = Mark.O;
            player1?.SetActive(false);
            player2?.SetActive(true);
        }
        else 
        { 
            currentPlayer = Mark.X;
            player1?.SetActive(true);
            player2?.SetActive(false); 
        }
    }

    public IEnumerator WaitR()
    {
        yield return new WaitForSeconds(0.5f);

        gameOver = false;
        currentPlayer = Mark.X;
        twowin.SetActive(false);
        onewin.SetActive(false);
        player1.SetActive(true);
        player2.SetActive(false);
        MenuButton.SetActive(false);
        Draw.SetActive(false);
        StopAllCoroutines();
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = Mark.Empty;
            cellImages[i].sprite = RestartSprite;
            cellButtons[i].interactable = true;
            cellButtons[i].image.color = new Color(1f, 1f, 1f);
            cellImages[i].transform.localScale = Vector3.one;
            Color c = cellImages[i].color;
            c.a = 0f;
            cellImages[i].color = c;
            cellImages[i].transform.DOKill();
        }
    }

    public void Restart()
    {
        audioManager.PlayButtonClick();
        StartCoroutine(WaitR());
    }
    public IEnumerator WaitExit()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(OfflineScene);
    }
    public void ExitM()
    {
        audioManager.PlayButtonClick();
        StartCoroutine(WaitExit());
    }
}