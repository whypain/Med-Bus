using UnityEngine.UI;

public static class ButtonExtension 
{
    public static void AddOneTimeListener(this Button.ButtonClickedEvent button, UnityEngine.Events.UnityAction action)
    {
        button.AddListener(action);
        button.AddListener(() => { button.RemoveListener(action); });
    }
}