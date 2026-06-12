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

    public void PlayVsEasyBot()
    {
        GameModeSettings.SetDifficulty(BotDifficulty.Easy);
        StartCoroutine(PlayOffline(true));
    }

    public void PlayVsNormalBot()
    {
        GameModeSettings.SetDifficulty(BotDifficulty.Normal);
        StartCoroutine(PlayOffline(true));
    }

    public void PlayVsHardBot()
    {
        GameModeSettings.SetDifficulty(BotDifficulty.Hard);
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
