using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Enemy TreeEnemy; //Allows us to put the prefab in the inspector
    public Enemy FireEnemy;
    public Enemy WaterEnemy;

    [SerializeField] public AbstractEnemy mekongPrefab;


    // Start is called before the first frame update
    void Start()
    {
        AbstractEnemy mek = Instantiate(mekongPrefab, transform.position, Quaternion.identity);
        mek.Init("Mekong", 20f, 2f, 5f);//name, health, moveSpeed, damage
        //StartCoroutine(SpawnEnemies());

    }

    // Update is called once per frame
    void Update()
    {
        //StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies() 
    {
        yield return new WaitForSeconds(2f);
/*
        //Create a new object per the child classes
        Enemy treeEnemy = Instantiate(TreeEnemy, transform.position, Quaternion.identity);
        treeEnemy.Init("Groot", 200f, 2f, 10f); //The parameters of the treeEnemy from the base class.

        Debug.Log(treeEnemy.enemyName + " Health: " + treeEnemy.health);*/

        yield return new WaitForSeconds(2f);
/*
        Enemy fireEnemy = Instantiate(FireEnemy, transform.position, Quaternion.identity);
        fireEnemy.Init("Blaze", 20f, 1f, 5f);// name, health, speed, damage

        Debug.Log(fireEnemy.enemyName + " Health: " + fireEnemy.health);*/

        yield return new WaitForSeconds(6f);
    }
}
