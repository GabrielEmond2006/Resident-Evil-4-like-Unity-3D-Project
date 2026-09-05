using UnityEngine;

public class CycleJourNuit : MonoBehaviour
{
    public float vitesseDuCycle = 0.50f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      transform.Rotate(Vector3.right * vitesseDuCycle * Time.deltaTime);
      //c'est pour créer un cycle jours/nuits.   
    }
}
