using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Repris en partie de votre script de l'alien de l'exercice 3 adapté a mes besoins.

public class mechantComportement : MonoBehaviour
{
    [Header("Etat")]
    [SerializeField] bool estMort = false;
    public int pvGlobaux = 2;

    [Header("Cible")]
    [SerializeField] GameObject joueur;

    [Header("Déplacement")]
    [SerializeField] bool peutBouger = true;
    [SerializeField] float distancePoursuite = 5f;
    [SerializeField] float vitessePoursuite = 2f;
    [SerializeField] float vitesseRetour = 3f;
    Vector3 positionInitiale;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip destructionClip;

    [Header("Visuel")]
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Animator animator;

    void Start()
    {
        if (agent == null) { agent = GetComponent<NavMeshAgent>(); }
        if (animator == null) { animator = GetComponentInChildren<Animator>(); }
        if (audioSource == null) { audioSource = GetComponent<AudioSource>(); }
        if (joueur == null) { joueur = GameObject.FindGameObjectWithTag("Player"); }

        positionInitiale = transform.position;
        StartCoroutine(GererDeplacement());
    }


    void Update()
    {
        vitessePoursuite += Time.deltaTime;
        if (vitessePoursuite >= 5)
        {
            vitessePoursuite = 5;
        }

        if (pvGlobaux <= 0 && !estMort)
        {
            Mort();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (estMort) return;

        if (collision.gameObject.CompareTag("munition"))
        {
            pvGlobaux--;
            Destroy(collision.gameObject);
        }
    }

    IEnumerator GererDeplacement()
    {
        while (!estMort)
        {
            Vector3 direction = joueur.transform.position - transform.position;
            float distance = direction.magnitude;

            if (distance <= 1f)
            {
                agent.isStopped = true;
                animator.SetBool("attaque", true);
                Debug.Log("attaque");

                yield return new WaitForSeconds(1f);
                animator.SetBool("attaque", false);
            }
            else if (distance < distancePoursuite)
            {
                agent.isStopped = false;
                agent.speed = vitessePoursuite;
                agent.SetDestination(joueur.transform.position);
            }
            else
            {
                agent.isStopped = false;
                agent.speed = vitesseRetour;
                agent.SetDestination(positionInitiale);
            }

            animator.SetFloat("vitesse", agent.velocity.magnitude);

            yield return null;
        }
    }

    void Mort()
    {
        estMort = true;
        agent.isStopped = true;

        audioSource.PlayOneShot(destructionClip);
        animator.SetTrigger("mort");
        StartCoroutine(DestructionDelai());
    }

    // Coroutine qui attend 2 secondes avant de détruire le NPC
    IEnumerator DestructionDelai()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}