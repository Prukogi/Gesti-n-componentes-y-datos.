using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;


public class InventoryUI : MonoBehaviour
{
	public Image[] inventorySlots;
	public string[] itemNames;
	public Sprite[] itemSprites;

	public void RefreshInventoryUI(List<string> inventory) 
	{
		for (int i = 0; i < inventorySlots.Length; i++) 
		{ 
			inventorySlots[i].sprite = null;

			Color clearColor = inventorySlots[i].color;
			clearColor.a = 0f; 
			inventorySlots[i].color = clearColor;
		}

		for (int i = 0; i < inventory.Count; i++)
		{
			string itemName = inventory[i];
			Sprite itemSprite = null;
			for (int j = 0; j < itemNames.Length; j++)
			{
				if (itemNames[j] == itemName)
				{
					itemSprite = itemSprites[j];
					break;
				}
			}

			if (itemSprite != null)
			{
			inventorySlots[i].sprite = itemSprite;

			Color visibleColor = inventorySlots[i].color;
			visibleColor.a = 1f; // visible
			inventorySlots[i].color = visibleColor;
			}
		}
	}
}

			





