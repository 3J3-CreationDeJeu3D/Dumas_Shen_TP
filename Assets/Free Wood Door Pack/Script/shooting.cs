using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class shooting : MonoBehaviour
{
    [Header("Raycast de tir")]
    [SerializeField] float longueur = 2f;

    [SerializeField] Rigidbody prefabProjectile;
    [SerializeField] Transform cam;
    [SerializeField] Rigidbody joueur;

    [Header("Inputs de tir")]
    [SerializeField] InputAction tirAction;
    [SerializeField] InputAction rechargementAction;

    [Header("Inputs de tir")]
    [SerializeField] Animator animator;

    [Header("Variables de tir")]
    [SerializeField] float force = 200f;
    [SerializeField] bool flagTir = true;
    public float cooldown = 2f;
    public int recul = 30;
    public int munitions = 10;
    public int munitionsActives = 2;
    public int munitionsCapacite = 2;

    void OnEnable()
    {
        tirAction.Enable();
        rechargementAction.Enable();
    }
    void OnDisable()
    {
        tirAction.Disable();
        rechargementAction.Disable();
    }

    void Update()
    {
        if (tirAction.WasPressedThisFrame()) { Tirer(); }
        if (rechargementAction.WasPressedThisFrame()) { Rechargement(); }

        // Sécurité Fallback pour éviter que le nombre de munitions ne devienne négatif
        if (munitions <= 0) { munitions = 0; }
    }

    // Créer un rayon vers l'avant du joueur
    Ray CreerRayon()
    {
        return new Ray(cam.position, cam.forward);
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
        if (munitionsActives > 0 && flagTir == true)
        {
            // Affecter le rayon retourné par la fonction à une variable
            Ray rayon = CreerRayon();

            // Instancier et propulser le projectile avec la direction du rayon
            Rigidbody projectileInstance = Instantiate(prefabProjectile, rayon.origin, Quaternion.LookRotation(rayon.direction));
            projectileInstance.AddForce(rayon.direction * force, ForceMode.Impulse);

            //Déclencher l'animation de tir
            // animator.SetTrigger("tir");

            // Appeler la fonction de recul après le tir
            Recul();

            // Décrémenter le nombre de munitions
            munitionsActives--;

            // Enclencher le cooldown de tir avec un flag bool pour éviter un tir continu
            flagTir = false;
            StartCoroutine(CooldownTir());
        }

        else
        {
            return;
        }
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
        // Déclencher l'animation de rechargement
        // animator.SetBool("rechargement, true");

        while (munitionsActives < munitionsCapacite && munitions > 0)
        {
            munitionsActives++;
            munitions--;
        }
    }

    IEnumerator CooldownTir()
    {
        yield return new WaitForSeconds(cooldown);
        flagTir = true;
    }


}
