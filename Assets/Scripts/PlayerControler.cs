using UnityEngine;
using System.Collections;

public class PlayerControler : MonoBehaviour
{
    public Animator animator;
    public CharacterController characterController;

    private float speed = 0f;
    public float walk_speed = 4f;
    public float run_speed = 7f;
    public float jump_power = 4f;
    public float gravity = 10f;
    public float airControl = 0.5f;
    public float slopeRayLength = 1.5f;
    public float maxSlopeAngle = 90f;
    public bool IsGround;
    public bool IsJump;
    public bool IsRun;
    public bool IsMove;

    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;
    }

    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Escape))
        // {
        //     Cursor.lockState = CursorLockMode.None;
        //     Cursor.visible = true;
        // }

        // Deteksi tanah termasuk slope
        IsGround = characterController.isGrounded || IsOnSlope();
        animator.SetBool("IsGround", IsGround);

        // Cek tombol lari
        IsRun = Input.GetKey(KeyCode.LeftShift);
        animator.SetBool("IsRun", IsRun);
        speed = IsRun ? run_speed : walk_speed;

        // Input pergerakan
        float inputX = Input.GetAxis("Horizontal");
        float inputY = Input.GetAxis("Vertical");

        if (Mathf.Abs(inputX) > 0.1f || Mathf.Abs(inputY) > 0.1f)
        {
            float inputAngle = Mathf.Atan2(inputX, inputY) * Mathf.Rad2Deg;
            float camAngle = Camera.main.transform.eulerAngles.y;
            float targetAngle = inputAngle + camAngle;

            transform.rotation = Quaternion.Euler(0f, targetAngle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            float controlFactor = (IsGround && !IsJump) ? 1f : airControl;

            velocity.x = moveDir.x * speed * controlFactor;
            velocity.z = moveDir.z * speed * controlFactor;

            animator.SetBool("IsMove", controlFactor > 0.1f && (inputX != 0 || inputY != 0));
            IsMove = controlFactor > 0.1f && (inputX != 0 || inputY != 0);
        }
        else
        {
            animator.SetBool("IsMove", false);
            velocity.x = 0;
            velocity.z = 0;
            IsMove = false;
        }

        // Lompat
        if (Input.GetButtonDown("Jump") && IsGround)
        {
            animator.SetBool("IsJump", true);
            animator.SetBool("IsMove", false);

            IsJump = true;
            StartCoroutine(clearJumping());
        }

        // Gravitasi
        if (!IsGround)
        {
            animator.SetBool("IsMove", false);
            animator.SetBool("IsRun", false);
            velocity.y -= gravity * Time.deltaTime;
        }
        else if (velocity.y < 0)
        {
            velocity.y = -10f;
        }


        // Gerakkan karakter
        characterController.Move(velocity * Time.deltaTime);
    }

    IEnumerator clearJumping()
    {
        animator.SetBool("IsJump", false);
        yield return new WaitForSeconds(0.1f);
        IsJump = false;
        velocity.y = jump_power;
    }

    bool IsOnSlope()
    {
        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.down) * slopeRayLength, Color.red);
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down), out RaycastHit hitInfo, slopeRayLength))
        {
            float angle = Vector3.Angle(hitInfo.normal, Vector3.up);
            return angle > 0 && angle <= maxSlopeAngle;
        }
        return false;
    }
}
