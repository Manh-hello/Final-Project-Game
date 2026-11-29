using UnityEngine;

/// <summary>Keeps distant scenery behind the camera viewport throughout a large level.</summary>
[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class BiomeBackdrop : MonoBehaviour
{
    public Camera viewCamera;
    public float levelCenterX;
    [Range(0, 0.1f)] public float parallax = 0.035f;
    SpriteRenderer spriteRenderer;

    void LateUpdate() { FitToCamera(); }

    public void FitToCamera()
    {
        if (!viewCamera) return;
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        if (!spriteRenderer.sprite) return;
        Vector2 size = spriteRenderer.sprite.bounds.size;
        float height = viewCamera.orthographicSize * 2;
        float scale = Mathf.Max(height / size.y, height * viewCamera.aspect / size.x) * 1.25f;
        transform.localScale = new Vector3(scale, scale, 1);
        Vector3 cameraPosition = viewCamera.transform.position;
        float horizontalMargin = Mathf.Max(0, (size.x * scale - height * viewCamera.aspect) * 0.5f - 0.02f);
        float verticalMargin = Mathf.Max(0, (size.y * scale - height) * 0.5f - 0.02f);
        float horizontalOffset = Mathf.Clamp((levelCenterX - cameraPosition.x) * parallax, -horizontalMargin, horizontalMargin);
        transform.position = new Vector3(cameraPosition.x + horizontalOffset, cameraPosition.y + Mathf.Min(0.5f, verticalMargin), 10);
    }
}
