using UnityEngine;
using System.Collections.Generic;
using IndieStudio.EnglishTracingBook.Utility;
using UnityEngine.SceneManagement;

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

namespace IndieStudio.EnglishTracingBook.Game
{
    [DisallowMultipleComponent]
    public class ShapesManager : MonoBehaviour
    {
        /// <summary>
        /// The shapes list.
        /// </summary>
        public List<CharacterSO> shapes = new List<CharacterSO>();

        /// <summary>
        /// The collected stars in the shapes.
        /// </summary>
        private int collectedStars;

        /// <summary>
        /// The shape label (example Letter or Number).
        /// </summary>
        public string shapeLabel = "Shape";

        /// <summary>
        /// The shape prefix used for DataManager only (example Lowercase or Uppercase or Number).
        /// </summary>
        public string shapePrefix = "Shape";

        /// <summary>
        /// The name of the scene.
        /// </summary>
        public string sceneName = "Album";

        /// <summary>
        /// The title of the album scene.
        /// </summary>
        public Sprite albumTitle;

        /// <summary>
        /// The shape scale factor in the preview/album scene.
        /// </summary>
        public float albumShapeScaleFactor = 0.7f;

        /// <summary>
        /// Line width factor for shapes/compound shapes in
        /// the Album/Game scenes
        /// </summary>
        public float AlbumShapeLineWidth = 1.03f;
        public float GameShapeLineWidth = 1.31f;
        public float AlbumCompoundShapeLineWidth = 0.28f;
        public float GameCompoundShapeLineWidth = 0.28f;

        /// <summary>
        /// The last selected group.
        /// </summary>
        [HideInInspector]
        public int lastSelectedGroup;

        /// <summary>
        /// Wehther to enable the test mode or not
        /// All shapes will be unlocked for testing
        /// Set this flag to false on production
        /// </summary>
        public bool testMode = false;

        /// <summary>
        /// Whether to enable shape boundary/bounds limit or not.
        /// (If enabled, then leaveing shape's boundary/bounds will be wrong)
        /// Shape's Collider gameobject used to define the boundary
        /// </summary>
        public bool enableTracingLimit = true;

        /// <summary>
        /// The name of the shapes manager.
        /// </summary>
        public static string shapesManagerReference = "UShapesManager";

        /// <summary>
        /// The list of the shapes managers in the scene.
        /// </summary>
        public static Dictionary<string, ShapesManager> shapesManagers = new();

        void Awake()
        {
            if (shapesManagers.ContainsKey(gameObject.name))
            {
                Destroy(gameObject);
            }
            else
            {
                //init values
                shapesManagers.Add(gameObject.name, this);

                RemoveEmptyShapes();

                for (int i = 0; i < shapes.Count; i++)
                {
                    shapes[i].ID = i;
                    shapes[i].isLocked = DataManager.IsShapeLocked(shapes[i].ID, this);
                    //shapes[i].starsNumber = DataManager.GetShapeStars(shapes[i].ID, this);

                    if (shapes[i].ID == 0)
                    {
                        shapes[i].isLocked = false;
                    }

                    if (shapes[i].prefab != null)
                    {
                        if (shapes[i].prefab.GetComponent<Shape>() != null)
                            shapes[i].prefab.GetComponent<Shape>().ID = shapes[i].ID;
                    }
                }

                collectedStars = CalculateCollectedStars();
                DontDestroyOnLoad(gameObject);
                lastSelectedGroup = 0;
            }
        }

        /// <summary>
        /// Calculate the collected stars in all shapes.
        /// </summary>
        /// <returns>The collected stars.</returns>
        private int CalculateCollectedStars()
        {
            int cs = 0;
            foreach (CharacterSO shape in shapes)
            {
                //cs +=(int)shape.starsNumber;
            }
            return cs;
        }

        /// <summary>
        /// Get the stars rate of the shapes.
        /// </summary>
        /// <returns>The stars rate from 3.</returns>
        public int GetStarsRate()
        {
            return Mathf.FloorToInt(collectedStars / (shapes.Count * 3.0f) * 3.0f);
        }

        /// <summary>
        /// Get the collected stars.
        /// </summary>
        /// <returns>The collected stars.</returns>
        public int GetCollectedStars()
        {
            return collectedStars;
        }

        /// <summary>
        /// Set the collected stars.
        /// </summary>
        /// <param name="collectedStars">Collected stars.</param>
        public void SetCollectedStars(int collectedStars)
        {
            this.collectedStars = collectedStars;
        }

        /// <summary>
        /// Get the current/ selected shapes manager by user
        /// </summary>
        /// <returns></returns>
        public static ShapesManager GetCurrentShapesManager()
        {
            return ShapesManager.shapesManagers[ShapesManager.shapesManagerReference];
        }

        public void RemoveEmptyShapes()
        {
            for (int i = 0; i < shapes.Count; i++)
            {
                if (shapes[i].prefab == null)
                {
                    shapes.RemoveAt(i);
                }
            }
        }

    }
}