using UnityEngine;
using UnityEngine.InputSystem; // New Input System

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class FootstepAudio : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip[] groundFootsteps; // Default sounds
    public float walkStepInterval = 0.5f;

    [Header("Movement Settings")]

    private CharacterController controller;
    private AudioSource audioSource;
    private PlayerInput playerInput;
    private Vector2 moveInput;
    private float stepCycle;
    private float nextStep;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
        playerInput = GetComponent<PlayerInput>();

        // Configure AudioSource for 3D sound
        audioSource.spatialBlend = 1f; // Fully 3D
        audioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        //New Input System movement when player is moving
        playerInput.actions["Move"].performed += OnMove;
        playerInput.actions["Move"].canceled += OnMove;
    }

    void OnDisable()
    {
        //New Input System movement when player stops moving
        playerInput.actions["Move"].performed -= OnMove;
        playerInput.actions["Move"].canceled -= OnMove;
    }

    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    void Update()
    {
        if (controller.isGrounded && moveInput.magnitude > 0.1f)
        {
            float speed = controller.velocity.magnitude;
            stepCycle += Time.deltaTime * speed;

            if (stepCycle > nextStep)
            {
                nextStep = stepCycle + (walkStepInterval);
                PlayFootstep();
            }
        }
        else
        {
            stepCycle = 0f;
            nextStep = 0f;
        }
    }

    void PlayFootstep()
    {
        AudioClip[] clips = GetFootstepClips();
        if (clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        audioSource.PlayOneShot(clip);
    }

    AudioClip[] GetFootstepClips()
    {
        // Raycast down to detect ground type
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 2f))
        {
            string tag = hit.collider.tag;

            if (tag == "Ground" && groundFootsteps.Length > 0) return groundFootsteps;
        }
        return groundFootsteps;
    }
}
