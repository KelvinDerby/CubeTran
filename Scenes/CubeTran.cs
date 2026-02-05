using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeTran : MonoBehaviour
{
    public Vector3 moveSpeed = new Vector3(0f, 1.5f, 0f);     // mainly used for up/down speed
    public Vector3 rotateSpeedUp = new Vector3(60f, 0f, 0f);   // degrees per second - upward (X axis)
    public Vector3 rotateSpeedSide = new Vector3(0f, 80f, 0f); // degrees per second - sideways (Y axis)
    public Vector3 scaleSpeed = new Vector3(0.2f, 0.2f, 0.2f);

    private float timer = 0f;
    private bool rotatingUpward = true;   // true = upward (X), false = sideways (Y)

    void Start()
    {
        Debug.Log("Cube transformation started - up/down + alternating rotation");
    }

    void Update()
    {
        // Position: move up and down 
        transform.position += moveSpeed * Time.deltaTime;

        // Reverse direction when we go too high or too low
        if (transform.position.y > 3f || transform.position.y < -1f)
        {
            moveSpeed.y = -moveSpeed.y;   // flip direction
        }

        // Rotation: 3 seconds up, 3 seconds side 
        timer += Time.deltaTime;

        if (timer >= 3f)
        {
            timer = 0f;
            rotatingUpward = !rotatingUpward;   // switch mode
        }

        Vector3 currentRotationSpeed = rotatingUpward ? rotateSpeedUp : rotateSpeedSide;
        transform.Rotate(currentRotationSpeed * Time.deltaTime);

        // Scale: grow until x reaches 3
        if (transform.localScale.x < 3f)
        {
            transform.localScale += scaleSpeed * Time.deltaTime;
        }
    }
}