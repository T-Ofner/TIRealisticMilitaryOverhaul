using System;
using FMOD.Studio;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005AB RID: 1451
	public class VariableAudioFX : MonoBehaviour
	{
		// Token: 0x06002759 RID: 10073 RVA: 0x000D74EC File Offset: 0x000D56EC
		private void Start()
		{
			if (this.playOnAwake)
			{
				if (this.variableSFXGroup.variableSFX.Length != 0)
				{
					this.index = global::UnityEngine.Random.Range(0, this.variableSFXGroup.variableSFX.Length - 1);
					this.eventPath = this.variableSFXGroup.variableSFX[this.index].variableEventPath;
				}
				if (this.eventPath != null)
				{
					if (!this.eventInstance.isValid())
					{
						this.eventInstance = AudioManager.CreateFMODInstance(this.eventPath);
					}
					if (TIGlobalValuesState.isSpaceCombatEnabled)
					{
						this.eventInstance.SetDistance(AudioManager.GetCombatAudioMaxDistance(this.eventInstance), 1f);
					}
					this.eventInstance.setPitch(this.variableSFXGroup.variableSFX[this.index].eventPitch + global::UnityEngine.Random.Range(-this.variableSFXGroup.variableSFX[this.index].eventPitchVariance, this.variableSFXGroup.variableSFX[this.index].eventPitchVariance));
					this.eventInstance.SetVolume(this.variableSFXGroup.variableSFX[this.index].eventVolume + global::UnityEngine.Random.Range(-this.variableSFXGroup.variableSFX[this.index].eventVolumeVariance, this.variableSFXGroup.variableSFX[this.index].eventVolumeVariance));
					this.eventInstance.Play(base.gameObject);
					this.eventInstance.Release();
				}
			}
		}

		// Token: 0x04001CF4 RID: 7412
		[Header("Variable Group SFX")]
		public VariableSFXGroup variableSFXGroup;

		// Token: 0x04001CF5 RID: 7413
		private int index;

		// Token: 0x04001CF6 RID: 7414
		public bool playOnAwake;

		// Token: 0x04001CF7 RID: 7415
		public string eventPath;

		// Token: 0x04001CF8 RID: 7416
		public EventInstance eventInstance;

		// Token: 0x02000CFC RID: 3324
		[Serializable]
		public class VariableSFX
		{
			// Token: 0x04004F9F RID: 20383
			public string variableEventPath;

			// Token: 0x04004FA0 RID: 20384
			[Range(0f, 1f)]
			public float eventVolume = 1f;

			// Token: 0x04004FA1 RID: 20385
			[Range(0f, 1f)]
			public float eventVolumeVariance;

			// Token: 0x04004FA2 RID: 20386
			[Range(0.01f, 3f)]
			public float eventPitch = 1f;

			// Token: 0x04004FA3 RID: 20387
			[Range(0f, 3f)]
			public float eventPitchVariance;
		}
	}
}
