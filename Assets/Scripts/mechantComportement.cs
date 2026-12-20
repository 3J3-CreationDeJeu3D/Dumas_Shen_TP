using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Repris en partie de votre script de l'alien de l'exercice 3 adapté à mes besoins.

public class mechantComportement : MonoBehaviour
{
    [Header("Etat")]
    public bool estMort = false;
    public bool estGele = false;
    public int pvGlobaux = 2;

    [Header("Cible")]
    [SerializeField] GameObject joueur;

    [Header("Déplacement")]
    [SerializeField] bool peutBouger = true;
    [SerializeField] float distancePoursuite = 30f;
    [SerializeField] float vitesseDepart = 2f;
    [SerializeField] float vitesseMax = 5f;
    [SerializeField] float gainVitesse = 1f;
    [SerializeField] float vitesseRetour = 3f;
    [SerializeField] float drift = 0.4f;

    [Header("Emotes")]
    [SerializeField] float delaiEmoteMin = 3f;
    [SerializeField] float delaiEmoteMax = 60f;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip mortClip01;
    [SerializeField] AudioClip mortClip02;
    [SerializeField] AudioClip mortClip03;

    [Header("Visuel")]
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Animator animator;
    [SerializeField] AnimationClip mortAnim;

    // Variables internes non visibles dans l'Inspector
    float vitessePoursuite;
    bool enPoursuite;
    Vector3 positionInitiale;
    Rigidbody rbJoueur;
    Coroutine geleRoutine;
    AudioClip randomMortClip;

    void Start()
    {
        // Va chercher les composants manquants automatiquement
        if (agent == null) { agent = GetComponent<NavMeshAgent>(); }
        if (animator == null) { animator = GetComponentInChildren<Animator>(); }
        if (audioSource == null) { audioSource = GetComponent<AudioSource>(); }
        if (joueur == null) { joueur = GameObject.FindGameObjectWithTag("Player"); }

        if (joueur != null)
        {
            rbJoueur = joueur.GetComponent<Rigidbody>();
        }

        positionInitiale = transform.position;
        vitessePoursuite = vitesseDepart;

        // Replace l'agent sur le point du NavMesh le plus proche s'il n'y est pas déjà
        bool trouve = NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 50f, NavMesh.AllAreas);

