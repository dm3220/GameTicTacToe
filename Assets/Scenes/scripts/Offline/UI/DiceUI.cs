using TMPro;
using UnityEngine;

public class DiceUI : MonoBehaviour
{
    [SerializeField] private GameObject dicePanel;
    [SerializeField] private TMP_Text diceNumberText;
    [SerializeField] private TMP_Text eventDescriptionText;

    public void Show(int number, string description)
    {
        dicePanel.SetActive(true);
        diceNumberText.text = number.ToString();
        eventDescriptionText.text = description;
    }

    public void Hide()
    {
        dicePanel.SetActive(false);
    }
}
