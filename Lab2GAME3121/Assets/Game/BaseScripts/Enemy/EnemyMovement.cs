using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform Player;
    private Animator anim;
    private NavMeshAgent JimmothyRectangle;

    void Awake()
    {
        JimmothyRectangle = GetComponent<NavMeshAgent>();
        JimmothyRectangle.speed = GameSettings.EnemySpeed;
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Player != null)
        {
            JimmothyRectangle.SetDestination(Player.position);
        }
    }

    public void SetSpeed(float s)
    {
        JimmothyRectangle.speed = s;
        Debug.Log("Enemy Speed is " + s);
    }
}