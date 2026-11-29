using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class CameraBattleController : MonoBehaviour
{
    [Header("Walking Camera")]
    [SerializeField] private float walkCameraDistance = 50f;
    [SerializeField] private float transitionDuration = 1f;

    [Header("Battle Camera")]
    [SerializeField] private float wallMarginPadding = 2.5f;
    [SerializeField] private float visibleFloorDepth = 3f;

    private CinemachineCamera _cam;
    private CinemachinePositionComposer _positionComposer;
    private Transform _playerTransform;
    private Transform _arenaAnchor;
    private Coroutine _transitionCoroutine;
    
    private Vector2 _defaultScreenOffset;
    private Vector2 _defaultDeadZoneSize;

    private void Awake()
    {
        _cam = GetComponent<CinemachineCamera>();
        _positionComposer = GetComponent<CinemachinePositionComposer>();
        
        if (_positionComposer != null)
        {
            _defaultScreenOffset = _positionComposer.Composition.ScreenPosition;
            _defaultDeadZoneSize = _positionComposer.Composition.DeadZone.Size;
        }
        
        GameObject anchorObj = new GameObject("CameraBattleAnchor");
        _arenaAnchor = anchorObj.transform;
    }

    private void OnEnable()
    {
        GameEvents.OnEnterCombatCamera += EnterCombatMode;
        GameEvents.OnExitCombatCamera += ExitCombatMode;
        GameEvents.OnPlayerDied += HandlePlayerDied;
    }

    private void OnDisable()
    {
        GameEvents.OnEnterCombatCamera -= EnterCombatMode;
        GameEvents.OnExitCombatCamera -= ExitCombatMode;
        GameEvents.OnPlayerDied -= HandlePlayerDied;
    }

    private void EnterCombatMode(Vector3 leftWallPos, Vector3 rightWallPos)
    {
        if (_cam.Follow != null && _cam.Follow != _arenaAnchor) _playerTransform = _cam.Follow;
        
        if (_positionComposer != null)
        {
            var comp = _positionComposer.Composition;
            comp.ScreenPosition = Vector2.zero;
            comp.DeadZone.Size = Vector2.zero;
            _positionComposer.Composition = comp;
        }
        
        float totalWidth = Mathf.Abs(rightWallPos.x - leftWallPos.x) + (wallMarginPadding * 2f);
        float verticalFov = _cam.Lens.FieldOfView;
        float aspect = Camera.main != null ? Camera.main.aspect : (16f / 9f);
        float halfFovRad = (verticalFov * 0.5f) * Mathf.Deg2Rad;

        float targetDistance = (totalWidth * 0.5f) / (Mathf.Tan(halfFovRad) * aspect);
        targetDistance = Mathf.Max(targetDistance, walkCameraDistance);
        
        float halfVisibleHeight = targetDistance * Mathf.Tan(halfFovRad);
        float pitchRad = _cam.transform.eulerAngles.x * Mathf.Deg2Rad;
        float cosPitch = Mathf.Max(Mathf.Cos(pitchRad), 0.1f);
        float worldHalfHeight = halfVisibleHeight / cosPitch;
        
        float composerYOffset = _positionComposer != null ? _positionComposer.TargetOffset.y : 0f;
        
        Vector3 targetCenterPos = (leftWallPos + rightWallPos) * 0.5f;
        targetCenterPos.y = targetCenterPos.y - visibleFloorDepth + worldHalfHeight - composerYOffset;
        targetCenterPos.z = _playerTransform != null ? _playerTransform.position.z : 0f;
        
        Vector3 startPos = _playerTransform != null ? _playerTransform.position : targetCenterPos;
        _arenaAnchor.position = startPos;
        _cam.Follow = _arenaAnchor;

        if (_transitionCoroutine != null) StopCoroutine(_transitionCoroutine);
        _transitionCoroutine = StartCoroutine(SmoothEnterBattleRoutine(startPos, targetCenterPos, targetDistance));
    }

    private void ExitCombatMode()
    {
        if (_positionComposer != null)
        {
            var comp = _positionComposer.Composition;
            comp.ScreenPosition = _defaultScreenOffset;
            comp.DeadZone.Size = _defaultDeadZoneSize;
            _positionComposer.Composition = comp;
        }
        
        if (_playerTransform != null) _cam.Follow = _playerTransform;
        
        if (_transitionCoroutine != null) StopCoroutine(_transitionCoroutine);
        
        _transitionCoroutine = StartCoroutine(SmoothExitBattleRoutine(walkCameraDistance));
    }

    private IEnumerator SmoothEnterBattleRoutine(Vector3 startPos, Vector3 targetPos, float targetDistance)
    {
        if (_positionComposer == null) yield break;

        float startDistance = _positionComposer.CameraDistance;
        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionDuration;
            float smoothT = t * t * (3f - 2f * t);
            _arenaAnchor.position = Vector3.Lerp(startPos, targetPos, smoothT);
            _positionComposer.CameraDistance = Mathf.Lerp(startDistance, targetDistance, smoothT);
            yield return null;
        }

        _arenaAnchor.position = targetPos;
        _positionComposer.CameraDistance = targetDistance;
        _transitionCoroutine = null;
    }

    private IEnumerator SmoothExitBattleRoutine(float targetDistance)
    {
        if (_positionComposer == null) yield break;

        float startDistance = _positionComposer.CameraDistance;
        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionDuration;
            float smoothT = t * t * (3f - 2f * t);

            _positionComposer.CameraDistance = Mathf.Lerp(startDistance, targetDistance, smoothT);
            yield return null;
        }

        _positionComposer.CameraDistance = targetDistance;
        _transitionCoroutine = null;
    }
    
    private void HandlePlayerDied()
    {
        if (_transitionCoroutine != null)
        {
            StopCoroutine(_transitionCoroutine);
            _transitionCoroutine = null;
        }

        if (_playerTransform != null) _cam.Follow = _playerTransform;
    }
}
