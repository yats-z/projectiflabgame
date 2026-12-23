using UnityEngine;

namespace ClassroomVN
{
    public class VNCharacterInteractable : MonoBehaviour
    {
        private static readonly int AnimStateHash = Animator.StringToHash("AnimState");

        [Header("Character Identity")]
        [SerializeField] private string characterName = "Siswa";
        [SerializeField] private string characterRole = "Teman Sekelas";
        [SerializeField] private Color accentColor = new Color(0.95f, 0.45f, 0.60f, 1f);
        [SerializeField] private string promptActionText = "Bicara";

        [Header("Camera & Interaction")]
        [SerializeField] private float eyeHeight = 1.48f;
        [SerializeField] private float dialogueCameraDistance = 1.65f;
        [SerializeField] private float dialogueCameraSideOffset = -0.30f;
        [SerializeField] private float turnSpeed = 6f;

        [Header("Animation")]
        [SerializeField] private Animator characterAnimator;

        [Header("Dialogue Script")]
        [SerializeField] private VNDialogueNode[] dialogueNodes = System.Array.Empty<VNDialogueNode>();

        private Quaternion _defaultRotation;
        private Transform _lookTarget;
        private bool _isTalking;
        private bool _isPlayerNear;
        private VNCharacterAnimState _currentAnimState = VNCharacterAnimState.Idle;

        public string CharacterName => characterName;
        public string CharacterRole => characterRole;
        public Color AccentColor => accentColor;
        public string PromptLabel => $"{promptActionText} dengan {characterName}";
        public VNDialogueNode[] DialogueNodes => dialogueNodes;
        public Animator CharacterAnimator => characterAnimator;
        public VNCharacterAnimState CurrentAnimState => _currentAnimState;

        private void Awake()
        {
            _defaultRotation = transform.rotation;
            if (characterAnimator == null)
            {
                characterAnimator = GetComponentInChildren<Animator>(true);
            }
            SetAnimationState(VNCharacterAnimState.Idle);
        }

        private void Update()
        {
            Quaternion targetRot = _defaultRotation;
            if ((_isTalking || _isPlayerNear) && _lookTarget != null)
            {
                Vector3 toTarget = _lookTarget.position - transform.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.001f)
                {
                    targetRot = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
                }
            }

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSpeed);
        }

        public void SetPlayerNearby(bool isNear, Transform playerTransform)
        {
            if (_isTalking) return;

            if (_isPlayerNear == isNear) return;
            _isPlayerNear = isNear;
            _lookTarget = isNear ? playerTransform : null;

            SetAnimationState(isNear ? VNCharacterAnimState.Wave : VNCharacterAnimState.Idle);
        }

        public void BeginDialogue(Transform playerTransform)
        {
            _isTalking = true;
            _isPlayerNear = false;
            _lookTarget = playerTransform;
            SetAnimationState(VNCharacterAnimState.Talking);
        }

        public void EndDialogue()
        {
            _isTalking = false;
            _isPlayerNear = false;
            _lookTarget = null;
            SetAnimationState(VNCharacterAnimState.Idle);
        }

        public void SetAnimationState(VNCharacterAnimState state)
        {
            _currentAnimState = state;
            if (characterAnimator != null)
            {
                characterAnimator.SetInteger(AnimStateHash, (int)state);
            }
        }

        public Vector3 GetFocusPoint()
        {
            return transform.position + Vector3.up * eyeHeight;
        }

        public void GetDialogueCameraPose(Transform playerTransform, out Vector3 camPos, out Quaternion camRot)
        {
            Vector3 toPlayer = playerTransform != null ? (playerTransform.position - transform.position) : transform.forward;
            toPlayer.y = 0f;
            Vector3 forwardDir = toPlayer.sqrMagnitude > 0.01f ? toPlayer.normalized : transform.forward;
            Vector3 rightDir = Vector3.Cross(Vector3.up, forwardDir).normalized;

            Vector3 focus = GetFocusPoint() - Vector3.up * 0.14f;
            camPos = transform.position
                + forwardDir * dialogueCameraDistance
                + rightDir * dialogueCameraSideOffset
                + Vector3.up * (eyeHeight - 0.10f);

            Vector3 lookTarget = focus - Vector3.up * 0.08f;
            camRot = Quaternion.LookRotation((lookTarget - camPos).normalized, Vector3.up);
        }

        public void Configure(
            string displayName,
            string role,
            Color accent,
            Animator animator,
            float targetEyeHeight,
            VNDialogueNode[] nodes)
        {
            characterName = displayName;
            characterRole = role;
            accentColor = accent;
            characterAnimator = animator;
            eyeHeight = targetEyeHeight;
            dialogueNodes = nodes;
        }
    }
}
