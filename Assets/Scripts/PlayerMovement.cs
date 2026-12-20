//Code des mouvements basé essentiellement sur : https://www.youtube.com/watch?v=XAC8U9-dTZU

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    /*****************************/
    /******Ma conception #1*******/
    /*****************************/

    // État personnage enum
    public enum EtatPerso
    {
        LIBRE,
        MORT,
        RECHARGEMENT,
    }

    [Header("État du personnage")]
    public EtatPerso etatPerso = EtatPerso.LIBRE;

    [Header("Contrôles")]
    [SerializeField] InputAction mouvementAction;
    [SerializeField] InputAction regardAction;
    [SerializeField] InputAction sautAction;
    [SerializeField] InputAction accroupirAction;
    [SerializeField] InputAction reappaitreAction;

    [Header("Animation")]
    [SerializeField] Animator animator;

    [Header("Sons")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip dashClip;
    [SerializeField] AudioClip jumpClip;

    // Activer les commandes du joueur.
    void OnEnable()
    {
        mouvementAction.Enable();
        regardAction.Enable();
        sautAction.Enable();
        accroupirAction.Enable();
        reappaitreAction.Enable();
    }

    // Désactiver les commandes avec le composant.
    void OnDisable()
    {
        mouvementAction.Disable();
        regardAction.Disable();
        sautAction.Disable();
        accroupirAction.Disable();
        reappaitreAction.Disable();
    }

    /*****************************/
    /***Fin de ma conception #1***/
    /*****************************/

    [Header("Caméra et orientation")]
    public Transform playerCam;
    public Transform orientation;

    private Rigidbody rb;

    private float xRotation;
    [Header("Sensibilité de la souris")]
    [SerializeField] private float sensitivity = 0.1f;
    private float desiredX;

    [Header("Déplacement")]
    public float moveSpeed = 4500;
    public float maxSpeed = 20;

    // Angle max d'une surface pour être considérée comme du sol (marchable).
    // Mets-le un peu au-dessus de l'angle de la pente la plus raide que tu veux marcher.
    [Header("Détection du sol")]
    public bool grounded;
    public LayerMask whatIsGround;
    public float maxSlopeAngle = 55f;

    private Vector3 crouchScale = new Vector3(1, 0.5f, 1);
    private Vector3 playerScale;

    [Header("Glissade")]
    public float slideForce = 400;

    private bool readyToJump = true;

    [Header("Délai entre les sauts")]
    [SerializeField] private float jumpCooldown = 0.25f;

    [Header("Saut")]
    public float jumpForce = 550f;

    // Les surfaces entre maxSlopeAngle et maxClimbAngle sont grimpables en avançant contre elles.
    [Header("Grimpe")]
    [SerializeField] private float maxClimbAngle = 100f;
    [SerializeField] private float climbAcceleration = 25f;
    [SerializeField] private float climbStick = 5f;

    float x, y;
    bool jumping, crouching, reapparaitre;

    private Vector3 normalVector = Vector3.up;
    private bool cancellingGrounded;

    // Vrai pendant une physique si le joueur touche une surface grimpable.
    private bool climbing;
    private Vector3 climbNormal = Vector3.up;

    // Récupérer le corps physique du joueur.
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        // Mémoriser la taille initiale avant tout accroupissement.
        playerScale = transform.localScale;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Appliquer les forces au rythme de la simulation physique.
    private void FixedUpdate()
    {
        Movement();
    }

    /*****************************/
    /******Ma conception #2*******/
    /*****************************/

    private void Update()
    {
        MyInput();
        if (etatPerso != EtatPerso.MORT)
        {
            Look();
        }
    }

    // Nouveau systeme d'Input lié à l'état du personnage selon le enum
    private void MyInput()
    {
        // Neutraliser les commandes de déplacement hors de l'état libre.
        if (etatPerso != EtatPerso.LIBRE)
        {
            x = 0;
            y = 0;
            jumping = false;
            crouching = false;
            return;
        }

        // Définir la valeur de chaque variable de input
        // selon la valeur enregistrée du input en question
        x = mouvementAction.ReadValue<Vector2>().x;
        y = mouvementAction.ReadValue<Vector2>().y;
        jumping = sautAction.IsPressed();
        crouching = accroupirAction.IsPressed();
        reapparaitre = reappaitreAction.IsPressed();

        // Réapparition
        if (reapparaitre)
        {
            Reappaitre();
        }

        //Accroupissement
        if (accroupirAction.WasPressedThisFrame())
        {
            StartCrouch();
        }

        if (accroupirAction.WasReleasedThisFrame())
        {
            StopCrouch();
        }
    }

    private bool canSlide = true;

    private void StartCrouch()
    {
        transform.localScale = crouchScale;
        transform.position = new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z);
        if (rb.linearVelocity.magnitude > 0.5f)
        {
            if (canSlide)
            {
                StartCoroutine(CooldownSliding());
            }
        }
    }

    // Déclencher la glissade puis attendre une seconde avant la suivante.
    IEnumerator CooldownSliding()
    {
        canSlide = false;
        animator.SetTrigger("isSliding");
        audioSource.PlayOneShot(dashClip);
        rb.AddForce(orientation.transform.forward * slideForce);
        yield return new WaitForSeconds(1f);
        canSlide = true;
    }

    /*****************************/
    /***Fin de ma conception #2***/
    /*****************************/

    // Rétablir la taille et la hauteur du joueur.
    private void StopCrouch()
    {
        transform.localScale = playerScale;
        transform.position = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
    }

    private void Movement()
    {
        // Lire puis réinitialiser le drapeau de grimpe (OnCollisionStay le remet à vrai s'il y a contact).
        bool grimpe = climbing;
        climbing = false;

        // MODIFICATION
        // Freiner au sol (et en grimpe) et renforcer la gravité en l'air.
        rb.linearDamping = (grounded || grimpe) ? 3f : 0f;
        if (!grounded && !grimpe)
        {
            rb.AddForce(Vector3.down * Time.deltaTime * 1000, ForceMode.Acceleration);
        }
        // FIN MODIFICATION

        // Mesurer la vitesse selon les axes du joueur.
        Vector2 mag = FindVelRelativeToLook();
        float xMag = mag.x;
        float yMag = mag.y;

        // Sauter si le délai est écoulé et la commande active.
        if (readyToJump && jumping)
        {
            Jump();
        }

        /*****************************/
        /******Ma conception #5*******/
        /*****************************/

        // Si on avance contre une surface raide, on est poussé vers le haut le long de celle-ci.
        if (grimpe && y > 0)
        {
            // Direction "vers le haut" qui suit la surface.
            Vector3 haut = Vector3.ProjectOnPlane(Vector3.up, climbNormal).normalized;
            rb.AddForce(haut * climbAcceleration, ForceMode.Acceleration);

            // Coller le joueur à la surface pour qu'il ne s'en décolle pas.
            rb.AddForce(-climbNormal * climbStick, ForceMode.Acceleration);
        }

        /*****************************/
        /***Fin de ma conception #5***/
        /*****************************/

        // Maintenir le joueur au sol pendant la glissade.
        if (crouching && grounded && readyToJump)
        {
            rb.AddForce(Vector3.down * Time.deltaTime * 3000);
            return;
        }

        // Limiter la vitesse sur chaque axe.
        if (x > 0 && xMag > maxSpeed) x = 0;
        if (x < 0 && xMag < -maxSpeed) x = 0;
        if (y > 0 && yMag > maxSpeed) y = 0;
        if (y < 0 && yMag < -maxSpeed) y = 0;

        float multiplier = 1f;
        float multiplierV = 1f;

        // Réduire le contrôle en l'air.
        if (!grounded)
        {
            multiplier = 0.5f;
            multiplierV = 0.5f;
        }

        // Annuler la poussée avant pendant la glissade.
        if (grounded && crouching)
        {
            multiplierV = 0f;
        }

        // MODIFICATION
        // Adapter les forces à la pente du sol.
        Vector3 avant = Vector3.ProjectOnPlane(orientation.transform.forward, normalVector);
        Vector3 droite = Vector3.ProjectOnPlane(orientation.transform.right, normalVector);
        avant = avant.sqrMagnitude > 0.0001f ? avant.normalized : Vector3.zero;
        droite = droite.sqrMagnitude > 0.0001f ? droite.normalized : Vector3.zero;

        rb.AddForce(avant * y * moveSpeed * Time.deltaTime * multiplier * multiplierV);
        rb.AddForce(droite * x * moveSpeed * Time.deltaTime * multiplier);
        // FIN MODIFICATION
    }

    private void Jump()
    {
        if (grounded && readyToJump)
        {
            readyToJump = false;

            // Combiner la verticale et la normale du sol pour sauter.
            rb.AddForce(Vector2.up * jumpForce * 1.5f);
            rb.AddForce(normalVector * jumpForce * 0.5f);

            animator.SetTrigger("inAir");
            audioSource.PlayOneShot(jumpClip);

            // Ajuster la vitesse verticale au départ du saut.
            Vector3 vel = rb.linearVelocity;
            if (rb.linearVelocity.y < 0.5f)
            {
                rb.linearVelocity = new Vector3(vel.x, 0, vel.z);
            }
            else if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector3(vel.x, vel.y / 2, vel.z);
            }

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    private void Look()
    {
        /*****************************/
        /******Ma conception #3*******/
        /*****************************/

        // Variables pour la gestion
        // de la camera en premiere personne à la souris
        Vector2 mouvementSouris = regardAction.ReadValue<Vector2>();
        float mouseX = mouvementSouris.x * sensitivity;
        float mouseY = mouvementSouris.y * sensitivity;

        /*****************************/
        /***Fin de ma conception #3***/
        /*****************************/

        // Calculer la rotation horizontale à partir du regard actuel.
        Vector3 rot = playerCam.transform.localRotation.eulerAngles;
        desiredX = rot.y + mouseX;

        // Limiter le regard vertical à 90 degrés dans chaque sens.
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Incliner la caméra sans incliner les axes de déplacement.
        playerCam.transform.localRotation = Quaternion.Euler(xRotation, desiredX, 0);
        orientation.transform.localRotation = Quaternion.Euler(0, desiredX, 0);
    }

    /*****************************/
    /******Ma conception #4*******/
    /*****************************/

    private void Reappaitre()
    {
        // Replacer le joueur et annuler ses vitesses.
        rb.transform.localPosition = new Vector3(0, 2.5f, 0);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    /*****************************/
    /***Fin de ma conception #4***/
    /*****************************/

    // Décomposer la vitesse selon la direction du regard.
    public Vector2 FindVelRelativeToLook()
    {
        float lookAngle = orientation.transform.eulerAngles.y;
        float moveAngle = Mathf.Atan2(rb.linearVelocity.x, rb.linearVelocity.z) * Mathf.Rad2Deg;

        float u = Mathf.DeltaAngle(lookAngle, moveAngle);
        float v = 90 - u;

        float magnitue = rb.linearVelocity.magnitude;
        float yMag = magnitue * Mathf.Cos(u * Mathf.Deg2Rad);
        float xMag = magnitue * Mathf.Cos(v * Mathf.Deg2Rad);

        return new Vector2(xMag, yMag);
    }

    // Comparer la pente à l'angle maximal autorisé.
    private bool IsFloor(Vector3 v)
    {
        float angle = Vector3.Angle(Vector3.up, v);
        return angle < maxSlopeAngle;
    }

    private void OnCollisionStay(Collision other)
    {
        // Ignorer les surfaces exclues du masque de sol.
        int layer = other.gameObject.layer;
        if (whatIsGround != (whatIsGround | (1 << layer))) { return; }

        // Vérifier la normale de chaque point de contact.
        for (int i = 0; i < other.contactCount; i++)
        {
            Vector3 normal = other.contacts[i].normal;
            if (IsFloor(normal))
            {
                grounded = true;
                cancellingGrounded = false;
                normalVector = normal;
                CancelInvoke(nameof(StopGrounded));
            }
            // Surface trop raide pour être du sol, mais assez verticale pour être grimpée.
            else if (Vector3.Angle(Vector3.up, normal) <= maxClimbAngle)
            {
                climbing = true;
                climbNormal = normal;
            }
        }

        // Prévoir la perte de contact si aucun sol valide n'est détecté à nouveau.
        float delay = 3f;
        if (!cancellingGrounded)
        {
            cancellingGrounded = true;
            Invoke(nameof(StopGrounded), Time.deltaTime * delay);
        }
    }

    private void StopGrounded()
    {
        grounded = false;
    }
}