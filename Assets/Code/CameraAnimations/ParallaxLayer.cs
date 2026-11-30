using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Header("Parallax (1 = Estático en cámara, 0 = Velocidad del mundo)")]
    [Range(0f, 1f)] [SerializeField] private float parallaxX = 0.5f;
    [Range(0f, 1f)] [SerializeField] private float parallaxY = 0.5f;

    [Header("2.5D World Depth & Camera Fit")]
    [Tooltip("Qué tan atrás del plano de RED (Z = 0) quedará esta capa en el mundo")]
    [SerializeField] private float depthBehindPlayer = 40f;
    [Tooltip("Margen extra para que al saltar o inclinar la cámara no se vean bordes")]
    [Range(1f, 1.6f)] [SerializeField] private float coverageMargin = 1.15f;
    [Tooltip("Ajusta la altura del horizonte en pantalla (-0.5 a 0.5)")]
    [Range(-0.5f, 0.5f)] [SerializeField] private float verticalOffset = 0f;

    [Header("Infinite Tiling")]
    [SerializeField] private bool infiniteHorizontal;

    private Camera _cam;
    private Transform _camTransform;
    private SpriteRenderer _spriteRenderer;

    private Vector3 _lastCamPosition;
    private float _spriteLocalWidth;
    private float _spriteLocalHeight;
    private float _localScrollX;
    private float _worldScrollY;
    private bool _isInitialized;

    private void Start()
    {
        _cam = Camera.main;
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_cam == null || _spriteRenderer.sprite == null)
        {
            Debug.LogWarning("[ParallaxLayer] Falta MainCamera o Sprite asignado.");
            enabled = false;
            return;
        }

        _camTransform = _cam.transform;
        _lastCamPosition = _camTransform.position;

        _spriteLocalWidth = _spriteRenderer.sprite.bounds.size.x;
        _spriteLocalHeight = _spriteRenderer.sprite.bounds.size.y;

        if (infiniteHorizontal && _spriteLocalWidth > 0.01f)
        {
            CreateSideTile("Tile_Left", -_spriteLocalWidth);
            CreateSideTile("Tile_Right", _spriteLocalWidth);
        }

        _isInitialized = true;
    }

    private void CreateSideTile(string tileName, float localX)
    {
        GameObject tileObj = new GameObject(tileName);
        tileObj.transform.SetParent(transform, false);
        tileObj.transform.localPosition = new Vector3(localX, 0f, 0f);
        tileObj.transform.localRotation = Quaternion.identity;
        tileObj.transform.localScale = Vector3.one;

        SpriteRenderer clone = tileObj.AddComponent<SpriteRenderer>();
        clone.sprite = _spriteRenderer.sprite;
        clone.color = _spriteRenderer.color;
        clone.flipX = _spriteRenderer.flipX;
        clone.flipY = _spriteRenderer.flipY;
        clone.sortingLayerID = _spriteRenderer.sortingLayerID;
        clone.sortingOrder = _spriteRenderer.sortingOrder;
        clone.sharedMaterial = _spriteRenderer.sharedMaterial;
    }

    private void LateUpdate()
    {
        if (!_isInitialized || _camTransform == null) return;
        
        transform.rotation = _camTransform.rotation;
        
        Vector3 currentCamPos = _camTransform.position;
        float forwardZ = Mathf.Abs(_camTransform.forward.z) > 0.05f ? _camTransform.forward.z : 1f;
        float targetWorldZ = Mathf.Sign(forwardZ) * Mathf.Abs(depthBehindPlayer);
        float distToPlane = Mathf.Max(5f, (targetWorldZ - currentCamPos.z) / forwardZ);
        
        float frustumHeight = 2f * distToPlane * Mathf.Tan(_cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float frustumWidth = frustumHeight * _cam.aspect;

        float scaleX = (frustumWidth * coverageMargin) / _spriteLocalWidth;
        float scaleY = (frustumHeight * coverageMargin) / _spriteLocalHeight;
        float uniformScale = Mathf.Max(scaleX, scaleY);
        transform.localScale = Vector3.one * uniformScale;

        float scaledWidth = _spriteLocalWidth * uniformScale;
        float scaledHeight = _spriteLocalHeight * uniformScale;
        
        Vector3 delta = currentCamPos - _lastCamPosition;
        _lastCamPosition = currentCamPos;

        float moveRight = Vector3.Dot(delta, _camTransform.right);
        float moveUp = Vector3.Dot(delta, _camTransform.up);
        
        _localScrollX -= (moveRight / uniformScale) * (1f - parallaxX);
        if (infiniteHorizontal)
        {
            _localScrollX = Mathf.Repeat(_localScrollX + _spriteLocalWidth * 0.5f, _spriteLocalWidth) - _spriteLocalWidth * 0.5f;
        }
        else
        {
            float maxOffsetX = Mathf.Max(0f, (scaledWidth - frustumWidth) * 0.5f);
            float clampedWorldX = Mathf.Clamp(_localScrollX * uniformScale, -maxOffsetX, maxOffsetX);
            _localScrollX = clampedWorldX / uniformScale;
        }


        float maxOffsetY = Mathf.Max(0f, (scaledHeight - frustumHeight) * 0.5f);
        _worldScrollY = Mathf.Clamp(_worldScrollY - moveUp * (1f - parallaxY), -maxOffsetY, maxOffsetY);
        
        Vector3 baseCenter = currentCamPos + _camTransform.forward * distToPlane;
        float baseVerticalShift = frustumHeight * verticalOffset;

        transform.position = baseCenter
            + _camTransform.right * (_localScrollX * uniformScale)
            + _camTransform.up * (_worldScrollY + baseVerticalShift);
    }

    public void SyncCameraPosition()
    {
        if (_camTransform != null)
            _lastCamPosition = _camTransform.position;
    }
}
