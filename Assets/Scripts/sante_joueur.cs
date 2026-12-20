using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class sante_joueur : MonoBehaviour
{
    [Header("Animations")]
    [SerializeField] Animator animator;
    [SerializeField] Animator animatorJoueur;

    [Header("Recul et santé")]
    [SerializeField] float multiplicateurRecul = 200f;
    [SerializeField] int pv;

    [Header("Barre de vie")]
    [SerializeField] Slider barreVie;

    [Header("Scripts du joueur")]
    [SerializeField] PlayerMovement mouvement;
    [SerializeField] shooting tir;

    [Header("Effets sonores")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip bumpClip;
    [SerializeField] AudioClip degatsClip01;
    [SerializeField] AudioClip degatsClip02;
    [SerializeField] AudioClip degatsClip03;

    AudioClip randomClip;

    // Afficher les valeurs des points de vie sur le slider du canvas
    void Start()
    {
        barreVie.maxValue = pv;
        barreVie.value = pv;
    }

    // Déclencher le son et l'animation au contact du décor.
    private void OnCollisionEnter(Collision collision)
    {
        if (mouvement.etatPerso == PlayerMovement.EtatPerso.MORT) { return; }

        if (collision.gameObject.CompareTag("decor"))
        {
            animator.SetBool("contact", true);
            audioSource.PlayOneShot(bumpClip);
        }
    }

    // Arrêter l'animation de contact en quittant le décor.
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("decor"))
        {
            animator.SetBool("contact", false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (mouvement.etatPerso == PlayerMovement.EtatPerso.MORT) { return; }

        // Repousser le joueur et retirer un point de vie ainsi que décrémenter le slider.
        if (other.CompareTag("mechant"))
        {
            mouvement.GetComponent<Rigidbody>().AddForce(((transform.position - other.transform.position).normalized + Vector3.up * 0.03f) * multiplicateurRecul, ForceMode.Impulse);
            pv--;
            barreVie.value = pv;
            SonAleatoire();
            if (pv <= 0)
            {
                Mourir();
            }
        }
    }

    // Bloquer les commandes et lancer l'animation de mort.
    void Mourir()
    {
        mouvement.etatPerso = PlayerMovement.EtatPerso.MORT;
        tir.enabled = false;
        animatorJoueur.SetTrigger("mort");
        StartCoroutine(FinJeu());
    }

    // Attendre trois secondes avant de changer de scène.
    IEnumerator FinJeu()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("Fin");
    }

    // Choisir un des trois sons de dégâts.
    void SonAleatoire()
    {
        int i = Random.Range(1, 4);
        if (i == 1) { randomClip = degatsClip01; }
        else if (i == 2) { randomClip = degatsClip02; }
        else if (i == 3) { randomClip = degatsClip03; }
        audioSource.PlayOneShot(randomClip);
    }
}
