using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

[Serializable]
[JsonObject(MemberSerialization.OptIn)]
public struct SnapshotData
{
    [JsonProperty()]
    public float frameTime;

    public Dictionary<string, SnapshotInfo> snapshots;
    
    // For editor preview
    [SerializeReference, JsonProperty()]
    private List<SnapshotInfo> m_snapshotList;

    public SnapshotData(float time)
    {
        frameTime = time;
        snapshots = new Dictionary<string, SnapshotInfo>();
        m_snapshotList = new List<SnapshotInfo>();
    }
    
    public void AddObjectSnapshot(SnapshotInfo saveSnapshot)
    {
        AddObjectSnapshot(saveSnapshot.id, saveSnapshot);
    }
    
    public void AddObjectSnapshot(string id, SnapshotInfo data)
    {
        snapshots.Add(id, data);
        
        // We don't need this, but it's so we can preview it in the editor because dictionaries aren't serialized
        m_snapshotList.Add(data);
    }

    public bool GetObjectSnapshot(string id, out SnapshotInfo info)
    {
        if (snapshots == null)
        {
            BuildDictionary();
        }

        return snapshots.TryGetValue(id, out info);
    }

    // For loading between play-modes. Optimised fetching of data when more than one exists.
    private void BuildDictionary()
    {
        snapshots = new Dictionary<string, SnapshotInfo>();
        foreach (SnapshotInfo snap in m_snapshotList)
        {
            snapshots.Add(snap.id, snap);
        }
    }
}
