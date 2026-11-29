using UnityEngine;
using UnityEngine.UI;

namespace Blayms.PNGS.Unity
{
    [AddComponentMenu("Feugravite/PNG Sequence RawImage Player")]
    public sealed class PngSequenceRawImagePlayer : PngSequencePlayerBase<RawImage, Texture2D>
    {
        protected override void PerformFrame()
        {
            if (target != null)
            {
                target.texture = clip.sequenceElements[i_PlaybackJob.currentSequenceIndex].source;
            }
        }
    }
}