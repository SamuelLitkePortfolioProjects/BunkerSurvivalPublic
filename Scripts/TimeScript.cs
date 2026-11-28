using TMPro;
using UnityEngine;

public class TimeScript : MonoBehaviour
{
    public float secondsPerDay = 720f; //1440 is equal to 24 minutes

    public int currentDay = 1; //keeps trakc of the day

    public float dayTimer = 0f;

    public TextMeshProUGUI DaysPasted;


    public SaveAndLoadJson saveAndLoadJson;

    void Awake()
    {
        saveAndLoadJson = new SaveAndLoadJson();
    }

    void Start()
    {
        currentDay = saveAndLoadJson.LoadValue("currentDay", 1);
    }

    void Update()
    {
        dayTimer += Time.deltaTime;

        if(dayTimer >= secondsPerDay)
        {
            currentDay ++;
            dayTimer = 0f;
            Debug.Log($"{currentDay} has passed!");
            DaysPasted.text = $"Day: {currentDay}";
            SaveDay();
        }
    }


    public void SaveDay()
    {
        saveAndLoadJson.SaveValue("currentDay", currentDay);
    }



}
