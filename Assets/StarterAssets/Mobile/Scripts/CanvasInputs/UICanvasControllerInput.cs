using System;
using Unity.VisualScripting;
using UnityEngine;

namespace StarterAssets
{
    public class UICanvasControllerInput : MonoBehaviour
    {

        [Header("Output")]
        public StarterAssetsInputs starterAssetsInputs;

        private Animator anim;

        private void Start()
        {
            anim = GetComponent<Animator>();
        }

        public void VirtualMoveInput(Vector2 virtualMoveDirection)
        {
            starterAssetsInputs.MoveInput(virtualMoveDirection);
        }

        public void VirtualLookInput(Vector2 virtualLookDirection)
        {
            starterAssetsInputs.LookInput(virtualLookDirection);
        }

        public void VirtualJumpInput(bool virtualJumpState)
        {
            starterAssetsInputs.JumpInput(virtualJumpState);
        }

        public void VirtualSprintInput(bool virtualSprintState)
        {
            starterAssetsInputs.SprintInput(virtualSprintState);
        }
        public void VirtualAimingInput(bool virtualAimingState)
        {
            starterAssetsInputs.AimingInput(virtualAimingState);
        }
        
        public void VirtualHipHopInput()
        {
            starterAssetsInputs.HipHopInput();
        }
        
        public void VirtualDanceInput()
        {
            starterAssetsInputs.DanceInput();
        }
        
        public void VirtualBreakDanceInput()
        {
            starterAssetsInputs.BreakDanceInput();
        }
    }

}
