using UnityEngine;
using System.Collections.Generic;

public class InfiniteWall : MonoBehaviour
{
    public static InfiniteWall instance { get; private set; }
    public GameObject wallPrefab;
    public int poolSize = 6;
    private Queue<GameObject> wallPool = new Queue<GameObject>();

    private void Awake()
    {
        if(instance == null) instance = this;
        else Destroy(gameObject);

        for (int i = 0; i < poolSize; i++)
        {
            GameObject wall = Instantiate(wallPrefab);
            wall.SetActive(false);
            wallPool.Enqueue(wall);
        }
    }

    public GameObject GetWall()
    {
        if (wallPool.Count > 0)
        {
            GameObject wall = wallPool.Dequeue();
            wall.SetActive(true);
            return wall;
        }
        GameObject newWall = Instantiate(wallPrefab);
        newWall.SetActive(true);
        return newWall;
    }
    public void ReturnWall(GameObject wall)
    {
        wall.SetActive(false);
        wallPool.Enqueue(wall);
    }
}
