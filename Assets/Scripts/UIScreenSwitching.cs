using UnityEngine;

public enum UIMenuScreenState
{
    Home,
    Options,
    Multiplayer,
    Student Info,
    Loading
}

public class UIScreenSwitching : MonoBehaviour
{
    private Dictionary <string, GameObject> UIElements;

    private UIMenuScreenState currentMenuScreen = UIMenuScreenState.Home;

    void Awake()
    {
        init()
    }

    //---------------------------------------------------------------------------------------------
    // Custom Functions
    //---------------------------------------------------------------------------------------------

    private void init()
    {
        UIElements = new Dictionary <string, GameObject> ();
        GameObject[] allObjects = GameObject.FindGameObject("UIElement");
        foreach (GameObject o in allObjects)
        {
            UIElements.Add(o.name, o);
        }
        Debug.Log("Number of objects with the tag 'UIElements' found:" UIElements.Count);
        UIElements["Back"].SetActive(false);
    }

    
}
