using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float jumpForce = 680f;

    Rigidbody2D rigid2D;
    Animator anim;

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float h = 0f;
        if (Input.GetKey(KeyCode.A)) h -= 1f;
        if (Input.GetKey(KeyCode.D)) h += 1f;

        rigid2D.linearVelocity = new Vector2(h * moveSpeed, rigid2D.linearVelocity.y);

        if (h != 0f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(h) * Mathf.Abs(scale.x);
            transform.localScale = scale;
        }

        if (anim != null)
        {
            anim.SetBool("isWalking", h != 0f);
        }

        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && Mathf.Abs(rigid2D.linearVelocity.y) <= 0.25f)
        {
            rigid2D.AddForce(Vector2.up * jumpForce);
        }
    }
}