using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void SetValue(float newValue)
    {
        _slider.value = newValue;
    }
}
