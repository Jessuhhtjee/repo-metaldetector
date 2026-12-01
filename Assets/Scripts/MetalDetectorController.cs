
using UnityEngine;

public class MetalDetectorController : MonoBehaviour
{
    [Header("Detection")]
    public Transform detectionOrigin;
    public float detectionRadius = 10f;
    public float digRadius = 1.5f;

    [Header("Sound")]
    public AudioSource audioSource;
    public float minVolume = 0.1f;
    public float maxVolume = 1f;
    public float minPitch = 0.8f;
    public float maxPitch = 2f;

    private GameObject closestObject;
    private float closestDistance;

    void Start()
    {
        if (detectionOrigin == null)
            detectionOrigin = transform;

        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
    }

    void Update()
    {
        FindClosestObject();
        UpdateDetectorSound();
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
            minVolume, maxVolume, intensity);

        audioSource.pitch = Mathf.Lerp(
            minPitch, maxPitch, intensity);

        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    void CheckDigInput()
    {
        if (closestObject == null)
            return;

        if (closestDistance <= digRadius)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                DigObject();
            }
        }
    }

    void DigObject()
    {
        Debug.Log("Je hebt een voorwerp opgegraven!");

        Destroy(closestObject);

        closestObject = null;
        audioSource.Stop();
    }

    void OnGUI()
    {
        if (closestObject != null &&
            closestDistance <= digRadius)
        {
            GUIStyle style = new GUIStyle();

            style.fontSize = 24;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleCenter;

            GUI.Label(
                new Rect(
                    Screen.width / 2 - 150,
                    Screen.height - 150,
                    300,
                    50
                ),
                "Druk op F om op te graven",
                style
            );
        }
    }
}
