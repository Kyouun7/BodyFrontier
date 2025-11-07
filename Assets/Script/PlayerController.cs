using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    Vector2 moveInput;

    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void Update()
    {
        Vector3 moveDirection = new Vector3(moveInput.x, moveInput.y, 0f);
        Vector3 moveVelocity = moveDirection.normalized * moveSpeed;
        transform.position += moveVelocity * Time.deltaTime;
        if (moveInput.x > 0)
        {
            anim.SetBool("AfterMovingRight", true);
        }
        else if (moveInput.x < 0)
        {
            anim.SetBool("AfterMovingRight", false);
        }
        else if(moveInput == Vector2.zero)
        {
            anim.SetBool("IsMovingRight", false);
            anim.SetBool("IsMovingLeft", false);
        }

        if(moveInput != Vector2.zero && anim.GetBool("AfterMovingRight") == true)
        {
            anim.SetBool("IsMovingRight", true);
            anim.SetBool("IsMovingLeft", false);
        }
        else if(moveInput != Vector2.zero && anim.GetBool("AfterMovingRight") == false)
        {
            anim.SetBool("IsMovingLeft", true);
            anim.SetBool("IsMovingRight", false);
        }
    }
}
