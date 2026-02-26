using UnityEngine;
using UnityEngine.UI;

public class PanelController : MonoBehaviour
{
    public GameObject currentPanel;
    public GameObject newPanel;

    public void SwitchPanels()
    {
        currentPanel.SetActive(false);
        newPanel.SetActive(true);
    }
}
