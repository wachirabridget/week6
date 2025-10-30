////using JetBrains.Annotations;
////using System.Collections;
////using System.Collections.Generic;
////using UnityEngine;

////public class BallController : MonoBehaviour
////{
////    public Rigidbody rb;
////    public float speed = 15;

////    public int minSwipeRecognition = 500;

////    private bool isTraveling;
////    private Vector3 travelDirection;

////    private Vector2 swipePosLastFrame;
////    private Vector2 swipePosCurrentFrame;
////    private Vector2 currentSwipe;

////    private Vector3 nextCollisionPosition;

////    private Color solveColor;
////    public ParticleSystem smokeParticle;
////    public AudioSource moveSound;


////    private void Start()
////    {
////        solveColor = Random.ColorHSV(.5f, 1); // Only take pretty light colors
////        GetComponent<MeshRenderer>().material.color = solveColor;
////        smokeParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
////        moveSound.Stop();
////    }

////    private void FixedUpdate()
////    {
////        // Set the balls speed when it should travel
////        if (isTraveling)
////        {
////            rb.velocity = travelDirection * speed;
////        }

////        // Paint the ground
////        Collider[] hitColliders = Physics.OverlapSphere(transform.position - (Vector3.up / 2), .05f);
////        int i = 0;
////        while (i < hitColliders.Length)
////        {
////            GroundPiece ground = hitColliders[i].transform.GetComponent<GroundPiece>();

////            if (ground && !ground.isColored)
////            {
////                ground.Colored(solveColor);
////            }

////            i++;
////        }

////        // Check if we have reached our destination
////        if (nextCollisionPosition != Vector3.zero)
////        {
////            if (Vector3.Distance(transform.position, nextCollisionPosition) < 1)
////            {
////                isTraveling = false;
////                travelDirection = Vector3.zero;
////                nextCollisionPosition = Vector3.zero;

////                if (moveSound.isPlaying)
////                {
////                    moveSound.Stop();
////                }
////                smokeParticle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
////            }
////        }


////        //if (isTraveling)
////        //    return;

////        //// Swipe mechanism
////        //if (Input.GetMouseButton(0))
////        //{
////        //    // Where is the mouse now?
////        //    swipePosCurrentFrame = new Vector2(Input.mousePosition.x, Input.mousePosition.y);

////        //    if (swipePosLastFrame != Vector2.zero)
////        //    {

////        //        // Calculate the swipe direction
////        //        currentSwipe = swipePosCurrentFrame - swipePosLastFrame;

////        //        if (currentSwipe.sqrMagnitude < minSwipeRecognition) // Minium amount of swipe recognition
////        //            return;

////        //        currentSwipe.Normalize(); // Normalize it to only get the direction not the distance (would fake the balls speed)

////        //        // Up/Down swipe
////        //        if (currentSwipe.x > -0.5f && currentSwipe.x < 0.5f)
////        //        {
////        //            SetDestination(currentSwipe.y > 0 ? Vector3.forward : Vector3.back);
////        //            Debug.Log("Up/Down Swipe");
////        //        }

////        //        // Left/Right swipe
////        //        if (currentSwipe.y > -0.5f && currentSwipe.y < 0.5f)
////        //        {
////        //            SetDestination(currentSwipe.x > 0 ? Vector3.right : Vector3.left);
////        //            Debug.Log("Left/Right Swipe");
////        //        }
////        //    }


////        //    swipePosLastFrame = swipePosCurrentFrame;
////        //}

////        //if (Input.GetMouseButtonUp(0))
////        //{
////        //    swipePosLastFrame = Vector2.zero;
////        //    currentSwipe = Vector2.zero;
////        //}
////    }
////    private void Update()
////    {
////        SwipeFunc();
////    }
////    private void SetDestination(Vector3 direction)
////    {
////        travelDirection = direction;

////        // Check with which object we will collide
////        RaycastHit hit;
////        if (Physics.Raycast(transform.position, direction, out hit, 100f))
////        {
////            nextCollisionPosition = hit.point;
////        }

////        isTraveling = true;

////        if (!moveSound.isPlaying)
////        {
////            moveSound.Play();
////        }
////        smokeParticle.Play();
////    }
////    private void SwipeFunc()
////    {
////        if (isTraveling)
////            return;

////        if (Input.GetMouseButton(0))
////        {
////            swipePosCurrentFrame = Input.mousePosition;

////            if (swipePosLastFrame != Vector2.zero)
////            {
////                currentSwipe = swipePosCurrentFrame - swipePosLastFrame;

////                if (currentSwipe.sqrMagnitude < minSwipeRecognition)
////                    return;

////                currentSwipe.Normalize();

////                // Vertical swipe
////                if (Mathf.Abs(currentSwipe.x) < 0.5f)
////                {
////                    SetDestination(currentSwipe.y > 0 ? Vector3.forward : Vector3.back);
////                    Debug.Log("Swipe: " + (currentSwipe.y > 0 ? "Up" : "Down"));
////                }
////                // Horizontal swipe
////                else if (Mathf.Abs(currentSwipe.y) < 0.5f)
////                {
////                    SetDestination(currentSwipe.x > 0 ? Vector3.right : Vector3.left);
////                    Debug.Log("Swipe: " + (currentSwipe.x > 0 ? "Right" : "Left"));
////                }
////            }

