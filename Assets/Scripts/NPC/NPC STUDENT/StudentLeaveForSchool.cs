using UnityEngine;

public class StudentLeaveForSchool : MonoBehaviour
{
    [Header("Path")]
    public Transform pathParent;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float pointReachDistance = 0.1f;

    [Header("Animation")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public string xParameter = "XInput";
    public string yParameter = "YInput";

    private Transform[] pathPoints;

    private int currentPointIndex;

    private bool departureStarted;
    private bool departureFinished;

    public bool DepartureStarted => departureStarted;
    public bool DepartureFinished => departureFinished;
    public int CurrentPointIndex => currentPointIndex;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (pathParent != null)
        {
            pathPoints = new Transform[pathParent.childCount];

            for (int i = 0; i < pathParent.childCount; i++)
            {
                pathPoints[i] = pathParent.GetChild(i);
            }
        }
    }

    void Update()
    {
        if (!departureStarted || departureFinished)
            return;

        if (PauseController.IsGamePaused)
        {
            SetIdle();
            return;
        }

        MoveToSchool();
    }

    public void BeginDeparture()
    {
        if (departureStarted)
            return;

        if (pathPoints == null || pathPoints.Length == 0)
        {
            Debug.LogWarning("GuidePathToSchool has no points.");
            return;
        }

        departureStarted = true;
        departureFinished = false;
        currentPointIndex = 0;

        Debug.Log("Nidz is leaving for school.");
    }

    void MoveToSchool()
    {
        if (currentPointIndex >= pathPoints.Length)
        {
            FinishDeparture();
            return;
        }

        Transform target = pathPoints[currentPointIndex];

        Vector2 difference =
            target.position - transform.position;

        if (difference.magnitude <= pointReachDistance)
        {
            currentPointIndex++;

            if (currentPointIndex >= pathPoints.Length)
                FinishDeparture();

            return;
        }

        Vector2 direction = difference.normalized;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        SetWalking(direction);
    }

    void SetWalking(Vector2 direction)
    {
        if (animator != null)
        {
            animator.SetFloat(xParameter, direction.x);
            animator.SetFloat(yParameter, direction.y);
        }

        if (spriteRenderer != null &&
            Mathf.Abs(direction.x) > 0.1f)
        {
            spriteRenderer.flipX = direction.x > 0f;
        }
    }

    void SetIdle()
    {
        if (animator == null)
            return;

        animator.SetFloat(xParameter, 0f);
        animator.SetFloat(yParameter, 0f);
    }

    void FinishDeparture()
    {
        departureStarted = true;
        departureFinished = true;

        SetIdle();

        Debug.Log("Nidz reached the school exit.");
    }

    // Used by save system
    public void RestoreDeparture(
        bool started,
        bool finished,
        int savedPointIndex)
    {
        departureStarted = started;
        departureFinished = finished;
        currentPointIndex = savedPointIndex;

        if (departureFinished)
            SetIdle();
    }
}