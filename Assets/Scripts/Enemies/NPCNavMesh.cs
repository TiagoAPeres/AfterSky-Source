using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NPCNavMesh : MonoBehaviour
{

    private NavMeshAgent agent;
    public Transform target;
    public Waypoint[] waypoints;
    public float chaseRadius;
    public AudioSource shootSound;

   [Header("Shooting")]
    public float attackRadius;
    public GameObject bulletPrefab;
    public float shootTimeInterval = 1;
    private float shootTimer = 0;


    private int i;

    // Start is called before the first frame update
    void Start()
    {
        i = Random.Range(0, waypoints.Length);
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(waypoints[i].transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        var currentDistance = Vector3.Distance(transform.position, target.transform.position); 
        if (currentDistance < chaseRadius && currentDistance > attackRadius)
        {
            GoToTarget();
        }
        else if (currentDistance < attackRadius)
        {
            //GoToTarget();
            Stop(true);
            Attack();
        }
        else
        {
            IsAtDestination(agent);
        }
        
       //Debug.Log(currentDistance);
    }

    
    public void IsAtDestination(NavMeshAgent a)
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

    //

    public void GoToTarget()
    {
        agent.SetDestination(target.position);
    }

    public void Stop(bool boolean)
    {
        agent.isStopped = boolean;
        agent.ResetPath();
    }

    public void Attack()
    {
        shootTimer += Time.deltaTime;
        if (shootTimer > shootTimeInterval)
        {
            shootTimer = 0;
            //get the rigidbody's velocity get the angle by subtracting the target position by the bullet, normalize it and times it by the speed
            Vector3 direction = (target.position - transform.position).normalized;
            direction.y += 0.2f;
            //spawns the bullet prefab at the desired position pointing fowards without rotation
            GameObject bullet = GameObject.Instantiate(bulletPrefab, transform.position + direction, Quaternion.identity);
            bullet.GetComponent<Rigidbody>().velocity = direction * 20;
            shootSound.Play();

        }
    }



    
}
