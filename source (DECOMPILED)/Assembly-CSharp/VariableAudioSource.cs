using System;
using UnityEngine;

// Token: 0x0200041B RID: 1051
[RequireComponent(typeof(AudioSource))]
public class VariableAudioSource : MonoBehaviour
{
	// Token: 0x060015E2 RID: 5602 RVA: 0x0006F740 File Offset: 0x0006D940
	private void Awake()
	{
		this.source = base.GetComponent<AudioSource>();
		this.InitSource();
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x0006F754 File Offset: 0x0006D954
	private void Start()
	{
		if (this.playOnAwake)
		{
			this.source.Play();
		}
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x0006F769 File Offset: 0x0006D969
	public void InitSource()
	{
		if (this.clip != null)
		{
			this.clip.InitSourceWithClip(base.GetComponent<AudioSource>());
		}
	}

	// Token: 0x040013B4 RID: 5044
	[SerializeField]
	private AbstractAudioClip clip;

	// Token: 0x040013B5 RID: 5045
	[SerializeField]
	private bool playOnAwake;

	// Token: 0x040013B6 RID: 5046
	private AudioSource source;
}
