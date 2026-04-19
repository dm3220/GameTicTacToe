using Mirror;
using TMPro;
using UnityEngine;

public class OnlineMenu : MonoBehaviour
{
    [SerializeField] TMP_InputField nicknameInput;
    [SerializeField] NetworkManager networkManager;
    [SerializeField] AudioManager audioManager;

    public void Host()
    {
        string nickname = nicknameInput.text;
        if (string.IsNullOrEmpty(nickname)) nickname = "guest";
        PlayerPrefs.SetString("PlayerNickName", nickname);
        PlayerPrefs.Save();
        audioManager.PlayButtonClick();
        networkManager.StartHost();
    }

    public void Join()
    {
        string nickname = nicknameInput.text;
        if (string.IsNullOrEmpty(nickname)) nickname = "guest";
        PlayerPrefs.SetString("PlayerNickName", nickname);
        PlayerPrefs.Save();
        audioManager.PlayButtonClick();
        networkManager.StartClient();
    }
}
