using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Analytics;
using Unity.Services.Core.Environments;

public class AnalysticManager : MonoBehaviour
{
    // void Awake()
    // {

    // }

    // async void Start()
    // {
    //     var options = new InitializationOptions();
    //     options.SetEnvironmentName("development");
    //     await UnityServices.InitializeAsync(options);

    //     AskForConsent();
    // }

    // // Update is called once per frame
    // void Update()
    // {

    // }

    // // 동의 여부 물어보기
    // public void AskForConsent()
    // {
    //     // 지금은 무조건 동의
    //     AnalyticsService.Instance.StartDataCollection();
    // }

    // public void OnGameOver(int diedTime, int totalGold, int relic0, int relic1, int relic2, int relic3, int relic4)
    // {
    //     AnalyticsService.Instance.CustomData("GameOver", new Dictionary<string, object>
    //     {
    //         { "DiedTime", diedTime },
    //         { "TotalGold", totalGold },
    //     });
    // }
}
