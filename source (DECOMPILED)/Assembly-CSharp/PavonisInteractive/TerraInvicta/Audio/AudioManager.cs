using System;
using System.Collections;
using System.Text;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Audio
{
	// Token: 0x020009CA RID: 2506
	public static class AudioManager
	{
		// Token: 0x06005DE8 RID: 24040 RVA: 0x002C2044 File Offset: 0x002C0244
		public static void Initialize()
		{
		}

		// Token: 0x06005DE9 RID: 24041 RVA: 0x002C2046 File Offset: 0x002C0246
		public static void CreateFMODObjects(string eventPath, out EventDescription eventDescription, out EventInstance eventInstance)
		{
			eventDescription = RuntimeManager.GetEventDescription(eventPath);
			eventDescription.createInstance(out eventInstance);
		}

		// Token: 0x06005DEA RID: 24042 RVA: 0x002C205C File Offset: 0x002C025C
		public static EventInstance CreateFMODInstance(string eventPath)
		{
			return RuntimeManager.CreateInstance(eventPath);
		}

		// Token: 0x06005DEB RID: 24043 RVA: 0x002C2064 File Offset: 0x002C0264
		public static EventInstance CreateFMODInstance(string eventPath, GameObject target)
		{
			EventInstance eventInstance = RuntimeManager.CreateInstance(eventPath);
			eventInstance.set3DAttributes(target.To3DAttributes());
			return eventInstance;
		}

		// Token: 0x06005DEC RID: 24044 RVA: 0x002C2087 File Offset: 0x002C0287
		public static EventDescription CreateFMODDescription(string eventPath)
		{
			return RuntimeManager.GetEventDescription(eventPath);
		}

		// Token: 0x06005DED RID: 24045 RVA: 0x002C208F File Offset: 0x002C028F
		public static void PlayEvent(EventInstance instance)
		{
			if (instance.isValid())
			{
				instance.Play();
			}
		}

		// Token: 0x06005DEE RID: 24046 RVA: 0x002C20A1 File Offset: 0x002C02A1
		public static void StopEvent(EventInstance instance, global::FMOD.Studio.STOP_MODE stopMode = global::FMOD.Studio.STOP_MODE.ALLOWFADEOUT)
		{
			if (instance.isValid())
			{
				instance.Stop(stopMode);
			}
		}

		// Token: 0x06005DEF RID: 24047 RVA: 0x002C20B4 File Offset: 0x002C02B4
		public static void StopAllEvents()
		{
			BusManager.StopAllEvents(BusManager.Ambient, global::FMOD.Studio.STOP_MODE.IMMEDIATE);
			BusManager.StopAllEvents(BusManager.SFX, global::FMOD.Studio.STOP_MODE.IMMEDIATE);
			BusManager.StopAllEvents(BusManager.Voice, global::FMOD.Studio.STOP_MODE.IMMEDIATE);
		}

		// Token: 0x06005DF0 RID: 24048 RVA: 0x002C20D8 File Offset: 0x002C02D8
		public static void PlayTutorialVO(string eventPath)
		{
			if (!string.IsNullOrEmpty(eventPath))
			{
				eventPath = eventPath.Replace(".Name", "");
				eventPath = new StringBuilder("event:/VO/ENG/Faction/Tutorial_").Append(eventPath).ToString();
				if (AudioManager.VerifyPath(eventPath, false))
				{
					AudioManager.StopTutorialVO();
					AudioManager.tutorialVOEvent = AudioManager.CreateFMODInstance(eventPath);
					if (AudioManager.tutorialVOEvent.isValid() && !AudioManager.tutorialVOEvent.IsPlaying())
					{
						AudioManager.tutorialVOEvent.Play();
					}
				}
			}
		}

		// Token: 0x06005DF1 RID: 24049 RVA: 0x002C2152 File Offset: 0x002C0352
		public static void StopTutorialVO()
		{
			if (AudioManager.tutorialVOEvent.isValid() && AudioManager.tutorialVOEvent.IsPlaying())
			{
				AudioManager.tutorialVOEvent.Stop(global::FMOD.Studio.STOP_MODE.IMMEDIATE);
			}
		}

		// Token: 0x06005DF2 RID: 24050 RVA: 0x002C2178 File Offset: 0x002C0378
		public static void PlayCinematicAudio(string eventPath)
		{
			if (!string.IsNullOrEmpty(eventPath))
			{
				eventPath = eventPath.Replace(".Name", "");
				eventPath = new StringBuilder("event:/VO/ENG/Faction/Cinematics/").Append(eventPath).ToString();
				if (AudioManager.VerifyPath(eventPath, true))
				{
					AudioManager.StopCinematicAudio();
					AudioManager.cinematicAudioEvent = AudioManager.CreateFMODInstance(eventPath);
					if (AudioManager.cinematicAudioEvent.isValid() && !AudioManager.cinematicAudioEvent.IsPlaying())
					{
						AudioManager.cinematicAudioEvent.Play();
					}
				}
			}
		}

		// Token: 0x06005DF3 RID: 24051 RVA: 0x002C21F2 File Offset: 0x002C03F2
		public static void StopCinematicAudio()
		{
			if (AudioManager.cinematicAudioEvent.isValid() && AudioManager.cinematicAudioEvent.IsPlaying())
			{
				AudioManager.cinematicAudioEvent.Stop(global::FMOD.Studio.STOP_MODE.IMMEDIATE);
			}
		}

		// Token: 0x06005DF4 RID: 24052 RVA: 0x002C2218 File Offset: 0x002C0418
		public static void PlayOneShot(string eventPath, bool useUIDelay = false, bool useGlobalUIDelay = false)
		{
			if (AudioManager.VerifyPath(eventPath, true))
			{
				if (!eventPath.Contains("UI_SFX"))
				{
					if (AudioManager.lastEventPlayed == eventPath && Time.time - AudioManager.lastTimePlayedUISpecial <= AudioManager.uiSpecialrepetitionDelay)
					{
						return;
					}
					AudioManager.lastEventPlayed = eventPath;
					AudioManager.lastTimePlayedUISpecial = Time.time;
				}
				else if (useUIDelay)
				{
					if (Time.time - AudioManager.lastTimePlayedUI <= AudioManager.uiSFXRepetitionDelay)
					{
						return;
					}
					AudioManager.lastTimePlayedUI = Time.time;
				}
				else if (useGlobalUIDelay && Time.time - AudioManager.lastTimePlayedUIGlobal <= AudioManager.uiSFXRepetitionDelayGlobal)
				{
					return;
				}
				AudioManager.lastTimePlayedUIGlobal = Time.time;
				RuntimeManager.PlayOneShot(eventPath, default(Vector3));
				return;
			}
			global::UnityEngine.Debug.LogWarning("FMOD Event " + eventPath + " Not Found!");
		}

		// Token: 0x06005DF5 RID: 24053 RVA: 0x002C22D7 File Offset: 0x002C04D7
		public static void PlayOneShot(string eventPath, Vector3 position)
		{
			if (AudioManager.VerifyPath(eventPath, true))
			{
				RuntimeManager.PlayOneShot(eventPath, position);
				return;
			}
			global::UnityEngine.Debug.LogError("FMOD Event " + eventPath + " Not Found!");
		}

		// Token: 0x06005DF6 RID: 24054 RVA: 0x002C22FF File Offset: 0x002C04FF
		public static void PlayOneShot(string eventPath, GameObject gameObject)
		{
			if (AudioManager.VerifyPath(eventPath, true))
			{
				RuntimeManager.PlayOneShotAttached(eventPath, gameObject);
				return;
			}
			global::UnityEngine.Debug.LogError("FMOD Event " + eventPath + " Not Found!");
		}

		// Token: 0x06005DF7 RID: 24055 RVA: 0x002C2328 File Offset: 0x002C0528
		public static bool VerifyPath(string eventPath, bool logError = true)
		{
			EventDescription eventDescription;
			if (RuntimeManager.StudioSystem.getEvent(eventPath, out eventDescription) == RESULT.OK)
			{
				return true;
			}
			if (logError)
			{
				global::UnityEngine.Debug.Log("AudioManager failed to play sound event: " + eventPath);
			}
			return false;
		}

		// Token: 0x06005DF8 RID: 24056 RVA: 0x002C2360 File Offset: 0x002C0560
		public static bool SetIntensity(float intensity)
		{
			if (intensity >= 0f)
			{
				RESULT result = RuntimeManager.StudioSystem.setParameterByName("Intensity", intensity, false);
				if (result == RESULT.OK)
				{
					return true;
				}
				global::UnityEngine.Debug.LogError("Error setting intensity paramter: " + result.ToString());
			}
			return false;
		}

		// Token: 0x06005DF9 RID: 24057 RVA: 0x002C23AC File Offset: 0x002C05AC
		public static float GetIntensity()
		{
			float num;
			RuntimeManager.StudioSystem.getParameterByName("Intensity", out num);
			return num;
		}

		// Token: 0x06005DFA RID: 24058 RVA: 0x002C23D0 File Offset: 0x002C05D0
		public static float GetCombatAudioMaxDistance(EventInstance eventInstance)
		{
			EventDescription eventDescription;
			eventInstance.getDescription(out eventDescription);
			float num;
			eventDescription.getMaximumDistance(out num);
			num *= 1.5f * SpaceCombatManager.GetScalingAdjustmentFactor();
			return num;
		}

		// Token: 0x06005DFB RID: 24059 RVA: 0x002C2400 File Offset: 0x002C0600
		public static float GetCombatAudioMinDistance(EventInstance eventInstance)
		{
			EventDescription eventDescription;
			eventInstance.getDescription(out eventDescription);
			float num;
			eventDescription.getMinimumDistance(out num);
			num *= SpaceCombatManager.GetScalingAdjustmentFactor();
			return num;
		}

		// Token: 0x06005DFC RID: 24060 RVA: 0x002C242A File Offset: 0x002C062A
		public static IEnumerator FadeAudio(EventInstance eventInstance, float time, float targetVolume)
		{
			float originalTime = time;
			float originalVolume = eventInstance.GetVolume();
			while (time > 0f && originalVolume != targetVolume)
			{
				yield return null;
				if (originalVolume > targetVolume)
				{
					eventInstance.SetVolume(Mathf.Lerp(targetVolume, originalVolume, time / originalTime));
				}
				else
				{
					eventInstance.SetVolume(Mathf.Lerp(targetVolume, originalVolume, time / originalTime));
				}
				time -= Time.deltaTime;
			}
			eventInstance.SetVolume(targetVolume);
			yield break;
		}

		// Token: 0x040042DC RID: 17116
		private static string lastEventPlayed;

		// Token: 0x040042DD RID: 17117
		private static float lastTimePlayedUISpecial;

		// Token: 0x040042DE RID: 17118
		private static float lastTimePlayedUI;

		// Token: 0x040042DF RID: 17119
		private static float lastTimePlayedUIGlobal;

		// Token: 0x040042E0 RID: 17120
		private static float uiSpecialrepetitionDelay = 2f;

		// Token: 0x040042E1 RID: 17121
		private static float uiSFXRepetitionDelay = 0.75f;

		// Token: 0x040042E2 RID: 17122
		private static float uiSFXRepetitionDelayGlobal = 0.15f;

		// Token: 0x040042E3 RID: 17123
		private static EventInstance tutorialVOEvent;

		// Token: 0x040042E4 RID: 17124
		private static EventInstance cinematicAudioEvent;
	}
}
