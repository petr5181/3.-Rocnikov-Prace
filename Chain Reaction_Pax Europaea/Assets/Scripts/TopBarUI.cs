using TMPro;
using UnityEngine;

public class TopBarUI : MonoBehaviour
{
    [SerializeField] private State currentState;
    [SerializeField] private TextMeshProUGUI politicalpowerText;
    [SerializeField] private TextMeshProUGUI stabilityText;
    [SerializeField] private TextMeshProUGUI warsupportText;
    [SerializeField] private TextMeshProUGUI manpowerText;

    private void OnEnable()
    {
        TimeManager.OnWeekPassed += ReloadResources;

        if (currentState != null)
        {
            currentState.OnStateDataChanged += ReloadResources;
            ReloadResources();
        }
    }

    private void ReloadResources()
    {
        politicalpowerText.text = $"{currentState.politicalpower}";
        stabilityText.text = $"{currentState.stability}%";
        warsupportText.text = $"{currentState.warsupport}%";
        manpowerText.text = $"{currentState.manpower}k";
    }
}
