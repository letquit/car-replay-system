using UnityEngine;

public interface IReplayObject
{
    public string GetId();
    SnapshotInfo SaveSnapshot();
    
    void LoadSnapshot(SnapshotInfo snapshotInfo);
}
