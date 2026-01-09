using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudManager : MonoBehaviour
{
    public TextMeshProUGUI activeCharacterNameText;
    public Button availableActionsButton;
    public Button characterCycleButton;
    public UIActionPanel actionPanelUI;

    public void UpdateActiveCharacterName(string characterName)
    {
        if (activeCharacterNameText != null)
        {
            activeCharacterNameText.text = characterName;
        }
    }
    
    public void SetAvailableActionsButtonInteractable(bool interactable)
    {
        if (availableActionsButton != null)
        {
            availableActionsButton.interactable = interactable;
        }
    }
}
