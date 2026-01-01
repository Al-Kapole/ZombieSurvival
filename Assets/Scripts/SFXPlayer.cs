using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;

namespace Kapolas
{
    [RequireComponent(typeof(AudioSource))]
    public class SFXPlayer : MonoBehaviour
    {
        [Tooltip("Use one mixer group for all sounds.")]
        [OnValueChanged("GroupSettingsChanged")]
        [AllowNesting]
        public bool useOneGroupForAll;
        [ShowIf("useOneGroupForAll")]
        [AllowNesting]
        public AudioMixerGroup mixerGroup;
        [OnValueChanged("SharedAudioSourcesChanged")]
        [AllowNesting]
        public uint sharedAudioSources;

        public SoundSet[] sounds;
        public SoundMultiSet[] soundsMulti;
        private AudioSource thisAudioSource;
        private Dictionary<string, SoundSetBase> soundsDict;

        void Awake()
        {
            AudioSource[] audioSources = new AudioSource[sharedAudioSources];

            thisAudioSource = GetComponent<AudioSource>();

            if (useOneGroupForAll) thisAudioSource.outputAudioMixerGroup = mixerGroup;

            soundsDict = new Dictionary<string, SoundSetBase>();

            //Simple sounds
            int length = sounds.Length;

            for (int i = 0; i < length; i++)
            {
                SoundSet soundSet = sounds[i];

                if (!useOneGroupForAll)///Different group for every sound effect
                {
                    if (soundSet.audioSourceMethod == SoundSetBase.AudioSourceMethod.CreateOwn)
                    {
                        soundSet.ownAS = GetNewAudioSource(soundSet.group, soundSet.audioSourceReference);
                        soundSet.action = soundSet.loop ? delegate { PlaySimpleSoundOwnLoop(soundSet); } : delegate { PlaySimpleSoundOwn(soundSet); };
                    }
                    else if (soundSet.audioSourceMethod == SoundSetBase.AudioSourceMethod.UseShared)
                    {
                        if (audioSources[soundSet.sharedAudioSource] == null) audioSources[soundSet.sharedAudioSource] = GetNewAudioSource(soundSet.group);

                        soundSet.ownAS = audioSources[soundSet.sharedAudioSource];
                        soundSet.action = delegate { PlaySimpleSoundOwn(soundSet); };
                    }
                    else soundSet.action = delegate { PlaySimpleSound(soundSet); };
                }
                else //One group for all
                {
                    if (soundSet.audioSourceMethod == SoundSetBase.AudioSourceMethod.CreateOwn)
                    {
                        soundSet.ownAS = GetNewAudioSource(mixerGroup, soundSet.audioSourceReference);
                        soundSet.action = soundSet.loop ? delegate { PlaySimpleSoundOwnLoop(soundSet); } : delegate { PlaySimpleSoundOwn(soundSet); };
                    }
                    else if (soundSet.audioSourceMethod == SoundSetBase.AudioSourceMethod.UseShared)
                    {
                        if (audioSources[soundSet.sharedAudioSource] == null) audioSources[soundSet.sharedAudioSource] = GetNewAudioSource(mixerGroup);

                        soundSet.ownAS = audioSources[soundSet.sharedAudioSource];
                        soundSet.action = delegate { PlaySimpleSoundOwn(soundSet); };
                    }
                    else soundSet.action = delegate { PlaySimpleSoundOnGroup(soundSet); };
                }

                soundsDict.Add(soundSet.id, soundSet);
            }

            //Multi sounds
            length = soundsMulti.Length;

            for (int i = 0; i < length; i++)
            {
                SoundMultiSet soundMultiSet = soundsMulti[i];

                if (!useOneGroupForAll)///Different group for every sound effect
                {
                    if (soundMultiSet.audioSourceMethod == SoundSetBase.AudioSourceMethod.CreateOwn)
                    {
                        soundMultiSet.ownAS = GetNewAudioSource(soundMultiSet.group, soundMultiSet.audioSourceReference);
                        soundMultiSet.action = delegate { PlayMultiSoundOwn(soundMultiSet); };
                    }
                    else if (soundMultiSet.audioSourceMethod == SoundSetBase.AudioSourceMethod.UseShared)
                    {
                        if (audioSources[soundMultiSet.sharedAudioSource] == null)
                            audioSources[soundMultiSet.sharedAudioSource] = GetNewAudioSource(soundMultiSet.group);
                        soundMultiSet.ownAS = audioSources[soundMultiSet.sharedAudioSource];
                        soundMultiSet.action = delegate { PlayMultiSoundOwn(soundMultiSet); };
                    }
                    else soundMultiSet.action = delegate { PlayMultiSound(soundMultiSet); };
                }
                else//One group for all
                {
                    if (soundMultiSet.audioSourceMethod == SoundSetBase.AudioSourceMethod.CreateOwn)
                    {
                        soundMultiSet.ownAS = GetNewAudioSource(mixerGroup, soundMultiSet.audioSourceReference);
                        soundMultiSet.action = delegate { PlayMultiSoundOwn(soundMultiSet); };
                    }
                    else if (soundMultiSet.audioSourceMethod == SoundSetBase.AudioSourceMethod.UseShared)
                    {
                        if (audioSources[soundMultiSet.sharedAudioSource] == null)
                            audioSources[soundMultiSet.sharedAudioSource] = GetNewAudioSource(mixerGroup);
                        soundMultiSet.ownAS = audioSources[soundMultiSet.sharedAudioSource];
                        soundMultiSet.action = delegate { PlayMultiSoundOwn(soundMultiSet); };
                    }
                    else soundMultiSet.action = delegate { PlayMultiSoundOnGroup(soundMultiSet); };
                }

                if (soundsDict.ContainsKey(soundMultiSet.id))
                {
                    Debug.Log("MGSKFX component by <b>" + name + "</b> has <b>" + soundMultiSet.id + "</b> id multiple times!");
                    soundsDict[soundMultiSet.id] = soundMultiSet;
                }
                else soundsDict.Add(soundMultiSet.id, soundMultiSet);

                soundMultiSet.Set();
            }
        }

