using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    public float speed;
    public float coolTime = 2f;
    public float nextActionTime = 0f;

    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (Time.time >= nextActionTime)
            {
                Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
                nextActionTime = Time.time + coolTime;
            }
            
            
        }
    }
}
