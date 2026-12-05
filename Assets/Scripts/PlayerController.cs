/*****************************************************************
 * The script is attached to the Player
 * Its purpose is to move the player while controlling player
 * animations and footstep audio.
 * 
 * Bruce Gustin
 * September 27, 2025
 * Version 1.0
 * ***************************************************************/
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StealthGame
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 1.0f;
        [SerializeField] private float turnSpeed = 20f;

        private float horizontalMovement;
        private float verticalMovement;
        private List<string> m_OwnedKeys = new();

        Animator m_Animator;
        Rigidbody m_Rigidbody;
        AudioSource m_AudioSource;
        Vector3 m_Movement;
        Quaternion m_Rotation = Quaternion.identity;

                

        void Start ()
        {
            m_Animator = GetComponentInChildren<Animator>();
            m_Rigidbody = GetComponent<Rigidbody> ();
            m_AudioSource = GetComponent<AudioSource> ();
      
        }

        private void FixedUpdate()
        {
            Move();
        }

        public void OnMovementInput(InputAction.CallbackContext ctx) => UpdateMoveDirection(ctx.ReadValue<Vector2>());

        private void UpdateMoveDirection(Vector2 value)
        {
            horizontalMovement = value.x;
            verticalMovement = value.y;
        }

        void Move ()
        {
            m_Movement.Set(horizontalMovement, 0f, verticalMovement);
            m_Movement.Normalize ();

            bool hasHorizontalInput = !Mathf.Approximately (horizontalMovement, 0f);
            bool hasVerticalInput = !Mathf.Approximately (verticalMovement, 0f);
            bool isWalking = hasHorizontalInput || hasVerticalInput;
            m_Animator.SetBool ("IsWalking", isWalking);
        
            if (isWalking)
            {
                if (!m_AudioSource.isPlaying)
                {
                    m_AudioSource.Play();
                }
            }
            else
            {
                m_AudioSource.Stop ();
            }

            Vector3 desiredForward = Vector3.RotateTowards (transform.forward, m_Movement, turnSpeed * Time.deltaTime, 0f);
            m_Rotation = Quaternion.LookRotation (desiredForward);
        
            m_Rigidbody.MoveRotation (m_Rotation);
            m_Rigidbody.MovePosition (m_Rigidbody.position + m_Movement * walkSpeed * Time.deltaTime);
        }

        public void AddKey(string keyName)
        {
            m_OwnedKeys.Add(keyName);
        }

        public bool OwnKey(string keyName)
        {
            return m_OwnedKeys.Contains(keyName);
        }
    }
}