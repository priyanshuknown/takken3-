
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 180f;
    public int health = 100;
    public int punchDamage = 10;
    public int kickDamage = 15;

    public GameObject punchHitbox;
    public GameObject kickHitbox;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Movement
        float move = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        transform.Translate(0, 0, move);

        // Rotation
        float rotate = Input.GetAxis("Horizontal") * rotateSpeed * Time.deltaTime;
        transform.Rotate(0, rotate, 0);

        // Animations
        if (move != 0)
        {
            anim.SetBool("isWalking", true);
        }
        else
        {
            anim.SetBool("isWalking", false);
        }

        // Actions
        if (Input.GetKeyDown(KeyCode.J))
        {
            anim.SetTrigger("punch");
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            anim.SetTrigger("kick");
        }
        if (Input.GetKey(KeyCode.L))
        {
            anim.SetBool("isBlocking", true);
        }
        else
        {
            anim.SetBool("isBlocking", false);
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
