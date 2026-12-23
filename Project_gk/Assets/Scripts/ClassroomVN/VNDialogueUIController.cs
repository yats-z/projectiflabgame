using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ClassroomVN
{
    public class VNDialogueUIController : MonoBehaviour
    {
        [Header("HUD Panels")]
        [SerializeField] private GameObject explorationHudPanel;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;
        [SerializeField] private string mainMenuSceneName = "Mainmenu";
        [SerializeField] private GameObject interactPromptPanel;
        [SerializeField] private TMP_Text interactPromptText;
        [SerializeField] private UnityEngine.UI.Image interactKeyBadge;

        [Header("Dialogue Panels")]
        [SerializeField] private GameObject dialogueRootPanel;
        [SerializeField] private UnityEngine.UI.Image dialogueAccentBar;
        [SerializeField] private UnityEngine.UI.Image speakerNameplateBg;
        [SerializeField] private TMP_Text speakerNameText;
        [SerializeField] private TMP_Text speakerRoleText;
        [SerializeField] private TMP_Text dialogueBodyText;
        [SerializeField] private TMP_Text continueHintText;
        [SerializeField] private UnityEngine.UI.Button dialogueAdvanceButton;

        [Header("Choice Buttons")]
        [SerializeField] private GameObject choicesContainer;
        [SerializeField] private UnityEngine.UI.Button[] choiceButtons = Array.Empty<UnityEngine.UI.Button>();
        [SerializeField] private TMP_Text[] choiceButtonLabels = Array.Empty<TMP_Text>();

        [Header("Typewriter Settings")]
        [SerializeField] private float charactersPerSecond = 45f;

        [Header("Optional Audio")]
        [SerializeField] private AudioSource uiAudioSource;
        [SerializeField] private AudioClip clickSound;

        private VNCharacterInteractable _currentCharacter;
        private VNDialogueNode[] _nodes = Array.Empty<VNDialogueNode>();
        private int _currentNodeIndex = -1;
        private bool _isDialogueOpen;
        private bool _isTyping;
        private string _currentFullLine = string.Empty;
        private Coroutine _typingCoroutine;
        private Action _onDialogueClosed;
        private float _inputLockUntil;

        public bool IsDialogueOpen => _isDialogueOpen;

        private void Awake()
        {
            charactersPerSecond = PlayerPrefs.GetFloat("textSpeed", charactersPerSecond);
            if (dialogueAdvanceButton != null)
            {
                dialogueAdvanceButton.onClick.AddListener(HandleAdvancePressed);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(LoadMainMenu);
            }

            for (int i = 0; i < choiceButtons.Length; i++)
            {
                int capturedIndex = i;
                if (choiceButtons[i] != null)
                {
                    choiceButtons[i].onClick.AddListener(() => SelectChoice(capturedIndex));
                }
            }

            HideDialogueImmediate();
            HideInteractPrompt();
        }

        private void Update()
        {
            if (!_isDialogueOpen || Time.unscaledTime < _inputLockUntil)
            {
                return;
            }

            var kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            if (kb.escapeKey.wasPressedThisFrame)
            {
                CloseDialogue();
                return;
            }

            bool hasChoices = CurrentNodeHasChoices();

            if (_isTyping)
            {
                if (kb.spaceKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)
                {
                    CompleteTypingImmediately();
                }
                return;
            }

            if (hasChoices)
            {
                if (kb.digit1Key.wasPressedThisFrame) SelectChoice(0);
                else if (kb.digit2Key.wasPressedThisFrame) SelectChoice(1);
                else if (kb.digit3Key.wasPressedThisFrame) SelectChoice(2);
            }
            else if (kb.spaceKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)
            {
                HandleAdvancePressed();
            }
        }

        public void ShowInteractPrompt(VNCharacterInteractable target)
        {
            if (_isDialogueOpen || target == null)
            {
                HideInteractPrompt();
                return;
            }

            if (interactPromptPanel != null && !interactPromptPanel.activeSelf)
            {
                interactPromptPanel.SetActive(true);
            }

            if (interactPromptText != null)
            {
                interactPromptText.text = target.PromptLabel;
            }

            if (interactKeyBadge != null)
            {
                interactKeyBadge.color = target.AccentColor;
            }
        }

        public void HideInteractPrompt()
        {
            if (interactPromptPanel != null && interactPromptPanel.activeSelf)
            {
                interactPromptPanel.SetActive(false);
            }
        }

        public void StartDialogue(VNCharacterInteractable character, Action onClosed)
        {
            if (character == null || character.DialogueNodes == null || character.DialogueNodes.Length == 0)
            {
                onClosed?.Invoke();
                return;
            }

            _currentCharacter = character;
            _nodes = character.DialogueNodes;
            _onDialogueClosed = onClosed;
            _isDialogueOpen = true;
            _inputLockUntil = Time.unscaledTime + 0.15f;

            HideInteractPrompt();
            if (explorationHudPanel != null) explorationHudPanel.SetActive(false);
            if (dialogueRootPanel != null) dialogueRootPanel.SetActive(true);

            if (speakerNameText != null) speakerNameText.text = character.CharacterName;
            if (speakerRoleText != null) speakerRoleText.text = character.CharacterRole;
            if (dialogueAccentBar != null) dialogueAccentBar.color = character.AccentColor;
            if (speakerNameplateBg != null) speakerNameplateBg.color = character.AccentColor;

            ShowNode(0);
        }

        public void CloseDialogue()
        {
            if (!_isDialogueOpen) return;

            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }

            _isDialogueOpen = false;
            _isTyping = false;
            _currentNodeIndex = -1;

            HideDialogueImmediate();
            if (explorationHudPanel != null) explorationHudPanel.SetActive(true);

            var callback = _onDialogueClosed;
            _onDialogueClosed = null;
            _currentCharacter = null;
            callback?.Invoke();
        }

        public void HandleAdvancePressed()
        {
            if (!_isDialogueOpen || Time.unscaledTime < _inputLockUntil) return;

            PlayClick();

            if (_isTyping)
            {
                CompleteTypingImmediately();
                return;
            }

            if (CurrentNodeHasChoices())
            {
                return;
            }

            int nextIdx = _nodes[_currentNodeIndex].nextNodeIndex;
            if (nextIdx < 0 || nextIdx >= _nodes.Length)
            {
                CloseDialogue();
            }
            else
            {
                ShowNode(nextIdx);
            }
        }

        public void SelectChoice(int choiceIndex)
        {
            if (!_isDialogueOpen || _isTyping || !CurrentNodeHasChoices()) return;

            var choices = _nodes[_currentNodeIndex].choices;
            if (choiceIndex < 0 || choiceIndex >= choices.Length) return;

            PlayClick();
            int nextIdx = choices[choiceIndex].nextNodeIndex;
            if (nextIdx < 0 || nextIdx >= _nodes.Length)
            {
                CloseDialogue();
            }
            else
            {
                ShowNode(nextIdx);
            }
        }

        private void ShowNode(int index)
        {
            if (index < 0 || index >= _nodes.Length)
            {
                CloseDialogue();
                return;
            }

            _currentNodeIndex = index;
            _currentFullLine = _nodes[index].lineText ?? string.Empty;

            if (_currentCharacter != null)
            {
                _currentCharacter.SetAnimationState(_nodes[index].animationState);
            }

            if (choicesContainer != null) choicesContainer.SetActive(false);
            if (continueHintText != null) continueHintText.gameObject.SetActive(false);

            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
            }
            _typingCoroutine = StartCoroutine(TypeLineRoutine(_currentFullLine));
        }

        private IEnumerator TypeLineRoutine(string fullLine)
        {
            _isTyping = true;
            if (dialogueBodyText != null)
            {
                dialogueBodyText.text = fullLine;
                dialogueBodyText.maxVisibleCharacters = 0;
            }

            float visible = 0f;
            int total = fullLine.Length;
            while (visible < total)
            {
                visible += Time.unscaledDeltaTime * charactersPerSecond;
                if (dialogueBodyText != null)
                {
                    dialogueBodyText.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(visible));
                }
                yield return null;
            }

            FinishCurrentNodeReveal();
        }

        private void CompleteTypingImmediately()
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }
            FinishCurrentNodeReveal();
        }

        private void FinishCurrentNodeReveal()
        {
            _isTyping = false;
            if (dialogueBodyText != null)
            {
                dialogueBodyText.text = _currentFullLine;
                dialogueBodyText.maxVisibleCharacters = _currentFullLine.Length;
            }

            if (CurrentNodeHasChoices())
            {
                PopulateChoices(_nodes[_currentNodeIndex].choices);
            }
            else if (continueHintText != null)
            {
                int nextIdx = _nodes[_currentNodeIndex].nextNodeIndex;
                continueHintText.text = (nextIdx < 0 || nextIdx >= _nodes.Length)
                    ? "Selesai  [F / Spasi / Klik]"
                    : "Lanjut  [F / Spasi / Klik]";
                continueHintText.gameObject.SetActive(true);
            }
        }

        private void PopulateChoices(VNDialogueChoice[] choices)
        {
            if (choicesContainer == null) return;

            choicesContainer.SetActive(true);
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                if (choiceButtons[i] == null) continue;
                bool active = i < choices.Length;
                choiceButtons[i].gameObject.SetActive(active);
                if (active && i < choiceButtonLabels.Length && choiceButtonLabels[i] != null)
                {
                    choiceButtonLabels[i].text = $"{i + 1}.  {choices[i].choiceText}";
                }
            }
        }

        private bool CurrentNodeHasChoices()
        {
            if (_currentNodeIndex < 0 || _currentNodeIndex >= _nodes.Length) return false;
            var choices = _nodes[_currentNodeIndex].choices;
            return choices != null && choices.Length > 0;
        }

        private void HideDialogueImmediate()
        {
            if (dialogueRootPanel != null) dialogueRootPanel.SetActive(false);
            if (choicesContainer != null) choicesContainer.SetActive(false);
        }

        public void LoadMainMenu()
        {
            PlayClick();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (!string.IsNullOrEmpty(mainMenuSceneName))
            {
                SceneManager.LoadScene(mainMenuSceneName);
            }
        }

        private void PlayClick()
        {
            if (uiAudioSource != null && clickSound != null)
            {
                uiAudioSource.PlayOneShot(clickSound);
            }
        }

        public void WireReferences(
            GameObject explorationHud,
            UnityEngine.UI.Button menuBtn,
            GameObject promptPanel,
            TMP_Text promptLabel,
            UnityEngine.UI.Image keyBadge,
            GameObject dialogueRoot,
            UnityEngine.UI.Image accentBar,
            UnityEngine.UI.Image nameplateBg,
            TMP_Text nameText,
            TMP_Text roleText,
            TMP_Text bodyText,
            TMP_Text hintText,
            UnityEngine.UI.Button advanceBtn,
            GameObject choicesRoot,
            UnityEngine.UI.Button[] choiceBtns,
            TMP_Text[] choiceLabels)
        {
            explorationHudPanel = explorationHud;
            mainMenuButton = menuBtn;
            interactPromptPanel = promptPanel;
            interactPromptText = promptLabel;
            interactKeyBadge = keyBadge;
            dialogueRootPanel = dialogueRoot;
            dialogueAccentBar = accentBar;
            speakerNameplateBg = nameplateBg;
            speakerNameText = nameText;
            speakerRoleText = roleText;
            dialogueBodyText = bodyText;
            continueHintText = hintText;
            dialogueAdvanceButton = advanceBtn;
            choicesContainer = choicesRoot;
            choiceButtons = choiceBtns;
            choiceButtonLabels = choiceLabels;
        }
    }
}