////            swipePosLastFrame = swipePosCurrentFrame;
////        }

////        if (Input.GetMouseButtonUp(0))
////        {
////            swipePosLastFrame = Vector2.zero;
////            currentSwipe = Vector2.zero;
////        }
////    }
////}


//using JetBrains.Annotations;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.EventSystems;

//public class BallController : MonoBehaviour
//{
//    public Rigidbody rb;
//    public float speed = 15;
//    public int minSwipeRecognition = 500;

//    private bool isTraveling;
//    private Vector3 travelDirection;

//    private Vector2 swipePosLastFrame;
//    private Vector2 swipePosCurrentFrame;
//    private Vector2 currentSwipe;

//    private Vector3 nextCollisionPosition;
//    private Vector3 _moveDirection;
//    private Vector3 _nextCollisionPos;
//    private bool _isMoving;


//    private Color solveColor;
//    public ParticleSystem smokeParticle;
//    public AudioSource moveSound;

//    private void Start()
//    {
//        solveColor = Random.ColorHSV(.5f, 1);
//        GetComponent<MeshRenderer>().material.color = solveColor;
//        smokeParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
//        moveSound.Stop();
//    }

//    private void Update()
//    {
//        SwipeFunc();
//    }

//    private void FixedUpdate()
//    {
//        if (isTraveling)

//        {
//            rb.velocity = travelDirection * speed;

//            Vector3 flatPos = new Vector3(transform.position.x, 0, transform.position.z);
//            Vector3 flatTarget = new Vector3(nextCollisionPosition.x, 0, nextCollisionPosition.z);

//            if (Vector3.Distance(flatPos, flatTarget) < 0.1f)
//            {
//                rb.velocity = Vector3.zero;
//                isTraveling = false;
//                travelDirection = Vector3.zero;
//                nextCollisionPosition = Vector3.zero;

//                if (moveSound.isPlaying)
//                    moveSound.Stop();

//                smokeParticle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
//                Debug.Log("Reached target, swipe unlocked.");
//            }
//        }

//        // Paint ground pieces
//        Collider[] hitColliders = Physics.OverlapSphere(transform.position - (Vector3.up / 2), .05f);
//        foreach (var collider in hitColliders)
//        {
//            GroundPiece ground = collider.transform.GetComponent<GroundPiece>();
//            if (ground && !ground.isColored)
//            {
//                ground.Colored(solveColor);
//            }
//        }
//    }

//    private void SwipeFunc()
//    {
//        // Don't allow swipes while ball is traveling
//        if (isTraveling)
//            return;

//        // Detect mouse drag (can later extend to touch)
//        if (Input.GetMouseButton(0))
//        {
//            swipePosCurrentFrame = Input.mousePosition;

//            if (swipePosLastFrame != Vector2.zero)
//            {
//                currentSwipe = swipePosCurrentFrame - swipePosLastFrame;

//                // If swipe too small, ignore
//                if (currentSwipe.sqrMagnitude < minSwipeRecognition)
//                    return;

//                currentSwipe.Normalize();

//                // Determine swipe direction
//                bool isVertical = Mathf.Abs(currentSwipe.x) < 0.5f;
//                bool isHorizontal = Mathf.Abs(currentSwipe.y) < 0.5f;

//                if (isVertical)
//                {
//                    SetDestination(currentSwipe.y > 0 ? Vector3.forward : Vector3.back);
//                    Debug.Log("Vertical Swipe");
//                }
//                else if (isHorizontal)
//                {
//                    SetDestination(currentSwipe.x > 0 ? Vector3.right : Vector3.left);
//                    Debug.Log("Horizontal Swipe");
//                }
//            }

//            swipePosLastFrame = swipePosCurrentFrame;
//        }

//        // Reset when mouse released
//        if (Input.GetMouseButtonUp(0))
//        {
//            swipePosLastFrame = Vector2.zero;
//            currentSwipe = Vector2.zero;
//        }
//    }

//    //private void SetDestination(Vector3 direction)
//    //{
//    //    travelDirection = direction;

//    //    RaycastHit hit;
//    //    if (Physics.Raycast(transform.position, direction, out hit, 100f))
//    //    {
//    //        Vector3 hitPoint = hit.point;
//    //        hitPoint.y = transform.position.y;
//    //        nextCollisionPosition = hitPoint;

//    //        Debug.Log("Target Set: " + nextCollisionPosition);
//    //    }

//    //    isTraveling = true;

//    //    if (!moveSound.isPlaying)
//    //        moveSound.Play();

//    //    smokeParticle.Play();
//    //}


////    private void SetDestination(Vector3 direction)
////    {
////        // Set the direction the ball will move
////        travelDirection = direction;

