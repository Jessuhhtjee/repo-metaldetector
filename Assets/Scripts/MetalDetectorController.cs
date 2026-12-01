
using UnityEngine;

public class MetalDetectorController : MonoBehaviour
{
    [Header("Detection Settings")]
    public float detectionRadius = 10f;
    public float digRadius = 1.5f;

    [Header("Sound Settings")]
    public AudioSource audioSource;
    public float minVolume = 0.1f;
    public float maxVolume = 1f;
    public float minPitch = 0.8f;
    public float maxPitch = 2f;

    private GameObject closestObject;
    private float closestDistance;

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
                transform.position,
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
            audioSource.Stop();
            return;
        }

        // 0 = ver weg, 1 = heel dichtbij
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
        {
            audioSource.Play();
        }
    }

    void CheckDigInput()
    {
        if (closestObject == null)
            return;

        if (closestDistance <= digRadius &&
            Input.GetKeyDown(KeyCode.F))
        {
            DigObject();
        }
    }

    void DigObject()
    {
        Debug.Log("Voorwerp gevonden!");

        Destroy(closestObject);

        closestObject = null;
        audioSource.Stop();
    }
}
