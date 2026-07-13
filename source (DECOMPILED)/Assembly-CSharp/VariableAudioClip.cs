using System;
using UnityEngine;

// Token: 0x0200041A RID: 1050
[CreateAssetMenu(menuName = "TerraInvicta/Sounds/Variable Audio Clip")]
public class VariableAudioClip : AbstractAudioClip
{
	// Token: 0x060015E0 RID: 5600 RVA: 0x0006F684 File Offset: 0x0006D884
	public override void InitSourceWithClip(AudioSource source)
	{
		source.clip = this.clip;
		source.volume = this.volume + global::UnityEngine.Random.Range(-this.volumeVariance, this.volumeVariance);
		source.pitch = this.pitch + global::UnityEngine.Random.Range(-this.pitchVariance, this.pitchVariance);
		if (this.lowPassFilter)
		{
			AudioLowPassFilter audioLowPassFilter = source.gameObject.AddComponent<AudioLowPassFilter>();
			if (audioLowPassFilter != null)
			{
				audioLowPassFilter.cutoffFrequency = this.lowPassFrequency + global::UnityEngine.Random.Range(-this.lowPassVariance, this.lowPassVariance);
			}
		}
	}

	// Token: 0x040013AC RID: 5036
	public AudioClip clip;

	// Token: 0x040013AD RID: 5037
	[Range(0.01f, 3f)]
	public float pitch = 1f;

	// Token: 0x040013AE RID: 5038
	[Range(0f, 3f)]
	public float pitchVariance;

	// Token: 0x040013AF RID: 5039
	[Range(0f, 1f)]
	public float volume = 1f;

	// Token: 0x040013B0 RID: 5040
	[Range(0f, 1f)]
	public float volumeVariance;

	// Token: 0x040013B1 RID: 5041
	public bool lowPassFilter;

	// Token: 0x040013B2 RID: 5042
	[Range(0f, 22000f)]
	public float lowPassFrequency = 5000f;

	// Token: 0x040013B3 RID: 5043
	[Range(0f, 22000f)]
	public float lowPassVariance;
}
