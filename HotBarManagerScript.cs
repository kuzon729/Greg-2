using UnityEngine;

public class HotBarManagerScript : MonoBehaviour
{
    public Object[] slots = new Object[9];
    public int selectedSlot = 0;

    private int previousIndex;

    private Player playerScript;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<Player>();
    }

    void Update()
    {
        for (int i = 0; i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                if(previousIndex != i)
                {
                
                    SelectSlot(i);
                    if(slots[previousIndex] != null)
                    {
                        slots[previousIndex].isHeld = false;
                    }
                    
                    
                }
                previousIndex = i;
            }
        }
        
    }

    public void SelectSlot(int index)
    {
        selectedSlot = index;
        if(slots[selectedSlot] != null)
        {
            slots[selectedSlot].isHeld = true;
            playerScript.isHoldingObject = true;
        }else
        {
            playerScript.isHoldingObject = false;
        }
       
    }

    public bool AddItem(Object obj)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = obj;
                return true;
            }
        }
        return false; // hotbar full
    }

    public Object GetSelectedItem()
    {
        return slots[selectedSlot];
    }

    public void RemoveSelectedItem()
    {
        slots[selectedSlot] = null;
    }
}
