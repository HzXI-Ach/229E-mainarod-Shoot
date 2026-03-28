using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float time = 0f;
    public TextMeshProUGUI timeText;

    void Update()
    {
        time += Time.deltaTime;
        UpdateTimeUI();
    }

    void UpdateTimeUI()
{
    int minutes = Mathf.FloorToInt(time / 60);
    int seconds = Mathf.FloorToInt(time % 60);

    timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
}
}