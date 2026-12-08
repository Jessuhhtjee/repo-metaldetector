
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class MetalDetectorController : MonoBehaviour
{
    [Header("Detection Settings")]
    public Transform detectionOrigin;
    public float detectionRadius = 10f;
    public float digRadius = 3f;

    [Header("Sound Settings")]
    public AudioSource audioSource;
    public float minVolume = 0.1f;
    public float maxVolume = 1f;
    public float minPitch = 0.8f;
    public float maxPitch = 2f;

    [Header("Terrain Digging")]
    public TerrainDigging terrainDigging;

    [Header("Canvas UI")]
    public TMP_Text hit;
    public TMP_Text pointsText;

    private GameObject closestObject;
    private float closestDistance;

    private int points = 0;

    void Awake()
    {
        // Detection origin automatisch instellen
        if (detectionOrigin == null)
            detectionOrigin = transform;

        // Punten op nul zetten
        points = 0;

        // Points zichtbaar maken
        if (pointsText != null)
        {
            pointsText.gameObject.SetActive(true);
            pointsText.text = "Points: 0";
        }
        else
        {
            Debug.LogError("Points TMP is niet gekoppeld!");
        }

        // Hit verbergen bij het starten
        if (hit != null)
        {
            hit.text = "";
            hit.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Hit TMP is niet gekoppeld!");
        }
    }

    void Start()
    {
        if (audioSource == null)
        {
            Debug.LogError("Geen AudioSource gekoppeld!");
            enabled = false;
            return;
        }

        if (audioSource.clip == null)
        {
            Debug.LogError("Geen AudioClip gekoppeld!");
            enabled = false;
            return;
        }

        audioSource.loop = true;
        audioSource.spatialBlend = 0f;

        Debug.Log("Metal Detector gestart!");
    }

    void Update()
    {
        FindClosestObject();
        UpdateDetectorSound();
        UpdateHitText();
        CheckDigInput();
    }

    void FindClosestObject()
    {
        closestObject = null;
        closestDistance = detectionRadius;

        GameObject[] objects =
            GameObject.FindGameObjectsWithTag("Detectable");

        foreach (GameObject obj in objects)
        {
            if (obj == null)
                continue;

            float distance = Vector3.Distance(
                detectionOrigin.position,
                obj.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObject = obj;
            }
        }
    }

    void UpdateDetectorSound()
    {
        if (closestObject == null)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();

            return;
        }

        float intensity = 1f -
            (closestDistance / detectionRadius);

        audioSource.volume = Mathf.Lerp(
            minVolume,
            maxVolume,
            intensity
        );

        audioSource.pitch = Mathf.Lerp(
            minPitch,
            maxPitch,
            intensity
        );

        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    void UpdateHitText()
    {
        if (hit == null)
            return;

        bool canDig =
            closestObject != null &&
            closestDistance <= digRadius;

        hit.gameObject.SetActive(canDig);

        if (canDig)
        {
            hit.text = "Druk op F om op te graven";
        }
    }

    void CheckDigInput()
    {
        if (closestObject == null)
            return;

        if (closestDistance <= digRadius &&
            Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            DigObject();
        }
    }

    void DigObject()
    {
        if (closestObject == null)
            return;

        Vector3 objectPosition =
            closestObject.transform.position;

        // Terrain kuiltje maken
        if (terrainDigging != null)
        {
            terrainDigging.DigAtPosition(objectPosition);
        }
        else
        {
            Debug.LogWarning(
                "TerrainDigging is niet gekoppeld!"
            );
        }

        // 1 punt erbij
        points++;

        // Points UI bijwerken
        UpdatePointsUI();

        Debug.Log("Je hebt een voorwerp opgegraven!");

        // Voorwerp verwijderen
        Destroy(closestObject);

        closestObject = null;

        // Geluid stoppen
        audioSource.Stop();

        // Hit tekst verbergen
        if (hit != null)
        {
            hit.gameObject.SetActive(false);
        }
    }

    void UpdatePointsUI()
    {
        if (pointsText != null)
        {
            pointsText.text = "Points: " + points;
        }
    }
}
