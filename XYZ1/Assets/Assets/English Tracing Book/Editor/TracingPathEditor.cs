using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using IndieStudio.EnglishTracingBook.Game;
using IndieStudio.EnglishTracingBook.Utility;

namespace IndieStudio.EnglishTracingBook.Editors
{
    [CustomEditor(typeof(TracingPath))]
    public class PathEditor : Editor
    {
        private Game.Shape shape;

        // Serialized properties
        private SerializedProperty fillMethodProp;
        private SerializedProperty completeOffsetProp;
        private SerializedProperty firstNumberProp;
        private SerializedProperty secondNumberProp;

        private void OnEnable()
        {
            // Link serialized properties
            fillMethodProp = serializedObject.FindProperty("fillMethod");
            completeOffsetProp = serializedObject.FindProperty("completeOffset");
            firstNumberProp = serializedObject.FindProperty("firstNumber");
            secondNumberProp = serializedObject.FindProperty("secondNumber");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            TracingPath tracingPath = (TracingPath)target;

            if (shape == null)
            {
                shape = tracingPath.GetComponentInParent<Game.Shape>();
            }

            EditorGUILayout.Separator();

#if !(UNITY_5 || UNITY_2017 || UNITY_2018_0 || UNITY_2018_1 || UNITY_2018_2)
            // Unity 2018.3 or higher prefab apply
            EditorGUILayout.BeginHorizontal();
            GUI.backgroundColor = Colors.cyanColor;
            EditorGUILayout.Separator();
            if (PrefabUtility.GetCorrespondingObjectFromSource(tracingPath.gameObject) != null)
            {
                if (GUILayout.Button("Apply", GUILayout.Width(70), GUILayout.Height(30), GUILayout.ExpandWidth(false)))
                {
                    PrefabUtility.ApplyPrefabInstance(tracingPath.gameObject, InteractionMode.AutomatedAction);
                }
            }
            GUI.backgroundColor = Colors.whiteColor;
            EditorGUILayout.EndHorizontal();
#endif

            EditorGUILayout.Separator();

            // Draw fields via SerializedProperty
            EditorGUILayout.PropertyField(fillMethodProp, new GUIContent("Fill Method"));
            EditorGUILayout.Slider(completeOffsetProp, 0, 1, new GUIContent("Complete Offset"));
            EditorGUILayout.PropertyField(firstNumberProp, new GUIContent("First Number"));

            if ((FillMethod)fillMethodProp.enumValueIndex != FillMethod.Point)
            {
                EditorGUILayout.PropertyField(secondNumberProp, new GUIContent("Second Number"));
            }

            EditorGUILayout.HelpBox("Click on the Create Curve button to create a curve for the Path.", MessageType.Info);
            EditorGUILayout.HelpBox("Click on the Apply button to save your changes.", MessageType.Info);

            // Handle Point mode hiding second number
            if ((FillMethod)fillMethodProp.enumValueIndex == FillMethod.Point && tracingPath.secondNumber != null)
            {
                tracingPath.secondNumber.gameObject.SetActive(false);
            }
            else if (tracingPath.secondNumber != null)
            {
                tracingPath.secondNumber.gameObject.SetActive(true);
            }

            // Curve button
            string btnLabel = "";
            Transform curveTransform = tracingPath.transform.Find("Curve");

            if (curveTransform != null)
            {
                btnLabel = "Curve is already created";
                EditorGUI.BeginDisabledGroup(true);
            }
            else
            {
                btnLabel = "Create Curve";
            }

            GUI.color = Colors.greenColor;
            if (GUILayout.Button(btnLabel, GUILayout.ExpandWidth(true), GUILayout.Height(25)))
            {
                Curve.CreateNewCurve();
            }
            EditorGUI.EndDisabledGroup();

            // Flip direction
            GUI.color = Colors.paleGreen;
            if (curveTransform != null && (FillMethod)fillMethodProp.enumValueIndex != FillMethod.Point)
            {
                if (GUILayout.Button("Flip Direction", GUILayout.ExpandWidth(true), GUILayout.Height(25)))
                {
                    Curve curve = curveTransform.GetComponent<Curve>();

                    Vector3 temp;
                    for (int i = 0; i < curve.points.Count / 2; i++)
                    {
                        temp = curve.points[i].position;
                        curve.points[i].position = curve.points[curve.points.Count - 1 - i].position;
                        curve.points[curve.points.Count - 1 - i].position = temp;
                    }

                    if ((FillMethod)fillMethodProp.enumValueIndex == FillMethod.Linear)
                    {
                        if (tracingPath.fillImage.fillMethod == Image.FillMethod.Horizontal)
                        {
                            if (tracingPath.fillImage.fillOrigin == (int)Image.OriginHorizontal.Right)
                                tracingPath.fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                            else if (tracingPath.fillImage.fillOrigin == (int)Image.OriginHorizontal.Left)
                                tracingPath.fillImage.fillOrigin = (int)Image.OriginHorizontal.Right;
                        }
                        else if (tracingPath.fillImage.fillMethod == Image.FillMethod.Vertical)
                        {
                            if (tracingPath.fillImage.fillOrigin == (int)Image.OriginVertical.Top)
                                tracingPath.fillImage.fillOrigin = (int)Image.OriginVertical.Bottom;
                            else if (tracingPath.fillImage.fillOrigin == (int)Image.OriginVertical.Bottom)
                                tracingPath.fillImage.fillOrigin = (int)Image.OriginVertical.Top;
                        }
                    }
                    else if ((FillMethod)fillMethodProp.enumValueIndex == FillMethod.Radial)
                    {
                        tracingPath.fillImage.fillClockwise = !tracingPath.fillImage.fillClockwise;
                    }

                    EditorUtility.DisplayDialog("Message", "Path's direction is flipped successfully", "ok");
                }
            }

            GUI.color = Colors.whiteColor;

            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2));

            // Navigation between paths
            EditorGUILayout.BeginHorizontal();

            if (shape == null)
            {
                serializedObject.ApplyModifiedProperties();
                return;
            }

            int pathIndex = shape.GetPathIndex(tracingPath);

            if (pathIndex == -1)
            {
                serializedObject.ApplyModifiedProperties();
                return;
            }

            if (pathIndex == 0)
                EditorGUI.BeginDisabledGroup(true);

            if (GUILayout.Button("◄ Previous Path", GUILayout.Width(120), GUILayout.Height(25)))
            {
                Selection.activeObject = shape.tracingPaths[pathIndex - 1];
            }
            EditorGUI.EndDisabledGroup();

            EditorGUILayout.Separator();

            if (pathIndex == shape.tracingPaths.Count - 1)
                EditorGUI.BeginDisabledGroup(true);

            if (GUILayout.Button("Next Path ►", GUILayout.Width(120), GUILayout.Height(25)))
            {
                Selection.activeObject = shape.tracingPaths[pathIndex + 1];
            }

            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndVertical();

            EditorGUILayout.Separator();
            EditorGUILayout.Separator();

            serializedObject.ApplyModifiedProperties();

            if (GUI.changed)
            {
                DirtyUtil.MarkSceneDirty();
            }
        }
    }
}
