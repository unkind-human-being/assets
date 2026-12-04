using System.Collections;
using UnityEngine;

public class waypointmover : MonoBehaviour
{
    public Transform waypointParent;

    public float moveSpeed = 2f;
    public float waitTime = 2f;

    public bool loopWaypoints = true;

    private Transform[] waypoints;

    private int currentWaypointIndex;

    private bool isWaiting;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // Remembers the last patrol waypoint
    // the Student actually touched.
    private int lastReachedWaypointIndex = -1;

    public int LastReachedWaypointIndex
    {
        get { return lastReachedWaypointIndex; }
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (waypointParent == null)
        {
            Debug.LogWarning(
                "Waypoint Parent is missing on " + gameObject.name
            );

            return;
        }

        waypoints =
            new Transform[waypointParent.childCount];

        for (int i = 0; i < waypointParent.childCount; i++)
        {
            waypoints[i] =
                waypointParent.GetChild(i);
        }
    }

    void Update()
    {
        // ==========================================
        // DURING DIALOGUE = IDLE
        // ==========================================

        if (PauseController.IsGamePaused)
        {
            SetIdle();
            return;
        }

        // ==========================================
        // WAITING AT WAYPOINT = IDLE
        // ==========================================

        if (isWaiting)
        {
            SetIdle();
            return;
        }

        MoveToWaypoint();
    }

    void MoveToWaypoint()
    {
        if (waypoints == null ||
            waypoints.Length == 0)
        {
            SetIdle();
            return;
        }

        Transform target =
            waypoints[currentWaypointIndex];

        Vector2 difference =
            target.position - transform.position;

        Vector2 direction =
            difference.normalized;

        // ==========================================
        // WALK ANIMATION
        // ==========================================

        animator.SetFloat(
            "XInput",
            direction.x
        );

        animator.SetFloat(
            "YInput",
            direction.y
        );

        // ==========================================
        // LEFT / RIGHT FLIP
        // ==========================================

        if (Mathf.Abs(direction.x) > 0.1f)
        {
            spriteRenderer.flipX =
                direction.x > 0f;
        }

        // ==========================================
        // MOVEMENT
        // ==========================================

        transform.position =
            Vector2.MoveTowards(
                transform.position,
                target.position,
                moveSpeed * Time.deltaTime
            );

        // ==========================================
        // REACHED WAYPOINT
        // ==========================================

        if (Vector2.Distance(
                transform.position,
                target.position
            ) <= 0.1f)
        {
            lastReachedWaypointIndex =
                currentWaypointIndex;

            StartCoroutine(
                WaitAtWaypoint()
            );
        }
    }

    IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;

        SetIdle();

        yield return new WaitForSeconds(
            waitTime
        );

        if (loopWaypoints)
        {
            currentWaypointIndex =
                (currentWaypointIndex + 1)
                % waypoints.Length;
        }
        else
        {
            currentWaypointIndex =
                Mathf.Min(
                    currentWaypointIndex + 1,
                    waypoints.Length - 1
                );
        }

        isWaiting = false;
    }

    public void StopPatrol()
    {
        StopAllCoroutines();

        isWaiting = false;

        SetIdle();

        enabled = false;
    }

    public void SetIdle()
    {
        if (animator == null)
            return;

        animator.SetFloat(
            "XInput",
            0f
        );

        animator.SetFloat(
            "YInput",
            0f
        );
    }

    public int GetNearestWaypointIndex()
    {
        if (waypoints == null ||
            waypoints.Length == 0)
        {
            return 0;
        }

        int nearestIndex = 0;

        float nearestDistance =
            Mathf.Infinity;

        for (int i = 0;
             i < waypoints.Length;
             i++)
        {
            float distance =
                Vector2.Distance(
                    transform.position,
                    waypoints[i].position
                );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        return nearestIndex;
    }
}