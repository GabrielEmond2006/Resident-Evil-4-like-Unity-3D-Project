using UnityEngine;

public class Flashlight : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.F))
        GetComponent<Light>().enabled = !GetComponent<Light>().enabled;
        
        

        

        
    }
}
