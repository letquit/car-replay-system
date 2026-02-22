using System;
using UnityEngine;

public class PhysicsPropController : MonoBehaviour, IReplayObject
{
    [Header("Settings")]
    public string guid;
    public bool recordVelocity = true;
    public float moveThreshold = 0.01f;
    public bool debugMode = false;
    
    [Header("References")]
    private Rigidbody propRigidbody;
    
    // 移动检测
    private Vector3 lastPosition;
    private Quaternion lastRotation;
    private bool hasBeenMoved = false;
    
    // 倒放状态追踪
    private bool isRewinding = false;
    private Vector3 rewoundVelocity;
    private Vector3 rewoundAngularVelocity;
    
    void Start()
    {
        propRigidbody = GetComponent<Rigidbody>();
        
        if (propRigidbody == null)
        {
            propRigidbody = GetComponentInChildren<Rigidbody>();
        }
        
        if (ReplayManager.instance != null)
        {
            ReplayManager.instance.Register(this);
        }
        
        if (string.IsNullOrEmpty(guid))
        {
            guid = Guid.NewGuid().ToString();
        }
        
        lastPosition = transform.position;
        lastRotation = transform.rotation;
        
        ReplayManager.onRewindStart += OnRewindStart;
        ReplayManager.onRewindStop += OnRewindStop;
    }
    
    private void OnRewindStart()
    {
        isRewinding = true;
        
        if (propRigidbody != null)
        {
            propRigidbody.isKinematic = true;
        }
    }
    
    private void OnRewindStop()
    {
        isRewinding = false;
        
        if (propRigidbody != null)
        {
            propRigidbody.isKinematic = false;
            
            propRigidbody.linearVelocity = Vector3.zero;
            propRigidbody.angularVelocity = Vector3.zero;
        }
    }
    
    void Update()
    {
        if (ReplayManager.instance != null && 
            ReplayManager.instance.currentState == ReplayManager.State.Record)
        {
            CheckMovement();
        }
    }
    
    private void CheckMovement()
    {
        if (!hasBeenMoved)
        {
            float positionChange = Vector3.Distance(transform.position, lastPosition);
            float rotationChange = Quaternion.Angle(transform.rotation, lastRotation);
            
            if (positionChange > moveThreshold || rotationChange > moveThreshold * 10)
            {
                hasBeenMoved = true;
                
                if (debugMode)
                {
                    Debug.Log($"[PhysicsProp] {gameObject.name} 开始移动！位置变化：{positionChange:F3}m");
                }
            }
        }
        
        lastPosition = transform.position;
        lastRotation = transform.rotation;
    }
    
    public string GetId()
    {
        if (string.IsNullOrEmpty(guid))
        {
            guid = Guid.NewGuid().ToString();
        }
        return guid;
    }
    
    public SnapshotInfo SaveSnapshot()
    {
        if (!hasBeenMoved)
        {
            return null;
        }
        
        PhysicsPropSnapshotInfo snapshotInfo = new PhysicsPropSnapshotInfo()
        {
            id = GetId(),
            position = transform.position,
            rotation = transform.rotation,
            hasBeenMoved = true
        };
        
        if (propRigidbody != null && recordVelocity)
        {
            snapshotInfo.velocity = propRigidbody.linearVelocity;
            snapshotInfo.angularVelocity = propRigidbody.angularVelocity;
        }
        
        return snapshotInfo;
    }
    
    public void LoadSnapshot(SnapshotInfo info)
    {
        if (info == null)
        {
            return;
        }
        
        PhysicsPropSnapshotInfo propSnapshot = (PhysicsPropSnapshotInfo)info;
        
        transform.position = propSnapshot.position;
        transform.rotation = propSnapshot.rotation;
        
        if (propRigidbody != null && recordVelocity && !isRewinding)
        {
            propRigidbody.linearVelocity = propSnapshot.velocity;
            propRigidbody.angularVelocity = propSnapshot.angularVelocity;
        }
        
        if (debugMode)
        {
            Debug.Log($"[PhysicsProp] 加载快照：{gameObject.name} @ {propSnapshot.position}");
        }
    }
    
    public void ResetMovementState()
    {
        hasBeenMoved = false;
        lastPosition = transform.position;
        lastRotation = transform.rotation;
    }
    
    public void ForceMarkAsMoved()
    {
        hasBeenMoved = true;
    }
    
    private void OnDestroy()
    {
        if (ReplayManager.instance != null)
        {
            ReplayManager.onRewindStart -= OnRewindStart;
            ReplayManager.onRewindStop -= OnRewindStop;
        }
    }
}