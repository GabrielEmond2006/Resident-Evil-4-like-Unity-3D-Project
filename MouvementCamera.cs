using UnityEngine;

public class MouvementCamera : MonoBehaviour
{
    public float sensibilite = 10f; 

    private float rotationX = 0f; //Cette variable numérique commence à zero car elle accumule le mouvement de la souris en Y. 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //1. Recuperer les mouvements de rotation en x et en y.
      float mouseX = Input.GetAxis("Mouse X") * sensibilite * Time.deltaTime; //La variable mouseX est le mouvement de la souris en X. 
      float mouseY = Input.GetAxis("Mouse Y") * sensibilite * Time.deltaTime; //La variable mouseY est le mouvement de la souris en Y. 
      //2. Rotation verticale
      rotationX -= mouseY; //Attribuer Le mouvement de souris en Y à une variable qui va ensuite être clampée. 
      rotationX = Mathf.Clamp(rotationX, -90f, 90f); //Empeche de faire le tour complet en y. 
      transform.localRotation = Quaternion.Euler(rotationX, 0, 0); //appliquer uniquement la rotation de la caméra sur l'axe des X (localRotation).
      //3. Appliquer la rotation horizontal, pas besoin de clamper. 
      transform.parent.Rotate(Vector3.up * mouseX); //La rotation horizontale est appliquer au parent, car on veut que le personnage au complet bouge et pas juste la camera.

      Cursor.lockState = CursorLockMode.Locked; //L'état de verrouillage du curseur est verrouillé. 
      Cursor.visible = false; //Le visiblité du curseur est fausse. 

      
    }
}
