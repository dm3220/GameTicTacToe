using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonAnimator : MonoBehaviour
{
    public void AnimateClick(Button button)
    {
        if (button == null) return;

        button.transform.DOKill();

        Sequence sequence = DOTween.Sequence();
        sequence.Append(button.transform.DOScale(0.9f, 0.3f));
        sequence.Append(button.transform.DOScale(1f, 0.3f));
    }
}
