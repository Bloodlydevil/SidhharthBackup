using UnityEngine;
using UnityEditor;
using IndieStudio.EnglishTracingBook.Game;
using IndieStudio.EnglishTracingBook.Utility;

/*
 * English Tracing Book Package
 *
 * @license		    Unity Asset Store EULA https://unity3d.com/legal/as_terms
 * @author		    Indie Studio - Baraa Nasser
 * @Website		    https://indiestd.com
 * @Asset Store     https://assetstore.unity.com/publishers/9268
 * @Unity Connect   https://connect.unity.com/u/5822191d090915001dbaf653/column
 * @email		    info@indiestd.com
 *
 */

namespace IndieStudio.EnglishTracingBook.Editors
{
    [CustomEditor(typeof(ShapesManager))]
    public class ShapesManagerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            ShapesManager shapesManager = (ShapesManager)target;

            EditorGUILayout.Separator();

#if !(UNITY_5 || UNITY_2017 || UNITY_2018_0 || UNITY_2018_1 || UNITY_2018_2)
            EditorGUILayout.BeginHorizontal();
            GUI.backgroundColor = Colors.cyanColor;
            EditorGUILayout.Separator();
            if (PrefabUtility.GetCorrespondingObjectFromSource(shapesManager.gameObject) != null)
                if (GUILayout.Button("Apply", GUILayout.Width(70), GUILayout.Height(30), GUILayout.ExpandWidth(false)))
                {
                    PrefabUtility.ApplyPrefabInstance(shapesManager.gameObject, InteractionMode.AutomatedAction);
                }
            GUI.backgroundColor = Colors.whiteColor;
            EditorGUILayout.EndHorizontal();
#endif

            EditorGUILayout.Separator();

            ShowAttributesSection(shapesManager);
            ShowManagementSection(shapesManager);

            // ✅ Let Unity draw the list normally
            serializedObject.Update();
            SerializedProperty shapesProperty = serializedObject.FindProperty("shapes");
            EditorGUILayout.PropertyField(shapesProperty, true); // show children
            serializedObject.ApplyModifiedProperties();

