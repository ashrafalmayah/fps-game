using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMotor : MonoBehaviour
{

    private CharacterController controller;
    private Vector3 playerVelocity;
    private float speed = 5f;
    private bool isGrounded;
    private float Gravity = -9.8f;
    private float JumpHight = 3f;
    private bool crouching;
    private float crouchTimer;
    private bool lerpCrouch;
    private bool Sprinting;
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = controller.isGrounded;
        if(lerpCrouch){
            crouchTimer += Time.deltaTime;
            float p = crouchTimer / 1;
            p *= p;
            if(crouching)
            controller.height = Mathf.Lerp(controller.height,1,p);
            else
            controller.height = Mathf.Lerp(controller.height,2,p);

            if(p>1){
                lerpCrouch = false;
                crouchTimer = 0f;
            }
            
        }
    }
    public void processMove(Vector2 Input){
        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = Input.x;
        moveDirection.z = Input.y;
        controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);
        playerVelocity.y += Gravity * 2f * Time.deltaTime;
        if(isGrounded && playerVelocity.y<0)
        playerVelocity.y = -2f; 
        controller.Move(playerVelocity * Time.deltaTime);

    }
    public void Jump(){
        if(isGrounded)
        playerVelocity.y = Mathf.Sqrt(JumpHight * -2.0f * Gravity);
    }
    public void Crouch(){
        crouching = !crouching;
        crouchTimer = 0f;
        lerpCrouch = true;
    }
    public void Sprint(){
        Sprinting = !Sprinting;
        if(Sprinting)
            speed = 8f;
        else
            speed = 5f;
    }
}
