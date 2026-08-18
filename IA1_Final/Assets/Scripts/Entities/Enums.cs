using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enums : MonoBehaviour

{ }

[Serializable]
public enum NPCTypes { mouses, lizards}

[Serializable]
public enum SoldierState { Follow, Idle, Pursuit, Recover, Search, Death };

[Serializable]
public enum LeaderStates { idle, Pathfinding, Attack, Death };

[Serializable]
public enum HealthStates { NoDamage, Good, Damaged, Death}

[Serializable]
public enum Animations { idle, onMove, onAttack, onDeath, onHit}
