// Code essentiellement inspiré de :
// https://www.youtube.com/watch?v=TYzZsBl3OI0
// https://www.youtube.com/watch?v=Xgh4v1w5DxU

using UnityEngine;
using UnityEngine.InputSystem;

public class GrapplingSwingingMecanics : MonoBehaviour
{
    /*****************************/
    /******Ma conception #1*******/
    /*****************************/

    // État du grappin enum
    public enum EtatGrappin
    {
        AUCUN,
        GRAPPIN,
        BALANCEMENT
    }
    public EtatGrappin etatGrappin = EtatGrappin.AUCUN;

    [Header("Controles")]
    [SerializeField] InputAction grappinAction;
    [SerializeField] InputAction balancementAction;

    void OnEnable()
    {
        grappinAction.Enable();
        balancementAction.Enable();
    }

    void OnDisable()
    {
        grappinAction.Disable();
        balancementAction.Disable();
    }

    /*****************************/
    /***Fin de ma conception #1***/
    /*****************************/

    [Header("References")]
    public Transform cam;
    public Transform gunTip;
    public LayerMask whatIsGrappleable;
    public LineRenderer lr;
    private PlayerMovement pm;
    private Rigidbody rb;

    [Header("Grappin")]
    public float maxGrappleDistance = 25f;
    public float grappleDelayTime = 0.25f;
    public float overshootYAxis = 2f;
    public float grapplingCd = 2f;
    private float grapplingCdTimer;

    [Header("Balancement")]
    public float maxSwingDistance = 100f;
    public float spring = 4.5f;
    public float damper = 7f;
    public float massScale = 4.5f;

    private Vector3 grapplePoint;
    private Vector3 cordeActuelle;
    private SpringJoint joint;

    void Awake()
    {
        pm = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody>();
    }

    /*****************************/
    /******Ma conception #2*******/
    /*****************************/

    // Inputs liés à l'état du personnage et à l'état du grappin
    private void Update()
    {
        // Personnage mort : on coupe tout
        if (pm.etatPerso != PlayerMovement.EtatPerso.LIBRE)
        {
            if (etatGrappin != EtatGrappin.AUCUN)
                ArreterTout();
            return;
        }

        if (grapplingCdTimer > 0)
            grapplingCdTimer -= Time.deltaTime;

        if (etatGrappin == EtatGrappin.AUCUN)
        {
            if (grappinAction.WasPressedThisFrame())
                CommencerGrappin();
            else if (balancementAction.WasPressedThisFrame())
                CommencerBalancement();
        }
        else if (etatGrappin == EtatGrappin.BALANCEMENT && balancementAction.WasReleasedThisFrame())
        {
            ArreterBalancement();
        }
    }

    /*****************************/
    /***Fin de ma conception #2***/
    /*****************************/

    private void LateUpdate()
    {
        if (etatGrappin == EtatGrappin.AUCUN || !lr) return;

        cordeActuelle = Vector3.Lerp(cordeActuelle, grapplePoint, Time.deltaTime * 8f);

        lr.SetPosition(0, gunTip.position);
        lr.SetPosition(1, cordeActuelle);
    }

    /************ GRAPPIN ************/

    private void CommencerGrappin()
    {
        if (grapplingCdTimer > 0) return;

        RaycastHit hit;
        if (!Physics.Raycast(cam.position, cam.forward, out hit, maxGrappleDistance, whatIsGrappleable))
            return;

        etatGrappin = EtatGrappin.GRAPPIN;
        grapplePoint = hit.point;
        ActiverCorde();

        Invoke(nameof(ExecuterGrappin), grappleDelayTime);
    }

    private void ExecuterGrappin()
    {
        float lowestY = transform.position.y - 1f;
        float grapplePointRelativeYPos = grapplePoint.y - lowestY;
        float highestPointOnArc = grapplePointRelativeYPos + overshootYAxis;

        if (grapplePointRelativeYPos < 0) highestPointOnArc = overshootYAxis;

        rb.linearVelocity = CalculerVitesseSaut(transform.position, grapplePoint, highestPointOnArc);

        Invoke(nameof(ArreterGrappin), 1f);
    }

    private void ArreterGrappin()
    {
        etatGrappin = EtatGrappin.AUCUN;
        grapplingCdTimer = grapplingCd;
        DesactiverCorde();
    }

    // Vitesse de départ pour atteindre un point en arc
    private Vector3 CalculerVitesseSaut(Vector3 depart, Vector3 arrivee, float hauteurArc)
    {
        float gravity = Physics.gravity.y;
        float deplacementY = arrivee.y - depart.y;
        Vector3 deplacementXZ = new Vector3(arrivee.x - depart.x, 0f, arrivee.z - depart.z);

        Vector3 vitesseY = Vector3.up * Mathf.Sqrt(-2 * gravity * hauteurArc);
        Vector3 vitesseXZ = deplacementXZ / (Mathf.Sqrt(-2 * hauteurArc / gravity)
            + Mathf.Sqrt(2 * (deplacementY - hauteurArc) / gravity));

        return vitesseXZ + vitesseY;
    }

    /********** BALANCEMENT **********/

    private void CommencerBalancement()
    {
        RaycastHit hit;
        if (!Physics.Raycast(cam.position, cam.forward, out hit, maxSwingDistance, whatIsGrappleable))
            return;

        etatGrappin = EtatGrappin.BALANCEMENT;
        grapplePoint = hit.point;

        joint = gameObject.AddComponent<SpringJoint>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = grapplePoint;

        float distance = Vector3.Distance(transform.position, grapplePoint);
        joint.maxDistance = distance * 0.8f;
        joint.minDistance = distance * 0.25f;

        joint.spring = spring;
        joint.damper = damper;
        joint.massScale = massScale;

        ActiverCorde();
    }

    private void ArreterBalancement()
    {
        if (joint) Destroy(joint);
        etatGrappin = EtatGrappin.AUCUN;
        DesactiverCorde();
    }

    /************ OUTILS ************/

    public void ArreterTout()
    {
        CancelInvoke();
        if (joint) Destroy(joint);
        etatGrappin = EtatGrappin.AUCUN;
        DesactiverCorde();
    }

    private void ActiverCorde()
    {
        if (!lr) return;
        lr.positionCount = 2;
        cordeActuelle = gunTip.position;
    }

    private void DesactiverCorde()
    {
        if (!lr) return;
        lr.positionCount = 0;
    }

    public bool IsGrappling()
    {
        return etatGrappin != EtatGrappin.AUCUN;
    }

    public Vector3 GetGrapplePoint()
    {
        return grapplePoint;
    }
}