using UnityEngine;
using UnityEngine.UI;

namespace Blayms.PNGS.Unity
{
    [AddComponentMenu("Feugravite/PNG Sequence UI Image Player")]
    public sealed class PngSequenceImagePlayer : PngSequencePlayerBase<Image, Sprite>
    {
        protected override void PerformFrame()
        {
            if (target != null)
            {
                target.sprite = clip.sequenceElements[i_PlaybackJob.currentSequenceIndex].source;
            }
        }
    }
}