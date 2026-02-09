using System;
using UnityEngine;

public class uimanager : MonoBehaviour
{
    private int score = 0;
    private int lives = 3;

    public GameObject win;


    public void AddLives(int value)
    {
        lives += value;
        if (lives <= 0) 
        { 
            Debug.Log("Game Over"); 
            lives = 0; 
        } 
        Debug.Log("Lives = " + lives); 
    }
    
    public void AddScore(int value) 
    { 
        score += value; 
        Debug.Log("Score = " + score); 
    } 
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
