using System.Collections;
using UnityEngine;

public class TomatoGrow : MonoBehaviour
{
    [Header("Plant Models")]
    public GameObject seedModel;
    public GameObject plantSmallModel;
    public GameObject plantLargeModel;
    public GameObject tomatoSmallModel;
    public GameObject tomatoLargeModel;
    public GameObject tomatoCratePrefab;

    [Header("Plant Settings")]
    public Transform[] plantPositions; // Spawn points
    public float growTime = 3f;

    private GameObject[] currentPlants; 
    private int growStage = 0;
    private int crateCount = 0;
    private bool fullyGrown = false;

    void Start()
    {
        currentPlants = new GameObject[plantPositions.Length];
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (growStage == 0 && !fullyGrown)
            {
                // Start growing cycle
                StartCoroutine(GrowTomatoes());
            }
            else if (fullyGrown)
            {
                // Harvest tomatoes
                HarvestTomatoes();
            }
        }
    }

    IEnumerator GrowTomatoes()
    {
        fullyGrown = false;
        yield return GrowStage(seedModel);
        yield return GrowStage(plantSmallModel);
        yield return GrowStage(plantLargeModel);
        yield return GrowStage(tomatoSmallModel);
        yield return GrowStage(tomatoLargeModel);

        growStage = 5;
        fullyGrown = true; // Plant is ready to harvest
    }

    IEnumerator GrowStage(GameObject model)
    {
        ClearPlants();

        for (int i = 0; i < plantPositions.Length; i++)
        {
            currentPlants[i] = Instantiate(model, plantPositions[i].position, plantPositions[i].rotation, plantPositions[i]);
        }

        growStage++;
        yield return new WaitForSeconds(growTime);
    }

    void HarvestTomatoes()
    {
        ClearPlants();

        // Spawn crate
        Vector3 basePos = new Vector3(3f, 0.2f, -7.2f);
        Vector3 spawnPos = basePos + new Vector3(crateCount * 0.7f, 0f, 0f);
        Instantiate(tomatoCratePrefab, spawnPos, Quaternion.identity);

        crateCount++;

        // Reset for next growth cycle
        growStage = 0;
        fullyGrown = false;
    }

    void ClearPlants()
    {
        for (int i = 0; i < currentPlants.Length; i++)
        {
            if (currentPlants[i] != null)
                Destroy(currentPlants[i]);
        }
    }
}

