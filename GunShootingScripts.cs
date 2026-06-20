using UnityEngine;

public class GunShootingScripts : MonoBehaviour

{
public float portee = 100f; 
public Transform PlayerCamera; 
public AudioSource playsound;
public AudioClip shootSound;
public Light MuzzleFlash;
public GameObject Sang;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(Input.GetButtonDown("Fire1")) 
       {
        Tirer();
       }
    }
    
    void Tirer()
    {
        playsound.Stop();
        playsound.clip = shootSound;
        playsound.time = 4.3f;
        playsound.Play();

        MuzzleFlash.enabled = true; 
        Invoke("DisableMuzzleFlash", 0.05f);
        
        RaycastHit hit; 
        
        if(Physics.Raycast(PlayerCamera.position, PlayerCamera.forward, out hit, portee))
        {
            if(hit.collider.CompareTag("Ennemy"))
            {
                hit.collider.GetComponent<IAGannado>();      
            }
        }
      IAGannado gannado = hit.collider.GetComponent<IAGannado>();
      if (gannado != null)
        {
            gannado.SubirDegats(25f); //25 pv retiré à l'impact
            Instantiate(Sang, hit.point, Quaternion.LookRotation(hit.normal)); //Le sang jaillit. 
            GameObject cloneSang = Instantiate(Sang, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(cloneSang, 1.0f);
        }
       
    } 

    void DisableMuzzleFlash()
    {
        MuzzleFlash.enabled = false;
    }
    
}

