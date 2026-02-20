using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image fillImage;

    public void SetHealth(float ratio)
    {
        ratio = Mathf.Clamp01(ratio);
        fillImage.fillAmount = ratio;
    }
}
