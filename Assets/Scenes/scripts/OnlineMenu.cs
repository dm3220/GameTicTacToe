using Mirror;
using TMPro;
using UnityEngine;

public class OnlineMenu : MonoBehaviour
{
    [SerializeField] TMP_InputField nicknameInput;
    [SerializeField] AudioManager audioManager;

    private NetworkManager GetManager()
    {
        var nm = NetworkManager.singleton;
        if (nm == null) nm = FindFirstObjectByType<NetworkManager>();
        return nm;
    }

    public void Host()
    {
        string nickname = nicknameInput.text;
        if (string.IsNullOrEmpty(nickname)) nickname = "guest";
        PlayerPrefs.SetString("PlayerNickName", nickname);
        PlayerPrefs.Save();
        audioManager?.PlayButtonClick();
        
        var nm = GetManager();
        if (nm != null)
        {
            Debug.Log("NetworkManager not found");
            return;
        }
        nm.StartHost();
    }

    public void Join()
    {
        string nickname = nicknameInput.text;
        if (string.IsNullOrEmpty(nickname)) nickname = "guest";
        PlayerPrefs.SetString("PlayerNickName", nickname);
        PlayerPrefs.Save();
        audioManager?.PlayButtonClick();

        var nm = GetManager();
        if (nm != null)
        {
            Debug.Log("NetworkManager not found");
            return;
        }
        nm.StartHost();
    }
}
