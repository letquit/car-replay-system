using System;
using System.Collections.Generic;
using UnityEngine;

public class ReplayManager : MonoBehaviour
{
    public static ReplayManager instance;
    
    // 倒放事件
    public static Action onRewindStart;
    public static Action onRewindStop;
    
    public enum State
    {
        Idle,
        Record,
        Playback,
        Scrub,
    }

    public ReplayContainer replayContainer;
    public List<IReplayObject> replayObjects;
    public State currentState;

    [Tooltip("What should the frame delta be between snapshots?")]
    public float snapshotDelta;

    private float m_snapshotDeltaTotal;
    private float m_time;
    private float m_nextSnapshotTime;
    private bool m_hasNextSnapshot = true;
    public int snapshotIndex = 0;

    // 倒放相关变量
    private bool isRewinding = false;
    [Tooltip("倒放速度倍数（1=正常速度倒放，2=2 倍速倒放）")]
    public float rewindSpeed = 2.0f;
    [Tooltip("最大可倒回时间（秒），限制内存占用")]
    public float maxRewindTime = 30f;

    private void Awake()
    {
        instance = this;
    }

    public void StartRewind()
    {
        if (currentState == State.Record)
        {
            isRewinding = true;
            currentState = State.Playback;
            
            if (replayContainer != null && replayContainer.m_snapshots.Count > 0)
            {
                snapshotIndex = replayContainer.m_snapshots.Count - 1;
                
                if (replayContainer.GetSnapshot(snapshotIndex, out SnapshotData currentSnapshot))
                {
                    m_time = currentSnapshot.frameTime;
                }
                
                if (snapshotIndex > 0 && replayContainer.GetSnapshot(snapshotIndex - 1, out SnapshotData prevSnapshot))
                {
                    m_nextSnapshotTime = prevSnapshot.frameTime;
                }
            }
            
            onRewindStart?.Invoke();
        }
    }

    public void StopRewind()
    {
        if (isRewinding)
        {
            isRewinding = false;
            currentState = State.Record;
            
            onRewindStop?.Invoke();
        }
    }

    public bool IsRewinding()
    {
        return isRewinding;
    }

    public float GetRewindSpeed()
    {
        return rewindSpeed;
    }

    private void LimitSnapshots()
    {
        if (replayContainer != null && replayContainer.m_snapshots != null && 
            replayContainer.m_snapshots.Count > 0)
        {
            float currentTime = replayContainer.m_snapshots[replayContainer.m_snapshots.Count - 1].frameTime;
            float cutoffTime = currentTime - maxRewindTime;
        
            while (replayContainer.m_snapshots.Count > 0 && 
                   replayContainer.m_snapshots[0].frameTime < cutoffTime)
            {
                replayContainer.m_snapshots.RemoveAt(0);
                if (snapshotIndex > 0) snapshotIndex--;
            }
        
            int maxSnapshots = 1000;
            while (replayContainer.m_snapshots.Count > maxSnapshots)
            {
                replayContainer.m_snapshots.RemoveAt(0);
                if (snapshotIndex > 0) snapshotIndex--;
            }
        }
    }

    public void StartRecording()
    {
        if (replayContainer != null)
        {
            replayContainer.ClearSnapshots();
        }
        
        m_time = 0;
        m_snapshotDeltaTotal = 0;
        snapshotIndex = 0;
        m_hasNextSnapshot = true;
        
        currentState = State.Record;
    }

    public void StartPlayback()
    {
        currentState = State.Playback;
    }

    public void Stop()
    {
        currentState = State.Idle;
    }

    public void Register(IReplayObject replayObject)
    {
        if (replayObjects == null)
        {
            replayObjects = new List<IReplayObject>();
        }
        replayObjects.Add(replayObject);
    }

    public void FixedUpdate()
    {
        if (currentState == State.Record)
        {
            m_snapshotDeltaTotal += Time.fixedDeltaTime; 
            if (m_snapshotDeltaTotal >= snapshotDelta)
            {
                TakeSnapshot();
                m_snapshotDeltaTotal -= snapshotDelta;
                LimitSnapshots();
            }
        }
        else if (currentState == State.Playback)
        {
            if (isRewinding)
            {
                if (snapshotIndex > 0)
                {
                    if (m_time <= m_nextSnapshotTime)
                    {
                        LoadPrevSnapshot();
                        snapshotIndex--;
                    
                        if (snapshotIndex > 0 && replayContainer.GetSnapshot(snapshotIndex - 1, out SnapshotData nextPrevSnapshot))
                        {
                            m_nextSnapshotTime = nextPrevSnapshot.frameTime;
                        }
                    }
                    
                    m_time -= Time.fixedDeltaTime * rewindSpeed;
                    if (m_time < 0) m_time = 0;
                }
                else
                {
                    StopRewind();
                }
            }
            else
            {
                if (m_time >= m_nextSnapshotTime && m_hasNextSnapshot)
                {
                    LoadNextSnapshot();
                    snapshotIndex++;
                    m_time += Time.fixedDeltaTime;
                }
            }
        } 
        else if (currentState == State.Scrub)
        {
            if (snapshotIndex >= 0 && snapshotIndex <= replayContainer.m_snapshots.Count - 1)
            {
                LoadNextSnapshot();
            }
        }
    }

    private void TakeSnapshot()
    {
        m_time += Time.fixedDeltaTime;
        SnapshotData snapshotData = new SnapshotData(m_time);

        foreach (IReplayObject replayObject in replayObjects)
        {
            SnapshotInfo info = replayObject.SaveSnapshot();
            if (info != null)
            {
                snapshotData.AddObjectSnapshot(info);
            }
        }
        
        replayContainer.AddSnapshot(snapshotData);
    }

    private void LoadNextSnapshot()
    {
        if (replayContainer.GetSnapshot(snapshotIndex, out SnapshotData currentSnapshot))
        {
            foreach (IReplayObject obj in replayObjects)
            {
                if (currentSnapshot.GetObjectSnapshot(obj.GetId(), out SnapshotInfo info))
                {
                    obj.LoadSnapshot(info);
                }
            }
        }
        
        m_hasNextSnapshot = replayContainer.GetSnapshot(snapshotIndex + 1, out SnapshotData nextSnapshot);
        if (m_hasNextSnapshot)
        {
            m_nextSnapshotTime = nextSnapshot.frameTime;
        }
    }

    private void LoadPrevSnapshot()
    {
        int prevIndex = snapshotIndex - 1;
        if (prevIndex >= 0 && replayContainer.GetSnapshot(prevIndex, out SnapshotData prevSnapshot))
        {
            foreach (IReplayObject obj in replayObjects)
            {
                if (prevSnapshot.GetObjectSnapshot(obj.GetId(), out SnapshotInfo info))
                {
                    obj.LoadSnapshot(info);
                }
            }
            
            m_nextSnapshotTime = prevSnapshot.frameTime;
        }
    }
}