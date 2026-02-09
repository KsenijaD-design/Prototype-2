using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
using UnityEngine.UI; 

public class DetectCollisions : MonoBehaviour
{
    private uimanager gameManager;
   
    
    void Start() 
    { 
        gameManager = GameObject.Find("ui_manager").GetComponent<uimanager>(); 
    } 
    private void OnTriggerEnter(Collider other)  
    {  
//Check if the other tag was the Player, if it was remove a life
        if (other.CompareTag("Player"))  
        {  
            gameManager.AddLives(
                -1); Destroy(gameObject);  
        }  
//Check if the other tag was an Animal, if so add points to the 
         else if (other.CompareTag("pizza"))  
 
        {  
            
            GetComponent<AnimalHunger>().FeedAnimal(1);  
            
            Destroy(other.gameObject);  
        }  
    } 
}