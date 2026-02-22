using System;
using UnityEngine;

[Serializable]
public class SnapshotInfo
{
    public string id;
}

[Serializable]
public class VehicleSnapshotInfo : SnapshotInfo
{
    public Vector3 velocity;
    public Vector3 angularVelocity;
    public Quaternion rotation;
    public Vector3 position;
    public float forwardInput;
    public float backInput;
    public float handbrake;
    public bool isBoosting;
}

[Serializable]
public class PhysicsPropSnapshotInfo : SnapshotInfo
{
    public Vector3 velocity;
    public Vector3 angularVelocity;
    public Quaternion rotation;
    public Vector3 position;
    public bool hasBeenMoved = false;
}