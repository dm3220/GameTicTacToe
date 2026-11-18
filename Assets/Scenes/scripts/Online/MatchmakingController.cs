using Unity.Services.Authentication;
using UnityEngine;
using Unity.Services.Multiplayer;
using System;

public class MatchmakingController : MonoBehaviour
{
    private ISession currentSession;
    public async void StartMatchmaking()
    {
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            Debug.Log("Игрок не авторизован!");
            return;
        }
        else Debug.Log("Начинаем поиск соперника");

        var sessionOptions = new SessionOptions
        {
            MaxPlayers = 2
        }.WithRelayNetwork();
        var quickJoinOptions = new QuickJoinOptions
        {
            Timeout = TimeSpan.FromSeconds(5),
            CreateSession = true
        };
        try
        {
            currentSession = await MultiplayerService.Instance.MatchmakeSessionAsync(
                quickJoinOptions,
                sessionOptions
            );
            Debug.Log($"{currentSession.Id}");
            if (currentSession.IsHost) Debug.Log("Я Host сессии.");
            else Debug.Log("Я Client сессии.");
            currentSession.PlayerJoined += OnPlayerJoined;
            Debug.Log($"Игроков в сессии: {currentSession.PlayerCount}/{currentSession.MaxPlayers}");
            Debug.Log($"Состояние сети: {currentSession.Network.State}");
        }
        catch ( Exception ex )
        {
            Debug.LogError(ex);
        }
    }

    private void OnPlayerJoined(string playerId)
    {
        Debug.Log($"Присоединился игрок: {playerId}");
    }
}
