
using UnityEditor;

namespace Editor
{
    [CustomEditor(typeof(ReplayManager))]
    public class ReplayManagerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (ReplayManager.instance != null)
            {
                int max = ReplayManager.instance.replayContainer.NumSnapshots;

                ReplayManager.instance.snapshotIndex =
                    EditorGUILayout.IntSlider(ReplayManager.instance.snapshotIndex, 0, max);
            }
        }
    }
}
