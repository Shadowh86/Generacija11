using TMPro;
using UnityEngine;

public class IncreaseNumber : MonoBehaviour
{
    [SerializeField] TMP_Text counterText;

    int counter;

    private void Start()
    {
        counter = 0;
        RefreshText();
    }

    public void Broj(int amout)
    {
        counter += amout;
        RefreshText();
    }
  

    private void RefreshText()
    {
        counterText.text = counter.ToString();
    }
}
