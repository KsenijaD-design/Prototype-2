using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    public float topBound = 30;
    public float bottomBound = -10;
    public float sideBound = 30;
    public float leftBound = -30;
    private uimanager gameManager;

    
    void Start() 
    { 
        gameManager = GameObject.Find("ui_manager").GetComponent<uimanager>(); 
    }
// Update is called once per frame
    void Update()
    {
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < bottomBound)
        {
            Destroy(gameObject);
            gameManager.AddLives(-1);
        }
        else if (transform.position.x > sideBound)
        {
            Destroy(gameObject);
            gameManager.AddLives(-1);
        }
        else if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
            gameManager.AddLives(-1);
        }
    }
}