////        RaycastHit hit;
////        if (Physics.Raycast(transform.position, direction, out hit, 100f))
////        {
////            // Set the next position the ball should stop at
////            Vector3 hitPoint = hit.point;
////            hitPoint.y = transform.position.y; // Lock Y position to ball's current height
////            nextCollisionPosition = hitPoint;

////            // Check if ball is already touching the wall
////            float flatDistance = Vector3.Distance(
////                new Vector3(transform.position.x, 0, transform.position.z),
////                new Vector3(hitPoint.x, 0, hitPoint.z)
////            );

////            if (flatDistance < 0.1f)
////            {
////                Debug.Log("Too close to wall. Cancel movement.");
////                isTraveling = false;
////                travelDirection = Vector3.zero;
////                nextCollisionPosition = Vector3.zero;
////                rb.velocity = Vector3.zero;
////                return;
////            }

////            // Start movement
////            isTraveling = true;

////            if (!moveSound.isPlaying)
////                moveSound.Play();

////            smokeParticle.Play();

////            Debug.Log("Target set: " + nextCollisionPosition);
////        }
////        else
////        {
////            // No collider ahead? cancel safely
////            Debug.Log("No collision detected. Cannot set destination.");
////            isTraveling = false;
////            travelDirection = Vector3.zero;
////            nextCollisionPosition = Vector3.zero;
////        }
////    }
////}
///

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Physics Settings")]
    public Rigidbody rb;
    public float speed = 15;

    private bool isTraveling;
    private Vector3 travelDirection;
    private Vector3 nextCollisionPosition;

    [Header("Swipe Settings")]
    public int minSwipeRecognition = 500;
    private Vector2 swipePosLastFrame;
    private Vector2 swipePosCurrentFrame;
    private Vector2 currentSwipe;

    [Header("Color Settings")]
    private Color solveColor;

    [Header("Particles & Audio")]
    public ParticleSystem smokeParticle;
    public AudioSource moveSound;

    private void Start()
    {
        solveColor = Random.ColorHSV(.5f, 1);
        GetComponent<MeshRenderer>().material.color = solveColor;

        smokeParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        moveSound.Stop();
    }

    private void FixedUpdate()
    {
        // Ball movement
        if (isTraveling)
        {
            rb.velocity = travelDirection * speed;

            Vector3 flatPos = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 flatTarget = new Vector3(nextCollisionPosition.x, 0, nextCollisionPosition.z);

            if (Vector3.Distance(flatPos, flatTarget) < 1f)
            {
                rb.velocity = Vector3.zero;
                isTraveling = false;
                travelDirection = Vector3.zero;
                nextCollisionPosition = Vector3.zero;

                if (moveSound.isPlaying)
                    moveSound.Stop();

                smokeParticle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                Debug.Log("Reached target, swipe unlocked.");
            }
        }

        // Color ground pieces
        Collider[] hitColliders = Physics.OverlapSphere(transform.position - (Vector3.up / 2), 0.05f);
        foreach (var collider in hitColliders)
        {
            GroundPiece ground = collider.transform.GetComponent<GroundPiece>();
            if (ground && !ground.isColored)
                ground.Colored(solveColor);
        }

        // Don't accept swipe if ball is moving
        if (isTraveling) return;

        // Swipe input
        if (Input.GetMouseButton(0))
        {
            swipePosCurrentFrame = Input.mousePosition;

            if (swipePosLastFrame != Vector2.zero)
            {
                currentSwipe = swipePosCurrentFrame - swipePosLastFrame;

                if (currentSwipe.sqrMagnitude < minSwipeRecognition)
                    return;

                currentSwipe.Normalize();

                // Up/Down swipe
                if (currentSwipe.x > -0.5f && currentSwipe.x < 0.5f)
                {
                    SetDestination(currentSwipe.y > 0 ? Vector3.forward : Vector3.back);
                    Debug.Log("Up/Down Swipe");
                }

                // Left/Right swipe
                else if (currentSwipe.y > -0.5f && currentSwipe.y < 0.5f)
                {
                    SetDestination(currentSwipe.x > 0 ? Vector3.right : Vector3.left);
                    Debug.Log("Left/Right Swipe");
                }
            }

            swipePosLastFrame = swipePosCurrentFrame;
        }

        if (Input.GetMouseButtonUp(0))
        {
            swipePosLastFrame = Vector2.zero;
            currentSwipe = Vector2.zero;
            smokeParticle.Play();
        }
    }
    private void SetDestination(Vector3 direction)
    {
        travelDirection = direction;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, direction, out hit, 100f))
        {
            nextCollisionPosition = hit.point;

            // If ball is already too close to wall, don't move
            Vector3 flatCurrent = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 flatHit = new Vector3(hit.point.x, 0, hit.point.z);
            float distance = Vector3.Distance(flatCurrent, flatHit);

            if (distance < 0.1f)
            {
                Debug.Log("Too close to wall. Cancel movement.");
                isTraveling = false;
                travelDirection = Vector3.zero;
                nextCollisionPosition = Vector3.zero;
                rb.velocity = Vector3.zero;
                return;
            }
        }

        isTraveling = true;

        if (!moveSound.isPlaying)
            moveSound.Play();

        smokeParticle.Play();
    }
}