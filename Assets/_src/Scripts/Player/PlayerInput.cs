using UnityEngine;

namespace PedroAurelio.HermitCrab
{
    [RequireComponent(typeof(RunnerMovement))]
    [RequireComponent(typeof(ShootBullet))]
    public class PlayerInput : MonoBehaviour
    {
        private float _screenHalfWidth;
        
        private RunnerMovement _movement;
        private ShootBullet _shoot;

        private void Awake()
        {
            _movement = GetComponent<RunnerMovement>();
            _shoot = GetComponent<ShootBullet>();

            _screenHalfWidth = Screen.width * 0.5f;
        }

        private void Update()
        {
            HandleTouchInputs();
            HandleKeyboardInputs();

            #if UNITY_EDITOR
            HandleMouseInputs();
            #endif
        }

        private void HandleMouseInputs()
        {
            if (Input.GetMouseButtonDown(0))
            {
                _shoot.SetShootInput(true);
            }

            if (Input.GetMouseButtonUp(0))
            {
                _shoot.SetShootInput(false);
            }

            if (Input.GetMouseButtonDown(1))
            {
                _movement.SetJumpInput(true);
            }

            if (Input.GetMouseButtonUp(1))
            {
                _movement.SetJumpInput(false);
            }
        }

        private void HandleKeyboardInputs()
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                _movement.SetJumpInput(true);
            }

            if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.UpArrow))
            {
                _movement.SetJumpInput(false);
            }

            if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl) || 
                Input.GetKeyDown(KeyCode.Mouse0) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                _shoot.SetShootInput(true);
            }

            if (Input.GetKeyUp(KeyCode.LeftControl) || Input.GetKeyUp(KeyCode.RightControl) || 
                Input.GetKeyUp(KeyCode.Mouse0) || Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.DownArrow))
            {
                _shoot.SetShootInput(false);
            }
        }

        private void HandleTouchInputs()
        {
            if (Input.touchCount == 0)
                return;
            
            foreach (Touch touch in Input.touches)
            {
                if (touch.position.x <= _screenHalfWidth)
                {
                    switch (touch.phase)
                    {
                        case TouchPhase.Began: _movement.SetJumpInput(true); break;
                        case TouchPhase.Ended: _movement.SetJumpInput(false); break;
                        default: break;
                    }
                }
                else
                {
                    switch (touch.phase)
                    {
                        case TouchPhase.Began: _shoot.SetShootInput(true); break;
                        case TouchPhase.Ended: _shoot.SetShootInput(false); break;
                        default: break;
                    }
                }
            }
        }
    }
}
