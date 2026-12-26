using System.Collections.Generic;
using UnityEngine;

public class Province : MonoBehaviour
{
    [SerializeField] private Transform centerPoint;
    [SerializeField] private List<Province> neighbors = new List<Province>();

    public IReadOnlyList<Province> Neighbors => neighbors;

    public Vector3 GetCenter(float zPos)
    {
        Vector3 pos = centerPoint != null ? centerPoint.position : GetComponent<Collider2D>().bounds.center;
        return new Vector3(pos.x, pos.y, zPos);
    }
}