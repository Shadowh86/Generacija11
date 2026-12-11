using UnityEngine;
using UnityEngine.UI;

public class TogglePrimjer : MonoBehaviour
{
    [SerializeField] GameObject cube;

    Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ToggleSwitch();
    }

    public void ToggleSwitch()
    {
        if (toggle.isOn)
        {
            cube.SetActive(true);
            
        }
        else
        {
            cube.SetActive(false);

        }
    }
}
