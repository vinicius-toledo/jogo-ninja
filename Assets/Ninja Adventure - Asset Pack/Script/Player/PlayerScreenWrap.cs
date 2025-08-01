using System;
using UnityEngine;

public class PlayerScreenWrap : MonoBehaviour
{
    public float xLimit = 9f;
    public float yLimit = 5f;

    private void Update()
    {
        Vector3 pos = transform.position;
        
        if (pos.x > xLimit)
            pos.x = -xLimit;
        else if (pos.x < -xLimit)
            pos.x = xLimit;

        if (pos.y > yLimit)
            pos.y = -yLimit;
        else if (pos.y < -yLimit)
            pos.y = yLimit;

        transform.position = pos;
    }
}
