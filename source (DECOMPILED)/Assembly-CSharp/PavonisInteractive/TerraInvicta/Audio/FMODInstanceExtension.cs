using System;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Audio
{
	// Token: 0x020009CC RID: 2508
	public static class FMODInstanceExtension
	{
		// Token: 0x06005E12 RID: 24082 RVA: 0x002C2653 File Offset: 0x002C0853
		public static bool Play(this EventInstance eventInstance)
		{
			eventInstance.start();
			return true;
		}

		// Token: 0x06005E13 RID: 24083 RVA: 0x002C265E File Offset: 0x002C085E
		public static bool Play(this EventInstance eventInstance, GameObject targetObject)
		{
			eventInstance.set3DAttributes(targetObject.To3DAttributes());
			eventInstance.start();
			return true;
		}

		// Token: 0x06005E14 RID: 24084 RVA: 0x002C2678 File Offset: 0x002C0878
		public static bool IsPlaying(this EventInstance eventInstance)
		{
			PLAYBACK_STATE playback_STATE;
			eventInstance.getPlaybackState(out playback_STATE);
			return playback_STATE == PLAYBACK_STATE.PLAYING;
		}

		// Token: 0x06005E15 RID: 24085 RVA: 0x002C2698 File Offset: 0x002C0898
		public static bool IsStopped(this EventInstance eventInstance)
		{
			PLAYBACK_STATE playback_STATE;
			eventInstance.getPlaybackState(out playback_STATE);
			return playback_STATE == PLAYBACK_STATE.STOPPED;
		}

		// Token: 0x06005E16 RID: 24086 RVA: 0x002C26B6 File Offset: 0x002C08B6
		public static bool Stop(this EventInstance eventInstance, global::FMOD.Studio.STOP_MODE stopMode = global::FMOD.Studio.STOP_MODE.IMMEDIATE)
		{
			eventInstance.stop(stopMode);
			return true;
		}

		// Token: 0x06005E17 RID: 24087 RVA: 0x002C26C2 File Offset: 0x002C08C2
		public static bool Release(this EventInstance eventInstance)
		{
			return eventInstance.isValid() && eventInstance.release() == RESULT.OK;
		}

		// Token: 0x06005E18 RID: 24088 RVA: 0x002C26DC File Offset: 0x002C08DC
		public static float GetVolume(this EventInstance eventInstance)
		{
			float num;
			eventInstance.getVolume(out num);
			return num;
		}

		// Token: 0x06005E19 RID: 24089 RVA: 0x002C26F4 File Offset: 0x002C08F4
		public static bool SetVolume(this EventInstance eventInstance, float volume)
		{
			if (volume >= 0f && volume <= 1f)
			{
				eventInstance.setVolume(volume);
				return true;
			}
			return false;
		}

		// Token: 0x06005E1A RID: 24090 RVA: 0x002C2712 File Offset: 0x002C0912
		public static bool ChangeVolume(this EventInstance eventInstance, float volumeDelta)
		{
			if (eventInstance.GetVolume() + volumeDelta >= 0f)
			{
				eventInstance.SetVolume(eventInstance.GetVolume() + volumeDelta);
				return true;
			}
			eventInstance.SetVolume(0f);
			return false;
		}

		// Token: 0x06005E1B RID: 24091 RVA: 0x002C2744 File Offset: 0x002C0944
		public static int GetLength(this EventInstance eventInstance)
		{
			EventDescription eventDescription;
			eventInstance.getDescription(out eventDescription);
			int num;
			eventDescription.getLength(out num);
			return num;
		}

		// Token: 0x06005E1C RID: 24092 RVA: 0x002C2768 File Offset: 0x002C0968
		public static int GetTime(this EventInstance eventInstance)
		{
			int num;
			eventInstance.getTimelinePosition(out num);
			return num;
		}

		// Token: 0x06005E1D RID: 24093 RVA: 0x002C2780 File Offset: 0x002C0980
		public static bool SetTime(this EventInstance eventInstance, int time)
		{
			if (time <= eventInstance.GetLength())
			{
				eventInstance.setTimelinePosition(time);
				return true;
			}
			return false;
		}

		// Token: 0x06005E1E RID: 24094 RVA: 0x002C2797 File Offset: 0x002C0997
		public static bool SetProperty(this EventInstance eventInstance, EVENT_PROPERTY property, float value)
		{
			if (eventInstance.isValid())
			{
				eventInstance.setProperty(property, value);
				return true;
			}
			return false;
		}

		// Token: 0x06005E1F RID: 24095 RVA: 0x002C27B0 File Offset: 0x002C09B0
		public static float GetProperty(this EventInstance eventInstance, EVENT_PROPERTY property)
		{
			float num = 0f;
			if (eventInstance.isValid())
			{
				eventInstance.getProperty(property, out num);
			}
			return num;
		}

		// Token: 0x06005E20 RID: 24096 RVA: 0x002C27D8 File Offset: 0x002C09D8
		public static float GetParameter(this EventInstance eventInstance, string parameterName)
		{
			float num = 0f;
			if (eventInstance.isValid())
			{
				eventInstance.getParameterByName(parameterName, out num);
			}
			return num;
		}

		// Token: 0x06005E21 RID: 24097 RVA: 0x002C2800 File Offset: 0x002C0A00
		public static bool SetParameter(this EventInstance eventInstance, PARAMETER_TYPE parameter, float value)
		{
			if (eventInstance.isValid())
			{
				eventInstance.SetParameter(parameter, value);
				return true;
			}
			return false;
		}

		// Token: 0x06005E22 RID: 24098 RVA: 0x002C2817 File Offset: 0x002C0A17
		public static bool SetParameter(this EventInstance eventInstance, string paramterName, float value)
		{
			if (eventInstance.isValid())
			{
				eventInstance.setParameterByName(paramterName, value, false);
				return true;
			}
			return false;
		}

		// Token: 0x06005E23 RID: 24099 RVA: 0x002C2830 File Offset: 0x002C0A30
		public static PLAYBACK_STATE GetPlaybackState(this EventInstance eventInstance)
		{
			if (eventInstance.isValid())
			{
				PLAYBACK_STATE playback_STATE;
				eventInstance.getPlaybackState(out playback_STATE);
				return playback_STATE;
			}
			return PLAYBACK_STATE.STOPPED;
		}

		// Token: 0x06005E24 RID: 24100 RVA: 0x002C2853 File Offset: 0x002C0A53
		public static bool SetDistance(this EventInstance eventInstance, float maximumDistance, float minimumDistance = 1f)
		{
			if (eventInstance.isValid() && maximumDistance > minimumDistance)
			{
				eventInstance.SetProperty(EVENT_PROPERTY.MAXIMUM_DISTANCE, maximumDistance);
				eventInstance.SetProperty(EVENT_PROPERTY.MINIMUM_DISTANCE, minimumDistance);
				return true;
			}
			return false;
		}
	}
}
