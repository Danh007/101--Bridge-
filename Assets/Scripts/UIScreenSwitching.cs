using UnityEngine;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

/*
    A simple screen switching system for a UI menu. Each screen is represented by a ScreenConfig, 
    which defines the root GameObject for the screen, the title to display, and whether to show the back and options buttons. 
    The UIScreenSwitching component manages the current and previous screens, allowing for easy navigation between them.
*/

public enum UIMenuScreenState
{
    Home,
    Options,
    Multiplayer,
    StudentInfo,
    Loading
}

[Serializable]
public struct ScreenConfig
{
    public UIMenuScreenState state;
    public GameObject screenRoot;
    public string title;
    public bool showBackButton;
    public bool showOptionsButton;
}

public class UIScreenSwitching : MonoBehaviour
{
    //=============================================================================================
    //Class Variables
    //=============================================================================================
    //----------------------------Inspector Configuration------------------------------
    [SerializeField] private List<ScreenConfig> screenConfigs = new List<ScreenConfig>();
    [SerializeField] private UIMenuScreenState initialScreen = UIMenuScreenState.Home;


   //----------------------------Runtime State-------------------------------
    private readonly Dictionary<string, GameObject> _uiElements = new Dictionary<string, GameObject>();
    private readonly Dictionary<UIMenuScreenState, ScreenConfig> _screenMap = new Dictionary<UIMenuScreenState, ScreenConfig>();

    private UIMenuScreenState _currentScreen;
    private UIMenuScreenState _previousScreen;

    private UIMenuScreenState _screenBeforeOptions;


    //---------------------------Public API-------------------------------
    public UIMenuScreenState CurrentScreen => _currentScreen;
    public UIMenuScreenState PreviousScreen => _previousScreen;

    //=============================================================================================
    // Unity Lifecycle Methods
    //=============================================================================================
    private void Awake()
    {
        Init();
    }

    //=============================================================================================
    // Custom Methods
    //=============================================================================================

    //---------------------------Initialization-------------------------------
    private void Init()
    {
        CacheSharedUIElements();
        BuildScreenMap();

        // Start all screens inactive so only initialScreen turns on
        foreach (ScreenConfig config in _screenMap.Values)
        {
            if (config.screenRoot != null)
            {
                config.screenRoot.SetActive(false);
            }
        }

        _currentScreen = initialScreen;
        _previousScreen = initialScreen;

        ApplyScreen(_currentScreen);
    }

    private void CacheSharedUIElements()
    {
        _uiElements.Clear();
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("UIElement");

        foreach (GameObject obj in taggedObjects)
        {
            if (!_uiElements.TryAdd(obj.name, obj))
            {
                Debug.LogWarning($"Duplicate UIElement name found: {obj.name}", obj);
            }
        }
    }

    private void BuildScreenMap()
    {
        _screenMap.Clear();

        foreach (ScreenConfig config in screenConfigs)
        {
            if (!_screenMap.TryAdd(config.state, config))
            {
                Debug.LogWarning($"Duplicate ScreenConfig for state: {config.state}");
            }
        }
    }



    //---------------------------Screen Switching-------------------------------
    public void RequestScreenChange(string screenName)
    {
        if (Enum.TryParse(screenName, ignoreCase: true, out UIMenuScreenState targetState))
        {
            SwitchTo(targetState);
        }
        else
        {
            Debug.LogWarning($"Invalid screen name: {screenName}");
        }
    }

    public void SwitchTo(UIMenuScreenState targetState)
    {
        if (!_screenMap.ContainsKey(targetState))
        {
            Debug.LogWarning($"No ScreenConfig registered for state: {targetState}");
            return;
        }

        if (targetState == _currentScreen)
        {
            return;
        }

        // Track the screen that opened Options so leaving Options returns there
        if (targetState == UIMenuScreenState.Options && _currentScreen != UIMenuScreenState.Options)
        {
            _screenBeforeOptions = _currentScreen;
        }

        // 1. Deactivate current screen
        if (_screenMap.TryGetValue(_currentScreen, out ScreenConfig oldConfig) && oldConfig.screenRoot != null)
        {
            oldConfig.screenRoot.SetActive(false);
        }

        // 2. Record previous and current screens
        _previousScreen = _currentScreen;
        _currentScreen = targetState;

        // 3. Activate new screen and apply shared UI chrome
        ApplyScreen(_currentScreen);
    }

    public void GoBack()
    {
        if (_currentScreen == UIMenuScreenState.Options)
        {
            SwitchTo(_screenBeforeOptions);
            return;
        }

        if (_currentScreen != UIMenuScreenState.Home)
        {
            SwitchTo(UIMenuScreenState.Home);
        }
    }


    //---------------------------Screen & Chrome Application---------------
    private void ApplyScreen(UIMenuScreenState state)
    {
        ScreenConfig config = _screenMap[state];

        if (config.screenRoot != null)
        {
            config.screenRoot.SetActive(true);
        }

        SetElementActive("BTN_Back", config.showBackButton);
        SetElementActive("BTN_Options", config.showOptionsButton);
        SetText("TXT_MainTitle", config.title);
    }

    private void SetElementActive(string elementName, bool isActive)
    {
        if (_uiElements.TryGetValue(elementName, out GameObject obj) && obj != null)
        {
            obj.SetActive(isActive);
        }
    }

    private void SetText(string elementName, string newText)
    {
        if (_uiElements.TryGetValue(elementName, out GameObject obj) && obj != null)
        {
            if (obj.TryGetComponent(out TMP_Text tmpText))
            {
                tmpText.text = newText;
            }
        }
    }

    //---------------------------Slider Logic---------------

    public void OnSliderValueChanged()
    {
        Slider slider = _uiElements["SDR_Slider"].GetComponent<Slider>();
        if (slider != null)
        {
            SetText("TXT_SliderValue", slider.value.ToString());
        }
    }
}