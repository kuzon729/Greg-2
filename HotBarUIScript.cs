using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HotBarUIScript : MonoBehaviour
{

    public GameObject[] UISlots;

    public TextMeshProUGUI InventoryText;

    public GameObject highlightedSlot;

    public GameObject inventory;
    private HotBarManagerScript inventoryManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryManager = inventory.GetComponent<HotBarManagerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        for(int i = 0; i < inventoryManager.slots.Length-1; i++)
        {
            if(inventoryManager.slots[i] != null)
            {
                UISlots[i].GetComponentInChildren<SpriteRenderer>().enabled = true;
                UISlots[i].GetComponentInChildren<SpriteRenderer>().sprite = inventoryManager.slots[i].GetComponent<SpriteRenderer>().sprite;
                
            }else
            {
                UISlots[i].GetComponentInChildren<SpriteRenderer>().enabled = false;
                
            }
        }

        if(inventoryManager.slots[inventoryManager.selectedSlot] != null)
        {
            InventoryText.text = inventoryManager.slots[inventoryManager.selectedSlot].name;
        }else
        {
            InventoryText.text = "empty";
        }
        highlightedSlot.transform.position = UISlots[inventoryManager.selectedSlot].transform.position;
        

        
    }
}
