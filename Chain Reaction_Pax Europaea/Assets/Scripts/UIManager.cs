using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private GameObject StateInfoPanel;
    [SerializeField] private GameObject ConscriptionLawPanel;
    [SerializeField] private GameObject RecruitmentPanel;
    [SerializeField] private GameObject RecruitAndDeployPanel;
    [SerializeField] private GameObject DivisionInfoPanel;

    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text attackText;
    [SerializeField] private TMP_Text defenseText;
    [SerializeField] private TMP_Text manpowercostText;
    [SerializeField] private TMP_Text weeklymoneycostText;
    [SerializeField] private TMP_Text infEqText;
    [SerializeField] private TMP_Text trainingtimeText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        StateInfoPanel.SetActive(false);
        ConscriptionLawPanel.SetActive(false);
        RecruitmentPanel.SetActive(false);
        RecruitAndDeployPanel.SetActive(false);
        DivisionInfoPanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame && !StateInfoPanel.activeSelf)
        {
            StateInfoPanel.SetActive(true);
        }
        else if (Keyboard.current.qKey.wasPressedThisFrame && StateInfoPanel.activeSelf)
        {
            StateInfoPanel.SetActive(false);
        }
    }

    public void ShowDivisionStats(DivisionTemplate template)
    {
        if (template == null || DivisionInfoPanel == null) return;

        DivisionInfoPanel.SetActive(true);

        nameText.text = $"{template.divisionName}";
        speedText.text = $"{template.movementSpeed}";
        hpText.text = $"{template.hp}";
        attackText.text = $"{template.softAttack}";
        defenseText.text = $"{template.defense}";
        manpowercostText.text = $"{template.manpowerCost}";
        weeklymoneycostText.text = $"{template.weeklyMoneyCost}";
        infEqText.text = $"{template.gunsCost}";
        trainingtimeText.text = $"{template.trainingTime}";
    }

    public void OpenRecruitAndDeployPanel()
    {
        if (!RecruitmentPanel.activeSelf)
        {
            RecruitmentPanel.SetActive(true);
        }
        else
        {
            RecruitmentPanel.SetActive(false);
        }
    }

    public void OpenConscriptionLawUI()
    {
        if (!ConscriptionLawPanel.activeSelf) 
        {
            ConscriptionLawPanel.SetActive(true);
        } 
        else
        {
            ConscriptionLawPanel.SetActive(false);
        }
    }

    public void CloseDivisionInfoPanel()
    {
        DivisionInfoPanel.SetActive(false);
    }

    public void DiscardDivision()
    {
        FeetDivision target = FeetDivision.Selected;

        target.Discard();
    }
}