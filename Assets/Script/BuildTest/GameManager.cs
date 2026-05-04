using UnityEngine;
using TMPro; // TextMeshPro UI를 사용하기 위한 네임스페이스

public class GameManager : MonoBehaviour
{
    [Header("Player Stats")]
    public int maxEnergy = 100;      // 기력 최대치
    public int currentEnergy;        // 현재 기력
    public int currentCoin = 0;      // 현재 재화(코인)

    [Header("Action Settings")]
    public int workEnergyCost = 20;  // 일할 때 소모되는 기력
    public int workCoinReward = 10;  // 일할 때 얻는 코인

    [Header("UI References")]
    public TextMeshProUGUI energyText;       // 기력 표시 텍스트
    public TextMeshProUGUI coinText;         // 코인 표시 텍스트
    public TextMeshProUGUI notificationText; // 경고/시스템 알림 텍스트

    void Start()
    {
        // 게임 시작 시 기력을 최대치로 채우고 UI를 초기화합니다.
        currentEnergy = maxEnergy;
        UpdateUI();
        
        if (notificationText != null) 
            notificationText.text = "Game Start!";
    }

    // --- [ 1. 일하기 로직 ] ---
    public void DoWork()
    {
        if (currentEnergy >= workEnergyCost)
        {
            currentEnergy -= workEnergyCost;
            currentCoin += workCoinReward;
            ShowNotification("Earned coins by working hard!");
            UpdateUI();
        }
        else
        {
            ShowNotification("Not enough energy. Get some rest!");
        }
    }

    // --- [ 2. 쉬기 로직 ] ---
    public void DoRest()
    {
        currentEnergy = maxEnergy;
        ShowNotification("Rested well! You recovered all your energy");
        UpdateUI();
    }

    // --- [ 3. 상점 구매 (재화 소모) 로직 ] ---
    // ShopManager 등 다른 스크립트에서 호출할 수 있도록 설계
    public bool SpendCoin(int cost)
    {
        if (currentCoin >= cost)
        {
            currentCoin -= cost;
            UpdateUI();
            return true; // 구매 성공 (이후 테마 해금 로직 실행)
        }
        else
        {
            ShowNotification("Not enough coin");
            return false; // 구매 실패
        }
    }

    // --- [ UI 업데이트 함수 ] ---
    private void UpdateUI()
    {
        if (energyText != null) 
            energyText.text = $"Energy: {currentEnergy} / {maxEnergy}";
            
        if (coinText != null) 
            coinText.text = $"Coin: {currentCoin} C";
    }

    // --- [ 알림 메시지 출력 함수 ] ---
    private void ShowNotification(string message)
    {
        if (notificationText != null)
        {
            notificationText.text = message;
        }
    }
}