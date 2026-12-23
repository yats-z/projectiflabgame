using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private Slider masterVolumeSlider = null;
    [SerializeField] private TMP_Text masterVolumeText = null;
    [SerializeField] private Slider bgmVolumeSlider = null;
    [SerializeField] private TMP_Text bgmVolumeText = null;
    [SerializeField] private Slider sfxVolumeSlider = null;
    [SerializeField] private TMP_Text sfxVolumeText = null;
    [SerializeField] private Toggle muteAudioToggle = null;
    [SerializeField] private float defaultVolume = 1.0f;

    [Header("Graphics Settings")]
    [SerializeField] private TMP_Text qualityValueText = null;
    [SerializeField] private UnityEngine.UI.Button qualityPrevButton = null;
    [SerializeField] private UnityEngine.UI.Button qualityNextButton = null;
    [SerializeField] private TMP_Text resolutionValueText = null;
    [SerializeField] private UnityEngine.UI.Button resolutionPrevButton = null;
    [SerializeField] private UnityEngine.UI.Button resolutionNextButton = null;
    [SerializeField] private Toggle fullscreenToggle = null;
    [SerializeField] private Toggle vsyncToggle = null;

    [Header("Gameplay Settings")]
    [SerializeField] private Slider mouseSensitivitySlider = null;
    [SerializeField] private TMP_Text mouseSensitivityText = null;
    [SerializeField] private Slider textSpeedSlider = null;
    [SerializeField] private TMP_Text textSpeedText = null;
    [SerializeField] private Toggle invertYToggle = null;

    [Header("Options Tabs")]
    [SerializeField] private GameObject audioTabPanel = null;
    [SerializeField] private GameObject graphicsTabPanel = null;
    [SerializeField] private GameObject gameplayTabPanel = null;
    [SerializeField] private UnityEngine.UI.Button audioTabButton = null;
    [SerializeField] private UnityEngine.UI.Button graphicsTabButton = null;
    [SerializeField] private UnityEngine.UI.Button gameplayTabButton = null;
    [SerializeField] private UnityEngine.UI.Image audioTabBg = null;
    [SerializeField] private UnityEngine.UI.Image graphicsTabBg = null;
    [SerializeField] private UnityEngine.UI.Image gameplayTabBg = null;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuContainer = null;
    [SerializeField] private GameObject optionsMenuContainer = null;
    [SerializeField] private GameObject newGameDialog = null;
    [SerializeField] private GameObject loadGameDialog = null;
    [SerializeField] private GameObject noSavedGameDialog = null;
    [SerializeField] private GameObject comfirmationPrompt = null;

    [Header("Buttons")]
    [SerializeField] private UnityEngine.UI.Button newGameButton = null;
    [SerializeField] private UnityEngine.UI.Button loadGameButton = null;
    [SerializeField] private UnityEngine.UI.Button optionsButton = null;
    [SerializeField] private UnityEngine.UI.Button exitButton = null;
    [SerializeField] private UnityEngine.UI.Button newGameYesButton = null;
    [SerializeField] private UnityEngine.UI.Button newGameNoButton = null;
    [SerializeField] private UnityEngine.UI.Button loadGameYesButton = null;
    [SerializeField] private UnityEngine.UI.Button loadGameNoButton = null;
    [SerializeField] private UnityEngine.UI.Button noSaveOkButton = null;
    [SerializeField] private UnityEngine.UI.Button optionsApplyButton = null;
    [SerializeField] private UnityEngine.UI.Button optionsResetButton = null;
    [SerializeField] private UnityEngine.UI.Button optionsBackButton = null;

    [Header("Levels To Load")]
    public string _newGameLevel = "School";
    private string levelToLoad;

    private static readonly string[] QualityLabels = { "Low", "Medium", "High", "Ultra" };
    private static readonly Vector2Int[] ResolutionPresets =
    {
        new Vector2Int(1280, 720),
        new Vector2Int(1600, 900),
        new Vector2Int(1920, 1080)
    };

    private static readonly Color TabActiveColor = new Color(0.91f, 0.35f, 0.51f, 1f);
    private static readonly Color TabInactiveColor = new Color(0.13f, 0.16f, 0.28f, 0.92f);

    private int _qualityIndex = 2;
    private int _resolutionIndex = 2;
    private Coroutine _confirmationRoutine;

    private void Awake()
    {
        if (newGameButton != null) newGameButton.onClick.AddListener(OpenNewGameDialog);
        if (loadGameButton != null) loadGameButton.onClick.AddListener(OpenLoadGameDialog);
        if (optionsButton != null) optionsButton.onClick.AddListener(OpenOptionsMenu);
        if (exitButton != null) exitButton.onClick.AddListener(ExitButton);

        if (newGameYesButton != null) newGameYesButton.onClick.AddListener(NewGameDialogYes);
        if (newGameNoButton != null) newGameNoButton.onClick.AddListener(ShowMainMenu);

        if (loadGameYesButton != null) loadGameYesButton.onClick.AddListener(LoadGameDialogYes);
        if (loadGameNoButton != null) loadGameNoButton.onClick.AddListener(ShowMainMenu);

        if (noSaveOkButton != null) noSaveOkButton.onClick.AddListener(ShowMainMenu);

        if (audioTabButton != null) audioTabButton.onClick.AddListener(() => SelectOptionsTab(0));
        if (graphicsTabButton != null) graphicsTabButton.onClick.AddListener(() => SelectOptionsTab(1));
        if (gameplayTabButton != null) gameplayTabButton.onClick.AddListener(() => SelectOptionsTab(2));

        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.AddListener(SetVolume);
        if (bgmVolumeSlider != null) bgmVolumeSlider.onValueChanged.AddListener(SetBgmVolume);
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.AddListener(SetSfxVolume);
        if (muteAudioToggle != null) muteAudioToggle.onValueChanged.AddListener(SetMuteAudio);

        if (qualityPrevButton != null) qualityPrevButton.onClick.AddListener(() => StepQuality(-1));
        if (qualityNextButton != null) qualityNextButton.onClick.AddListener(() => StepQuality(1));
        if (resolutionPrevButton != null) resolutionPrevButton.onClick.AddListener(() => StepResolution(-1));
        if (resolutionNextButton != null) resolutionNextButton.onClick.AddListener(() => StepResolution(1));
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        if (vsyncToggle != null) vsyncToggle.onValueChanged.AddListener(SetVSync);

        if (mouseSensitivitySlider != null) mouseSensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
        if (textSpeedSlider != null) textSpeedSlider.onValueChanged.AddListener(SetTextSpeed);

        if (optionsApplyButton != null) optionsApplyButton.onClick.AddListener(ApplyAllSettings);
        if (optionsResetButton != null) optionsResetButton.onClick.AddListener(ResetAllSettings);
        if (optionsBackButton != null) optionsBackButton.onClick.AddListener(ShowMainMenu);
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        LoadSavedSettingsIntoUI();
        ShowMainMenu();
    }

    private void LoadSavedSettingsIntoUI()
    {
        float master = PlayerPrefs.GetFloat("masterVolume", defaultVolume);
        float bgm = PlayerPrefs.GetFloat("bgmVolume", 0.85f);
        float sfx = PlayerPrefs.GetFloat("sfxVolume", 0.90f);
        bool muted = PlayerPrefs.GetInt("muteAudio", 0) == 1;

        AudioListener.volume = muted ? 0f : master;
        if (masterVolumeSlider != null) masterVolumeSlider.SetValueWithoutNotify(master);
        if (masterVolumeText != null) masterVolumeText.text = Mathf.RoundToInt(master * 100f) + "%";
        if (bgmVolumeSlider != null) bgmVolumeSlider.SetValueWithoutNotify(bgm);
        if (bgmVolumeText != null) bgmVolumeText.text = Mathf.RoundToInt(bgm * 100f) + "%";
        if (sfxVolumeSlider != null) sfxVolumeSlider.SetValueWithoutNotify(sfx);
        if (sfxVolumeText != null) sfxVolumeText.text = Mathf.RoundToInt(sfx * 100f) + "%";
        if (muteAudioToggle != null) muteAudioToggle.SetIsOnWithoutNotify(muted);

        int maxQ = Mathf.Max(0, QualitySettings.names.Length - 1);
        _qualityIndex = Mathf.Clamp(PlayerPrefs.GetInt("graphicsQuality", Mathf.Min(2, maxQ)), 0, QualityLabels.Length - 1);
        _resolutionIndex = Mathf.Clamp(PlayerPrefs.GetInt("resolutionIndex", 2), 0, ResolutionPresets.Length - 1);
        bool fs = PlayerPrefs.GetInt("fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        bool vsync = PlayerPrefs.GetInt("vsync", QualitySettings.vSyncCount > 0 ? 1 : 0) == 1;

        RefreshGraphicsLabels();
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(fs);
        if (vsyncToggle != null) vsyncToggle.SetIsOnWithoutNotify(vsync);

        float sens = PlayerPrefs.GetFloat("mouseSensitivity", 0.16f);
        float textSpd = PlayerPrefs.GetFloat("textSpeed", 45f);
        bool invertY = PlayerPrefs.GetInt("invertY", 0) == 1;

        if (mouseSensitivitySlider != null) mouseSensitivitySlider.SetValueWithoutNotify(sens);
        if (mouseSensitivityText != null) mouseSensitivityText.text = sens.ToString("0.00");
        if (textSpeedSlider != null) textSpeedSlider.SetValueWithoutNotify(textSpd);
        if (textSpeedText != null) textSpeedText.text = Mathf.RoundToInt(textSpd) + " ch/s";
        if (invertYToggle != null) invertYToggle.SetIsOnWithoutNotify(invertY);
    }

    public void ShowMainMenu()
    {
        SetPanelState(mainMenu: true, options: false, newGame: false, loadGame: false, noSave: false);
    }

    public void OpenOptionsMenu()
    {
        SetPanelState(mainMenu: true, options: true, newGame: false, loadGame: false, noSave: false);
        SelectOptionsTab(0);
    }

    public void SelectOptionsTab(int tabIndex)
    {
        if (audioTabPanel != null) audioTabPanel.SetActive(tabIndex == 0);
        if (graphicsTabPanel != null) graphicsTabPanel.SetActive(tabIndex == 1);
        if (gameplayTabPanel != null) gameplayTabPanel.SetActive(tabIndex == 2);

        if (audioTabBg != null) audioTabBg.color = tabIndex == 0 ? TabActiveColor : TabInactiveColor;
        if (graphicsTabBg != null) graphicsTabBg.color = tabIndex == 1 ? TabActiveColor : TabInactiveColor;
        if (gameplayTabBg != null) gameplayTabBg.color = tabIndex == 2 ? TabActiveColor : TabInactiveColor;
    }

    public void OpenNewGameDialog()
    {
        SetPanelState(mainMenu: true, options: false, newGame: true, loadGame: false, noSave: false);
    }

    public void OpenLoadGameDialog()
    {
        SetPanelState(mainMenu: true, options: false, newGame: false, loadGame: true, noSave: false);
    }

    private void SetPanelState(bool mainMenu, bool options, bool newGame, bool loadGame, bool noSave)
    {
        if (mainMenuContainer != null) mainMenuContainer.SetActive(mainMenu);
        if (optionsMenuContainer != null) optionsMenuContainer.SetActive(options);
        if (newGameDialog != null) newGameDialog.SetActive(newGame);
        if (loadGameDialog != null) loadGameDialog.SetActive(loadGame);
        if (noSavedGameDialog != null) noSavedGameDialog.SetActive(noSave);
        if (comfirmationPrompt != null) comfirmationPrompt.SetActive(false);
    }

    public void NewGameDialogYes()
    {
        string targetScene = string.IsNullOrEmpty(_newGameLevel) ? "School" : _newGameLevel;
        PlayerPrefs.SetString("SavedLevel", targetScene);
        PlayerPrefs.Save();
        SceneManager.LoadScene(targetScene);
    }

    public void LoadGameDialogYes()
    {
        if (PlayerPrefs.HasKey("SavedLevel"))
        {
            levelToLoad = PlayerPrefs.GetString("SavedLevel");
            SceneManager.LoadScene(levelToLoad);
        }
        else
        {
            SetPanelState(mainMenu: true, options: false, newGame: false, loadGame: false, noSave: true);
        }
    }

    public void ExitButton()
    {
        Application.Quit();
    }

    public void SetVolume(float volume)
    {
        bool muted = muteAudioToggle != null && muteAudioToggle.isOn;
        AudioListener.volume = muted ? 0f : volume;
        if (masterVolumeText != null) masterVolumeText.text = Mathf.RoundToInt(volume * 100f) + "%";
    }

    public void SetBgmVolume(float volume)
    {
        if (bgmVolumeText != null) bgmVolumeText.text = Mathf.RoundToInt(volume * 100f) + "%";
    }

    public void SetSfxVolume(float volume)
    {
        if (sfxVolumeText != null) sfxVolumeText.text = Mathf.RoundToInt(volume * 100f) + "%";
    }

    public void SetMuteAudio(bool muted)
    {
        float master = masterVolumeSlider != null ? masterVolumeSlider.value : defaultVolume;
        AudioListener.volume = muted ? 0f : master;
    }

    private void StepQuality(int delta)
    {
        _qualityIndex = (_qualityIndex + delta + QualityLabels.Length) % QualityLabels.Length;
        RefreshGraphicsLabels();
    }

    private void StepResolution(int delta)
    {
        _resolutionIndex = (_resolutionIndex + delta + ResolutionPresets.Length) % ResolutionPresets.Length;
        RefreshGraphicsLabels();
    }

    private void RefreshGraphicsLabels()
    {
        if (qualityValueText != null) qualityValueText.text = QualityLabels[_qualityIndex];
        if (resolutionValueText != null)
        {
            var r = ResolutionPresets[_resolutionIndex];
            resolutionValueText.text = $"{r.x} x {r.y}";
        }
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void SetVSync(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
    }

    public void SetMouseSensitivity(float sens)
    {
        if (mouseSensitivityText != null) mouseSensitivityText.text = sens.ToString("0.00");
    }

    public void SetTextSpeed(float speed)
    {
        if (textSpeedText != null) textSpeedText.text = Mathf.RoundToInt(speed) + " ch/s";
    }

    public void VolumeApply()
    {
        ApplyAllSettings();
    }

    public void ApplyAllSettings()
    {
        float master = masterVolumeSlider != null ? masterVolumeSlider.value : defaultVolume;
        float bgm = bgmVolumeSlider != null ? bgmVolumeSlider.value : 0.85f;
        float sfx = sfxVolumeSlider != null ? sfxVolumeSlider.value : 0.90f;
        bool muted = muteAudioToggle != null && muteAudioToggle.isOn;

        AudioListener.volume = muted ? 0f : master;
        PlayerPrefs.SetFloat("masterVolume", master);
        PlayerPrefs.SetFloat("bgmVolume", bgm);
        PlayerPrefs.SetFloat("sfxVolume", sfx);
        PlayerPrefs.SetInt("muteAudio", muted ? 1 : 0);

        int clampedQ = Mathf.Clamp(_qualityIndex, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        QualitySettings.SetQualityLevel(clampedQ, true);
        bool fs = fullscreenToggle != null && fullscreenToggle.isOn;
        bool vsync = vsyncToggle != null && vsyncToggle.isOn;
        QualitySettings.vSyncCount = vsync ? 1 : 0;
        var res = ResolutionPresets[_resolutionIndex];
        Screen.SetResolution(res.x, res.y, fs);

        PlayerPrefs.SetInt("graphicsQuality", _qualityIndex);
        PlayerPrefs.SetInt("resolutionIndex", _resolutionIndex);
        PlayerPrefs.SetInt("fullscreen", fs ? 1 : 0);
        PlayerPrefs.SetInt("vsync", vsync ? 1 : 0);

        float sens = mouseSensitivitySlider != null ? mouseSensitivitySlider.value : 0.16f;
        float textSpd = textSpeedSlider != null ? textSpeedSlider.value : 45f;
        bool invertY = invertYToggle != null && invertYToggle.isOn;

        PlayerPrefs.SetFloat("mouseSensitivity", sens);
        PlayerPrefs.SetFloat("textSpeed", textSpd);
        PlayerPrefs.SetInt("invertY", invertY ? 1 : 0);
        PlayerPrefs.Save();

        if (_confirmationRoutine != null) StopCoroutine(_confirmationRoutine);
        _confirmationRoutine = StartCoroutine(ConfirmationBox());
    }

    public void ResetButton(string MenuType)
    {
        ResetAllSettings();
    }

    public void ResetAllSettings()
    {
        if (masterVolumeSlider != null) masterVolumeSlider.value = defaultVolume;
        if (bgmVolumeSlider != null) bgmVolumeSlider.value = 0.85f;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = 0.90f;
        if (muteAudioToggle != null) muteAudioToggle.isOn = false;

        _qualityIndex = 2;
        _resolutionIndex = 2;
        RefreshGraphicsLabels();
        if (fullscreenToggle != null) fullscreenToggle.isOn = true;
        if (vsyncToggle != null) vsyncToggle.isOn = true;

        if (mouseSensitivitySlider != null) mouseSensitivitySlider.value = 0.16f;
        if (textSpeedSlider != null) textSpeedSlider.value = 45f;
        if (invertYToggle != null) invertYToggle.isOn = false;

        ApplyAllSettings();
    }

    public IEnumerator ConfirmationBox()
    {
        if (comfirmationPrompt != null)
        {
            comfirmationPrompt.SetActive(true);
            yield return new WaitForSeconds(2f);
            comfirmationPrompt.SetActive(false);
        }
        _confirmationRoutine = null;
    }

    public void WireAllReferences(
        GameObject mainMenu,
        GameObject optionsMenu,
        GameObject newGameDlg,
        GameObject loadGameDlg,
        GameObject noSaveDlg,
        GameObject confirmBox,
        GameObject audioPanel,
        GameObject graphicsPanel,
        GameObject gameplayPanel,
        UnityEngine.UI.Button tabAudioBtn,
        UnityEngine.UI.Button tabGraphicsBtn,
        UnityEngine.UI.Button tabGameplayBtn,
        UnityEngine.UI.Image tabAudioBg,
        UnityEngine.UI.Image tabGraphicsBg,
        UnityEngine.UI.Image tabGameplayBg,
        Slider masterSlider,
        TMP_Text masterText,
        Slider bgmSlider,
        TMP_Text bgmText,
        Slider sfxSlider,
        TMP_Text sfxText,
        Toggle muteToggle,
        TMP_Text qualityText,
        UnityEngine.UI.Button qPrevBtn,
        UnityEngine.UI.Button qNextBtn,
        TMP_Text resText,
        UnityEngine.UI.Button rPrevBtn,
        UnityEngine.UI.Button rNextBtn,
        Toggle fsToggle,
        Toggle vsToggle,
        Slider sensSlider,
        TMP_Text sensText,
        Slider txtSpdSlider,
        TMP_Text txtSpdText,
        Toggle invYToggle,
        UnityEngine.UI.Button btnNew,
        UnityEngine.UI.Button btnLoad,
        UnityEngine.UI.Button btnOpt,
        UnityEngine.UI.Button btnExit,
        UnityEngine.UI.Button btnNewYes,
        UnityEngine.UI.Button btnNewNo,
        UnityEngine.UI.Button btnLoadYes,
        UnityEngine.UI.Button btnLoadNo,
        UnityEngine.UI.Button btnNoSaveOk,
        UnityEngine.UI.Button btnOptApply,
        UnityEngine.UI.Button btnOptReset,
        UnityEngine.UI.Button btnOptBack,
        string targetLevel)
    {
        mainMenuContainer = mainMenu;
        optionsMenuContainer = optionsMenu;
        newGameDialog = newGameDlg;
        loadGameDialog = loadGameDlg;
        noSavedGameDialog = noSaveDlg;
        comfirmationPrompt = confirmBox;

        audioTabPanel = audioPanel;
        graphicsTabPanel = graphicsPanel;
        gameplayTabPanel = gameplayPanel;
        audioTabButton = tabAudioBtn;
        graphicsTabButton = tabGraphicsBtn;
        gameplayTabButton = tabGameplayBtn;
        audioTabBg = tabAudioBg;
        graphicsTabBg = tabGraphicsBg;
        gameplayTabBg = tabGameplayBg;

        masterVolumeSlider = masterSlider;
        masterVolumeText = masterText;
        bgmVolumeSlider = bgmSlider;
        bgmVolumeText = bgmText;
        sfxVolumeSlider = sfxSlider;
        sfxVolumeText = sfxText;
        muteAudioToggle = muteToggle;

        qualityValueText = qualityText;
        qualityPrevButton = qPrevBtn;
        qualityNextButton = qNextBtn;
        resolutionValueText = resText;
        resolutionPrevButton = rPrevBtn;
        resolutionNextButton = rNextBtn;
        fullscreenToggle = fsToggle;
        vsyncToggle = vsToggle;

        mouseSensitivitySlider = sensSlider;
        mouseSensitivityText = sensText;
        textSpeedSlider = txtSpdSlider;
        textSpeedText = txtSpdText;
        invertYToggle = invYToggle;

        newGameButton = btnNew;
        loadGameButton = btnLoad;
        optionsButton = btnOpt;
        exitButton = btnExit;
        newGameYesButton = btnNewYes;
        newGameNoButton = btnNewNo;
        loadGameYesButton = btnLoadYes;
        loadGameNoButton = btnLoadNo;
        noSaveOkButton = btnNoSaveOk;
        optionsApplyButton = btnOptApply;
        optionsResetButton = btnOptReset;
        optionsBackButton = btnOptBack;
        _newGameLevel = targetLevel;
    }
}
