using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DeliveryZone : MonoBehaviour
{
    [Header("Victoria")]
    public GameObject winUI;
    public AudioClip winClip;
    public bool lockPlayerOnWin = true;

    [Header("Faltan Objetos (Error)")]
    public AudioClip missingItemsClip;

    private AudioSource zoneAudioSource;
    private bool hasWon = false;

    void Awake()
    {
        zoneAudioSource = GetComponent<AudioSource>();
        zoneAudioSource.playOnAwake = false;
    }

    void Start()
    {
        if (winUI != null)
            winUI.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasWon) return;

        Player player = other.GetComponent<Player>();
        if (player == null) return;

        if (player.collectedCount >= player.requiredCollectibles)
        {
            TriggerWin(player);
        }
        else
        {
            int remaining = player.requiredCollectibles - player.collectedCount;
            Debug.Log($"Aún te faltan {remaining} recolectable(s) para ganar.");

            if (missingItemsClip != null)
            {
                zoneAudioSource.PlayOneShot(missingItemsClip);
            }
        }
    }

    void TriggerWin(Player player)
    {
        hasWon = true;
        Debug.Log("¡Ganaste! Llevaste todos los recolectables al punto.");

        if (lockPlayerOnWin && player != null)
        {
            player.OnPlayerWin();
        }

        if (winClip != null)
        {
            zoneAudioSource.PlayOneShot(winClip);
        }

        if (winUI != null)
        {
            winUI.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}