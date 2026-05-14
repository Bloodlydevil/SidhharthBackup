using UnityEngine;

public class MascotAnimationOverrider : MonoBehaviour
{
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private AnimatorOverrideController playerOverrideController;
    private AnimatorOverrideController runtimeOverrideController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        runtimeOverrideController = new AnimatorOverrideController(playerOverrideController);
        playerAnimator.runtimeAnimatorController = runtimeOverrideController;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateAnimationClips(PlatformerLevelItemSO levelSO)
    {
        if(levelSO == null)
        {
            return;
        }

        runtimeOverrideController["Idle"] = levelSO.idle;
        runtimeOverrideController["Walk"] = levelSO.walk;

        for(int i=0; i<5; i++)
        {
            runtimeOverrideController["Jump" + i] = levelSO.jump[i];
        }
    }
}
