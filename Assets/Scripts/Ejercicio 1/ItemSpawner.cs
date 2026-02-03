using UnityEngine;
using System;

public class ItemSpawner : MonoBehaviour
{
	public GameObject[] gameObjects = new GameObject[4];
	const string LAST_ITEM_INDEX = "LastItemIndex";
	const string LAST_ITEM_POS_X = "LastItemPosX";
	const string LAST_ITEM_POS_Y = "LastItemPosY";
	const string LAST_ITEM_POS_Z = "LastItemPosZ";

	public string lastItemName;
	

	[NonSerialized]public Renderer lastItemRenderer;
	[NonSerialized]public GameObject lastItemSpawned;

	private void Start()
	{
		LoadLastItem();
	}

	private void LoadLastItem()
	{
		if (!PlayerPrefs.HasKey(LAST_ITEM_INDEX))
			return;

		int index = PlayerPrefs.GetInt(LAST_ITEM_INDEX);

		Vector3 pos = new Vector3(PlayerPrefs.GetFloat(LAST_ITEM_POS_X),PlayerPrefs.GetFloat(LAST_ITEM_POS_Y),PlayerPrefs.GetFloat(LAST_ITEM_POS_Z));

		lastItemSpawned = Instantiate(gameObjects[index], pos, Quaternion.identity);
		lastItemName = gameObjects[index].name;

		changeColorLastItem();
	}

	public void SpawnItem() 
	{

		int randomIndex = UnityEngine.Random.Range(0, gameObjects.Length);

		lastItemSpawned = Instantiate(gameObjects[randomIndex],transform.position,Quaternion.identity);

		lastItemName = gameObjects[randomIndex].name;
		SaveLastItemData(randomIndex, transform.position);
		changeColorLastItem();
		

	}

	public void changeColorLastItem()
	{
		if (lastItemRenderer != null)
			lastItemRenderer.material.color = Color.white;

		lastItemRenderer = lastItemSpawned.GetComponent<Renderer>();
		lastItemRenderer.material.color = Color.red;
	}


	void SaveLastItemData(int index, Vector3 position)
	{
		PlayerPrefs.SetInt(LAST_ITEM_INDEX, index);
		PlayerPrefs.SetFloat(LAST_ITEM_POS_X, position.x);
		PlayerPrefs.SetFloat(LAST_ITEM_POS_Y, position.y);
		PlayerPrefs.SetFloat(LAST_ITEM_POS_Z, position.z);

		PlayerPrefs.Save();
	}
}
		



		



