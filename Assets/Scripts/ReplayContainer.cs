using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

[CreateAssetMenu(menuName = "Replay Container")]
[Serializable, JsonObject(MemberSerialization.OptIn)]
public class ReplayContainer : ScriptableObject
{
    [SerializeField, JsonProperty] public List<SnapshotData> m_snapshots;
    
    public int NumSnapshots => m_snapshots != null ? m_snapshots.Count : 0;
    
    public void Init()
    {
        if (m_snapshots == null)
        {
            m_snapshots = new List<SnapshotData>();
        }
        else
        {
            m_snapshots.Clear();
        }
    }

    public void ClearSnapshots()
    {
        if (m_snapshots != null)
        {
            m_snapshots.Clear();
        }
    }

    public void AddSnapshot(SnapshotData snapshot)
    {
        if (m_snapshots == null)
        {
            m_snapshots = new List<SnapshotData>();
        }
        m_snapshots.Add(snapshot);
    }

    public bool GetSnapshot(int index, out SnapshotData data)
    {
        if (m_snapshots == null || m_snapshots.Count == 0)
        {
            data = new SnapshotData(-1);
            return false;
        }
        
        if (index >= m_snapshots.Count)
        {
            data = new SnapshotData(-1);
            return false;
        }

        if (index < 0)
        {
            data = new SnapshotData(-1);
            return false;
        }
        
        data = m_snapshots[index];
        return true;
    }
}