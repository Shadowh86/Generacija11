using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    [Header("Resources")]
    [SerializeField] int population; // trosi: food
    [SerializeField] int food;
    [SerializeField] int gold;
    [SerializeField] int wood;
    [SerializeField] int stone;
    [SerializeField] int animals;
    [SerializeField] int house;
    [SerializeField] int day;
    //[SerializeField] int[,] buildings;

    [Space(10)]
    [Header("Modifiers")]
    [SerializeField] float foodModifier = 1f;
    [SerializeField] float dayLength = 20;

    [Space(20)]
    [Header("UI")]
    [SerializeField] TMP_Text populationText;
    [SerializeField] TMP_Text foodText;
    [SerializeField] TMP_Text goldText;
    [SerializeField] TMP_Text woodText;
    [SerializeField] TMP_Text stoneText;
    [SerializeField] TMP_Text animalsText;
    [SerializeField] TMP_Text houseText;
    [SerializeField] TMP_Text farmText;
    [SerializeField] TMP_Text lumbermillText;
    [SerializeField] TMP_Text quarryText;
    [SerializeField] TMP_Text dayText;
    [SerializeField] Slider daySlider;

    //Buildings
    int farm;
    int lumbermill;
    int quarry;

    bool isGameOver;


    private void HUD()
    {
        populationText.text = $"Population: {population}";
        foodText.text = $"Food: {food}kg";
        goldText.text = $"Goold: {gold}€";
        woodText.text = $"Wood: {wood}m";
        stoneText.text = $"Stone: {stone}t";
        animalsText.text = animals.ToString();
        dayText.text = day.ToString();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SliderSetup();
        StartCoroutine(DayTimer());
        HUD();

    }

    private void SliderSetup()
    {
        daySlider.minValue = 0;
        daySlider.maxValue = dayLength;
        daySlider.value = 0;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void FarmBuilt()
    {
        if (wood >= 5 && stone >= 5 && animals >= 2)
        {
            wood -= 5;
            stone -= 5;
            animals -= 2;
            farm++;
            farmText.text = $"Farma: {farm}";
            HUD();
        }
    }
    public void LumbermillBuilt()
    {
        if (wood >= 10 && stone >= 5)
        {
            wood -= 10;
            stone -= 5;
            lumbermill++;
            lumbermillText.text = $"Lumbermill: {lumbermill}";
            HUD();
        }
    }

    public void QuarryBuilt()
    {
        if (wood >= 10 && stone >= 10)
        {
            wood -= 10;
            stone -= 10;
            quarry++;
            quarryText.text = $"Quarry: {quarry}";
            HUD();
        }
    }

    void BuildingProduction()
    {
        food += farm * 10;
        wood += lumbermill * 10;
        stone += quarry * 10;
    }

    void PopulationIncrease(int foodTemp)
    {
        if (foodTemp >= population * foodModifier && house >= population / 4)
        {
            population *= (int)Random.Range(1.1f, 1.3f);
        }

        else if (foodTemp * foodModifier < population)
        {
            population -= (int)(foodTemp * foodModifier);
        }
    }

    void FoodCheck()
    {
        if (food > 0)
        {

            int foodTemp = food;
            food -= (int)(population * foodModifier);
            PopulationIncrease(foodTemp);
        }
        else
        {
            food = 0;
            population = 0;
            isGameOver = true;
        }

    }

    IEnumerator DayTimer()
    {
        while (isGameOver == false)
        {
            daySlider.value += Time.deltaTime;
            if (daySlider.value >= dayLength)
            {
                DayIncrease();
                daySlider.value = 0;

            }

            yield return new WaitForEndOfFrame();

        }
    }

    void DayIncrease()
    {
        day++;
        BuildingProduction();
        FoodCheck();
        HUD();

    }
}
