using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public GameObject winUI;

    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            winUI.SetActive(true);
            Time.timeScale = 0f; // หยุดเกม
        }
    }
}