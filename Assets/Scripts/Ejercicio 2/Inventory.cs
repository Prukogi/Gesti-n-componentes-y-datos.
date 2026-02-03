using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Inventory : MonoBehaviour
{
	public InventoryUI inventoryUI;

	public List<string> inventory = new List<string>();
	public int inventorySize = 6;
	
	public string[] items = {"Sword","Shield","Dagger","Spear","Health Potion","Mana Potion","Apple","Map","Axe"};

	public int IndexOfAvaiableItem = 0;

	private void Start()
	{
		LoadInventory();

		if (inventoryUI != null)
			inventoryUI.RefreshInventoryUI(inventory);
	}


	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.E))
			AddItemToInventory();
		if (Input.GetKeyDown(KeyCode.R))
			ClearInventory();
		if (Input.GetKeyDown(KeyCode.Q))
			DropItemFromInventory();
	}

	private void DropItemFromInventory()
	{
		if (inventory.Count > 0)
		{
			inventory.RemoveAt(inventory.Count - 1);
			SaveInventory();
			if (inventoryUI != null)
				inventoryUI.RefreshInventoryUI(inventory);
			Debug.Log("Dropped last item from inventory.");
		}
		else
		{
			Debug.Log("Inventory is empty, nothing to drop.");
			if (inventoryUI != null)
				inventoryUI.RefreshInventoryUI(inventory);
		}
	}

	private void ClearInventory()
	{
		if(inventory.Count >= 0)
		{
			inventory.Clear();
			SaveInventory();
			if (inventoryUI != null)
				inventoryUI.RefreshInventoryUI(inventory);
			Debug.Log("Inventory cleared.");
		}
		else
		{
			Debug.Log("Inventory is already empty.");
			if (inventoryUI != null)
				inventoryUI.RefreshInventoryUI(inventory);
		}



	}

	private void AddItemToInventory()
	{
			string newItem = items[IndexOfAvaiableItem];
			IndexOfAvaiableItem++;
			if (IndexOfAvaiableItem >= items.Length)
				IndexOfAvaiableItem = 0;
		if (inventory.Count < inventorySize)
		{
			inventory.Add(newItem);
			SaveInventory();

			if (inventoryUI != null)
				inventoryUI.RefreshInventoryUI(inventory);
		}
		else 
		{
			Debug.Log("Inventory Full, replacing item in first position.");

			if (inventory.Count > 0)
				inventory.RemoveAt(0);

			inventory.Add(newItem);
			SaveInventory();
		}
		inventoryUI.RefreshInventoryUI(inventory);
	}

	private void SaveInventory()
	{
		string inventoryString = string.Join(",", inventory.ToArray());
		PlayerPrefs.SetString("InventoryList", inventoryString);

		PlayerPrefs.SetInt("NextItemIndex", IndexOfAvaiableItem);

		PlayerPrefs.Save();
	}
	private void LoadInventory()
	{
		inventory.Clear();
		if (PlayerPrefs.HasKey("InventoryList"))
		{
			string inventoryString = PlayerPrefs.GetString("InventoryList");
			if (!string.IsNullOrEmpty(inventoryString)) 
			{
				inventory.AddRange(inventoryString.Split(','));
			}
			IndexOfAvaiableItem = PlayerPrefs.GetInt("NextItemIndex");
		}
		inventoryUI.RefreshInventoryUI(inventory);
	}
}
			















