using UnityEngine;
using UnityEngine.UI;
public class WaterBarUI : MonoBehaviour
{
    [SerializeField] private Slider waterSlider;

    public void UpdateWater(float currentWater, float maxWater)
    {
        waterSlider.maxValue = maxWater;
        waterSlider.value = currentWater;
    }
}
