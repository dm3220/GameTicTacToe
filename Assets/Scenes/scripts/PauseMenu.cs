using System.Collections;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    TicTacToeGame GameCode;
    [SerializeField] GameObject panelPause;
    [SerializeField] GameObject panelSettings;
    [SerializeField] AudioManager audioManager;

    public IEnumerator WaitBackPause()
    {
        yield return new WaitForSeconds(0.5f);
        panelPause?.SetActive(true);
        panelSettings?.SetActive(false);
    }
    public IEnumerator WaitPause()
    {
        yield return new WaitForSeconds(0.5f);
        GameCode.SetPause(true);
        GameCode.IsPause();
        panelPause?.SetActive(true);
    }

    public IEnumerator WaitReturn()
    {
        yield return new WaitForSeconds(0.5f);
        GameCode.SetPause(false);
        GameCode.IsPause();
        panelPause?.SetActive(false);
    }

    public IEnumerator WaitSettings()
    {
        yield return new WaitForSeconds(0.8f);
        panelPause?.SetActive(false);
        panelSettings?.SetActive(true);
    }

    public void OpenSettings()
    {
        audioManager?.PlayButtonClick();
        StartCoroutine(WaitSettings());
    }

    public void OpenPause()
    {
        audioManager?.PlayButtonClick();
        StartCoroutine(WaitPause());
    }

    public void SetBackPause()
    {
        audioManager?.PlayButtonClick();
        StartCoroutine(WaitBackPause());
    }

    public void ReturnGame()
    {
        audioManager?.PlayButtonClick();
        StartCoroutine(WaitReturn());
    }
}
