using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>
/// Runtime controller for the main menu UIDocument.
/// Attach this to the same GameObject as the UIDocument that uses MainMenu.uxml.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class MainMenuController : MonoBehaviour
{
    [SerializeField] string startNewSceneName = "Forest";

    UIDocument _document;
    VisualElement _buttonColumn;
    VisualElement _settingsPanel;
    Button _continueButton;

    void OnEnable()
    {
        _document = GetComponent<UIDocument>();
        var root = _document.rootVisualElement;

        _buttonColumn = root.Q<VisualElement>("ButtonColumn");
        _settingsPanel = root.Q<VisualElement>("SettingsPanel");
        _continueButton = root.Q<Button>("Continue");

        root.Q<Button>("Continue")?.RegisterCallback<ClickEvent>(OnContinue);
        root.Q<Button>("StartNew")?.RegisterCallback<ClickEvent>(OnStartNew);
        root.Q<Button>("LoadGame")?.RegisterCallback<ClickEvent>(OnLoadGame);
        root.Q<Button>("Settings")?.RegisterCallback<ClickEvent>(OnSettings);
        root.Q<Button>("Quit")?.RegisterCallback<ClickEvent>(OnQuit);
        root.Q<Button>("SettingsBack")?.RegisterCallback<ClickEvent>(OnSettingsBack);

        RefreshContinueState();
    }

    void RefreshContinueState()
    {
        // Enable Continue once you have a save system; for now it stays off if no flag is set.
        bool hasSave = PlayerPrefs.GetInt("HasSave", 0) == 1;
        if (_continueButton != null)
            _continueButton.SetEnabled(hasSave);
    }

    void OnContinue(ClickEvent _)
    {
        string scene = PlayerPrefs.GetString("ContinueScene", startNewSceneName);
        SceneManager.LoadScene(scene);
    }

    void OnStartNew(ClickEvent _)
    {
        PlayerPrefs.SetInt("HasSave", 1);
        PlayerPrefs.SetString("ContinueScene", startNewSceneName);
        PlayerPrefs.Save();
        SceneManager.LoadScene(startNewSceneName);
    }

    void OnLoadGame(ClickEvent _)
    {
        Debug.Log("Load Game — add a load panel here when saves exist.");
    }

    void OnSettings(ClickEvent _)
    {
        SetSettingsVisible(true);
    }

    void OnSettingsBack(ClickEvent _)
    {
        SetSettingsVisible(false);
    }

    void SetSettingsVisible(bool visible)
    {
        if (_settingsPanel != null)
            _settingsPanel.EnableInClassList("settings-panel--hidden", !visible);

        if (_buttonColumn != null)
            _buttonColumn.style.display = visible ? DisplayStyle.None : DisplayStyle.Flex;

        var title = _document.rootVisualElement.Q("Title");
        if (title != null)
            title.style.display = visible ? DisplayStyle.None : DisplayStyle.Flex;
    }

    void OnQuit(ClickEvent _)
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
