using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MeleeNavMesh : MonoBehaviour
{

    private NavMeshAgent agent;
    public Transform target;
    public Waypoint[] waypoints;
    public float chaseRadius;
    public float pushForce;
    public AudioSource pushSound;

    private GameObject shield;
    [SerializeField] float shieldedRadius;

    [Header ("Animation")]
    public Animator animator;
    private int animPush;


    private int i;

    // Start is called before the first frame update
    void Start()
    {
        i = Random.Range(0, waypoints.Length);
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(waypoints[i].transform.position);
        animPush = Animator.StringToHash("pushing");
        shield = transform.GetChild(0).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        var currentDistance = Vector3.Distance(transform.position, target.transform.position); 
        if (currentDistance < chaseRadius)
        {
            GoToTargets();
        }
        else
        {
            IsAtDestinations(agent);
        }

        if (currentDistance < shieldedRadius)
        {
            shield.SetActive(false);
        }
        else
        {
            shield.SetActive(true);
        }
        
       //Debug.Log(currentDistance);
    }

    public void IsAtDestinations(NavMeshAgent a)
    {
        if (!a.pathPending)
        {
            if (a.remainingDistance <= a.stoppingDistance)
            {
                if (!a.hasPath || a.velocity.sqrMagnitude == 0f)
                {
                    i = Random.Range(0, waypoints.Length);
                    a.SetDestination(waypoints[i].transform.position);
                }
            }
        }
        return;
    }

    public void GoToTargets()
    {
        agent.SetDestination(target.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.collider.GetComponent<Rigidbody>();



        if (collision.collider.name == "Player")
        {
            Debug.Log("hit");
            animator.SetTrigger(animPush);
            Vector3 direction = collision.transform.position - transform.position;
            direction.y = 0;
            rb.AddForce(direction.normalized * pushForce, ForceMode.Impulse);
            pushSound.Play();
        }
        
        //Debug.Log(collision.collider.name);
    }
  
}
