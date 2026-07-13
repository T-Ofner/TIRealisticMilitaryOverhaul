using System;
using UnityEngine;

// Token: 0x02000419 RID: 1049
[CreateAssetMenu(menuName = "TerraInvicta/Sounds/Audio Clip Group")]
public class AudioClipGroup : AbstractAudioClip
{
	// Token: 0x060015DE RID: 5598 RVA: 0x0006F628 File Offset: 0x0006D828
	public override void InitSourceWithClip(AudioSource source)
	{
		int num = this.clips.Length;
		int num2 = this.variableClips.Length;
		int num3 = Mathf.FloorToInt((float)global::UnityEngine.Random.Range(0, num + num2));
		if (num3 < num)
		{
			source.clip = this.clips[num3];
			return;
		}
		this.variableClips[num3 - num].InitSourceWithClip(source);
	}

	// Token: 0x040013AA RID: 5034
	public AudioClip[] clips;

	// Token: 0x040013AB RID: 5035
	public VariableAudioClip[] variableClips;
}
