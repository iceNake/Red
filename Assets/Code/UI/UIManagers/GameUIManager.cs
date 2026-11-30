using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance;
    
    [Header("Canvas References")]
    [SerializeField] private Canvas pauseCanvas;
    [SerializeField] private Canvas gameOverCanvas;
    [SerializeField] private Canvas exitCanvas;
    [SerializeField] private Canvas hudCanvas;
    [SerializeField] private Canvas rewardCanvas;
    
    [Header("Visual Effects")]
    [SerializeField] private SpriteRenderer redGameOverBackground;
    [SerializeField] private float deathZoomDuration = 3f;
    [SerializeField] private float deathCameraDistance = 14f;
    [SerializeField] private Vector3 fineTuneOffset = new Vector3(0f, 1f, 0f);
    
    [Header("Controllers")]
    [SerializeField] private RewardCanvasController rewardCanvasController;
    
    private Transform _deathFocusAnchor;
    private Coroutine _enableInputRoutine;
    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);

        DisableAllCanvases();
    }
    
    private void OnEnable()
    {
        GameEvents.OnScreenFadeInComplete += ShowHUD;
        GameEvents.OnRoomRewardCollected += HandleRoomRewardCollected;
    }

    private void OnDisable()
    {
        GameEvents.OnScreenFadeInComplete -= ShowHUD;
        GameEvents.OnRoomRewardCollected -= HandleRoomRewardCollected;
    }
    
    public void DisableAllCanvases()
    {
        if (pauseCanvas != null) pauseCanvas.enabled = false;
        if (gameOverCanvas != null) gameOverCanvas.enabled = false;
        if (exitCanvas != null) exitCanvas.enabled = false;
        if (hudCanvas != null) hudCanvas.enabled = false;
        if (rewardCanvas != null) rewardCanvas.enabled = false;
        
        UIFocusHelper.ClearFocus();
    }
    
    public void ShowReward()
    {
        DisableAllCanvases();
        SetPlayerInput(false);

        if (rewardCanvasController != null) rewardCanvasController.PopulateRandomRewards();

        if (rewardCanvas != null)
        {
            rewardCanvas.enabled = true;
            UIFocusHelper.FocusFirstInCanvas(rewardCanvas);
        }
    }
    
    private void HandleRoomRewardCollected(int clusterID)
    {
        ShowReward();
    }

    public void ShowHUD()
    {
        DisableAllCanvases();
        SetPlayerInput(true);
        
        if (hudCanvas != null) hudCanvas.enabled = true;
    }
    
    public void ShowPause()
    {
        DisableAllCanvases();
        SetPlayerInput(false);
        
        if (pauseCanvas != null)
        {
            pauseCanvas.enabled = true;
            UIFocusHelper.FocusFirstInCanvas(pauseCanvas);
        }
    }
    
    public void ShowExit()
    {
        DisableAllCanvases();
        SetPlayerInput(false);
        
        if (exitCanvas != null)
        {
            exitCanvas.enabled = true;
            UIFocusHelper.FocusFirstInCanvas(exitCanvas);
        }
    }
    
    public void ShowGameOver()
    {
        DisableAllCanvases();
        SetPlayerInput(false);
        CinemachineCamera cam = Object.FindFirstObjectByType<CinemachineCamera>();
        Player player = Object.FindFirstObjectByType<Player>();
        SpriteRenderer playerSprite = player != null ? player.GetComponentInChildren<SpriteRenderer>() : null;

        if (_deathFocusAnchor == null)
            _deathFocusAnchor = new GameObject("DeathFocusAnchor").transform;

        if (player != null)
            _deathFocusAnchor.position = GetDeathFocusPosition(player, playerSprite);
        
        if (cam != null)
        {
            cam.Follow = _deathFocusAnchor;
            cam.PreviousStateIsValid = false;
            
            CinemachinePositionComposer composer = cam.GetComponent<CinemachinePositionComposer>();
            if (composer != null)
            {
                var comp = composer.Composition;
                comp.ScreenPosition = Vector2.zero;
                comp.DeadZone.Size = Vector2.zero;
                comp.HardLimits.Offset = Vector2.zero;
                composer.Composition = comp;

                composer.Damping = Vector3.zero;
                composer.TargetOffset = Vector3.zero;
            }
        }
        
        StartCoroutine(ShowGameOverRoutine(cam, player, playerSprite));
    }

    private Vector3 GetDeathFocusPosition(Player player, SpriteRenderer playerSprite)
    {
        Vector3 basePos = playerSprite != null ? playerSprite.bounds.center : player.transform.position;
        Vector3 adjustedOffset = fineTuneOffset;
        
        if (player.isPlayerFlipped) adjustedOffset.x = -adjustedOffset.x;

        return basePos + adjustedOffset;
    }

    private IEnumerator ShowGameOverRoutine(CinemachineCamera camera, Player player, SpriteRenderer playerSprite)
    {
        CinemachinePositionComposer composer = camera != null ? camera.GetComponent<CinemachinePositionComposer>() : null;

        if (redGameOverBackground != null)
        {
            redGameOverBackground.gameObject.SetActive(true);
            redGameOverBackground.color = new Color(1f, 0f, 0f, 0f);
        }

        if (composer != null)
        {
            float startDistance = composer.CameraDistance;
            float elapsedTime = 0f;
            
            while (elapsedTime < deathZoomDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / deathZoomDuration;
                float smoothT = t * t * (3f - 2f * t); 

                if (player != null)
                    _deathFocusAnchor.position = GetDeathFocusPosition(player, playerSprite);

                composer.TargetOffset = Vector3.zero;
                composer.CameraDistance = Mathf.Lerp(startDistance, deathCameraDistance, smoothT);
                
                if (redGameOverBackground != null)
                {
                    float alpha = Mathf.Lerp(0f, 1f, smoothT);
                    redGameOverBackground.color = new Color(1f, 0f, 0f, alpha);
                    
                    redGameOverBackground.transform.position = new Vector3(
                        _deathFocusAnchor.position.x,
                        _deathFocusAnchor.position.y,
                        _deathFocusAnchor.position.z - 6f
                    );
                }
            
                yield return null;
            }
            
            composer.CameraDistance = deathCameraDistance;
        }

        yield return new WaitForSeconds(1f);
        
        if (gameOverCanvas != null)
        {
            gameOverCanvas.enabled = true;
            UIFocusHelper.FocusFirstInCanvas(gameOverCanvas);
        }
    }
    
    private void SetPlayerInput(bool enabled)
    {
        if (_enableInputRoutine != null)
        {
            StopCoroutine(_enableInputRoutine);
            _enableInputRoutine = null;
        }

        if (enabled)
        {
            _enableInputRoutine = StartCoroutine(EnablePlayerInputNextFrame());
        }
        else
        {
            Player player = Object.FindFirstObjectByType<Player>();
            
            if (player != null) player.SetInputEnabled(false);
        }
    }

    private IEnumerator EnablePlayerInputNextFrame()
    {
        yield return null;
        Player player = Object.FindFirstObjectByType<Player>();
        
        if (player != null) player.SetInputEnabled(true);
        
        _enableInputRoutine = null;
    }
}
