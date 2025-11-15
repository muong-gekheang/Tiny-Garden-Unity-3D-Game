using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TomatoBehavior : MonoBehaviour
{
    [Header("Tag & Physics Settings")]
    public string plantTag  = "tomato_plant";
    public float mass = 0.5f;
    public float drag = 0.2f;
    public float angularDrag = 0.1f;

    [Header("Hinge Settings")]
    public float swayAngle = 15f;       // maximum sway angle
    public Vector3 hingeAxis = Vector3.right;  // axis around which plant sways

    [Header("Wind Settings")]
    public float windStrength = 50f;    // torque applied to sway
    public float windSpeed = 2f;        // how fast the wind oscillates

    private GameObject[] plants;

    void Start()
    {
        // Get all plants with the tag
        plants = GameObject.FindGameObjectsWithTag(plantTag);

        foreach (GameObject plant in plants)
        {
            // --- Rigidbody Setup ---
            Rigidbody rb = plant.GetComponent<Rigidbody>();
            if (rb == null)
                rb = plant.AddComponent<Rigidbody>();

            rb.mass = mass;
            rb.drag = drag;
            rb.angularDrag = angularDrag;
            rb.isKinematic = false; 

            // --- HingeJoint Setup ---
            HingeJoint hinge = plant.GetComponent<HingeJoint>();
            if (hinge == null)
                hinge = plant.AddComponent<HingeJoint>();

            hinge.anchor = new Vector3(0, -plant.transform.localScale.y / 2f, 0);
            hinge.axis = hingeAxis;
            hinge.useLimits = true;

            JointLimits limits = hinge.limits;
            limits.min = -swayAngle;
            limits.max = swayAngle;
            hinge.limits = limits;
        }
    }

    void FixedUpdate()
    {
        // Oscillating wind force
        float wind = Mathf.Sin(Time.time * windSpeed) * windStrength;

        foreach (GameObject plant in plants)
        {
            Rigidbody rb = plant.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Apply torque along the local axis
                rb.AddTorque(plant.transform.right * wind, ForceMode.Force);
            }
        }
    }
}
