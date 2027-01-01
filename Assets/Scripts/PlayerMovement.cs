using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    PlayerInput playerInput;
    InputAction move;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput=GetComponent<PlayerInput>();
        move= playerInput.actions.FindAction("Move");
        //Get playerinput component
    }

    // Update is called once per frame
    void Update()
    {
       Vector2 moveVector = move.ReadValue<Vector2>();
        Vector3 movementDirection = new Vector3(moveVector.x, 0, moveVector.y); // read current move value
        // turn the value to a direction to walk towards
        // multiply direction by speed and timedeltatime
        // move character by that amount
    }
}
