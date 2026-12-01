
using UnityEngine;

public class TerrainDigging : MonoBehaviour
{
    [Header("Dig Settings")]
    public Terrain terrain;

    public float digRadius = 2f;
    public float digDepth = 0.3f;

    public void DigAtPosition(Vector3 worldPosition)
    {
        if (terrain == null)
        {
            Debug.LogError("Geen Terrain gekoppeld!");
            return;
        }

        TerrainData data = terrain.terrainData;

        Vector3 terrainPosition =
            worldPosition - terrain.transform.position;

        int resolution = data.heightmapResolution;

        int centerX = Mathf.RoundToInt(
            terrainPosition.x / data.size.x * (resolution - 1)
        );

        int centerZ = Mathf.RoundToInt(
            terrainPosition.z / data.size.z * (resolution - 1)
        );

        int radiusX = Mathf.CeilToInt(
            digRadius / data.size.x * (resolution - 1)
        );

        int radiusZ = Mathf.CeilToInt(
            digRadius / data.size.z * (resolution - 1)
        );

        int startX = Mathf.Clamp(centerX - radiusX, 0, resolution - 1);
        int startZ = Mathf.Clamp(centerZ - radiusZ, 0, resolution - 1);

        int endX = Mathf.Clamp(centerX + radiusX, 0, resolution - 1);
        int endZ = Mathf.Clamp(centerZ + radiusZ, 0, resolution - 1);

        int width = endX - startX + 1;
        int height = endZ - startZ + 1;

        float[,] heights = data.GetHeights(
            startX, startZ, width, height
        );

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                float normalizedX =
                    (startX + x - centerX) / (float)radiusX;

                float normalizedZ =
                    (startZ + z - centerZ) / (float)radiusZ;

                float distance = Mathf.Sqrt(
                    normalizedX * normalizedX +
                    normalizedZ * normalizedZ
                );

                if (distance < 1f)
                {
                    float strength =
                        Mathf.Pow(1f - distance, 2f);

                    float depth =
                        digDepth / data.size.y * strength;

                    heights[z, x] = Mathf.Max(
                        0f,
                        heights[z, x] - depth
                    );
                }
            }
        }

        data.SetHeights(startX, startZ, heights);

        Debug.Log("Er is een kuiltje gegraven!");
    }
}
