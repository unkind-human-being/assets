using System.Collections.Generic;
using UnityEngine;

public class StudentLeadToVendor : MonoBehaviour
{
    [Header("References")]
    public NPC npc;
    public Transform player;
    public waypointmover waypointMovement;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Route Entry Points")]
    [Tooltip("Used when Student last touched waypoint (1)")]
    public Transform guidePointFromWaypoint1;

    [Tooltip("Used when Student last touched waypoint (2)")]
    public Transform guidePointFromWaypoint2;

    [Header("Common Guide Points")]
    public Transform guidePoint1;
    public Transform guidePoint2;
    public Transform guidePoint3;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float pointReachDistance = 0.1f;

    [Header("Wait For Player")]
    public bool waitForPlayer = true;
    public float maxPlayerDistance = 4f;

    [Header("Animation")]
    public string xParameter = "XInput";
    public string yParameter = "YInput";

    private List<Transform> activeRoute =
        new List<Transform>();

    private int currentRouteIndex;

    private bool isLeading;
    private bool arrivedAtVendor;
    public bool HasArrivedAtVendor
    {
        get { return arrivedAtVendor; }
    }

    void Start()
    {
        if (npc == null)
            npc = GetComponent<NPC>();

        if (waypointMovement == null)
            waypointMovement = GetComponent<waypointmover>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    void Update()
    {
        if (npc == null)
            return;

        // Conversation fully completed:
        // "Maybe someone at the market saw him.
        // Come with me."
        if (!isLeading &&
            !arrivedAtVendor &&
            npc.DialogueCompletedOnce)
        {
            StartGuide();
        }

        if (!isLeading || arrivedAtVendor)
            return;

        if (PauseController.IsGamePaused)
            return;

        // Wait when the player gets left behind.
        if (waitForPlayer && player != null)
        {
            float distanceToPlayer =
                Vector2.Distance(
                    transform.position,
                    player.position
                );

            if (distanceToPlayer > maxPlayerDistance)
            {
                SetIdle();
                return;
            }
        }

        MoveAlongRoute();
    }

    void StartGuide()
    {
        activeRoute.Clear();

        int patrolWaypoint;

        if (waypointMovement.LastReachedWaypointIndex >= 0)
        {
            patrolWaypoint =
                waypointMovement.LastReachedWaypointIndex;
        }
        else
        {
            patrolWaypoint =
                waypointMovement.GetNearestWaypointIndex();
        }


        Debug.Log(
            "Student begins guide route from patrol waypoint: "
            + patrolWaypoint
        );


        BuildRoute(patrolWaypoint);


        if (activeRoute.Count == 0)
        {
            Debug.LogWarning(
                "No guide route was created."
            );

            return;
        }


        currentRouteIndex = 0;
        isLeading = true;


        // ==========================================
        // SHOW FOLLOW NIDZ REMINDER
        // ==========================================

        if (GuideObjectiveUI.Instance != null)
        {
            GuideObjectiveUI.Instance
                .StartFollowingStudent();
        }


        // Completely stop the old patrol system.
        if (waypointMovement != null)
        {
            waypointMovement.StopPatrol();
        }


        Debug.Log(
            "OBJECTIVE: Follow Nidz."
        );
    }

    void BuildRoute(int patrolWaypoint)
    {
        /*
         * Patrol hierarchy:
         *
         * index 0 = waypoint
         * index 1 = waypoint (1)
         * index 2 = waypoint (2)
         * index 3 = waypoint (3)
         */

        switch (patrolWaypoint)
        {
            // ==============================
            // waypoint
            // → GuidePoint 2
            // → GuidePoint 3
            // ==============================
            case 0:

                AddPoint(guidePoint2);
                AddPoint(guidePoint3);

                break;


            // ==============================
            // waypoint (1)
            // → GuidePoint 0 (1)
            // → GuidePoint 1
            // → GuidePoint 2
            // → GuidePoint 3
            // ==============================
            case 1:

                AddPoint(guidePointFromWaypoint1);
                AddPoint(guidePoint1);
                AddPoint(guidePoint2);
                AddPoint(guidePoint3);

                break;


            // ==============================
            // waypoint (2)
            // → GuidePoint 0 (2)
            // → GuidePoint 1
            // → GuidePoint 2
            // → GuidePoint 3
            // ==============================
            case 2:

                AddPoint(guidePointFromWaypoint2);
                AddPoint(guidePoint1);
                AddPoint(guidePoint2);
                AddPoint(guidePoint3);

                break;


            // ==============================
            // waypoint (3)
            // → GuidePoint 1
            // → GuidePoint 2
            // → GuidePoint 3
            // ==============================
            case 3:

                AddPoint(guidePoint1);
                AddPoint(guidePoint2);
                AddPoint(guidePoint3);

                break;


            // Safety fallback
            default:

                AddPoint(guidePoint1);
                AddPoint(guidePoint2);
                AddPoint(guidePoint3);

                break;
        }
    }

    void AddPoint(Transform point)
    {
        if (point != null)
            activeRoute.Add(point);
    }

    void MoveAlongRoute()
    {
        if (currentRouteIndex >= activeRoute.Count)
        {
            ArriveAtVendor();
            return;
        }

        Transform target =
            activeRoute[currentRouteIndex];

        Vector2 currentPosition =
            transform.position;

        Vector2 targetPosition =
            target.position;

        Vector2 direction =
            targetPosition - currentPosition;

        // Reached current guide point.
        if (direction.magnitude <= pointReachDistance)
        {
            currentRouteIndex++;

            if (currentRouteIndex >= activeRoute.Count)
            {
                ArriveAtVendor();
            }

            return;
        }

        Vector2 movementDirection =
            direction.normalized;

        transform.position =
            Vector2.MoveTowards(
                currentPosition,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

        UpdateAnimation(movementDirection);
    }

    void UpdateAnimation(Vector2 direction)
    {
        if (animator == null)
            return;

        if (Mathf.Abs(direction.x) >
            Mathf.Abs(direction.y))
        {
            animator.SetFloat(
                xParameter,
                direction.x > 0 ? 1f : -1f
            );

            animator.SetFloat(
                yParameter,
                0f
            );

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX =
                    direction.x > 0;
            }
        }
        else
        {
            animator.SetFloat(
                xParameter,
                0f
            );

            animator.SetFloat(
                yParameter,
                direction.y > 0 ? 1f : -1f
            );
        }
    }

    void SetIdle()
    {
        if (animator == null)
            return;

        animator.SetFloat(
            xParameter,
            0f
        );

        animator.SetFloat(
            yParameter,
            0f
        );
    }

    void ArriveAtVendor()
    {
        isLeading = false;
        arrivedAtVendor = true;

        SetIdle();


        // ==========================================
        // STOP FOLLOW NIDZ REMINDER
        // ==========================================

        if (GuideObjectiveUI.Instance != null)
        {
            GuideObjectiveUI.Instance
                .StopFollowingStudent();
        }


        Debug.Log(
            "Student arrived beside the Fish Vendor."
        );
    }
}