using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wallmanager : MonoBehaviour
{
    public GameObject[] llow;
    public GameObject[] rlow;
    public GameObject[] rhigh;
    public GameObject[] lhigh;
    public Collider2D character1;
    public Collider2D character2;

    private HashSet<Collider2D> leftOccupants = new HashSet<Collider2D>();
    private HashSet<Collider2D> rightOccupants = new HashSet<Collider2D>();

    void Start()
    {
        UpdateWalls();
    }

    public void OnZoneEnter(bool isLeftSide, Collider2D character)
    {
        if (character != character1 && character != character2) return;

        if (isLeftSide)
            leftOccupants.Add(character);
        else
            rightOccupants.Add(character);

        UpdateWalls();
    }

    public void OnZoneExit(bool isLeftSide, Collider2D character)
    {
        if (character != character1 && character != character2) return;

        if (isLeftSide)
            leftOccupants.Remove(character);
        else
            rightOccupants.Remove(character);

        UpdateWalls();
    }

    private void UpdateWalls()
    {
        bool inDifferentLanes = (leftOccupants.Count == 1 && rightOccupants.Count == 1);

        // Bottom doors stay OPEN (false) so players can enter and switch lanes freely
        SetWallGroup(llow, false);
        SetWallGroup(rlow, false);

        // Top doors OPEN (false) only when in different lanes; CLOSE (true) otherwise
        bool closeTopDoors = !inDifferentLanes;
        SetWallGroup(lhigh, closeTopDoors);
        SetWallGroup(rhigh, closeTopDoors);
    }

    private void SetWallGroup(GameObject[] walls, bool active)
    {
        if (walls == null) return;

        for (int i = 0; i < walls.Length; i++)
        {
            if (walls[i] == null) continue;

            walls[i].SetActive(active);
        }
    }
}
