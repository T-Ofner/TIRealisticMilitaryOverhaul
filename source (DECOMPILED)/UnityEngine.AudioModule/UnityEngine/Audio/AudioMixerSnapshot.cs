using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine.Audio
{
	// Token: 0x02000028 RID: 40
	[NativeHeader("Modules/Audio/Public/AudioMixerSnapshot.h")]
	public class AudioMixerSnapshot : Object, ISubAssetNotDuplicatable
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0000344E File Offset: 0x0000164E
		internal AudioMixerSnapshot()
		{
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001BD RID: 445
		[NativeProperty]
		public extern AudioMixer audioMixer
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000035F8 File Offset: 0x000017F8
		public void TransitionTo(float timeToReach)
		{
			this.audioMixer.TransitionToSnapshot(this, timeToReach);
		}
	}
}