        private AudioSource GetNewAudioSource(AudioMixerGroup mixerGroup)
        {
            return GetNewAudioSource(mixerGroup, thisAudioSource);
        }

        private AudioSource GetNewAudioSource(AudioMixerGroup mixerGroup, AudioSource refSource)
        {
            if (!refSource) refSource = thisAudioSource;

            AudioSource newAS = gameObject.AddComponent<AudioSource>();

            newAS.outputAudioMixerGroup = mixerGroup;
            newAS.spatialBlend = refSource.spatialBlend;
            newAS.playOnAwake = refSource.playOnAwake;
            newAS.minDistance = refSource.minDistance;
            newAS.maxDistance = refSource.maxDistance;
            newAS.volume = refSource.volume;
            newAS.dopplerLevel = refSource.dopplerLevel;
            newAS.spread = refSource.spread;
            newAS.rolloffMode = refSource.rolloffMode;
            newAS.minDistance = refSource.minDistance;
            newAS.maxDistance = refSource.maxDistance;

            return newAS;
        }

        #region Public
        public void PlaySound(string _id)
        {
            soundsDict[_id].action();
        }
        public void StopSound(string _id)
        {
            if (soundsDict[_id].ownAS != null)
                soundsDict[_id].ownAS.Stop();
            else
                thisAudioSource.Stop();
        }
        public bool IsPlayingSound(string _id)
        {
            if (soundsDict[_id].ownAS != null)
                return soundsDict[_id].ownAS.isPlaying || thisAudioSource.isPlaying;
            else
                return thisAudioSource.isPlaying;
        }

        public bool HasSound(string id)
        {
            return soundsDict.ContainsKey(id);
        }
        public void SetPitchAtSound(string id, float pitch)
        {
            soundsDict[id].ownAS.pitch = pitch;
        }

        #endregion
        //Simple Sound
        private void PlaySimpleSound(SoundSet _soundSet)
        {
            thisAudioSource.outputAudioMixerGroup = _soundSet.group;
            if (_soundSet.PitchRandomize)
                thisAudioSource.pitch = Random.Range(_soundSet.PitchMinMaxValue.x, _soundSet.PitchMinMaxValue.y);
            else
                thisAudioSource.pitch = 1;
            thisAudioSource.PlayOneShot(_soundSet.audio);
        }
        private void PlaySimpleSoundOnGroup(SoundSet _soundSet)
        {
            if (_soundSet.PitchRandomize)
                thisAudioSource.pitch = Random.Range(_soundSet.PitchMinMaxValue.x, _soundSet.PitchMinMaxValue.y);
            else
                thisAudioSource.pitch = 1;
            thisAudioSource.PlayOneShot(_soundSet.audio);
        }
        private void PlaySimpleSoundOwn(SoundSet _soundSet)
        {
            if (_soundSet.PitchRandomize)
                _soundSet.ownAS.pitch = Random.Range(_soundSet.PitchMinMaxValue.x, _soundSet.PitchMinMaxValue.y);
            else
                _soundSet.ownAS.pitch = 1;
            _soundSet.ownAS.PlayOneShot(_soundSet.audio);
        }
        private void PlaySimpleSoundOwnLoop(SoundSet _soundSet)
        {
            if (_soundSet.PitchRandomize)
                _soundSet.ownAS.pitch = Random.Range(_soundSet.PitchMinMaxValue.x, _soundSet.PitchMinMaxValue.y);
            else
                _soundSet.ownAS.pitch = 1;
            _soundSet.ownAS.loop = true;
            _soundSet.ownAS.clip = _soundSet.audio;
            _soundSet.ownAS.Play();
        }

