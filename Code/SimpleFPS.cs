using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SimpleFPS : MonoBehaviour
{
    public float moveSpeed = 5f;
    private float mouseSensitivity;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;   // độ cao nhảy

    public Transform cameraHolder;

    [Header("Audio")]
public AudioSource audioSource;

public AudioClip[] footstepSounds;
public AudioClip jumpSound;
public AudioClip landSound;

public float stepInterval = 0.5f;
private float stepTimer;

private bool wasGrounded;

    private CharacterController controller;
    private float yVelocity;
    private float xRotation = 0f;

    private PaperInteract currentPaper;

 void Start()
{
    controller = GetComponent<CharacterController>();

    mouseSensitivity = PlayerPrefs.GetFloat("Sensitivity", 2f);

    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
}

   void Update()
{
    Move();
    Look();
    Attack();
    Interact();
    mouseSensitivity = PlayerPrefs.GetFloat("Sensitivity", 2f);
}

   void Move()
{
    Vector2 input = Vector2.zero;

    if (Keyboard.current != null)
    {
        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;
    }

    Vector3 move = transform.right * input.x + transform.forward * input.y;

    bool isMoving = move.magnitude > 0.1f;

    // chạm đất
    if (controller.isGrounded && yVelocity < 0)
    {
        yVelocity = -2f;

        // landing sound
        if (!wasGrounded && landSound != null)
        {
            audioSource.PlayOneShot(landSound);
        }

        // nhảy
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            if (jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }

        // footsteps
        if (isMoving)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0)
            {
                PlayFootstep();
                stepTimer = stepInterval;
            }
        }
    }

    yVelocity += gravity * Time.deltaTime;

    Vector3 finalMove = moveSpeed * Time.deltaTime * move;
    finalMove.y = yVelocity * Time.deltaTime;

    controller.Move(finalMove);

    wasGrounded = controller.isGrounded;
}

void PlayFootstep()
{
    if (footstepSounds.Length == 0) return;

    int index = Random.Range(0, footstepSounds.Length);
    audioSource.PlayOneShot(footstepSounds[index]);
}

    void Look()
    {
        if (Mouse.current == null) return;

       Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity;

xRotation -= mouseDelta.y;
xRotation = Mathf.Clamp(xRotation, -80f, 80f);

cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
transform.Rotate(Vector3.up * mouseDelta.x);
    }

  void Attack()
{
    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
        Ray ray = new Ray(cameraHolder.position, cameraHolder.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 50f))
        {
            BatEnemy bat = hit.collider.GetComponentInParent<BatEnemy>();

            if (bat != null)
            {
                Vector3 pushDir = (bat.transform.position - transform.position).normalized;
                bat.PushBack(pushDir);
            }
        }
    }
}


void Interact()
{
    Ray ray = new Ray(cameraHolder.position, cameraHolder.forward);
    RaycastHit hit;

    if (Physics.Raycast(ray, out hit, 5f))
    {
        PaperInteract paper = hit.collider.GetComponent<PaperInteract>();

        if (paper != null)
        {
            if (currentPaper != paper)
            {
                ClearPaper();
                currentPaper = paper;
                currentPaper.ShowHint(true);
            }

            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                currentPaper.Interact();
            }

            return;
        }
    }

    ClearPaper();
}

void ClearPaper()
{
    if (currentPaper != null)
    {
        currentPaper.ShowHint(false);
        currentPaper = null;
    }
}

    
}