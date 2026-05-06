using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Manager References")]
    public GameManager gameManager;      
    public GameObject shopPanel;         

    [Header("1. 일 효율 증가 (Work Efficiency)")]
    public int efficiencyLevel = 1;
    public int efficiencyCost = 20;      // 초기 구매 비용
    public int efficiencyBonus = 5;      // 업그레이드 시 추가되는 코인 획득량

    [Header("2. 기력 최대치 증가 (Max Energy)")]
    public int energyLevel = 1;
    public int energyCost = 30;          // 초기 구매 비용
    public int energyBonus = 20;         // 업그레이드 시 늘어나는 기력 최대치

    [Header("3. 테마 해금 (Theme Unlock)")]
    public int themeLevel = 1;
    public int themeCost = 100;          // 초기 테마 해금 비용

    [Header("UI References")]
    public TextMeshProUGUI shopInfoText;  // 전체 강화 상태 및 비용 표시 텍스트
    public TextMeshProUGUI shopAlertText; // 상점 알림 텍스트

    void Start()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    public void OpenShop()
    {
        shopPanel.SetActive(true);
        UpdateShopUI();
        ShowAlert("Welcome.\nChoose your upgrade");
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }

    // --- [ 강화 1: 일 효율 증가 ] ---
    public void BuyEfficiencyUpgrade()
    {
        if (gameManager.SpendCoin(efficiencyCost))
        {
            efficiencyLevel++;
            gameManager.workCoinReward += efficiencyBonus; // 획득 코인 증가
            
            efficiencyCost = Mathf.RoundToInt(efficiencyCost * 1.5f); // 다음 구매 비용 1.5배 증가
            
            ShowAlert($"Work efficiency increased! ({gameManager.workCoinReward}/Click)");
            UpdateShopUI();
        }
    }

    // --- [ 강화 2: 기력 최대치 증가 ] ---
    public void BuyEnergyUpgrade()
    {
        if (gameManager.SpendCoin(energyCost))
        {
            energyLevel++;
            gameManager.maxEnergy += energyBonus; // 최대치 증가
            gameManager.currentEnergy += energyBonus; // 늘어난 만큼 현재 기력도 회복
            
            energyCost = Mathf.RoundToInt(energyCost * 1.5f); // 다음 구매 비용 1.5배 증가
            
            ShowAlert($"Max energy increased! (Max energy: {gameManager.maxEnergy})");
            UpdateShopUI();
            
            // 메인 UI의 기력 텍스트도 즉시 갱신 (GameManager의 UpdateUI 함수 필요)
            gameManager.UpdateUI(); 
        }
    }

    // --- [ 강화 3: 테마 해금 ] ---
    public void BuyThemeUpgrade()
    {
        if (gameManager.SpendCoin(themeCost))
        {
            themeLevel++;
            themeCost *= 2; // 테마는 변경 폭이 크므로 비용을 2배씩 증가
            
            // TODO: 배경 이미지 및 캐릭터 의상 렌더링 교체 로직 추가 예정
            
            ShowAlert($"[Theme Lv.{themeLevel}] Unlocked!");
            UpdateShopUI();
        }
    }

    // --- [ UI 갱신 함수 ] ---
    private void UpdateShopUI()
    {
        if (shopInfoText != null)
        {
            // \n을 사용해 여러 줄로 텍스트를 깔끔하게 표시합니다.
            shopInfoText.text = 
                $"[Work Efficiency Lv.{efficiencyLevel}] Next cost: {efficiencyCost} C\n" +
                $"[Max Energy Lv.{energyLevel}] Next cost: {energyCost} C\n" +
                $"[Current Theme Lv.{themeLevel}] Next cost: {themeCost} C";
        }
    }

    private void ShowAlert(string message)
    {
        if (shopAlertText != null)
        {
            shopAlertText.text = message;
        }
    }
}