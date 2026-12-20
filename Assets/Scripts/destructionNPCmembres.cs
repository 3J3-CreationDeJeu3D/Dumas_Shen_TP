using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class destructionNPCmembres : MonoBehaviour
{
    public enum Partie { brasDroit, brasGauche, corps, jambeDroite, jambeGauche, morceau01, morceau02, morceau03, crane }

    [SerializeField] Partie membre;
    [SerializeField] Animator animator;
    [SerializeField] AnimationClip blessureAnim;
    [SerializeField] Material blessure;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip destructionClip01;
    [SerializeField] AudioClip destructionClip02;
    [SerializeField] AudioClip destructionClip03;
    [SerializeField] AudioClip randomDestructionClip;
    [SerializeField] int pv = 2;

    Renderer rend;

    void Awake()
    {
        if (animator == null) { animator = GetComponentInParent<Animator>(); }
        rend = GetComponentInChildren<Renderer>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("munition"))
        {

            // Va chercher le script de destruction global du NPC dont ce membre fait partie
            mechantComportement mechantComportement = GetComponentInParent<mechantComportement>();

            // Évite de relancer une blessure sur un mob déjà mort
            if (mechantComportement.pvGlobaux <= 0) { return; }

            SonAleatoire();

            // Décrémenter les points de vie du membre du NPC et le détruire si les points de vie sont inférieurs ou égaux à 0 ainsiq que décrémenter les points de vie globaux du NPC
            pv--;

            // Le membre touché devient rouge
            if (rend != null)
            {
                Material[] mats = rend.materials;
                mats[0] = blessure;
                rend.materials = mats;
            }

            animator.SetInteger("membreTouche", (int)membre);
            animator.SetTrigger("blessure");
            mechantComportement.Geler(blessureAnim != null ? blessureAnim.length : 0.5f);

            if (pv <= 0)
            {
                mechantComportement.pvGlobaux--;
                this.gameObject.SetActive(false);
            }
        }
    }

    // Sélectionne un index aléatoirement entre 1 et 3 et joue le clip correspondant à l'index sélectionné
    void SonAleatoire()
    {
        int i = Random.Range(1, 4);
        if (i == 1) { randomDestructionClip = destructionClip01; }
        else if (i == 2) { randomDestructionClip = destructionClip02; }
        else if (i == 3) { randomDestructionClip = destructionClip03; }
        audioSource.PlayOneShot(randomDestructionClip);
    }
}