            if (GUI.changed)
            {
                DirtyUtil.MarkSceneDirty();
            }
        }


        private void ShowAttributesSection(ShapesManager shapesManager)
        {
            if (shapesManager == null) return;

            //controlled by settings scene
            //shapesManager.tracingMode = (ShapesManager.TracingMode)EditorGUILayout.EnumPopup("Tracing Mode", shapesManager.tracingMode);
            shapesManager.testMode = EditorGUILayout.Toggle("Test Mode", shapesManager.testMode);
            shapesManager.enableTracingLimit = EditorGUILayout.Toggle("Enable Tracing Limit", shapesManager.enableTracingLimit);
            EditorGUILayout.Separator();

            shapesManager.shapeLabel = EditorGUILayout.TextField("Shape Label", shapesManager.shapeLabel);
            shapesManager.shapePrefix = EditorGUILayout.TextField("Shape Prefix", shapesManager.shapePrefix);
            shapesManager.sceneName = EditorGUILayout.TextField("Scene Name", shapesManager.sceneName);
            shapesManager.albumTitle = (Sprite)EditorGUILayout.ObjectField("Album Title", shapesManager.albumTitle, typeof(Sprite), true);
            shapesManager.albumShapeScaleFactor = EditorGUILayout.Slider("Album Shape Scale", shapesManager.albumShapeScaleFactor, 0.001f, 10);
            EditorGUILayout.Separator();

            shapesManager.AlbumShapeLineWidth = EditorGUILayout.Slider("Album Shape Line Width", shapesManager.AlbumShapeLineWidth, 0.01f, 10);
            shapesManager.AlbumCompoundShapeLineWidth = EditorGUILayout.Slider("Album CompoundShapeLine Width", shapesManager.AlbumCompoundShapeLineWidth, 0.01f, 10);
            EditorGUILayout.Separator();
            shapesManager.GameShapeLineWidth = EditorGUILayout.Slider("Game Shape Line Width", shapesManager.GameShapeLineWidth, 0.01f, 10);
            shapesManager.GameCompoundShapeLineWidth = EditorGUILayout.Slider("Game CompoundShape Line Width", shapesManager.GameCompoundShapeLineWidth, 0.01f, 10);

            EditorGUILayout.Separator();
        }

        private void ShowManagementSection(ShapesManager shapesManager)
        {
            if (shapesManager == null) return;

            GUILayout.BeginHorizontal();
            GUI.backgroundColor = Colors.greenColor;

            if (GUILayout.Button("Add New Shape", GUILayout.Width(110), GUILayout.Height(20)))
            {
                //if (shapesManager.shapePrefix.ToLower() == "sentence")
                //{
                //    shapesManager.shapes.Add(new CharacterSO() { starsTimePeriod = 25 });
                //}
                //else
                //{
                //    shapesManager.shapes.Add(new CharacterSO() { starsTimePeriod = 15 });
                //}
            }

            GUI.backgroundColor = Colors.redColor;
            if (GUILayout.Button("Remove All", GUILayout.Width(110), GUILayout.Height(20)))
            {
                bool isOk = EditorUtility.DisplayDialog("Confirm Message", "Are you sure that you want to remove all shapes ?", "yes", "no");

                if (isOk)
                {
                    shapesManager.shapes.Clear();
                    return;
                }
            }

            GUI.backgroundColor = Colors.whiteColor;
            GUILayout.EndHorizontal();
            EditorGUILayout.Separator();
        }

        //private void ShowShapesSection(ShapesManager shapesManager)
        //{
        //    if (shapesManager == null) return;

        //    EditorGUILayout.Separator();
        //    GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2));

        //    for (int i = 0; i < shapesManager.shapes.Count; i++)
        //    {
        //        shapesManager.shapes[i].showContents = EditorGUILayout.Foldout(shapesManager.shapes[i].showContents, "Shape[" + i + "]");

        //        EditorGUILayout.BeginHorizontal();
        //        GUILayout.Space(10);
        //        EditorGUILayout.BeginVertical();

        //        if (shapesManager.shapes[i].showContents)
        //        {
        //            EditorGUILayout.Separator();

        //            EditorGUILayout.BeginHorizontal();
        //            //EditorGUILayout.Separator();

        //            GUI.backgroundColor = Colors.redColor;
        //            if (GUILayout.Button("Remove", GUILayout.Width(70), GUILayout.Height(20)))
        //            {
        //                bool isOk = EditorUtility.DisplayDialog("Confirm Message", "Are you sure that you want to remove the selected shape ?", "yes", "no");

        //                if (isOk)
        //                {
        //                    shapesManager.shapes.RemoveAt(i);
        //                    return;
        //                }
        //            }
        //            GUI.backgroundColor = Colors.whiteColor;
        //            EditorGUILayout.EndHorizontal();

        //            EditorGUILayout.Separator();

        //            shapesManager.shapes[i].picture = EditorGUILayout.ObjectField("Picture", shapesManager.shapes[i].picture, typeof(Sprite), true) as Sprite;
        //            shapesManager.shapes[i].prefab = EditorGUILayout.ObjectField("Prefab", shapesManager.shapes[i].prefab, typeof(GameObject), true) as GameObject;
        //            shapesManager.shapes[i].clip = EditorGUILayout.ObjectField("Clip", shapesManager.shapes[i].clip, typeof(AudioClip), true) as AudioClip;
        //            shapesManager.shapes[i].starsTimePeriod = EditorGUILayout.IntSlider("Stars Time Period", shapesManager.shapes[i].starsTimePeriod, 5, 500);

        //            EditorGUILayout.BeginHorizontal();

        //            EditorGUI.BeginDisabledGroup(i == shapesManager.shapes.Count - 1);
        //            if (GUILayout.Button("▼", GUILayout.Width(22), GUILayout.Height(22)))
        //            {
        //                MoveDown(i, shapesManager);
        //            }
        //            EditorGUI.EndDisabledGroup();

        //            EditorGUI.BeginDisabledGroup(i - 1 < 0);
        //            if (GUILayout.Button("▲", GUILayout.Width(22), GUILayout.Height(22)))
        //            {
        //                MoveUp(i, shapesManager);
        //            }
        //            EditorGUI.EndDisabledGroup();

        //            EditorGUILayout.EndHorizontal();

        //            EditorGUILayout.Separator();
        //            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2));
        //        }
        //        EditorGUILayout.EndVertical();
        //        EditorGUILayout.EndHorizontal();
        //    }

        //    EditorGUILayout.Separator();
        //}

        //private void MoveUp(int index, ShapesManager sm)
        //{
        //    Character shape = sm.shapes[index];
        //    sm.shapes.RemoveAt(index);
        //    sm.shapes.Insert(index - 1, shape);
        //}

        //private void MoveDown(int index, ShapesManager sm)
        //{
        //    Character shape = sm.shapes[index];
        //    sm.shapes.RemoveAt(index);
        //    sm.shapes.Insert(index + 1, shape);
        //}
    }
}