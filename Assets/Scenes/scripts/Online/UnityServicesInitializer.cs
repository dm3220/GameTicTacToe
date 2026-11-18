using UnityEngine;
using Unity.Services.Core;
using System;
using Unity.Services.Authentication;

public class UnityServicesInitializer: MonoBehaviour
{
    private async void Start()
    {
        try
        {
            await UnityServices.InitializeAsync();
            Debug.Log("Unity Services готовы");
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            if (AuthenticationService.Instance.IsSignedIn) Debug.Log("Игрок авторизован");
        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
        }
    }
}
