#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Wave))]
public class WaveEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if(GUILayout.Button("Add all enemies in Scene to wave"))
        {
            AddEnemysToWave();
        }
    }


    private void AddEnemysToWave()
    {
        Wave wave = (Wave)target;

        Enemy[] enemies = FindObjectsOfType<Enemy>();
        Debug.Log(enemies[0]);


        //Create an instance of the serialized wave
        SerializedObject serializedWave = new SerializedObject(wave);

        //Access the wave spawns serialized property (so that we can change the values before runtime)
        SerializedProperty spawnsProperty = serializedWave.FindProperty("spawns");

        // Resize the array in the inspector to fit all enemies
        spawnsProperty.arraySize = enemies.Length;

        //iterate through the array of enemies and add their data to the wave
        for (int i = 0; i < enemies.Length; i++)
        {
            // Get the Spawns array element at the current index
            SerializedProperty element = spawnsProperty.GetArrayElementAtIndex(i);

            // Access the values stored at the current spawns array index
            SerializedProperty positionProperty = element.FindPropertyRelative("position");
            SerializedProperty rotationProperty = element.FindPropertyRelative("rotation");
            SerializedProperty scaleProperty = element.FindPropertyRelative("scale");
            SerializedProperty enemyPrefabProperty = element.FindPropertyRelative("enemyPrefab");

            // Assign the position, rotation, and scale from each enemy in the scene
            positionProperty.vector3Value = enemies[i].transform.position;
            rotationProperty.quaternionValue = enemies[i].transform.rotation;
            scaleProperty.vector3Value = enemies[i].transform.localScale;


            // Find the prefab associated with the scene object
            GameObject prefab = PrefabUtility.GetCorrespondingObjectFromSource(enemies[i].gameObject);

            if (prefab != null)
            {
                // Assign the prefab reference (NOT the scene instance) to the enemyPrefab field
                enemyPrefabProperty.objectReferenceValue = prefab;
            }
            else
            {
                Debug.LogWarning($"No prefab found for enemy {enemies[i].name}. Using scene instance.");
                enemyPrefabProperty.objectReferenceValue = enemies[i].gameObject;
            }
        }

        serializedWave.ApplyModifiedProperties();

    }
}

#endif