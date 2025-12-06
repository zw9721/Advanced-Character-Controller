using UnityEngine;

namespace AdvancedController {
    [RequireComponent(typeof(PlayerController))]
    public class AnimationController : MonoBehaviour {
        PlayerController controller;
        Animator animator;

        readonly int speedHash = Animator.StringToHash("Speed");
        readonly int isJumpingHash = Animator.StringToHash("IsJumping");
        readonly int isFallingHash = Animator.StringToHash("IsFalling");

        void Start() {
            controller = GetComponent<PlayerController>();
            animator = GetComponentInChildren<Animator>();
            
            controller.OnJump += HandleJump;
            controller.OnLand += HandleLand;
            controller.OnFall += HandleFall;
        }

        void Update() {
            animator.SetFloat(speedHash, controller.GetMovementVelocity().magnitude);
        }

        void HandleJump(Vector3 momentum) => animator.SetBool(isJumpingHash, true);
        void HandleLand(Vector3 momentum) { 
            animator.SetBool(isJumpingHash, false); 
            animator.SetBool(isFallingHash, false);
        }
        void HandleFall(Vector3 momentum) => animator.SetBool(isFallingHash, true);
    }
}