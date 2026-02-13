using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{

    public List<GameObject> Inventory = new List<GameObject>();
    public int size = 5;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    public void addItem(GameObject newItem) {
        Inventory.Add(newItem);
    }

    public void removeItem(GameObject itemToRemove) {
        Inventory.Remove(itemToRemove);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
