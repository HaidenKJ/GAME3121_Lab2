using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform Player;
    private Animator anim;
    private NavMeshAgent JimmothyRectangle;
    private float BaseSpeed = 1;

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

        anim.speed = JimmothyRectangle.speed / BaseSpeed;
    }

    public void SetSpeed(float s)
    {
        JimmothyRectangle.speed = s;
        Debug.Log("Enemy Speed is " + s);
    }
}