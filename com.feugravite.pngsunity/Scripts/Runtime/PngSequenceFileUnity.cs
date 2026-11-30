using System.Collections.Generic;
using UnityEngine;

namespace Blayms.PNGS.Unity
{
    public class PngSequenceFileUnity<TSource> : ScriptableObject where TSource : Object
    {
        internal PngSequenceFile native;
        [field: SerializeField] public SequenceElement<TSource>[] sequenceElements { get; internal set; }
        [field: SerializeField] public int loopCount { get; internal set; } = -1;
        [field: SerializeField][HideInInspector] public bool isModifiable { get; internal set; } = false;
        /// <summary>
        /// The preferred resolution for rendering this PNG Sequence file
        /// </summary>
        [field: SerializeField] public Vector2Int preferredResolution { get; internal set; }
        /// <summary>
        /// Total duration / length of the PNG Sequence file
        /// </summary>
        public uint totalLength
        {
            get
            {
                uint ms = 0;
                for (int i = 0; i < sequenceElements.Length; i++)
                {
                    ms += sequenceElements[i].length;
                }
                return ms;
            }
        }
        /// <summary>
        /// Highly recommended method to change a name of this PNGS file object, instead of using a "name" property
        /// </summary>
        /// <param name="name"></param>
        public virtual void ChangeAssetName(string name)
        {
            this.name = name;
            for (int i = 0; i < sequenceElements.Length; i++)
            {
                sequenceElements[i].source.name = $"{name}_{typeof(TSource).Name}#{i}";
            }
        }
        /// <summary>
        /// Sets the <c>source</c> of the sequence element at <paramref name="index"/>
        /// </summary>
        /// <param name="index">The index of the sequence element to modify</param>
        /// <param name="source">The new source to assign</param>
        public virtual void ModifySequenceSource(int index, TSource source)
        {
            if (!isModifiable)
            {
                Debug.LogError($"[PNGS]: {GetType().Name} named \"{base.name}\" is not modifiable!");
                return;
            }
            sequenceElements[index].source = source;
        }

        /// <summary>
        /// Sets the <c>source</c> of the given sequence element, if it belongs to this sequence
        /// </summary>
        /// <param name="instance">The sequence element to modify. Ignored if not part of this sequence</param>
        /// <param name="source">The new source to assign</param>
        public virtual void ModifySequenceSource(SequenceElement<TSource> instance, TSource source)
        {
            if (!isModifiable)
            {
                Debug.LogError($"[PNGS]: {GetType().Name} named \"{base.name}\" is not modifiable!");
                return;
            }
            if (System.Array.IndexOf(sequenceElements, instance) != -1)
            {
                instance.source = source;
            }
        }

        /// <summary>
        /// Sets the <c>length</c> of the sequence element at <paramref name="index"/>
        /// </summary>
        /// <param name="index">The index of the sequence element to modify</param>
        /// <param name="length">The new length to assign</param>
        public virtual void ModifySequenceLength(int index, uint length)
        {
            if (!isModifiable)
            {
                Debug.LogError($"[PNGS]: {GetType().Name} named \"{base.name}\" is not modifiable!");
                return;
            }
            sequenceElements[index].length = length;
        }

        /// <summary>
        /// Sets the <c>length</c> of the given sequence element, if it belongs to this sequence
        /// </summary>
        /// <param name="instance">The sequence element to modify. Ignored if not part of this sequence</param>
        /// <param name="length">The new length to assign</param>
        public virtual void ModifySequenceLength(SequenceElement<TSource> instance, uint length)
        {
            if (!isModifiable)
            {
                Debug.LogError($"[PNGS]: {GetType().Name} named \"{base.name}\" is not modifiable!");
                return;
            }
            if (System.Array.IndexOf(sequenceElements, instance) != -1)
            {
                instance.length = length;
            }
        }
        /// <summary>
        /// Sets the <c>source</c> of every sequence element matching <paramref name="predicate"/>
        /// </summary>
        /// <param name="predicate">The predicate to test each element against. Must not be null</param>
        /// <param name="source">The new source to assign</param>
        public virtual void ModifySequenceSource(System.Func<SequenceElement<TSource>, bool> predicate, TSource source)
        {
            if (!isModifiable)
            {
                Debug.LogError($"[PNGS]: {GetType().Name} named \"{base.name}\" is not modifiable!");
                return;
            }
            if (predicate == null)
            {
                return;
            }
            for (int i = 0; i < sequenceElements.Length; i++)
            {
                if (predicate(sequenceElements[i]))
                {
                    sequenceElements[i].source = source;
                }
            }
        }

        /// <summary>
        /// Sets the <c>source</c> of every sequence element whose current <c>source</c> equals <paramref name="matchingSource"/>
        /// </summary>
        /// <param name="matchingSource">The source value to match. May be null</param>
        /// <param name="source">The new source to assign</param>
        public virtual void ModifySequenceSource(TSource matchingSource, TSource source)
        {
            if (!isModifiable)
            {
                Debug.LogError($"[PNGS]: {GetType().Name} named \"{base.name}\" is not modifiable!");
                return;
            }
            for (int i = 0; i < sequenceElements.Length; i++)
            {
                if (EqualityComparer<TSource>.Default.Equals(sequenceElements[i].source, matchingSource))
                {
                    sequenceElements[i].source = source;
                }
            }
        }

        /// <summary>
        /// Sets the <c>length</c> of every sequence element matching <paramref name="predicate"/>
        /// </summary>
        /// <param name="predicate">The predicate to test each element against. Must not be null</param>
        /// <param name="length">The new length to assign</param>
        public virtual void ModifySequenceLength(System.Func<SequenceElement<TSource>, bool> predicate, uint length)
        {
            if (!isModifiable)
            {
                Debug.LogError($"[PNGS]: {GetType().Name} named \"{base.name}\" is not modifiable!");
                return;
            }
            if (predicate == null)
            {
                return;
            }
            for (int i = 0; i < sequenceElements.Length; i++)
            {
                if (predicate(sequenceElements[i]))
                {
                    sequenceElements[i].length = length;
                }
            }
        }
        internal virtual TSource CreateSourceFromNativeElement(PngSequenceFile.SequenceElement sequenceElement, out Object subAsset)
        {
            subAsset = null;
            return default;
        }
        [System.Obsolete("This function is highly unstable and not guaranteed to return the native PngSequenceFile object", false)]
        public PngSequenceFile GetNativeObject()
        {
            return native;
        }
    }
}
