using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class Player : MonoBehaviour
{
    [Header("Movimiento y Cámara")]
    public float moveSpeed = 6f;
    public float sprintSpeed = 10f;
    public float mouseSensitivity = 2f;
    public Transform cameraTransform;
    public float interactRange = 3f;

    [Header("Estamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainRate = 25f;      // Estamina gastada por segundo al correr
    public float staminaRegenRate = 18f;      // Estamina recuperada por segundo
    public float staminaRegenDelay = 1.0f;    // Pausa antes de empezar a regenerar tras correr
    [Range(0.05f, 0.5f)]
    public float minStaminaToSprintRatio = 0.15f; // Mínimo (15%) tras agotarse para volver a correr
    public Slider staminaSlider;

    [Header("Linterna")]
    public Light flashlight;
    public AudioClip flashlightToggleClip;

    [Header("Sonido de Pasos")]
    public AudioSource footstepSource;
    public AudioClip[] footstepClips;
    public float stepInterval = 0.5f;
    public float sprintStepInterval = 0.3f;

    [Header("Recolección de Objetos")]
    public AudioSource pickupSource;
    public AudioClip pickupClip;
    [Range(0.1f, 1f)]
    public float pickupCutFraction = 0.5f;
    public LayerMask pickupLayer;
    public int collectedCount = 0;
    public int requiredCollectibles = 3;

    [Header("Vida y UI")]
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthSlider;
    public AudioClip hurtClip;
    public AudioClip deathClip;
    public float invulnerabilityDuration = 0.75f;
    public GameObject gameOverUI;

    public bool IsDead { get; private set; }
    public bool IsSprinting { get; private set; }

    private CharacterController controller;
    private AudioSource sfxSource;
    private float verticalRotation = 0f;
    private float stepTimer = 0f;
    private int currentStepIndex = -1;
    private Coroutine pickupCutCoroutine;
    private bool hasWonGame = false;
    private float lastDamageTime = -999f;
    private float lastSprintTime = -999f;
    private bool isExhausted = false;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        sfxSource = GetComponent<AudioSource>();
        ConfigureSfxSource(sfxSource, false);

        if (footstepSource == null)
        {
            footstepSource = gameObject.AddComponent<AudioSource>();
        }
        ConfigureSfxSource(footstepSource, true);

        if (pickupSource == null)
        {
            pickupSource = gameObject.AddComponent<AudioSource>();
        }
        ConfigureSfxSource(pickupSource, false);
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (flashlight != null)
            flashlight.enabled = false;

        currentHealth = maxHealth;
        IsDead = false;

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
            healthSlider.interactable = false;
        }

        currentStamina = maxStamina;
        isExhausted = false;

        if (staminaSlider != null)
        {
            staminaSlider.minValue = 0f;
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
            staminaSlider.interactable = false;
        }

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
    }

    void ConfigureSfxSource(AudioSource source, bool loop)
    {
        if (source == null) return;
        source.playOnAwake = false;
        source.loop = loop;
        source.mute = false;
        source.volume = 1f;
        source.spatialBlend = 0f;
    }

    void Update()
    {
        if (hasWonGame || IsDead) return;

        HandleLook();
        HandleMove();
        HandleStamina();
        HandleFlashlight();
        HandlePickup();
    }

    void OnDisable()
    {
        StopAllPlayerAudio();
    }

    public void OnPlayerWin()
    {
        hasWonGame = true;
        StopAllPlayerAudio();
        enabled = false;
    }

    public void StopAllPlayerAudio()
    {
        StopFootsteps();

        if (pickupCutCoroutine != null)
        {
            StopCoroutine(pickupCutCoroutine);
            pickupCutCoroutine = null;
        }

        if (pickupSource != null && pickupSource.isPlaying)
        {
            pickupSource.Stop();
        }

        if (sfxSource != null && sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || hasWonGame) return;
        if (Time.time - lastDamageTime < invulnerabilityDuration) return;

        lastDamageTime = Time.time;
        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (hurtClip != null && sfxSource != null)
        {
            sfxSource.pitch = 1f;
            sfxSource.PlayOneShot(hurtClip);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        IsDead = true;
        StopAllPlayerAudio();

        if (deathClip != null)
        {
            Vector3 soundPos = cameraTransform != null ? cameraTransform.position : transform.position;
            AudioSource.PlayClipAtPoint(deathClip, soundPos, 1f);
        }

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        enabled = false;
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void HandleMove()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        bool hasInput = Mathf.Abs(moveX) > 0.1f || Mathf.Abs(moveZ) > 0.1f;
        bool wantsSprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool canSprint = !isExhausted && currentStamina > 0.01f;

        IsSprinting = controller.isGrounded && hasInput && wantsSprint && canSprint;

        float currentSpeed = IsSprinting ? sprintSpeed : moveSpeed;

        Vector3 moveDirection = transform.right * moveX + transform.forward * moveZ;
        moveDirection.y = -9.81f;

        controller.Move(moveDirection * currentSpeed * Time.deltaTime);

        bool isMovingOnGround = controller.isGrounded && hasInput;

        if (isMovingOnGround)
        {
            float activeInterval = IsSprinting ? sprintStepInterval : stepInterval;

            if (!footstepSource.isPlaying)
            {
                PlayNextFootstepLoop();
                stepTimer = 0f;
            }
            else
            {
                stepTimer += Time.deltaTime;
                if (stepTimer >= activeInterval)
                {
                    PlayNextFootstepLoop();
                    stepTimer = 0f;
                }
            }
        }
        else
        {
            IsSprinting = false;
            StopFootsteps();
        }
    }

    void HandleStamina()
    {
        if (IsSprinting)
        {
            currentStamina = Mathf.Max(0f, currentStamina - staminaDrainRate * Time.deltaTime);
            lastSprintTime = Time.time;

            if (currentStamina <= 0.01f)
            {
                currentStamina = 0f;
                isExhausted = true;
                IsSprinting = false;
            }
        }
        else
        {
            if (isExhausted && currentStamina >= maxStamina * minStaminaToSprintRatio)
            {
                isExhausted = false;
            }

            if (Time.time - lastSprintTime >= staminaRegenDelay && currentStamina < maxStamina)
            {
                currentStamina = Mathf.Min(maxStamina, currentStamina + staminaRegenRate * Time.deltaTime);
            }
        }

        if (staminaSlider != null)
        {
            staminaSlider.value = currentStamina;
        }
    }

    void PlayNextFootstepLoop()
    {
        if (footstepClips == null || footstepClips.Length == 0) return;

        int nextIndex = Random.Range(0, footstepClips.Length);
        if (footstepClips.Length > 1 && nextIndex == currentStepIndex)
        {
            nextIndex = (nextIndex + 1) % footstepClips.Length;
        }
        currentStepIndex = nextIndex;

        footstepSource.clip = footstepClips[currentStepIndex];
        float basePitch = IsSprinting ? Random.Range(1.08f, 1.2f) : Random.Range(0.94f, 1.06f);
        footstepSource.pitch = basePitch;
        footstepSource.Play();
    }

    void StopFootsteps()
    {
        stepTimer = 0f;
        if (footstepSource != null && footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }

    void HandleFlashlight()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (flashlight != null)
                flashlight.enabled = !flashlight.enabled;

            if (flashlightToggleClip != null)
            {
                sfxSource.pitch = 1f;
                sfxSource.PlayOneShot(flashlightToggleClip);
            }
        }
    }

    void HandlePickup()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactRange, pickupLayer))
            {
                if (pickupClip != null)
                {
                    PlayCutPickupSound(pickupClip);
                }

                collectedCount++;
                collectedCount = Mathf.Clamp(collectedCount, 0, requiredCollectibles);
                Debug.Log($"Recolectables: {collectedCount}/{requiredCollectibles}");

                Destroy(hit.collider.gameObject);
            }
        }
    }

    void PlayCutPickupSound(AudioClip clip)
    {
        if (pickupCutCoroutine != null)
        {
            StopCoroutine(pickupCutCoroutine);
            pickupCutCoroutine = null;
        }

        pickupSource.Stop();
        pickupSource.pitch = 1f;
        pickupSource.clip = clip;
        pickupSource.Play();

        float cutDuration = (clip.length * pickupCutFraction) / Mathf.Max(0.01f, pickupSource.pitch);
        pickupCutCoroutine = StartCoroutine(StopPickupAfterDelay(cutDuration));
    }

    IEnumerator StopPickupAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (pickupSource != null && pickupSource.isPlaying)
        {
            pickupSource.Stop();
        }
        pickupCutCoroutine = null;
    }
}