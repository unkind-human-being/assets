using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraFollow : MonoBehaviour
{
    [Header("Target to Follow")]
    public Transform target;

    [Header("Camera Settings")]
    public float smoothSpeed = 5f;
    public Vector3 offset;

    [Header("Cinematic Settings")]
    public float cinematicSmoothSpeed = 3f;

    [Header("Map Edge Tilemap")]
    public Tilemap mapEdgeTilemap;

    private Camera cam;

    private bool cinematicActive;
    private Transform cinematicTarget;

    public bool IsCinematicActive => cinematicActive;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (mapEdgeTilemap != null)
        {
            mapEdgeTilemap.CompressBounds();
        }
    }

    void LateUpdate()
    {
        if (cam == null || mapEdgeTilemap == null)
            return;

        Transform currentTarget;

        // ==========================================
        // CINEMATIC CAMERA
        // ==========================================

        if (cinematicActive && cinematicTarget != null)
        {
            currentTarget = cinematicTarget;
        }
        else
        {
            currentTarget = target;
        }

        if (currentTarget == null)
            return;

        Vector3 targetPosition =
            GetClampedCameraPosition(currentTarget);

        float speed =
            cinematicActive
                ? cinematicSmoothSpeed
                : smoothSpeed;

        // IMPORTANT:
        // unscaledDeltaTime allows the camera to move
        // even while PauseController pauses gameplay.
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            speed * Time.unscaledDeltaTime
        );
    }

    // =====================================================
    // START CINEMATIC
    // =====================================================

    public void StartCinematic(Transform newTarget)
    {
        if (newTarget == null)
        {
            Debug.LogWarning(
                "Camera cinematic target is missing."
            );

            return;
        }

        cinematicTarget = newTarget;
        cinematicActive = true;
    }

    // =====================================================
    // RETURN TO PLAYER
    // =====================================================

    public void EndCinematic()
    {
        cinematicActive = false;
        cinematicTarget = null;
    }

    // =====================================================
    // CHECK IF CAMERA REACHED CINEMATIC TARGET
    // =====================================================

    public bool IsAtCinematicTarget(float tolerance = 0.15f)
    {
        if (!cinematicActive ||
            cinematicTarget == null)
        {
            return false;
        }

        Vector3 desiredPosition =
            GetClampedCameraPosition(
                cinematicTarget
            );

        return Vector3.Distance(
            transform.position,
            desiredPosition
        ) <= tolerance;
    }

    // =====================================================
    // CHECK IF CAMERA RETURNED TO PLAYER
    // =====================================================

    public bool IsAtFollowTarget(float tolerance = 0.15f)
    {
        if (target == null)
            return false;

        Vector3 desiredPosition =
            GetClampedCameraPosition(
                target
            );

        return Vector3.Distance(
            transform.position,
            desiredPosition
        ) <= tolerance;
    }

    // =====================================================
    // CALCULATE CAMERA POSITION + MAP BOUNDS
    // =====================================================

    Vector3 GetClampedCameraPosition(
        Transform followTarget
    )
    {
        Vector3 desiredPosition =
            followTarget.position + offset;

        Bounds mapBounds =
            mapEdgeTilemap.localBounds;

        Vector3 min =
            mapEdgeTilemap.transform.TransformPoint(
                mapBounds.min
            );

        Vector3 max =
            mapEdgeTilemap.transform.TransformPoint(
                mapBounds.max
            );

        float cameraHalfHeight =
            cam.orthographicSize;

        float cameraHalfWidth =
            cameraHalfHeight * cam.aspect;

        float minX =
            min.x + cameraHalfWidth;

        float maxX =
            max.x - cameraHalfWidth;

        float minY =
            min.y + cameraHalfHeight;

        float maxY =
            max.y - cameraHalfHeight;

        float targetX =
            Mathf.Clamp(
                desiredPosition.x,
                minX,
                maxX
            );

        float targetY =
            Mathf.Clamp(
                desiredPosition.y,
                minY,
                maxY
            );

        return new Vector3(
            targetX,
            targetY,
            transform.position.z
        );
    }
}