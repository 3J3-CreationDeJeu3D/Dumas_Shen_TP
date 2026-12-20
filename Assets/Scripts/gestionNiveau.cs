using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class gestionNiveau : MonoBehaviour
{
    [Header("Musique")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip chanson01;
    [SerializeField] AudioClip chanson02;
    [SerializeField] AudioClip chanson03;
    [SerializeField] AudioClip chanson04;

    AudioClip randomClip;

    [Header("Animation")]
    [SerializeField] Animator animator;

    [Header("Commande")]
    [SerializeField] InputAction quitterAction;

    void Start()
    {
        audioSource.loop = false;
        SonAleatoire();

        // Déclencher l'animation de vie dans la scène Discussion.
        if (SceneManager.GetActiveScene().name == "Discussion")
        {
            animator.SetTrigger("vie");
        }
        else
        {
            return;
        }
    }

    void Update()
    {

        // Permet de retourner à l'intro pendant les scènes de gameplay ou de quitter le jeu
        if (quitterAction.WasPressedThisFrame())
        {
            if (SceneManager.GetActiveScene().name == "Intro")
            {
                Application.Quit();
            }

            SceneManager.LoadScene("Intro");
        }

        // Choisir un morceau à la fin du précédent.
        if (!audioSource.isPlaying)
        {
            SonAleatoire();
        }
    }

    // Sélectionne un index aléatoirement entre 1 et 4 et joue le clip correspondant à l'index sélectionné
    void SonAleatoire()
    {
        int i = Random.Range(1, 5);
        if (i == 1) { randomClip = chanson01; }
        else if (i == 2) { randomClip = chanson02; }
        else if (i == 3) { randomClip = chanson03; }
        else if (i == 4) { randomClip = chanson04; }
        audioSource.PlayOneShot(randomClip);
    }

    // Charger la scène Epreuve au passage du joueur.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPrefs.SetInt("score", 0);
            SceneManager.LoadScene("Epreuve");
        }
    }
}
