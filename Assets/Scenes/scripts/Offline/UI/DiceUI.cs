using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class DiceUI : MonoBehaviour
{
    [SerializeField] private GameObject dicePanel;
    [SerializeField] private TMP_Text eventDescriptionText;
    [SerializeField] private Image diceImage;
    [SerializeField] private Sprite[] rollFrames;
    [SerializeField] private Sprite[] finalFaces;

    [SerializeField] private float frameDelay = 0.05f;
    [SerializeField] private int rollLoops = 3;

    public void Show(int number, string description)
    {
        dicePanel.SetActive(true);
        eventDescriptionText.text = description;
    }

    public void Hide()
    {
        dicePanel.SetActive(false);
    }

    public IEnumerator PlayRoll(int number, string description)
    {
        dicePanel.SetActive(true);

        eventDescriptionText.text = "Кубик крутится...";

        for (int loop = 0; loop < rollLoops; loop++)
        {
            for (int i = 0; i < rollFrames.Length; i++)
            {
                diceImage.sprite = rollFrames[i];
                yield return new WaitForSeconds(frameDelay);
            }
        }

        diceImage.sprite = finalFaces[number - 1];
        eventDescriptionText.text = description;
    }
}
