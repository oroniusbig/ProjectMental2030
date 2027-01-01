using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    PlayerInput playerInput;
    InputAction Move;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput=GetComponent<PlayerInput>();
        Move= playerInput.actions.FindAction("Move");
        //Get playerinput component
    }

    // Update is called once per frame
    void Update()
    {
        
        // read current move value
        // turn the value to a direction to walk towards
        // multiply direction by speed and timedeltatime
        // move character by that amount
    }
}
