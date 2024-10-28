#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Encounter))]
public class EncounterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if(GUILayout.Button("Add Wave"))
        {
            AddWave();
        }
        if(GUILayout.Button("Remove Wave"))
        {
            RemoveWave();
        }
    }
    
    [SerializeField]
    private float waves;
    GameObject CreateChild(Transform parent)
    {
        Encounter encounter = (Encounter)target;

        // Create a new GameObject
        GameObject childObject = new GameObject($"wave {encounter.GetTotalWaves()}");
            
        waves =encounter.GetTotalWaves();

        // Set the new GameObject as a child of the current GameObject
        childObject.transform.parent = parent;

        // Alternatively, you can use SetParent to keep the local position, rotation, and scale
        // childObject.transform.SetParent(this.transform, false);

        // Optionally, set the position of the child GameObject
        childObject.transform.localPosition = Vector3.zero; // Sets position to (0,0,0) relative to the parent
        // You can set other properties like rotation or scale if needed

        return childObject;
    }

    void AddWave()
    {
        Encounter encounter = (Encounter)target;
        waves =encounter.GetTotalWaves();

        
        GameObject child = CreateChild(encounter.transform);

        Wave wave = child.AddComponent<Wave>();

        wave.encounterRef = encounter;

        encounter.children.Add(child);
        encounter.IncrementTotalWaves();

        SerializedObject serializedEncounter = new SerializedObject(encounter);

        SerializedProperty wavesProperty = serializedEncounter.FindProperty("waves");

        wavesProperty.arraySize++;

        SerializedProperty newWaveProperty = wavesProperty.GetArrayElementAtIndex(wavesProperty.arraySize - 1);

        newWaveProperty.objectReferenceValue  = wave;

        serializedEncounter.ApplyModifiedProperties();
    }

    void RemoveWave()
    {
        Encounter encounter = (Encounter)target;

        SerializedObject serializedEncounter = new SerializedObject(encounter);

        SerializedProperty wavesProperty = serializedEncounter.FindProperty("waves");

        if (wavesProperty.arraySize == 0)
        {
            Debug.LogWarning("There are no waves to delete from this encounter");
            return;
        }

        // First, remove from the serialized property
        wavesProperty.DeleteArrayElementAtIndex(wavesProperty.arraySize - 1);

        // Apply the changes to the serialized object
        serializedEncounter.ApplyModifiedProperties();

        // Now we can safely decrement the total encounters
        encounter.DecrementTotalWaves();

        // Then, remove the last child GameObject
        GameObject childToRemove = encounter.children[wavesProperty.arraySize];
        DestroyImmediate(childToRemove);
        
        // Remove from the children list
        encounter.children.RemoveAt(encounter.children.Count - 1);

        Debug.Log(encounter.children.Count);

    }
}
#endif