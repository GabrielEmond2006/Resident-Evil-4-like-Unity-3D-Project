using UnityEngine;

public class MouvementCamera : MonoBehaviour
{
    public float sensibilite = 10f; 

    private float rotationX = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //1. Recuperer les mouvements de rotation en x et en y.
      float mouseX = Input.GetAxis("Mouse X") * sensibilite * Time.deltaTime;
      float mouseY = Input.GetAxis("Mouse Y") * sensibilite * Time.deltaTime;
      //2. Rotation verticale
      rotationX -= mouseY;
      rotationX = Mathf.Clamp(rotationX, -90f, 90f); //Empeche de faire le tour complet.
      transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
      //3. Rotation horizontale
      transform.parent.Rotate(Vector3.up * mouseX);

      Cursor.lockState = CursorLockMode.Locked;
      Cursor.visible = false;

      
    }
}
