using System;
using UnityEngine;

public class PlatfromController : MonoBehaviour
{
    private bool isUp;
    private Collider2D plateformCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        plateformCollider = transform.parent.GetComponent<Collider2D>();

        if (gameObject.name == "up")
        {
            isUp = true;
        }
        else
        {
            isUp = false;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        plateformCollider.enabled = isUp;
    }
}
