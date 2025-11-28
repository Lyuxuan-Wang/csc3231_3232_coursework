using UnityEngine;
using System.Collections.Generic;

public class WallManager : MonoBehaviour
{
    public Transform player;
    public float wallLength;
    public Vector3 wallAxis = Vector3.right;
    public int activeWallCount;
    private List<GameObject> activeWalls = new List<GameObject>();
    private float PlayerPosition;

    private void Start()
    {
        PlayerPosition = player.position.x;
        int halfWallCount = activeWallCount / 2;
        for (int i = -halfWallCount; i < activeWallCount - halfWallCount; i++)
        {
            GameObject wall = InfiniteWall.instance.GetWall();
            float wallPos = PlayerPosition + i * wallLength;
            wall.transform.position = GetWorldPositionOnAxis(wallPos);
            activeWalls.Add(wall);
        }
    }
    private void Update()
    {
        PlayerPosition = player.position.x;

        float wallHaftLength = wallLength / 2;
        if(NeedRepositionWalls(wallHaftLength)) RepositionWalls();
    }
    private bool NeedRepositionWalls(float wallHaftLength)
    {
        float firstWallPos = GetWallPositionOnAxis(activeWalls[0]);
        float lastWallPos = GetWallPositionOnAxis(activeWalls[activeWalls.Count - 1]);

        return PlayerPosition > lastWallPos - wallHaftLength ||
               PlayerPosition < firstWallPos + wallHaftLength;
    }
    private void RepositionWalls()
    {
        int halfWallCount = activeWallCount / 2;
        float startPos = PlayerPosition - halfWallCount * wallLength;
        for (int i = 0; i < activeWalls.Count; i++)
        {
            float wallPos = startPos + i * wallLength;
            activeWalls[i].transform.position = GetWorldPositionOnAxis(wallPos);
        }
    }

    private Vector3 GetWorldPositionOnAxis(float positionOnAxis)
    {
        Vector3 basePos = transform.position;
        basePos += wallAxis * (positionOnAxis - Vector3.Dot(basePos, wallAxis));
        return basePos;
    }
    private float GetWallPositionOnAxis(GameObject wall)
    {
        return Vector3.Dot(wall.transform.position, wallAxis);
    }
}
