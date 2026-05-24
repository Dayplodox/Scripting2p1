using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
public class EnemyAi : MonoBehaviour
{
  private NavMeshAgent agent;
  private Transform playerTransform;
  private bool gameOver = false;

  [SerializeField] private Animator animator;



    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();


    }

    private void Update()
    {
        if (gameOver) return;
        
        if(playerTransform == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                playerTransform = playerObject.transform;
            }
            return;
        }

        agent.SetDestination(playerTransform.position);

        if(animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }

        if(!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            CatchPlayer();
        }
       

    }


    private void CatchPlayer()
    {
        gameOver = true;
        agent.isStopped = true;

        if(animator != null)
        {
            animator.SetTrigger("Attack");
        }

        GameManager.Instance.Defeat();
    }
}
