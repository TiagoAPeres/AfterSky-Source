using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Grappling : MonoBehaviour
{
    [Header ("Animation")]
    public Animator animator;
    private int animGrapple;

    public GameObject explosionPrefab;

    private GameObject grappleCollider;

    private PlayerMovement pm;
     public AudioSource ExplosionSound;
    public Transform cam;
    public Transform gunTip;
    public LayerMask whatIsGrappleable;
    public LineRenderer lr;
    public Slider slider;

    [Header("Grappling")]
    public float maxGrappleDistance;
    public float grappleDelayTime;
    public float overshootYAxis;

    private Vector3 grapplePoint;

    public AudioSource grappleSound;

    [Header("Cooldown")]
    public float grapplingCd;
    private float grapplingCdTimer;

    public KeyCode grappleKey = KeyCode.Mouse1;

    private bool grappling;

    private void Start()
    {
        pm = GetComponent<PlayerMovement>();
        animGrapple = Animator.StringToHash("isGrappling");
    }

    private void Update()
    {
        if (Input.GetKeyDown(grappleKey)) StartGrapple();

        if (grapplingCdTimer < 1) grapplingCdTimer += Time.deltaTime;
        //Debug.Log(grapplingCdTimer);
        slider.value = 1f - grapplingCdTimer;

        animator.SetBool(animGrapple, grappling);
    }

    private void LateUpdate()
    {
        if (grappling) lr.SetPosition(0, gunTip.position);
    }

    private void StartGrapple()
    {
        if (grapplingCdTimer < 1) return;

        if (grappleSound.isPlaying == false)
        {
            grappleSound.Play();

        }

        grappling = true;

        pm.freeze = true;

        RaycastHit hit;
        if (Physics.Raycast(cam.position, cam.forward, out hit, maxGrappleDistance, whatIsGrappleable))
        {
            Debug.Log(hit.collider.gameObject.layer);
            grapplePoint = hit.point;
            if(hit.collider.gameObject.layer == 13)
            {
                grappleCollider = hit.collider.transform.GetChild(0).gameObject;
                hit.collider.transform.GetChild(0).gameObject.SetActive(true);
                Invoke(nameof(ExecuteGrapple), grappleDelayTime);
            }
            else if (hit.collider.gameObject.layer == 21)
            {
                Invoke(nameof(StopGrapple), grappleDelayTime);
            }
            else if (hit.collider.gameObject.layer == 17)
            {
                GameObject explosion = Instantiate(explosionPrefab, hit.collider.transform.position, hit.collider.transform.rotation);
                hit.collider.transform.root.gameObject.SetActive(false);
                Invoke(nameof(StopGrapple), grappleDelayTime);
                ExplosionSound.Play();
            }
            
        }
        else
        {
            grapplePoint = cam.position + cam.forward * maxGrappleDistance;

            Invoke(nameof(StopGrapple), grappleDelayTime);
        }

        lr.enabled = true;
        lr.SetPosition(1, grapplePoint);
    }

    private void ExecuteGrapple()
    {
        pm.freeze = false;

        Vector3 lowestPoint = new Vector3(transform.position.x, transform.position.y - 1f, transform.position.z);

        float grapplePointRelativeYPos = grapplePoint.y - lowestPoint.y;
        float highestPointOnArc = grapplePointRelativeYPos + overshootYAxis;

        if (grapplePointRelativeYPos < 0) highestPointOnArc = overshootYAxis;

        pm.JumpToPosition(grapplePoint, highestPointOnArc);

        Invoke(nameof(StopGrapple), 1f);

        
    }

    public void StopGrapple()
    {
        
        pm.freeze = false;

        grappling = false;

        grapplingCdTimer = grapplingCd;

        lr.enabled = false;

        if (grappleCollider && grappleCollider.name == "Grapple")
            grappleCollider.SetActive(false);
    }

    public bool IsGrappling()
    {
        return grappling;
    }

    public Vector3 GetGrapplePoint()
    {
        return grapplePoint;
    }
}