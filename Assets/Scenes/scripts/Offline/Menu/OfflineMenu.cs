using UnityEngine;
using System.Collections;

public class OfflineMenu : MonoBehaviour
{
    [SerializeField] string offlineScene = "OfflineGame";
    [SerializeField] AudioManager audioManager;
    [SerializeField] private SceneLoader sceneLoader;

    public void PlayVsPlayer()
    {
        StartCoroutine(PlayOffline(false));
    }

    public void PlayVsBot()
    {
        StartCoroutine(PlayOffline(true));
    }

    public IEnumerator PlayOffline(bool playWithBot)
    {
        audioManager.PlayButtonClick();
        yield return new WaitForSeconds(0.5f);
        GameModeSettings.SetPlayWithBot(playWithBot);
        sceneLoader?.LoadScene(offlineScene);
    }
}
