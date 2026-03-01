using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Important References")] [SerializeField]
    public Image healthFillImage;
    
    public void UpdateBar(float percent)
    {
        healthFillImage.fillAmount = percent * 0.01f;
        healthFillImage.color = Color.Lerp(Color.red, Color.green, percent);
    }
}
