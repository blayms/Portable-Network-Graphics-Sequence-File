using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Blayms.PNGS.Unity
{
    public sealed class PngSequenceSpriteFileUnity : PngSequenceFileUnity<Sprite>
    {
        internal override Sprite CreateSourceFromNativeElement(PngSequenceFile.SequenceElement sequenceElement, out Object subAsset)
        {
            Texture2D texture = PngSequenceTextureFileUnity.CreateTextureFromNativeElement(sequenceElement);

            float rectX = 0;
            float rectY = 0;
            float rectWidth = texture.width;
            float rectHeight = texture.height;
            float pivotX = 0.5f;
            float pivotY = 0.5f;
            float pixelsPerUnit = 100.0f;

            string metadata = sequenceElement.File.Header.GetMetadataWhere(x => x.StartsWith("unityspriteconfig=")).FirstOrDefault();
            if (!string.IsNullOrEmpty(metadata))
            {
                string[] splits = metadata.Replace("unityspriteconfig=", "").Split(InternalHelper.MetadataSeparator);

                if (splits.Length < 7)
                {
                    Debug.LogWarning($"[PNGS]: Expected 7 fields but got {splits.Length} in metadata: '{metadata}'");
                }
                else
                {
                    splits[2] = splits[2].Replace("$texW", texture.width.ToString()).Replace("$texH", texture.height.ToString());
                    splits[3] = splits[3].Replace("$texW", texture.width.ToString()).Replace("$texH", texture.height.ToString());

                    if (float.TryParse(splits[0], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsedRectX))
                    {
                        rectX = parsedRectX;
                    }
                    else
                    {
                        Debug.LogWarning($"[PNGS]: Failed to parse rectX from '{splits[0]}'");
                    }

                    if (float.TryParse(splits[1], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsedRectY))
                    {
                        rectY = parsedRectY;
                    }
                    else
                    {
                        Debug.LogWarning($"[PNGS]: Failed to parse rectY from '{splits[1]}'");
                    }

                    if (float.TryParse(splits[2], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsedRectWidth))
                    {
                        rectWidth = parsedRectWidth;
                    }
                    else
                    {
                        Debug.LogWarning($"[PNGS]: Failed to parse rectWidth from '{splits[2]}'");
                    }

                    if (float.TryParse(splits[3], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsedRectHeight))
                    {
                        rectHeight = parsedRectHeight;
                    }
                    else
                    {
                        Debug.LogWarning($"[PNGS]: Failed to parse rectHeight from '{splits[3]}'");
                    }

                    if (float.TryParse(splits[4], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsedPivotX))
                    {
                        pivotX = parsedPivotX;
                    }
                    else
                    {
                        Debug.LogWarning($"[PNGS]: Failed to parse pivotX from '{splits[4]}'");
                    }

                    if (float.TryParse(splits[5], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsedPivotY))
                    {
                        pivotY = parsedPivotY;
                    }
                    else
                    {
                        Debug.LogWarning($"[PNGS]: Failed to parse pivotY from '{splits[5]}'");
                    }

                    if (float.TryParse(splits[6], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsedPixelsPerUnit))
                    {
                        pixelsPerUnit = parsedPixelsPerUnit;
                    }
                    else
                    {
                        Debug.LogWarning($"[PNGS]: Failed to parse pixelsPerUnit from '{splits[6]}'");
                    }
                }
            }

            Sprite sprite = Sprite.Create(texture, new Rect(rectX, rectY, rectWidth, rectHeight), new Vector2(pivotX, pivotY), pixelsPerUnit);
            subAsset = texture;
            return sprite;
        }
        public override void ChangeAssetName(string name)
        {
            base.ChangeAssetName(name);
            for (int i = 0; i < sequenceElements.Length; i++)
            {
                sequenceElements[i].source.texture.name = $"{name}_Texture2D#{i}";
            }
        }
        /// <summary>
        /// Creates an instance of <see cref="PngSequenceSpriteFileUnity"/> from *.pngs file path
        /// </summary>
        public static PngSequenceSpriteFileUnity LoadFromPath(string pngsPath, bool? isModifiableOverride = null)
        {
            return LoadFromBytes(System.IO.File.ReadAllBytes(pngsPath), isModifiableOverride);
        }
        /// <summary>
        /// Creates an instance of <see cref="PngSequenceSpriteFileUnity"/> from *.pngs file bytes
        /// </summary>
        public static PngSequenceSpriteFileUnity LoadFromBytes(byte[] pngsBytes, bool? isModifiableOverride = null)
        {
            PngSequenceFile nativeFile = new PngSequenceFile(pngsBytes);
            bool metadataIsModifiable = nativeFile.Header.GetMetadataWhere(x => x.StartsWith("isModifiable")).Any();
            bool isModifiable = isModifiableOverride ?? metadataIsModifiable;
            PngSequenceSpriteFileUnity pngsSprite = InternalHelper.CreateFromRawData<PngSequenceSpriteFileUnity, Sprite>(nativeFile, isModifiable, out Object[] output, out Object[] potentialSubAssets);
            return pngsSprite;
        }
        public class BasicSpriteSequenceElement : SequenceElement<Sprite>
        {
            public override int pixelsCount => source.texture.width * source.texture.height;
            public override byte[] EncodeToPNG()
            {
                return source.texture.EncodeToPNG();
            }
        }
    }
}