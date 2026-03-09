using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Skieur : MonoBehaviour
{
    public TMP_Text textePoints;

    public TMP_Text texteTime;

    public AudioClip sonPoints;
    public AudioClip sonMort;
    public AudioClip sonObstacle;
    public AudioClip sonBackground;

    public float vitesse;
    public int points;
    public float time;
    public InputAction onDeplacementVertical;
    public InputAction onDeplacementHorizontal;
    public GameObject ecranVictoire;
    public GameObject ecranDefaite;

    Rigidbody2D rigid;
    AudioSource audioSource;
    float deplacementHor = 0;
    float deplacementVert = 0;
    public bool estMort = false;
    public bool estVictoire = false;
    bool estBumped = false;



    // Utiliser ces fonctions pour activer et désactiver les InputActions
    private void OnEnable()
    {
        onDeplacementHorizontal.Enable();
        onDeplacementVertical.Enable();        
    }

    private void OnDisable()
    {
        onDeplacementHorizontal.Disable();
        onDeplacementVertical.Disable();
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(sonBackground);
        rigid = GetComponent<Rigidbody2D>();
        ecranVictoire.SetActive(false);  
        ecranDefaite.SetActive(false); 
        points = 0; 
        time = 0;    
    }

    void Update()
    {
        if (estMort == false && estVictoire == false && estBumped == false)
        {
            deplacementHor = onDeplacementHorizontal.ReadValue<float>();
            deplacementVert = onDeplacementVertical.ReadValue<float>();
            time += Time.deltaTime;
            texteTime.text = $"Time: {time.ToString("0.00")}s";
        }
        else
        {
            deplacementHor = 0;
            deplacementVert = 0;
            if(Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                RedemarrerScene();
            }
        }

        // Modifier la vélocité linéaire du yeti.
        rigid.linearVelocityX = deplacementHor * vitesse;
        rigid.linearVelocityY = deplacementVert * vitesse;

        // Rotation simple du yeti en fonction de la direction horizontale
        if (deplacementHor < 0f)
        {
            
            transform.rotation = Quaternion.Euler(0f, 0f, -45f);
        }
        else if (deplacementHor > 0f)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 45f);
        }
        else
        {
            // Pas de rotation quand il n'y a pas d'input horizontal
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

     void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Danger")
        {
            // Ajouter un son de mort
            audioSource.PlayOneShot(sonMort);

            Debug.Log("Mort!");
            Mourir();
        }
        if (collision.gameObject.tag == "Obstacle")
        {
            audioSource.PlayOneShot(sonObstacle);

            estBumped = true;

            Invoke("Debloquer", 0.5f); // 0.5 seconde d'arrêt
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bonhomme")
        {
            audioSource.PlayOneShot(sonPoints);
            points++;
            collision.gameObject.GetComponent<GestionBonhomme>().Cacher();
            Destroy(collision.gameObject); //Détruit le gameobject
            Debug.Log(points);
            textePoints.text = "Points : " + points;
        }
        if (collision.gameObject.tag == "Portail")
        {
            audioSource.PlayOneShot(sonPoints);
            points++;
            Debug.Log(points);
            textePoints.text = "Points : " + points;
            collision.enabled = false; //Désactive le portail pour empêcher les collisions multiples
        }
        if (collision.gameObject.tag == "ZoneVictoire")
        {
            Gagner();
        }
    }

    void Mourir()
    {
        estMort = true;

        audioSource.Stop(); // Arrête la musique

        ecranDefaite.SetActive(true); // Montre le UI Défaite

        Debug.Log("Défaite!");
    }

        void Gagner()
    {
        estVictoire = true;

        audioSource.Stop(); // Arrête la musique

        ecranVictoire.SetActive(true); // Montre le UI Victoire

        Debug.Log("Victoire!");
    }

        void Debloquer()
    {
        estBumped = false;
    }
        void RedemarrerScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    // Il faut appeller cette fonction dans la collision avec le yéti.
    void DeconnecterCamera()
    {
        Camera.main.GetComponent<PositionConstraint>().enabled = false;
    }
}
