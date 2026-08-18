using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DataDefault", menuName = "ScriptableObjects/Data/Movement")]
public class Movement_SO : ScriptableObject
{
    [Header("Movement")]
    public float maxSpeed;
    public float radius;
    public float maxForce;
    public float pauseDist;

    [Header("Flock Movement")]
    public LayerMask flockLayer;
    public float CohesiveWheight;
    public float cohesiveradius;
    public float SeparationWeight;
    public float separationradius;

    [Header("Obstacles settings")]
    public LayerMask obstacleLayer;
    public float obstacleDist;
    public float modelRadius;

    [Header("FoV")]
    public float fovRadius = 5f;
    public float fovAngle = 70f;
}
