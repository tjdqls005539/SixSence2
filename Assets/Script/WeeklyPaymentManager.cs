using UnityEngine;
using TMPro;
using System.Collections;

public class WeeklyPaymentManager : MonoBehaviour
{
    public static WeeklyPaymentManager Instance;

    [Header("게임 기본 설정")]
    public int baseAmount = 1000;
    public int dayCounter = 0;

    [Header("할당금 관리")]
    public int currentWeekQuota;    // 이번 주 차감할 금액
    public int nextWeekQuota;       // 다음 주 지급 예정 금액

    [Header("UI 슬롯")]
    public TMP_Text todayDayText;
    public TMP_Text currentWeekAmountText;
    public TMP_Text nextWeekAmountText;
    public TMP_Text daysUntilPaymentText;

    [Header("패널 설정")]
    public GameObject OpeningPanel;
    public GameObject ResultPanel;
    public GameObject GameOverPanel;

    private string[] daysOfWeek = { "월", "화", "수", "목", "금", "토", "일" };
    private bool isOpeningActive = false;
    private bool inputLock = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // 초기 할당금 설정
        currentWeekQuota = baseAmount;
        nextWeekQuota = baseAmount + 100;

        UpdateUI();

        // OpeningPanel 켜기
        if (OpeningPanel != null)
        {
            OpeningPanel.SetActive(true);
            isOpeningActive = true;
        }

        // ResultPanel 시작 시 꺼주기
        if (ResultPanel != null)
            ResultPanel.SetActive(false);

        if (GameOverPanel != null)
            GameOverPanel.SetActive(false);

        // TimeManager 이벤트 구독
        if (TimeManager.Instance != null)
            TimeManager.Instance.OnClosingPanelAnyKey += ShowResultPanel;
    }

    void Update()
    {
        if (isOpeningActive && !inputLock && Input.GetKeyDown(KeyCode.Space))
        {
            if (OpeningPanel != null)
                OpeningPanel.SetActive(false);

            isOpeningActive = false;
            StartBusiness();
        }
    }

    void UpdateUI()
    {
        int currentDayIndex = dayCounter % 7;
        int currentWeek = dayCounter / 7;

        int daysUntilNextPayment = 7 - (currentDayIndex + 1);

        if (todayDayText != null)
            todayDayText.text = $"오늘의 요일 : {daysOfWeek[currentDayIndex]}요일";
        if (currentWeekAmountText != null)
            currentWeekAmountText.text = $"이번 주 할당금: {currentWeekQuota}원";
        if (nextWeekAmountText != null)
            nextWeekAmountText.text = $"다음 주 할당금: {nextWeekQuota}원";
        if (daysUntilPaymentText != null)
            daysUntilPaymentText.text = $"다음 할당금까지 남은 일 수: {daysUntilNextPayment}일";
    }

    public void AdvanceDay()
    {
        dayCounter++;
        UpdateUI();
    }

    void StartBusiness()
    {
        if (TimeManager.Instance != null)
            TimeManager.Instance.StartGame();

        CustomerSpawner spawner = FindObjectOfType<CustomerSpawner>();
        if (spawner != null)
            spawner.StartSpawning();
    }

    void ShowResultPanel()
    {
        if (ResultPanel != null)
            ResultPanel.SetActive(true);
    }

    public void PrepareNextDay()
    {
        // ResultPanel 닫기
        if (ResultPanel != null && ResultPanel.activeSelf)
            ResultPanel.SetActive(false);

        // 이전 라운드 손님 제거
        Customer[] remainingCustomers = FindObjectsOfType<Customer>();
        foreach (Customer c in remainingCustomers)
            Destroy(c.gameObject);

        // 날짜 증가
        AdvanceDay();

        // 타이머 초기화
        if (TimeManager.Instance != null)
            TimeManager.Instance.ResetTimer();

        // MoneyManager 새 라운드 초기화
        if (MoneyManager.Instance != null)
            MoneyManager.Instance.StartNewRound();

        // 남은 일 수 체크 → 이번 주 할당금 처리
        int currentDayIndex = dayCounter % 7;
        if (currentDayIndex == 0) // 주가 끝나면
        {
            ProcessWeeklyQuota();
        }

        // OpeningPanel 켜기
        if (OpeningPanel != null)
            StartCoroutine(WaitAndEnableInput());

        // UI 갱신
        UpdateUI();
    }

    private void ProcessWeeklyQuota()
    {
        int playerMoney = MoneyManager.Instance.totalMoney;

        if (playerMoney < currentWeekQuota)
        {
            // 보유 금액 부족 → 게임 오버
            if (GameOverPanel != null)
                GameOverPanel.SetActive(true);

            Debug.Log("게임오버! 보유 금액 부족");
        }
        else
        {
            // 보유 금액 충분 → 이번 할당금 차감
            MoneyManager.Instance.totalMoney -= currentWeekQuota;
            MoneyManager.Instance.UpdateUI(); // UI 갱신

            // 다음 주 할당금으로 갱신
            currentWeekQuota = nextWeekQuota;
            nextWeekQuota += 100; // 예: 다음 주 할당금 증가량
            Debug.Log($"이번 주 할당금 {currentWeekQuota}원 차감 완료. 다음 할당금 {nextWeekQuota}원 예정.");
        }
    }

    IEnumerator WaitAndEnableInput()
    {
        inputLock = true;
        isOpeningActive = true;
        OpeningPanel.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        inputLock = false;
    }
}















































