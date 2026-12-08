using System.Collections.Generic;
using UnityEngine;

public class RagdollManager : MonoBehaviour
{
    public bool isRagdollAtStart = false;
    private Collider mainCollider;
    private List<Collider> subColliders;
    private Rigidbody mainRigidbody;
    private List<Rigidbody> subRigidbodies;
    private Animator animator;
    private bool isRagdoll;

    void Awake()
    {
        // Load the animator
        animator = GetComponent<Animator>();

        // Load the main collider
        mainCollider = GetComponent<Collider>();

        // Load the main rigidbody
        mainRigidbody = GetComponent<Rigidbody>();

        // Load all our sub colliders
        subColliders = new List<Collider>(GetComponentsInChildren<Collider>());
        subColliders.Remove(mainCollider);

        // Load all our rigidbodies
        subRigidbodies = new List<Rigidbody>(GetComponentsInChildren<Rigidbody>());
        subRigidbodies.Remove(mainRigidbody);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set our ragdoll based on our boolean
        if (isRagdollAtStart)
        {
            EnableRagdoll();
        }
        else
        {
            DisableRagdoll();
        }
    }

    public void EnableRagdoll()
    {
        // save that we are now ragdoll
        isRagdoll = true;

        // Turn OFF the animator
        animator.enabled = false;

        // Turn OFF the main collider
        mainCollider.enabled = false;
        // Turn OFF the main rigidbody
        mainRigidbody.isKinematic = true;

        // Turn ON all the subcolliders
        foreach (Collider sub in subColliders)
        {
            sub.enabled = true;
        }
        // Turn ON all the subrigidbodies
        foreach (Rigidbody sub in subRigidbodies)
        {
            sub.isKinematic = false;
        }

    }

    public void DisableRagdoll()
    {
        // save that we are not ragdoll
        isRagdoll = false;

        // Turn ON the animator
        animator.enabled = true;

        // Turn ON the main collider
        mainCollider.enabled = true;
        // Turn ON the main rigidbody
        mainRigidbody.isKinematic = false;

        // Turn OFF all the subcolliders
        foreach (Collider sub in subColliders)
        {
            sub.enabled = false;
        }

        // Turn OFF all the subrigidbodies
        foreach (Rigidbody sub in subRigidbodies)
        {
            sub.isKinematic = true;
        }
    }
    public void ToggleRagdoll()
    {
        if (isRagdoll)
        {
            DisableRagdoll();
        } else
        {
            EnableRagdoll();
        }
    }





}
