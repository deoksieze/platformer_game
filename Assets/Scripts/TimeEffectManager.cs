using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class TimeEffectManager : MonoBehaviour
{
    [SerializeField] private PostProcessVolume timeStopVolume;
    [SerializeField] private PlayerCopyPastAbility playerAbilities;


    private void Update()
    {
        if (timeStopVolume != null)
        {
            timeStopVolume.enabled = playerAbilities.timeStoped;
        }

    }
}
