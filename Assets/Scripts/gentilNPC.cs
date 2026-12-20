using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class gentilNPC : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] NavMeshAgent agent;

    [Header("Animations")]
    [SerializeField] Animator animator;
    [SerializeField] Animator animatorUI;

    [Header("Dialogue")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip clip01;
    [SerializeField] AudioClip clip02;
    [SerializeField] AudioClip clip03;

    [Header("Cibles")]
    [SerializeField] Transform joueur;
    [SerializeField] Transform porte;

    [Header("Distances")]
    [SerializeField] float distanceDetection = 16f;
    [SerializeField] float distanceArret = 12f;

    [Header("Déplacement")]
    [SerializeField] float vitesse = 2f;
    [SerializeField] float acceleration = 1.5f;

    [Header("État de la discussion")]
    [SerializeField] bool rencontre;
    [SerializeField] bool discussionTerminee;

    Coroutine discussion;

    void Start()
    {
        // Appliquer les réglages du déplacement.
        agent.speed = vitesse;
        agent.acceleration = acceleration;
    }

    void Update()
    {
        animator.SetFloat("vitesse", agent.velocity.magnitude);

        // Vérifier la distance restante sans reprendre la poursuite.
        if (discussionTerminee)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                Destroy(gameObject);
            }

            return;
        }

        // S'approcher uniquement entre les deux seuils de distance.
        float distance = Vector3.Distance(transform.position, joueur.position);
        bool doitStop = distance > distanceDetection || distance <= distanceArret;

        agent.isStopped = doitStop;

        // Interrompre le dialogue si le joueur s'éloigne.
        if (rencontre && distance > distanceArret)
        {
            StopCoroutine(discussion);
            audioSource.Stop();
            rencontre = false;
            animator.SetTrigger("finInteraction");
        }

        // Suivre le joueur ou commencer la rencontre à proximité.
        if (!doitStop)
        {
            agent.SetDestination(joueur.position);
        }
        else if (distance <= distanceArret && !rencontre)
        {
            rencontre = true;
            animator.SetTrigger("rencontre");
            discussion = StartCoroutine(Discussion());
        }
    }

    IEnumerator Discussion()
    {
        // Espacer les deux premières répliques.
        audioSource.PlayOneShot(clip01);
        yield return new WaitForSeconds(clip01.length + 1f);

        audioSource.PlayOneShot(clip02);
        yield return new WaitForSeconds(clip02.length + 3f);

        // Empêcher toute reprise avant la dernière réplique.
        discussionTerminee = true;
        rencontre = false;

        agent.isStopped = false;

        audioSource.PlayOneShot(clip03);
        animator.SetTrigger("finInteraction");
        yield return new WaitForSeconds(clip03.length);
        // Attendre la fin de la dernière réplique avant de viser la porte.
        agent.SetDestination(porte.position);
        animatorUI.SetTrigger("nmi");
    }
}
