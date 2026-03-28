using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallShooter : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform shootPoint;
    public float force = 500f;

   void Update()
{
    if (Input.GetMouseButtonDown(0))
    {
        GameObject ball = Instantiate(ballPrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        float mass = rb.mass;
        float acceleration = 350f;
        float force = mass * acceleration;

        rb.AddForce(Camera.main.transform.forward * force);
    }
}
}