        if (!agent.isOnNavMesh && trouve) agent.Warp(hit.position);
        StartCoroutine(GererDeplacement());
        StartCoroutine(EmotesPeriodiques());
    }

    void Update()
    {
        // La vitesse de poursuite monte progressivement, sinon elle revient à la vitesse de départ
        if (enPoursuite)
        {
            vitessePoursuite = Mathf.MoveTowards(vitessePoursuite, vitesseMax, gainVitesse * Time.deltaTime);
        }
        else
        {
            vitessePoursuite = vitesseDepart;
        }

        // Déclenche la mort quand les points de vie globaux tombent à 0
        if (pvGlobaux <= 0 && !estMort)
        {
            Mort();
        }
    }

    // Retire un point de vie global quand une munition touche le méchant, puis détruit la munition
    void OnCollisionEnter(Collision collision)
    {
        if (estMort) { return; }

        if (collision.gameObject.CompareTag("munition"))
        {
            pvGlobaux--;
            Destroy(collision.gameObject);
        }
    }

    // Boucle principale qui fait attaquer de près, poursuivre à distance moyenne, retourner à la position initiale sinon
    IEnumerator GererDeplacement()
    {
        while (!estMort)
        {
            if (joueur == null)
            {
                yield return null;
                continue;
            }

            // Le méchant ne bouge pas tant qu'il est gelé
            if (estGele)
            {
                yield return null;
                continue;
            }

            Vector3 direction = joueur.transform.position - transform.position;
            float distance = direction.magnitude;

            // Suffisamment proche il s'arrête et attaque
            if (distance <= 5f)
            {
                enPoursuite = false;
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                LancerAttaqueAleatoire();
                Debug.Log("attaque");

                yield return new WaitForSeconds(1f);
                ArreterAttaques();
            }
            // Dans la zone de poursuite il court vers le joueur
            else if (distance < distancePoursuite && peutBouger)
            {
                enPoursuite = true;
                if (!estGele) agent.isStopped = false;
                agent.speed = vitessePoursuite;

                // Prévoie la trajectoire du joueur en anticipant son mouvement avec le drift
                Vector3 cible = joueur.transform.position;
                if (rbJoueur != null) { cible += rbJoueur.linearVelocity * drift; }
                agent.SetDestination(cible);
            }
            // Si il est trop loin il retourne à sa position initiale
            else
            {
                enPoursuite = false;
                if (!estGele) agent.isStopped = false;
                agent.speed = vitesseRetour;
                agent.SetDestination(positionInitiale);
            }

            // Envoie la vitesse réelle à l'Animator
            animator.SetFloat("vitesse", agent.velocity.magnitude);

            yield return null;
        }
    }



    // Gèle le méchant pendant une durée
    public void Geler(float duree)
    {
        if (estMort) { return; }
        if (geleRoutine != null) StopCoroutine(geleRoutine);
        geleRoutine = StartCoroutine(GelRoutine(duree));
    }

    // Arrête l'agent pendant la durée du gel, puis le relâche
    IEnumerator GelRoutine(float duree)
    {
        estGele = true;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        yield return new WaitForSeconds(duree);
        estGele = false;
        if (!estMort) agent.isStopped = false;
    }

    // Un tir du joueur fait réagir le méchant avec une emote à une chance sur trois
    public void ReagirAuTir()
    {
        if (estMort || estGele) { return; }

        // Probabilité de faire une emote aléatoirement (1/3)
        // Code basé sur : https://discussions.unity.com/t/making-random-range-generate-a-value-with-probability/586731
        int[] valeurs = { 0, 0, 1 };
        int probabilite = valeurs[Random.Range(0, valeurs.Length)];

        // Une chance sur 3 de réagir au tir
        if (probabilite == 0) { return; }

        // Choisir une emote aléatoirement
        int i = Random.Range(1, 8);

        if (i == 1) { animator.SetTrigger("emote01"); }
        else if (i == 2) { animator.SetTrigger("emote02"); }
        else if (i == 3) { animator.SetTrigger("emote03"); }
        else if (i == 4) { animator.SetTrigger("emote04"); }
        else if (i == 5) { animator.SetTrigger("emote05"); }
        else if (i == 6) { animator.SetTrigger("emote06"); }
        else { animator.SetTrigger("emote07"); }
    }

    // Joue une emote aléatoire à intervalles aléatoires
    IEnumerator EmotesPeriodiques()
    {
        while (!estMort)
        {
            yield return new WaitForSeconds(Random.Range(delaiEmoteMin, delaiEmoteMax));
            if (estMort) yield break;
            if (estGele) continue;

            // Choisir une emote aléatoirement
            int i = Random.Range(1, 8);

            if (i == 1) { animator.SetTrigger("emote01"); }
            else if (i == 2) { animator.SetTrigger("emote02"); }
            else if (i == 3) { animator.SetTrigger("emote03"); }
            else if (i == 4) { animator.SetTrigger("emote04"); }
            else if (i == 5) { animator.SetTrigger("emote05"); }
            else if (i == 6) { animator.SetTrigger("emote06"); }
            else { animator.SetTrigger("emote07"); }
        }
    }

    // Choisit une des trois attaques au hasard et l'active
    void LancerAttaqueAleatoire()
    {
        ArreterAttaques();

        int i = Random.Range(1, 4);
        if (i == 1) { animator.SetBool("attaque01", true); }
        else if (i == 2) { animator.SetBool("attaque02", true); }
        else { animator.SetBool("attaque03", true); }
    }

    // Désactive les trois attaques
    void ArreterAttaques()
    {
        animator.SetBool("attaque01", false);
        animator.SetBool("attaque02", false);
        animator.SetBool("attaque03", false);
    }

    // Arrête le méchant, joue son, animation de mort et programme sa destruction
    void Mort()
    {
        estMort = true;

        // Ajouter un point au score de la partie
        int score = PlayerPrefs.GetInt("score", 0) + 1;
        PlayerPrefs.SetInt("score", score);

        // Ajouter un point au score total
        PlayerPrefs.SetInt("totalScore", PlayerPrefs.GetInt("totalScore", 0) + 1);

        // Sauvegarder le meilleur score
        if (score > PlayerPrefs.GetInt("MeilleurScore", 0))
        {
            PlayerPrefs.SetInt("MeilleurScore", score);
        }

        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        ArreterAttaques();

        SonAleatoire();
        animationAleatoire();
        StartCoroutine(DestructionDelai());
    }

    // Joue un des trois sons de mort au hasard
    void SonAleatoire()
    {
        int i = Random.Range(1, 4);
        if (i == 1) { randomMortClip = mortClip01; }
        else if (i == 2) { randomMortClip = mortClip02; }
        else if (i == 3) { randomMortClip = mortClip03; }
        audioSource.PlayOneShot(randomMortClip);
    }

    // Déclenche une des trois animations de mort au hasard
    void animationAleatoire()
    {
        int i = Random.Range(1, 4);
        if (i == 1) { animator.SetTrigger("mort01"); }
        else if (i == 2) { animator.SetTrigger("mort02"); }
        else if (i == 3) { animator.SetTrigger("mort03"); }
    }

    // Attend la fin de l'animation de mort, 2 secondes si aucune n'est assignée puis détruit le méchant
    IEnumerator DestructionDelai()
    {
        float delai = mortAnim != null ? mortAnim.length : 2f;
        yield return new WaitForSeconds(delai);
        Destroy(gameObject);
    }
}