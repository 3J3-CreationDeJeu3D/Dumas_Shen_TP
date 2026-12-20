using UnityEngine;
using System.Collections;
using TMPro;

public class interactionMunitions : MonoBehaviour
{
    [Header("Sources audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource audioSourceAmbiance;

    [Header("Sons")]
    [SerializeField] AudioClip moquerieClip;
    [SerializeField] AudioClip wowClip;
    [SerializeField] AudioClip yesClip;

    [Header("UI")]

    [SerializeField] TMP_Text buffUI;
    [SerializeField] Animator animatorUI;

    [Header("Buff")]

    [SerializeField] Rigidbody megaBoom;
    [SerializeField] Rigidbody ultraLaser;

    void Start()
    {
        // Aller chercher UI et Animator
        animatorUI = GameObject.Find("buffUI").GetComponent<Animator>();
        buffUI = GameObject.Find("buffUI").GetComponent<TMP_Text>();

        // Lancer le son d'ambiance à l'apparition de l'objet.
        audioSourceAmbiance.loop = true;
        audioSourceAmbiance.PlayOneShot(wowClip);
    }

    void OnTriggerEnter(Collider other)
    {
        // Vérifier si l'objet qui entre en collision est le joueur et ajoute des munitions au joueur si c'est le cas
        if (other.CompareTag("Player"))
        {
            // Récupérer le script de tir
            shooting tir = GameObject.FindWithTag("Player").GetComponentInChildren<shooting>();

            tir.munitions += 5;

            audioSource.PlayOneShot(yesClip);

            // Probabilité de donner une amélioration aléatoire (1/5)
            // Code basé sur : https://discussions.unity.com/t/making-random-range-generate-a-value-with-probability/586731
            int[] valeurs = { 0, 0, 0, 0, 1 };
            int probabilite = valeurs[Random.Range(0, valeurs.Length)];

            // Une chance sur 5 de donner un buff
            if (probabilite == 0) { Destroy(this.gameObject); return; }

            // Choisir un buff aléatoirement puis l'afficher sur le UI
            int i = Random.Range(1, 6);
            if (i == 1) { tir.cooldown = tir.cooldown /= 2; animatorUI.SetTrigger("buff"); buffUI.text = "AK-47"; }
            else if (i == 2) { tir.recul /= 2; animatorUI.SetTrigger("buff"); buffUI.text = "0 RECUL"; }
            else if (i == 3) { tir.recul *= 2; animatorUI.SetTrigger("buff"); buffUI.text = "MAX RECUL"; }
            else if (i == 4) { tir.munitionsCapacite *= 2; animatorUI.SetTrigger("buff"); buffUI.text = "POCKET DIMENSION"; }
            else
            {
                if (tir.prefabProjectile == megaBoom || tir.prefabProjectile == ultraLaser)
                {
                    tir.prefabProjectile = ultraLaser;
                    animatorUI.SetTrigger("buff");
                    buffUI.text = "ANNIHILATION";
                }
                else
                {
                    tir.prefabProjectile = megaBoom;
                    animatorUI.SetTrigger("buff");
                    buffUI.text = "MEGA BOOM";
                }
            }

            Destroy(this.gameObject);
        }

        // Vérifie si un méchant entre en collision avec l'objet de munitions puis appel la fonction de destruction après une coroutine si c'est le cas
        else if (other.CompareTag("mechant"))
        {
            audioSource.PlayOneShot(moquerieClip);
            StartCoroutine(DestructionDelai());
        }

        // Ignorer les autres objets.
        else
        {
            return;
        }
    }

    // Coroutine qui attend 2 secondes avant de détruire l'objet de munitions
    IEnumerator DestructionDelai()
    {
        yield return new WaitForSeconds(2f);
        Destroy(this.gameObject);
    }
}
