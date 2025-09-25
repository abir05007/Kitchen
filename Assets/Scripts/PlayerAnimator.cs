using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private const string IS_WALKING = "IsWalking";
    [SerializeField] private Player player;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        // Check if the player is walking and update the animator parameter
        animator.SetBool(IS_WALKING, player.IsWalking());
    }
}
