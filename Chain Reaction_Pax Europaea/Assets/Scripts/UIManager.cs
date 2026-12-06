using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject StateInfoPanel;
    [SerializeField] private GameObject ConscriptionLawPanel;

    void Start()
    {
        StateInfoPanel.SetActive(false);
        ConscriptionLawPanel.SetActive(false);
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
