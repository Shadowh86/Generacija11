using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimeSLider : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [SerializeField] Slider slider;
    [SerializeField] float maxTime = 10;

    float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = maxTime;
        slider.maxValue = maxTime;
        slider.value = timer;
        slider.interactable = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        slider.value = timer;
        text.text = timer.ToString("F2");

        if(timer <= 0)
        {
            
            text.text = $"HAHA Izgubio si";
        }
    }
}
