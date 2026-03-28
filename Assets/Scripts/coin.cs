using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<ScoreManager>().AddScore(value);
            Destroy(gameObject);
        }
    }
    void Update()
{
    transform.Rotate(1, 0 * Time.deltaTime, 0);
}
}