        //Multi Sound
        private void PlayMultiSound(SoundMultiSet _soundMultiSet)
        {
            thisAudioSource.outputAudioMixerGroup = _soundMultiSet.group;
            if (_soundMultiSet.PitchRandomize)
                thisAudioSource.pitch = Random.Range(_soundMultiSet.PitchMinMaxValue.x, _soundMultiSet.PitchMinMaxValue.y);
            else
                thisAudioSource.pitch = 1;
            thisAudioSource.PlayOneShot(_soundMultiSet.GetUniqueSound());
        }
        private void PlayMultiSoundOnGroup(SoundMultiSet _soundMultiSet)
        {
            if (_soundMultiSet.PitchRandomize)
                thisAudioSource.pitch = Random.Range(_soundMultiSet.PitchMinMaxValue.x, _soundMultiSet.PitchMinMaxValue.y);
            else
                thisAudioSource.pitch = 1;
            thisAudioSource.PlayOneShot(_soundMultiSet.GetUniqueSound());
        }
        private void PlayMultiSoundOwn(SoundMultiSet _soundMultiSet)
        {
            if (_soundMultiSet.PitchRandomize)
                _soundMultiSet.ownAS.pitch = Random.Range(_soundMultiSet.PitchMinMaxValue.x, _soundMultiSet.PitchMinMaxValue.y);
            else
                _soundMultiSet.ownAS.pitch = 1;
            _soundMultiSet.ownAS.PlayOneShot(_soundMultiSet.GetUniqueSound());
        }

        public void EditorEnabled()
        {
            GroupSettingsChanged();
            SharedAudioSourcesChanged();
        }
        private void GroupSettingsChanged()
        {
            int length = sounds.Length;
            for (int i = 0; i < length; i++)
                sounds[i].useGroup = !useOneGroupForAll;
            length = soundsMulti.Length;
            for (int i = 0; i < length; i++)
                soundsMulti[i].useGroup = !useOneGroupForAll;
        }
        private void SharedAudioSourcesChanged()
        {
            int[] ids = new int[sharedAudioSources];
            for (int i = 0; i < sharedAudioSources; i++)
                ids[i] = i;
            int length = sounds.Length;
            for (int i = 0; i < length; i++)
                sounds[i].UpdateSourceIds(ids);
            length = soundsMulti.Length;
            for (int i = 0; i < length; i++)
                soundsMulti[i].UpdateSourceIds(ids);
        }
    }

    [System.Serializable]
    public class SoundSet : SoundSetBase
    {
        public AudioClip audio;
    }
    [System.Serializable]
    public class SoundMultiSet : SoundSetBase
    {
        public AudioClip[] audios;

        private List<int> nums;
        private int randomSound;

        public void Set()
        {
            if (audios == null || audios.Length == 0)
            {
                nums = new List<int>();
                randomSound = -1;
                return;
            }

            nums = new List<int>(audios.Length);

            for (int i = 0; i < audios.Length; i++)
                nums.Add(i);

            int r = Random.Range(0, nums.Count);
            randomSound = nums[r];
            nums.RemoveAt(r);
        }

        public AudioClip GetUniqueSound()
        {
            if (audios == null || audios.Length == 0)
                return null;

            if (nums == null || nums.Count == 0)
                Set(); // reinitialize safely

            int prevSound = randomSound;
            int r = Random.Range(0, nums.Count);

            randomSound = nums[r];
            nums.RemoveAt(r);

            nums.Add(prevSound);

            return audios[randomSound];
        }
    }
    [System.Serializable]
    public class SoundSetBase
    {
        public enum AudioSourceMethod { UseOriginal, UseShared, CreateOwn }
        public string id;
        internal bool useGroup;

        [Tooltip("1-Use the original audio source the object already has. 2-Create its own audio source to use. 3-Use a shared audio source that other sounds can also use.")]
        //[OnValueChanged("UpdateSourceIds")]
        //[AllowNesting]
        public AudioSourceMethod audioSourceMethod;

        [ShowIf("audioSourceMethod", AudioSourceMethod.CreateOwn)]
        [AllowNesting]
        public AudioSource audioSourceReference;

        [ShowIf("audioSourceMethod", AudioSourceMethod.CreateOwn)]
        [AllowNesting]
        public bool loop;

        [ShowIf("useGroup")]
        [AllowNesting]
        public AudioMixerGroup group;

        [AllowNesting, OnValueChanged(nameof(SetRandomizer))]
        public bool PitchRandomize = false;
        [AllowNesting, MinMaxSlider(-3, 3), ShowIf(nameof(PitchRandomize))]
        public Vector2 PitchMinMaxValue;

        [ShowIf("audioSourceMethod", AudioSourceMethod.UseShared)]
        [Dropdown("sourcesIds")]
        [AllowNesting]
        public int sharedAudioSource;

        internal UnityAction action;
        internal AudioSource ownAS;

        internal int[] sourcesIds;


        [SerializeField, HideInInspector]
        private int savedId;

        internal void UpdateSourceIds(int[] ids)
        {
            sourcesIds = ids;
            if ((sourcesIds == null || sourcesIds.Length == 0)
                && audioSourceMethod == AudioSourceMethod.UseShared)
            {
                audioSourceMethod = AudioSourceMethod.UseOriginal;
                Debug.Log("Sound: <b>" + id + "</b> was using <b>shared</b> audio source. Turned it to <b>original</b>!");
            }
        }
        private void SetRandomizer()
        {
            if(PitchMinMaxValue == Vector2.zero)
                PitchMinMaxValue = Vector2.one;
        }
    }
}