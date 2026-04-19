using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class OfflineMenu : MonoBehaviour
{
    [SerializeField] string offlineScene = "OfflineGame";
    [SerializeField] AudioManager audioManager;

    public void PlayVsPlayer()
    {
        audioManager.PlayButtonClick();
        Buttons.playWithBot = false;
        StartCoroutine(PlayOffline());
    }

    public void PlayVsBot()
    {
        audioManager.PlayButtonClick();
        Buttons.playWithBot = true;
        StartCoroutine(PlayOffline());
    }

    public IEnumerator PlayOffline()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(offlineScene);
    }
}
