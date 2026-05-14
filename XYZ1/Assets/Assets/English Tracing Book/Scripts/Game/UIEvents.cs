using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Events;
using IndieStudio.EnglishTracingBook.Utility;
using MyThings.ExtendableClass;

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
    public class UIEvents : Singleton<UIEvents>
    {

        //Set of dialogs
        private Dialog renewHelpBoosterDialog;

        /// <summary>
        /// A Unity event.
        /// </summary>
        private UnityEvent unityEvent = new UnityEvent();

        protected override void Awake()
        {
            base.Awake();

            GameObject temp;

            temp = GameObject.Find("RenewHelpBoosterDialog");
            if (temp != null)
            {
                renewHelpBoosterDialog = temp.GetComponent<Dialog>();
            }
        }

        public void AlbumShapeEvent(TableShape tableShape)
        {
            //if (tableShape == null)
            //{
            //    return;
            //}

            //ShapesManager shapesManager = ShapesManager.GetCurrentShapesManager();

            //if (shapesManager == null)
            //{
            //    return;
            //}

            //if (shapesManager.shapes[tableShape.ID].isLocked && !shapesManager.testMode)
            //{
            //    return;
            //}



            // Main Is This Line Which Sets The Character To The Selected Id ... Which is Loaded In Game


            CharacterSO.selectedShapeID = tableShape.ID;


            // 1111

            LoadGameScene();
        }

        public void PointerButtonEvent(Pointer pointer)
        {
            if (pointer == null)
            {
                return;
            }
            if (pointer.group != null)
            {
                if (ScrollSlider.instance != null)
                {
                    ScrollSlider.instance.DisableCurrentPointer();
                    ScrollSlider.instance.currentGroupIndex = pointer.group.Index;
                    ScrollSlider.instance.GoToCurrentGroup();
                }
            }
        }

        public void LoadMainScene()
        {
            DestroyUserTraceInput();

            SceneHandler.Instance.LoadLevel((int)SceneType.Logo, TransitionType.None);

            //StartCoroutine(SceneLoader.instance.LoadScene("Main"));
        }

        public void LoadGameScene()
        {
            SceneHandler.Instance.LoadLevel((int)SceneType.Tracing, TransitionType.None);


            //StartCoroutine(SceneLoader.instance.LoadScene("Game"));
        }

        //public void LoadSettingsScene()
        //{
        //    //SceneHandler.Instance.LoadLevelNoTransition((int)AllSceneHolder.SceneType.Settings);


        //    //StartCoroutine(SceneLoader.instance.LoadScene("Settings"));
        //}

        public void LoadAlbumScene()
        {
            //if (UserTraceInput.instance != null)
            //{
            //    LoadUserInputScene();
            //}
            ////Load Album scene based on current shapesManagerReference
            //else if (ShapesManager.GetCurrentShapesManager() != null)
            //{
            //    SceneHandler.Instance.LoadLevel((int)AllSceneHolder.SceneType.Album);

            //    //StartCoroutine(SceneLoader.instance.LoadScene(ShapesManager.GetCurrentShapesManager().sceneName));
            //}
        }

        public void LoadAlbumScene(string shapesManagerReference)
        {
            //Load Album scene based on given shapesManagerReference
            if (string.IsNullOrEmpty(shapesManagerReference))
            {
                Debug.LogError("Empty Shapes Manager Reference in the Button Component");
                return;
            }
            ShapesManager shapesManager = ShapesManager.shapesManagers[shapesManagerReference];
            ShapesManager.shapesManagerReference = shapesManagerReference;

            SceneHandler.Instance.LoadLevel((int)SceneType.LessonSelector, TransitionType.None);

            //StartCoroutine(SceneLoader.instance.LoadScene(shapesManager.sceneName));
        }

        public void LoadUserInputScene()
        {
            SceneHandler.Instance.LoadLevel((int)SceneType.UserInput, TransitionType.None);


            //StartCoroutine(SceneLoader.instance.LoadScene("UserInput"));
        }

        private void DestroyUserTraceInput()
        {
            if (UserTraceInput.instance != null)
            {
                UserTraceInput.instance.DestroyReference();
            }
        }

        public void NextClickEvent()
        {
            //GameManager.instance.NextShape();
        }

        public void PreviousClickEvent()
        {
            //GameManager.instance.PreviousShape();
        }

        public void SpeechClickEvent()
        {
            //GameManager.instance.Spell();
        }

        public void ResetShape()
        {
            if (!GameManager.instance.shape.completed)
            {
                //GameManager.instance.DisableGameManager();
                GameObject.Find("ResetShapeConfirmDialog").GetComponent<Dialog>().Show(false);
            }
            else
            {
                GameManager.instance.ResetShape();
            }
        }

        public void PencilClickEvent(Pencil pencil)
        {
            if (pencil == null)
            {
                return;
            }
            if (GameManager.instance == null)
            {
                return;
            }
            //if (GameManager.instance.currentPencil != null)
            //{
            //    GameManager.instance.currentPencil.DisableSelection();
            //    GameManager.instance.currentPencil = pencil;
            //}
            //GameManager.instance.SetShapeOrderColor();
            pencil.EnableSelection();
        }

        public void HelpUserBoosterClick(Booster booster)
        {
            if (booster == null || !GameManager.instance.isRunning)
            {
                return;
            }
           
            if (booster.GetValue() == 0)
            {
                AudioSources.instance.PlayLockedSFX();
                ShowRenewHelpBoosterDialog();
                return;
            }

            booster.DecreaseValue();

            //GameManager.instance.HelpUser();
        }

        public void RenewHelpBooster(Booster booster)
        {
            if (booster == null)
            {
                return;
            }

            //GameManager.instance.Resume();
            renewHelpBoosterDialog.Hide(true);

            //Set yes button of the dialog as interactable false
            renewHelpBoosterDialog.transform.Find("YesButton").GetComponent<Button>().interactable = false;

            //Renew booster value when the Ad is sucessfully appeared
            unityEvent.RemoveAllListeners();
            unityEvent.AddListener(() => booster.ResetValue());
            unityEvent.AddListener(() => renewHelpBoosterDialog.transform.Find("YesButton").GetComponent<Button>().interactable = true);
        }

        public void ResetShapeClickEvent()
        {
            GameManager.instance.ResetShape();
            Progress.instance.ResetDropFlags();
        }

        public void ShowResetGameDialog()
        {
            GameObject.Find("ResetGameConfirmDialog").GetComponent<Dialog>().Show(true);
        }

        public void ShowRenewHelpBoosterDialog()
        {
            GameManager.instance.Pause();
            renewHelpBoosterDialog.Show(true);
        }

        public void ResetGame()
        {
            DataManager.ResetGame();
        }

        public void LeaveApp()
        {
            Application.Quit();
        }
    }
}