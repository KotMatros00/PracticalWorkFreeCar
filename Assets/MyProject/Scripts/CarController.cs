using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    private float move = 0f;
    private float turn = 0f;
    private float turnSpeed = 90f;
    private float speed = 5f;

    public void Move(InputAction.CallbackContext context)
    {
        move = context.ReadValue<float>();
    }
    private void Update()
    {
        transform.Translate(Vector3.forward * move * speed * Time.deltaTime);
        transform.Rotate(Vector3.up * turn * turnSpeed * Time.deltaTime);
    }
    public void Turn(InputAction.CallbackContext context)
    {
        turn = context.ReadValue<float>();
    }
}
