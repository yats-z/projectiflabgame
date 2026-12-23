using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ClassroomVN
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class ClassroomPlayerController : MonoBehaviour
    {
        [Header("Movement (Rigidbody)")]
        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float sprintSpeed = 5.0f;

        [Header("Camera Look")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float mouseSensitivity = 0.16f;
        [SerializeField] private bool invertY = false;
        [SerializeField] private float keyboardTurnSpeed = 95f;
        [SerializeField] private float minPitch = -55f;
        [SerializeField] private float maxPitch = 65f;

        [Header("Interaction")]
        [SerializeField] private float interactDistance = 2.8f;
        [SerializeField] private float interactMaxAngle = 70f;
        [SerializeField] private VNDialogueUIController dialogueUI;

        [Header("Scene Navigation")]
        [SerializeField] private string mainMenuSceneName = "Mainmenu";

        [Header("VN Camera Framing")]
        [SerializeField] private float cameraBlendSpeed = 7f;

        private Rigidbody _rigidbody;
        private VNCharacterInteractable[] _interactables = System.Array.Empty<VNCharacterInteractable>();
        private VNCharacterInteractable _focusedTarget;
        private VNCharacterInteractable _activeDialogueTarget;

        private Vector2 _moveInput;
        private bool _isSprinting;
        private float _yaw;
        private float _pitch;
        private bool _inDialogue;
        private bool _cursorLocked;
        private Vector3 _dialogueCamPos;
        private Quaternion _dialogueCamRot;

        public VNCharacterInteractable FocusedTarget => _focusedTarget;
        public bool IsInDialogue => _inDialogue;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.freezeRotation = true;
            _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            _rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;

            _yaw = transform.eulerAngles.y;
            if (cameraPivot != null)
            {
                float x = cameraPivot.localEulerAngles.x;
                _pitch = x > 180f ? x - 360f : x;
            }
        }

        private void Start()
        {
            mouseSensitivity = PlayerPrefs.GetFloat("mouseSensitivity", mouseSensitivity);
            invertY = PlayerPrefs.GetInt("invertY", 0) == 1;
            _interactables = FindObjectsByType<VNCharacterInteractable>(FindObjectsSortMode.None);
            SetCursorLock(true);
        }

        private void Update()
        {
            if (_inDialogue)
            {
                _moveInput = Vector2.zero;
                _isSprinting = false;
                UpdateDialogueCamera();
                return;
            }

            HandleCursorAndMenuShortcut();
            ReadMoveInput();
            UpdateLook();
            UpdateInteractionDetection();
            HandleInteractInput();
        }

        private void FixedUpdate()
        {
            if (_rigidbody == null) return;

            if (_inDialogue)
            {
                _rigidbody.linearVelocity = new Vector3(0f, _rigidbody.linearVelocity.y, 0f);
                return;
            }

            float speed = _isSprinting ? sprintSpeed : walkSpeed;
            Vector3 moveDir = transform.right * _moveInput.x + transform.forward * _moveInput.y;
            Vector3 horizontalVel = moveDir * speed;
            _rigidbody.linearVelocity = new Vector3(horizontalVel.x, _rigidbody.linearVelocity.y, horizontalVel.z);
        }

        private void HandleCursorAndMenuShortcut()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            if (kb != null && kb.mKey.wasPressedThisFrame)
            {
                ReturnToMainMenu();
                return;
            }

            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                SetCursorLock(false);
            }
            else if (!_cursorLocked && mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                // Avoid re-locking if user clicked a UI button
                if (UnityEngine.EventSystems.EventSystem.current == null ||
                    !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    SetCursorLock(true);
                }
            }
        }

        private void ReadMoveInput()
        {
            var kb = Keyboard.current;
            Vector2 input = Vector2.zero;

            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1f;
                _isSprinting = kb.leftShiftKey.isPressed;
            }
            else
            {
                _isSprinting = false;
            }

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            _moveInput = input;
        }

        private void UpdateLook()
        {
            float deltaYaw = 0f;
            float deltaPitch = 0f;

            var mouse = Mouse.current;
            if (_cursorLocked && mouse != null)
            {
                Vector2 mouseDelta = mouse.delta.ReadValue();
                deltaYaw += mouseDelta.x * mouseSensitivity;
                deltaPitch += (invertY ? 1f : -1f) * mouseDelta.y * mouseSensitivity;
            }

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.qKey.isPressed) deltaYaw -= keyboardTurnSpeed * Time.deltaTime;
                if (kb.eKey.isPressed) deltaYaw += keyboardTurnSpeed * Time.deltaTime;
            }

            _yaw += deltaYaw;
            _pitch = Mathf.Clamp(_pitch + deltaPitch, minPitch, maxPitch);

            _rigidbody.MoveRotation(Quaternion.Euler(0f, _yaw, 0f));

            if (cameraPivot != null)
            {
                cameraPivot.localPosition = Vector3.Lerp(cameraPivot.localPosition, new Vector3(0f, 1.56f, 0f), Time.deltaTime * cameraBlendSpeed);
                cameraPivot.localRotation = Quaternion.Slerp(cameraPivot.localRotation, Quaternion.Euler(_pitch, 0f, 0f), Time.deltaTime * 22f);
            }
        }

        private void UpdateInteractionDetection()
        {
            VNCharacterInteractable best = null;
            float bestScore = float.MaxValue;

            Vector3 lookForward = cameraPivot != null ? cameraPivot.forward : transform.forward;
            lookForward.y = 0f;
            if (lookForward.sqrMagnitude < 0.001f) lookForward = transform.forward;
            lookForward.Normalize();

            foreach (var npc in _interactables)
            {
                if (npc == null || !npc.gameObject.activeInHierarchy) continue;

                Vector3 delta = npc.transform.position - transform.position;
                delta.y = 0f;
                float dist = delta.magnitude;
                if (dist > interactDistance || dist < 0.01f) continue;

                float angle = Vector3.Angle(lookForward, delta.normalized);
                if (angle > interactMaxAngle && dist > 1.35f) continue;

                float score = dist + (angle / 90f);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = npc;
                }
            }

            if (_focusedTarget != best)
            {
                if (_focusedTarget != null)
                {
                    _focusedTarget.SetPlayerNearby(false, null);
                }
                _focusedTarget = best;
                if (_focusedTarget != null)
                {
                    _focusedTarget.SetPlayerNearby(true, transform);
                }
            }

            if (dialogueUI != null)
            {
                if (_focusedTarget != null)
                {
                    dialogueUI.ShowInteractPrompt(_focusedTarget);
                }
                else
                {
                    dialogueUI.HideInteractPrompt();
                }
            }
        }

        private void HandleInteractInput()
        {
            if (_focusedTarget == null) return;

            var kb = Keyboard.current;
            if (kb != null && kb.fKey.wasPressedThisFrame)
            {
                StartInteraction(_focusedTarget);
            }
        }

        public void StartInteraction(VNCharacterInteractable target)
        {
            if (target == null || _inDialogue || dialogueUI == null) return;

            _inDialogue = true;
            _moveInput = Vector2.zero;
            if (_rigidbody != null)
            {
                _rigidbody.linearVelocity = new Vector3(0f, _rigidbody.linearVelocity.y, 0f);
            }

            _activeDialogueTarget = target;
            _activeDialogueTarget.BeginDialogue(transform);
            _activeDialogueTarget.GetDialogueCameraPose(transform, out _dialogueCamPos, out _dialogueCamRot);

            SetCursorLock(false);
            dialogueUI.StartDialogue(_activeDialogueTarget, EndInteraction);
        }

        public void ReturnToMainMenu()
        {
            SetCursorLock(false);
            if (!string.IsNullOrEmpty(mainMenuSceneName))
            {
                SceneManager.LoadScene(mainMenuSceneName);
            }
        }

        private void UpdateDialogueCamera()
        {
            if (cameraPivot == null || _activeDialogueTarget == null) return;

            cameraPivot.position = Vector3.Lerp(cameraPivot.position, _dialogueCamPos, Time.deltaTime * cameraBlendSpeed);
            cameraPivot.rotation = Quaternion.Slerp(cameraPivot.rotation, _dialogueCamRot, Time.deltaTime * cameraBlendSpeed);
        }

        private void EndInteraction()
        {
            if (_activeDialogueTarget != null)
            {
                _activeDialogueTarget.EndDialogue();
                _activeDialogueTarget = null;
            }

            _inDialogue = false;
            SetCursorLock(true);
        }

        private void SetCursorLock(bool locked)
        {
            _cursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        public void WireReferences(Transform camPivot, VNDialogueUIController uiController)
        {
            cameraPivot = camPivot;
            dialogueUI = uiController;
        }
    }
}
