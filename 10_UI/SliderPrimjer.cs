using UnityEngine;
using UnityEngine.UI;

public class SliderPrimjer : MonoBehaviour
{
    [SerializeField] Slider slider;
    [SerializeField] AudioSource music;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.value = music.volume;

        //Kao da smo u inspektoru namjestili
        slider.onValueChanged.AddListener(ChangeVolume);
    }

   void ChangeVolume(float value)
    {
        music.volume = value;
    }
}
