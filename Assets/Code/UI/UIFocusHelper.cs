using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIFocusHelper : MonoBehaviour
{
    private static GameObject _lastValidSelection;

    private void Update()
    {
        if (EventSystem.current == null) return;

        GameObject current = EventSystem.current.currentSelectedGameObject;
        
        if (current != null && current.activeInHierarchy)
        {
            _lastValidSelection = current;
        }
        else if (_lastValidSelection != null && _lastValidSelection.activeInHierarchy)
        {
            Canvas parentCanvas = _lastValidSelection.GetComponentInParent<Canvas>();
            
            if (parentCanvas != null && parentCanvas.enabled)
                EventSystem.current.SetSelectedGameObject(_lastValidSelection);
        }
    }

    public static void FocusFirstInCanvas(Canvas targetCanvas)
    {
        if (EventSystem.current == null) return;

        EventSystem.current.SetSelectedGameObject(null);
        _lastValidSelection = null;

        if (targetCanvas == null) return;

        Selectable[] selectables = targetCanvas.GetComponentsInChildren<Selectable>(true);
        for (int i = 0; i < selectables.Length; i++)
        {
            Selectable item = selectables[i];
            
            if (item.gameObject.activeInHierarchy && item.interactable && item.navigation.mode != Navigation.Mode.None)
            {
                _lastValidSelection = item.gameObject;
                EventSystem.current.SetSelectedGameObject(item.gameObject);
                return;
            }
        }
    }

    public static void ClearFocus()
    {
        _lastValidSelection = null;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
}
