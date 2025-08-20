using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public LayerMask SolidObjectsLayer;
    public Joystick joy; // Assign FixedJoystick from scene in Inspector

    private Vector2 input;
    private bool isMoving;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        // 1. Read Input from New Input System (Keyboard)
        input = new Vector2(
            Keyboard.current?.aKey.isPressed == true ? -1 :
            Keyboard.current?.dKey.isPressed == true ? 1 : 0,

            Keyboard.current?.sKey.isPressed == true ? -1 :
            Keyboard.current?.wKey.isPressed == true ? 1 : 0
        );

        // 2. If Joystick is active and moved, override input
        if (joy != null)
        {
            Vector2 joyInput = new Vector2(joy.Horizontal, joy.Vertical);
            if (joyInput.magnitude > 0.1f)
            {
                input = joyInput;

                // Optional: Force to 4-direction (remove if you want 8-direction movement)
                if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
                    input.y = 0;
                else
                    input.x = 0;
            }
        }

        // 3. Handle movement
        if (!isMoving && input != Vector2.zero)
        {
            animator.SetFloat("movex", input.x);
            animator.SetFloat("movey", input.y);

            Vector3 targetPos = transform.position + new Vector3(Mathf.Sign(input.x), Mathf.Sign(input.y), 0);

            if (IsWalkable(targetPos))
                StartCoroutine(Move(targetPos));
        }

        animator.SetBool("isMoving", isMoving);
    }

    IEnumerator Move(Vector3 targetPos)
    {
        isMoving = true;

        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
    }

    private bool IsWalkable(Vector3 targetPos)
    {
        return Physics2D.OverlapCircle(targetPos, 0.2f, SolidObjectsLayer) == null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Portal"))
        {
            SceneManager.LoadScene("MoreLevelsComing");
        }
    }
}
