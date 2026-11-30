using UnityEngine;

public class InitialMenuUIManager : MonoBehaviour
{
    public static InitialMenuUIManager Instance;
    
    [Header("Canvas References")]
    [SerializeField] private Canvas menuCanvas;
    [SerializeField] private Canvas optionsCanvas;
    [SerializeField] private Canvas exitCanvas;
    [SerializeField] private Canvas audioCanvas;
    [SerializeField] private Canvas creditsCanvas;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);
    }

    private void Start()
    {
        ShowMenu();
    }

    private void DisableAllCanvases()
    {
        if (menuCanvas != null) menuCanvas.enabled = false;
        if (optionsCanvas != null) optionsCanvas.enabled = false;
        if (exitCanvas != null) exitCanvas.enabled = false;
        if (audioCanvas != null) audioCanvas.enabled = false;
        if (creditsCanvas != null) creditsCanvas.enabled = false;
        
        UIFocusHelper.ClearFocus();
    }

    public void ShowMenu()
    {
        DisableAllCanvases();
        
        if (menuCanvas != null) menuCanvas.enabled = true;
        
        UIFocusHelper.FocusFirstInCanvas(menuCanvas);
    }
    
    public void ShowOptions()
    {
        DisableAllCanvases();
        
        if (optionsCanvas != null) optionsCanvas.enabled = true;
        
        UIFocusHelper.FocusFirstInCanvas(optionsCanvas);
    }
    
    public void ShowExit()
    {
        DisableAllCanvases();
        
        if (exitCanvas != null) exitCanvas.enabled = true;
        
        UIFocusHelper.FocusFirstInCanvas(exitCanvas);
    }
    
    public void ShowAudio()
    {
        DisableAllCanvases();
        
        if (audioCanvas != null) audioCanvas.enabled = true;
        
        UIFocusHelper.FocusFirstInCanvas(audioCanvas);
    }
    
    public void ShowCredits()
    {
        DisableAllCanvases();
        
        if (creditsCanvas != null) creditsCanvas.enabled = true;
        
        UIFocusHelper.FocusFirstInCanvas(creditsCanvas);
    }
}
