using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lets the player pick up, hold, rotate, drop, and throw objects tagged "canPickUp".
/// Requires Unity's Input System package to be installed and enabled.
/// </summary>
public class PickUpScript : MonoBehaviour
{
    [Header("References")]
    public GameObject player;
    public Transform holdPos;

    [Header("Pickup Settings")]
    public float pickUpRange = 5f;
    [SerializeField] private string pickupTag = "canPickUp";
    [SerializeField] private string holdLayerName = "holdLayer";

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSensitivity = 1f;

    // Input actions are created here so you do not need to make an Input Actions asset.
    // You can change these bindings in the Unity Inspector if desired.
    private InputAction interactAction; // E: pick up or drop
    private InputAction rotateAction;   // Hold R while moving the mouse to rotate

    private GameObject heldObj;
    private Rigidbody heldObjRb;
    private Collider heldObjCollider;
    private Collider playerCollider;

    private bool canDrop = true;
    private int holdLayer;
    private int originalLayer;

    private void Awake()
    {
        // Define keyboard and mouse controls using the new Input System.
        interactAction = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");
        rotateAction = new InputAction("Rotate", InputActionType.Button, "<Keyboard>/r");

        // Cache the player's collider so we can temporarily ignore collisions while holding.
        if (player != null)
            playerCollider = player.GetComponent<Collider>();
    }

    private void OnEnable()
    {
        interactAction.Enable();
        rotateAction.Enable();
    }

    private void OnDisable()
    {
        interactAction.Disable();
        rotateAction.Disable();

        // Avoid leaving an object attached/kinematic if this component is disabled.
        if (heldObj != null)
            DropObject();
    }

    private void Start()
    {
        // Resolve the layer once. NameToLayer returns -1 if the layer does not exist.
        holdLayer = LayerMask.NameToLayer(holdLayerName);
        if (holdLayer == -1)
            Debug.LogWarning($"Layer '{holdLayerName}' does not exist. Add it in Project Settings > Tags and Layers.", this);

        if (player == null)
            Debug.LogWarning("Assign the Player reference in the Inspector.", this);

        if (holdPos == null)
            Debug.LogWarning("Assign the Hold Pos transform in the Inspector.", this);
    }

    private void Update()
    {
        if (holdPos == null)
            return;

        // E picks up an object when hands are empty, or drops the held object.
        if (interactAction.WasPressedThisFrame())
        {
            if (heldObj == null)
                TryPickUpObject();
            else if (canDrop)
            {
                StopClipping();
                DropObject();
            }
        }

        if (heldObj == null)
            return;

        MoveObject();
        RotateObject();

        {
            StopClipping();
        }
    }

    private void TryPickUpObject()
    {
        // Cast forward from this transform (normally the player's camera).
        if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, pickUpRange))
            return;

        // Compare tags using CompareTag, which is safer than reading the tag string directly.
        if (hit.collider.CompareTag(pickupTag))
            PickUpObject(hit.collider.gameObject);
    }

    private void PickUpObject(GameObject pickUpObj)
    {
        if (pickUpObj == null || !pickUpObj.TryGetComponent(out Rigidbody body))
            return;

        // A collider is needed to ignore collisions with the player while holding.
        Collider objectCollider = pickUpObj.GetComponent<Collider>();
        if (objectCollider == null)
        {
            Debug.LogWarning($"'{pickUpObj.name}' needs a Collider to be picked up.", pickUpObj);
            return;
        }

        heldObj = pickUpObj;
        heldObjRb = body;
        heldObjCollider = objectCollider;
        originalLayer = heldObj.layer;

        // Make the object follow the hold position without physics fighting the movement.
        heldObjRb.isKinematic = true;
        heldObj.transform.SetParent(holdPos, true);
        if (holdLayer != -1)
            SetLayerRecursively(heldObj, holdLayer);

        if (playerCollider != null)
            Physics.IgnoreCollision(heldObjCollider, playerCollider, true);
    }

    private void DropObject()
    {
        if (heldObj == null)
            return;

        // Restore collision and physics, then detach the object from the hold point.
        if (playerCollider != null && heldObjCollider != null)
            Physics.IgnoreCollision(heldObjCollider, playerCollider, false);

        SetLayerRecursively(heldObj, originalLayer);
        heldObj.transform.SetParent(null, true);
        heldObjRb.isKinematic = false;
        ClearHeldObject();
    }

    private void MoveObject()
    {
        // Keep the held object's position aligned with the designated hold point.
        heldObj.transform.position = holdPos.position;
    }

    private void RotateObject()
    {
        if (rotateAction.IsPressed())
        {
            canDrop = false;

            // Mouse delta replaces the old Input.GetAxis("Mouse X/Y") calls.
            Vector2 mouseDelta = Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
            heldObj.transform.Rotate(Vector3.down, mouseDelta.x * rotationSensitivity, Space.World);
            heldObj.transform.Rotate(Vector3.right, mouseDelta.y * rotationSensitivity, Space.Self);
        }
        else
        {
            canDrop = true;
        }
    }

    private void ClearHeldObject()
    {
        heldObj = null;
        heldObjRb = null;
        heldObjCollider = null;
        canDrop = true;
    }

    private void StopClipping()
    {
        if (heldObj == null)
            return;

        // Check the space between the player/camera and the held object before releasing it.
        float clipRange = Vector3.Distance(heldObj.transform.position, transform.position);
        RaycastHit[] hits = Physics.RaycastAll(transform.position, transform.forward, clipRange);

        // More than one hit usually means a wall is between the player and held object.
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.gameObject != heldObj && !hit.collider.transform.IsChildOf(heldObj.transform))
            {
                heldObj.transform.position = transform.position + new Vector3(0f, -0.5f, 0f);
                break;
            }
        }
    }

    // Apply the hold layer to child objects too, so nested colliders behave consistently.
    private void SetLayerRecursively(GameObject target, int layer)
    {
        target.layer = layer;
        foreach (Transform child in target.transform)
            SetLayerRecursively(child.gameObject, layer);
    }
}
