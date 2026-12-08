using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject StateInfoPanel;
    [SerializeField] private GameObject ConscriptionLawPanel;
    [SerializeField] private GameObject RecruitmentPanel;
    [SerializeField] private GameObject RecruitAndDeployPanel;
    [SerializeField] private GameObject DivisionInfo;

    void Start()
    {
        StateInfoPanel.SetActive(false);
        ConscriptionLawPanel.SetActive(false);
        RecruitmentPanel.SetActive(false);
        RecruitAndDeployPanel.SetActive(false);
        DivisionInfo.SetActive(false);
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

    public void OpenDivisionInfoPanel()
    {
        if (!DivisionInfo.activeSelf)
        {
            DivisionInfo.SetActive(true);
        }
        else
        {
            DivisionInfo.SetActive(false);
        }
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
}
