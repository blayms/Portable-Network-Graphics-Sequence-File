using System.Linq;
using UnityEngine;

namespace Blayms.PNGS.Unity
{
    public class PngSequenceTextureFileUnity : PngSequenceFileUnity<Texture2D>
    {
        internal override Texture2D CreateSourceFromNativeElement(PngSequenceFile.SequenceElement sequenceElement, out Object subAsset)
        {
            subAsset = null;
            return CreateTextureFromNativeElement(sequenceElement);
        }
        internal static Texture2D CreateTextureFromNativeElement(PngSequenceFile.SequenceElement sequenceElement)
        {
            try
            {
                TextureFormat textureFormat = TextureFormat.RGBA32;
                int mipCount = 0;
                bool linear = false;
                FilterMode filterMode = FilterMode.Point;
                int mipMapBias = 0;
                int minimumMipmapLevel = 0;
                int anisoLevel = 1;
                bool isReadable = false;
                TextureWrapMode wrapMode = TextureWrapMode.Clamp;

                string metadata = sequenceElement.File.Header.GetMetadataWhere(x => x.StartsWith("unitytexconfig=")).FirstOrDefault();
                if (!string.IsNullOrEmpty(metadata))
                {
                    string[] splits = metadata.Replace("unitytexconfig=", "").Split(InternalHelper.MetadataSeparator);

                    if (splits.Length < 9)
                    {
                        Debug.LogWarning($"[PNGS]: Expected 9 fields but got {splits.Length} in metadata: '{metadata}'");
                    }
                    else
                    {
                        if (System.Enum.TryParse<TextureFormat>(splits[0], out var parsedTextureFormat))
                        {
                            textureFormat = parsedTextureFormat;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse TextureFormat from '{splits[0]}'");
                        }

                        if (int.TryParse(splits[1], out var parsedMipCount))
                        {
                            mipCount = parsedMipCount;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse mipCount from '{splits[1]}'");
                        }

                        if (bool.TryParse(splits[2], out var parsedLinear))
                        {
                            linear = parsedLinear;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse linear from '{splits[2]}'");
                        }

                        if (System.Enum.TryParse<FilterMode>(splits[3], out var parsedFilterMode))
                        {
                            filterMode = parsedFilterMode;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse FilterMode from '{splits[3]}'");
                        }

                        if (int.TryParse(splits[4], out var parsedMipMapBias))
                        {
                            mipMapBias = parsedMipMapBias;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse mipMapBias from '{splits[4]}'");
                        }

                        if (int.TryParse(splits[5], out var parsedMinimumMipmapLevel))
                        {
                            minimumMipmapLevel = parsedMinimumMipmapLevel;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse minimumMipmapLevel from '{splits[5]}'");
                        }

                        if (int.TryParse(splits[6], out var parsedAnisoLevel))
                        {
                            anisoLevel = parsedAnisoLevel;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse anisoLevel from '{splits[6]}'");
                        }

                        if (bool.TryParse(splits[7], out var parsedIsReadable))
                        {
                            isReadable = parsedIsReadable;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse isReadable from '{splits[7]}'");
                        }

                        if (System.Enum.TryParse<TextureWrapMode>(splits[8], out var parsedWrapMode))
                        {
                            wrapMode = parsedWrapMode;
                        }
                        else
                        {
                            Debug.LogWarning($"[PNGS]: Failed to parse wrapMode from '{splits[8]}'");
                        }
                    }
                }

                Texture2D texture = new Texture2D(2, 2, textureFormat, mipCount, linear);
                texture.filterMode = filterMode;
                texture.mipMapBias = mipMapBias;
                texture.minimumMipmapLevel = minimumMipmapLevel;
                texture.anisoLevel = anisoLevel;
                texture.wrapMode = wrapMode;
#if UNITY_EDITOR
                texture.alphaIsTransparency = true;
#endif
                ImageConversion.LoadImage(texture, sequenceElement.EncodeToPNG(), isReadable);
                return texture;
            }
            catch (System.Exception ex)
            {
                Debug.LogError(ex.ToString());
                return null;
            }
        }
        /// <summary>
        /// Creates an instance of <see cref="PngSequenceTextureFileUnity"/> from *.pngs file path
        /// </summary>
        public static PngSequenceTextureFileUnity LoadFromPath(string pngsPath, bool? isModifiableOverride = null)
        {
            return LoadFromBytes(System.IO.File.ReadAllBytes(pngsPath), isModifiableOverride);
        }
        /// <summary>
        /// Creates an instance of <see cref="PngSequenceTextureFileUnity"/> from *.pngs file bytes
        /// </summary>
        public static PngSequenceTextureFileUnity LoadFromBytes(byte[] pngsBytes, bool? isModifiableOverride = null)
        {
            PngSequenceFile nativeFile = new PngSequenceFile(pngsBytes);
            bool metadataIsModifiable = nativeFile.Header.GetMetadataWhere(x => x.StartsWith("isModifiable")).Any();
            bool isModifiable = isModifiableOverride ?? metadataIsModifiable;
            PngSequenceTextureFileUnity pngsTex = InternalHelper.CreateFromRawData<PngSequenceTextureFileUnity, Texture2D>(nativeFile, isModifiable, out Object[] output, out Object[] potentialSubAssets);
            return pngsTex;
        }
        public class BasicTexture2DSequenceElement : SequenceElement<Texture2D>
        {
            public override int pixelsCount => source.width * source.height;
            public override byte[] EncodeToPNG()
            {
                return source.EncodeToPNG();
            }
        }
    }
}