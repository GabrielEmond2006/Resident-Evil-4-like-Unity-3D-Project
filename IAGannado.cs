using UnityEngine;
using UnityEngine.AI; //obligatoire pour le NavMeshAgent
public class IAGannado : MonoBehaviour
{
    public Transform Player; 
    public float DistanceMax = 100f; 
    public NavMeshAgent agent;
    public Animator anim; 
    public float PointsDeVie = 100f; 
   
   //Voix Villageois
    public AudioClip[] CrisEspagnols;
    public AudioSource audioSource;
    public float tempsAttenteParole = 4.0f;
    private float prochaineParoleAutorise = 0f; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       float DistanceActuelle = Vector3.Distance(transform.position, Player.position);
       if (DistanceActuelle <= DistanceMax)
       {
        //l'ennemi vous voit
        agent.SetDestination(Player.position);

         if(Time.time >= prochaineParoleAutorise)
      {
         int indexAleatoire = Random.Range(0, CrisEspagnols.Length);

         audioSource.PlayOneShot(CrisEspagnols[indexAleatoire]);

         prochaineParoleAutorise = Time.time + tempsAttenteParole;

      }
         
       }
       anim.SetFloat("Vitesse", agent.velocity.magnitude);

    }


    public void SubirDegats(float montant) //fonction qui s'appelle quand on perd de la vie, et on y attribue une valeur numérique. 
    {
      PointsDeVie -= montant; // on retire de la vie au total et on sauvegarde.

      if (PointsDeVie <= 0f)
        {
          Destroy(gameObject);
        }

        

    }
}
