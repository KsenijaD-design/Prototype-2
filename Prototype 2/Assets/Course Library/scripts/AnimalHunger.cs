using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
using UnityEngine.UI; 

public class AnimalHunger : MonoBehaviour
{
    public Slider Slider; 
    public int amountToBeFed; 
    private int currentFedAmount = 0; 
 
    private uimanager gameManager; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()  
    {  
        Slider.maxValue = amountToBeFed; 
        Slider.value = 0; 
        Slider.fillRect.gameObject.SetActive(false);  
 
        gameManager = GameObject.Find("ui_manager").GetComponent<uimanager>();  
    } 

    // Update is called once per frame
    public void FeedAnimal(int amount)  
    {  
        currentFedAmount += amount; 
        Slider.fillRect.gameObject.SetActive(true); 
        Slider.value = currentFedAmount;  
 
        Debug.LogWarning(currentFedAmount);
        Debug.Log(amountToBeFed);
        if(currentFedAmount >= amountToBeFed)  
        {  
            gameManager.AddScore(amountToBeFed);  
            Destroy(gameObject, 0.1f);  
        }  
    }
}
