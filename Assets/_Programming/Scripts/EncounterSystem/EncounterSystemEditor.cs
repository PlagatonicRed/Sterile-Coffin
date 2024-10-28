#if UNITY_EDITOR
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EncounterSystem))]

public class EncounterSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if(GUILayout.Button("Add Encounter"))
        {
            AddEncounter();
        }
        if(GUILayout.Button("Remove Encounter"))
        {
            RemoveEncounter();
        }
    }

    GameObject CreateChild(Transform parent)
    {
        EncounterSystem encounterSystem = (EncounterSystem)target;

        // Create a new GameObject
        GameObject childObject = new GameObject($"Encounter {encounterSystem.GetTotalEncounters()}");

        // Set the new GameObject as a child of the current GameObject
        childObject.transform.parent = parent;

        // Alternatively, you can use SetParent to keep the local position, rotation, and scale
        // childObject.transform.SetParent(this.transform, false);

        // Optionally, set the position of the child GameObject
        childObject.transform.localPosition = Vector3.zero; // Sets position to (0,0,0) relative to the parent
        // You can set other properties like rotation or scale if needed

        return childObject;
    }

    void AddEncounter()
    {
        EncounterSystem encounterSystem = (EncounterSystem)target;

        
        GameObject child = CreateChild(encounterSystem.transform);

        Encounter encounter = child.AddComponent<Encounter>();
        encounter.encounterTrigger = encounter.AddComponent<BoxCollider>();
        encounter.encounterTrigger.isTrigger = true;
        

        encounter.encounterSysRef = encounterSystem;


        encounterSystem.children.Add(child);
        encounterSystem.IncrementTotalEncounters();

        SerializedObject serializedEncounter = new SerializedObject(encounterSystem);

        SerializedProperty encountersProperty = serializedEncounter.FindProperty("encounters");

        encountersProperty.arraySize++;

        SerializedProperty newEncounterProperty = encountersProperty.GetArrayElementAtIndex(encountersProperty.arraySize - 1);

        newEncounterProperty.objectReferenceValue  = encounter;

        serializedEncounter.ApplyModifiedProperties();
    }

    void RemoveEncounter()
    {
        EncounterSystem encounterSystem = (EncounterSystem)target;

        SerializedObject serializedEncounter = new SerializedObject(encounterSystem);
        SerializedProperty encountersProperty = serializedEncounter.FindProperty("encounters");

        if (encountersProperty.arraySize == 0)
        {
            Debug.LogWarning("There are no encounters to delete from this system");
            return;
        }

        // First, remove from the serialized property
        encountersProperty.DeleteArrayElementAtIndex(encountersProperty.arraySize - 1);

        // Apply the changes to the serialized object
        serializedEncounter.ApplyModifiedProperties();

        // Now we can safely decrement the total encounters
        encounterSystem.DecrementTotalEncounters();

        // Then, remove the last child GameObject
        GameObject childToRemove = encounterSystem.children[encountersProperty.arraySize];
        DestroyImmediate(childToRemove);
        
        // Remove from the children list
        encounterSystem.children.RemoveAt(encounterSystem.children.Count - 1);

        Debug.Log(encounterSystem.children.Count);
    }
}
#endif