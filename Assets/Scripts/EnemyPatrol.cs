using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public Transform player;

    public float detectionRange = 6f;

    private NavMeshAgent agent;
    private Transform currentTarget;
    private bool isChasing = false;
    private bool hasCaughtPlayer = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        currentTarget = pointA;
        agent.SetDestination(currentTarget.position);
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer < detectionRange && CanSeePlayer())
            isChasing = true;
        else
            isChasing = false;

        if (isChasing)
            agent.SetDestination(player.position);
        else
            Patrol();
    }

    void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            if (currentTarget == pointA)
                currentTarget = pointB;
            else
                currentTarget = pointA;

            agent.SetDestination(currentTarget.position);
        }
    }

    bool CanSeePlayer()
    {
        Vector3 directionToPlayer = player.position - transform.position;
        float distanceToPlayer = directionToPlayer.magnitude;

        Ray ray = new Ray(transform.position + Vector3.up * 0.5f, directionToPlayer.normalized);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanceToPlayer))
        {
            if (hit.collider.CompareTag("Player"))
            {
                return true;
            }

            if (hit.collider.CompareTag("Obstacle"))
            {
                return false;
            }
        }

        return false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasCaughtPlayer)
        {
            hasCaughtPlayer = true;
            StartCoroutine(CatchPlayer(other.GetComponent<PlayerHealth>()));
        }
    }

    IEnumerator CatchPlayer(PlayerHealth playerHealth)
    {
        agent.isStopped = true;

        Debug.Log("PLAYER CAUGHT!");

        yield return new WaitForSeconds(0.2f);

        if (playerHealth != null)
        {
            playerHealth.RespawnPlayer();
        }

        agent.isStopped = false;
        hasCaughtPlayer = false;
    }
}