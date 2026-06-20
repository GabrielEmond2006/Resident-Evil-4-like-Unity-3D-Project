using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    public float vitesseMarche = 5.0f;
    public float forceSaut = 0.50f; 
    public float vitesseCourse = 7.0f;
    private float ProchainSautAutorise = 0f; 
    

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      if (Input.GetKey(KeyCode.W))
      transform.Translate(Vector3.forward * vitesseMarche * Time.deltaTime);
      if (Input.GetKey(KeyCode.S))
      transform.Translate(-Vector3.forward * vitesseMarche * Time.deltaTime);
      if (Input.GetKey(KeyCode.A))
      transform.Translate(Vector3.left * vitesseMarche * Time.deltaTime);
      if (Input.GetKey(KeyCode.D))
      transform.Translate(Vector3.right * vitesseMarche * Time.deltaTime);
      if (Input.GetKeyDown(KeyCode.Space) && Time.time >= ProchainSautAutorise)
      {
       GetComponent<Rigidbody>().AddForce(Vector3.up * forceSaut, ForceMode.Impulse); 
       ProchainSautAutorise = Time.time + 1.5f;
      }
      
      
      
      
        
      
      if ((Input.GetKey(KeyCode.W)) && (Input.GetKey(KeyCode.LeftShift))) 
      transform.Translate(Vector3.forward * vitesseCourse * Time.deltaTime);



      



        
    }
}
