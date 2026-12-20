using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class shooting : MonoBehaviour
{

    [Header("Raycast de tir")]
    [SerializeField] float longueur = 2f;
    public Rigidbody prefabProjectile;
    public Rigidbody ultraLaser;
    [SerializeField] Transform cam;
    [SerializeField] Transform mire;
    [SerializeField] Rigidbody joueur;

    [Header("Commandes de tir")]
    [SerializeField] InputAction tirAction;
    [SerializeField] InputAction rechargementAction;
    [SerializeField] InputAction aimAction;

    [Header("Animation")]
    [SerializeField] Animator animator;
    [SerializeField] Animator consignesUI;
    [SerializeField] AnimationClip reload;
    [SerializeField] AnimationClip shoot;

    [Header("Sons")]
    [SerializeField] AudioClip tirClip;
    [SerializeField] AudioClip reloadClip;
    [SerializeField] AudioClip noReloadClip;
    [SerializeField] AudioClip aimClip;
    [SerializeField] AudioSource audioSource;

    [Header("Variables de tir")]
    [SerializeField] float force = 200f;
    [SerializeField] bool flagTir = true;

    [Header("Éclair de tir")]
    [SerializeField] ParticleSystem muzzleFlash01;
    [SerializeField] ParticleSystem muzzleFlash02;
    [SerializeField] Light flashLight;
    [SerializeField] float dureeFlash = 0.5f;

    [Header("Cadence et recul")]
    public float cooldown = 2f;
    public int recul = 30;

    [Header("Munitions")]
    public int munitions = 10;
    public int munitionsActives = 2;
    public int munitionsCapacite = 2;

    private bool reloading;

    void OnEnable()
    {
        tirAction.Enable();
        rechargementAction.Enable();
        aimAction.Enable();
    }

    void OnDisable()
    {
        tirAction.Disable();
        rechargementAction.Disable();
        aimAction.Disable();

        // Réinitialiser les délais quand le script est désactivé.
        StopAllCoroutines();
        flagTir = true;
        reloading = false;
    }

    void Start()
    {
        consignesUI.SetTrigger("nmi");
    }

    void Update()
    {
        if (tirAction.WasPressedThisFrame())
        {
            Tirer();
        }
        if (rechargementAction.WasPressedThisFrame())
        {
            Rechargement();
        }

        // Mettre à jour la visée.
        if (aimAction.IsPressed())
        {
            animator.SetBool("isAiming", true);
        }
        else
        {
            animator.SetBool("isAiming", false);
        }

        // Jouer le Son au moment du click ou en sortie de click
        if (aimAction.WasPressedThisFrame() || aimAction.WasReleasedThisFrame())
        {
            audioSource.PlayOneShot(aimClip);
        }

        // Sécurité Fallback pour éviter que le nombre de munitions ne devienne négatif
        if (munitions <= 0)
        {
            munitions = 0;
        }
    }

    // Créer un rayon vers l'avant du joueur
    Ray CreerRayon()
    {
        return new Ray(mire.position, -mire.up);
    }

    // Dessiner un rayon pour visualiser le tir
    void OnDrawGizmos()
    {
        // Affecter le rayon retourné par la fonction à une variable
        Ray rayon = CreerRayon();

        Gizmos.color = Color.red;
        Gizmos.DrawRay(rayon.origin, rayon.direction * longueur);
    }

    void Tirer()
    {
        // Permettre de tirer uniquement si le joueur a des munitions
        if (munitionsActives > 0 && flagTir == true && reloading == false)
        {
            // Déclencher l'animation de tir
            aimAction.Disable();
            StartCoroutine(CooldownRecul());
            animator.SetTrigger("shooting");

            // Affecter le rayon retourné par la fonction à une variable
            Ray rayon = CreerRayon();

            // Instancier et propulser le projectile avec la direction du rayon
            Rigidbody projectileInstance = Instantiate(prefabProjectile, rayon.origin, Quaternion.LookRotation(rayon.direction));
            projectileInstance.AddForce(rayon.direction * force, ForceMode.Impulse);

            StartCoroutine(SolidificationMunition(projectileInstance));
            audioSource.PlayOneShot(tirClip);

            // Faire réagir les méchants au tir
            foreach (mechantComportement mechant in FindObjectsByType<mechantComportement>(FindObjectsSortMode.None))
            {
                mechant.ReagirAuTir();
            }

            // Appeler la fonction de recul après le tir
            Recul();
            muzzleFlash01.Play();
            muzzleFlash02.Play();
            StartCoroutine(FlashLumiere());

            // Décrémenter le nombre de munitions
            munitionsActives--;

            // Enclencher le cooldown de tir avec un flag bool pour éviter un tir continu
            if (flagTir)
            {
                StartCoroutine(CooldownTir());
            }
        }
        else
        {
            return;
        }
    }

    // Éteindre la lumière une fois la durée du flash écoulée.
    IEnumerator FlashLumiere()
    {
        flashLight.enabled = true;
        yield return new WaitForSeconds(dureeFlash);
        flashLight.enabled = false;
    }

    // Rétablir la visée après l'animation de tir.
    IEnumerator CooldownRecul()
    {
        yield return new WaitForSeconds(shoot.length);
        aimAction.Enable();
    }

    // Applique une force de recul au joueur dans la direction opposée du tir
    void Recul()
    {
        // Affecter le rayon retourné par la fonction à une variable
        Ray rayon = CreerRayon();

        joueur.AddForce(-rayon.direction * recul, ForceMode.Impulse);
    }

    // Une boucle while qui recharge les munitions tant qu'il en reste dépendamment de la capacité du chargeur
    void Rechargement()
    {
        audioSource.PlayOneShot(noReloadClip);

        // Pas de reload si déjà en cours, chargeur plein ou plus de munitions
        if (reloading || munitionsActives >= munitionsCapacite || munitions <= 0)
        {
            return;
        }

        audioSource.PlayOneShot(reloadClip);
        reloading = true;

        while (munitionsActives < munitionsCapacite && munitions > 0)
        {
            munitionsActives++;
            munitions--;
        }

        // Déclencher l'animation de rechargement
        animator.SetTrigger("rechargement");
        StartCoroutine(CooldownReload());
    }

    // Bloquer le prochain tir pendant le délai prévu.
    IEnumerator CooldownTir()
    {
        flagTir = false;
        yield return new WaitForSeconds(cooldown);
        flagTir = true;
    }

    // Attendre la fin de l'animation avant d'autoriser un nouveau tir.
    IEnumerator CooldownReload()
    {
        yield return new WaitForSeconds(reload.length);
        reloading = false;
    }

    // Rendre le projectile solide après un court délai.
    IEnumerator SolidificationMunition(Rigidbody projectileInstance)
    {
        Collider collider = projectileInstance.GetComponent<Collider>();
        yield return new WaitForSeconds(0.03f);

        if (collider != null && prefabProjectile != ultraLaser)
        {
            collider.isTrigger = !collider.isTrigger;
        }
    }

}
