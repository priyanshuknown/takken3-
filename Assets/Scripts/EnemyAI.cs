
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float rotateSpeed = 150f;
    public int health = 100;
    public int punchDamage = 10;
    public int kickDamage = 15;

    public GameObject punchHitbox;
    public GameObject kickHitbox;

    private Animator anim;
    private Transform player;

    private float decisionTimer = 1f;

    void Start()
    {
        anim = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        // Simple AI decision making
        decisionTimer -= Time.deltaTime;
        if (decisionTimer <= 0)
        {
            MakeRandomDecision();
            decisionTimer = Random.Range(0.5f, 2f);
        }

        // Always face the player
        Vector3 direction = player.position - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), rotateSpeed * Time.deltaTime);

        if (anim.GetBool("isWalking"))
        {
            transform.Translate(0, 0, moveSpeed * Time.deltaTime);
        }
    }

    void MakeRandomDecision()
    {
        int decision = Random.Range(0, 5);

        switch (decision)
        {
            case 0: // Move forward
                anim.SetBool("isWalking", true);
                break;
            case 1: // Punch
                anim.SetTrigger("punch");
                anim.SetBool("isWalking", false);
                break;
            case 2: // Kick
                anim.SetTrigger("kick");
                anim.SetBool("isWalking", false);
                break;
            case 3: // Block
                anim.SetBool("isBlocking", true);
                anim.SetBool("isWalking", false);
                break;
            default: // Idle
                anim.SetBool("isWalking", false);
                anim.SetBool("isBlocking", false);
                break;
        }
    }

    public void TakeDamage(int damage)
    {
        if (!anim.GetBool("isBlocking"))
        {
            health -= damage;
            anim.SetTrigger("takeHit");
            if (health <= 0)
            {
                anim.SetTrigger("knockout");
            }
        }
    }

    public void EnablePunchHitbox()
    {
        punchHitbox.SetActive(true);
    }

    public void DisablePunchHitbox()
    {
        punchHitbox.SetActive(false);
    }

    public void EnableKickHitbox()
    {
        kickHitbox.SetActive(true);
    }

    public void DisableKickHitbox()
    {
        kickHitbox.SetActive(false);
    }
}
