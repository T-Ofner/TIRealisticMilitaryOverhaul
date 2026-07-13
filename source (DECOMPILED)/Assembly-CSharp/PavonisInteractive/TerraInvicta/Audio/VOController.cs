using System;
using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Audio
{
	// Token: 0x020009D2 RID: 2514
	public class VOController : MonoBehaviour
	{
		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x06005E3E RID: 24126 RVA: 0x002C2E4B File Offset: 0x002C104B
		public static VOController Instance
		{
			get
			{
				return VOController._instance;
			}
		}

		// Token: 0x06005E3F RID: 24127 RVA: 0x002C2E52 File Offset: 0x002C1052
		private void Awake()
		{
			if (VOController._instance != null && VOController._instance != this)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			VOController._instance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(this);
		}

		// Token: 0x06005E40 RID: 24128 RVA: 0x002C2E88 File Offset: 0x002C1088
		public void AddVOToQueue(EventInstance eventInstance, bool onEarth)
		{
			this.eventInstanceList.Add(eventInstance);
			if (this.VOQueue != null)
			{
				if (this.eventInstanceList.Count == 1)
				{
					base.StopCoroutine(this.VOQueue);
					this.VOQueue = base.StartCoroutine(this.AddToQueue(eventInstance, onEarth));
					return;
				}
			}
			else
			{
				this.VOQueue = base.StartCoroutine(this.AddToQueue(eventInstance, onEarth));
			}
		}

		// Token: 0x06005E41 RID: 24129 RVA: 0x002C2EEC File Offset: 0x002C10EC
		public void AddVOToQueue(string eventPath, bool onEarth)
		{
			if (AudioManager.VerifyPath(eventPath, true))
			{
				this.AddVOToQueue(AudioManager.CreateFMODInstance(eventPath), onEarth);
			}
		}

		// Token: 0x06005E42 RID: 24130 RVA: 0x002C2F04 File Offset: 0x002C1104
		private IEnumerator AddToQueue(EventInstance eventInstance, bool onEarth)
		{
			while (this.eventInstanceList.Count > 0)
			{
				if (!this.eventInstanceList[0].IsStopped())
				{
					while (!this.eventInstanceList[0].IsPlaying())
					{
						yield return new WaitForSeconds(0.1f);
					}
					yield return new WaitForSeconds((float)this.eventInstanceList[0].GetLength() / 1000f);
					this.instanceToRelease = this.eventInstanceList[0];
					this.eventInstanceList.Remove(this.eventInstanceList[0]);
					this.instanceToRelease.Release();
					if (this.radioProcessingEarth.isValid())
					{
						this.radioProcessingEarth.Stop(STOP_MODE.IMMEDIATE);
					}
					if (this.radioProcessingSpace.isValid())
					{
						this.radioProcessingSpace.Stop(STOP_MODE.IMMEDIATE);
					}
				}
				else
				{
					if (!this.radioProcessingEarth.isValid())
					{
						this.radioProcessingEarth = AudioManager.CreateFMODInstance("snapshot:/Voice_Processsing_EARTH_ON");
					}
					if (!this.radioProcessingSpace.isValid())
					{
						this.radioProcessingSpace = AudioManager.CreateFMODInstance("snapshot:/Voice_Processsing_SPACE_ON");
					}
					if (onEarth)
					{
						if (this.radioProcessingEarth.isValid())
						{
							this.radioProcessingEarth.Play();
						}
					}
					else if (this.radioProcessingSpace.isValid())
					{
						this.radioProcessingSpace.Play();
					}
					this.eventInstanceList[0].Play();
				}
			}
			yield break;
		}

		// Token: 0x040042F7 RID: 17143
		private List<EventInstance> eventInstanceList = new List<EventInstance>();

		// Token: 0x040042F8 RID: 17144
		private EventInstance radioProcessingEarth;

		// Token: 0x040042F9 RID: 17145
		private EventInstance radioProcessingSpace;

		// Token: 0x040042FA RID: 17146
		private Coroutine VOQueue;

		// Token: 0x040042FB RID: 17147
		private static VOController _instance;

		// Token: 0x040042FC RID: 17148
		private EventInstance instanceToRelease;
	}
}
