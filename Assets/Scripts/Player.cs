using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotatespeed = 5f;
    [SerializeField] private GameInput gameInput;
    private bool isWalking;
    private void Update()
    {
        // Update logic here
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();
        Vector3 movedir = new Vector3(inputVector.x, 0f, inputVector.y);
        float moveDistance = speed * Time.deltaTime;
        float playerRadius = .7f; // Adjust this value based on your player size
        float playerHeight = 2f; // Adjust this value based on your player height
        bool canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, movedir, moveDistance );
        if (canMove)
        {
            transform.position += movedir * moveDistance;
        }
        // transform.eulerAngles = new Vector3(0f, Mathf.Atan2(inputVector.x, inputVector.y) * Mathf.Rad2Deg, 0f);
        // transform.LookAt(transform.position + movedir);
        isWalking = movedir != Vector3.zero;
        transform.forward = Vector3.Slerp(transform.forward, movedir, Time.deltaTime * rotatespeed);
        Debug.Log(Time.deltaTime);
    }
    public bool IsWalking()
    {
        return isWalking;
    }
}
