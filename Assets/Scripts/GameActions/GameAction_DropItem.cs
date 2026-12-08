using System;
using System.Collections.Generic;
using UnityEngine;

public class GameAction_DropItem : MonoBehaviour
{
    public List<DropTableItem> dropTable;

    public void DropItem ()
    {
        if (dropTable.Count > 0) 
        {
            GameObject prefabToDrop = GetRandomObject();
            if (prefabToDrop != null )
            {
                Instantiate(prefabToDrop, transform.position, transform.rotation);
            }
        }
    }

    public GameObject GetRandomObject()
    {
        // Create a parallel density array
        float[] CDA = new float[dropTable.Count];

        int cumulativeDensity = 0;
        for (int i=0; i<dropTable.Count; i++)
        {
            // Add the density of the next item to the total
            cumulativeDensity += dropTable[i].weight;

            // Store that in the CDA
            CDA[i] = cumulativeDensity;
        }

        // Choose a number up to the max density
        int randomValue = UnityEngine.Random.Range(0, cumulativeDensity);

        // Find where that random number sits in the parallel array
        int dropIndex = Array.BinarySearch(CDA, randomValue);
        
        // If the binary search gives a value less than 0, then we want to use the binary not of the value it gives
        if (dropIndex < 0 )
        {
            dropIndex = ~dropIndex;
        }

        // Return the same object that matches that location
        return dropTable[dropIndex].prefabToDrop;
    }
}

[System.Serializable]
public struct DropTableItem
{
    public GameObject prefabToDrop;
    public int weight;
}
