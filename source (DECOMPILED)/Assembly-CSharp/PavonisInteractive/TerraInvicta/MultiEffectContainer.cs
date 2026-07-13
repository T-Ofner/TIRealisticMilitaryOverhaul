using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000582 RID: 1410
	public struct MultiEffectContainer
	{
		// Token: 0x0600257F RID: 9599 RVA: 0x000CB750 File Offset: 0x000C9950
		public MultiEffectContainer(List<ParticleSystem> particleSystems)
		{
			this.effects = new List<ParticleSystem>(particleSystems);
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x000CB760 File Offset: 0x000C9960
		public void Play()
		{
			for (int i = 0; i < this.effects.Count; i++)
			{
				if (this.effects[i].isStopped)
				{
					this.effects[i].Play();
				}
			}
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x000CB7A8 File Offset: 0x000C99A8
		public void Stop()
		{
			for (int i = 0; i < this.effects.Count; i++)
			{
				if (this.effects[i] != null)
				{
					this.effects[i].Stop();
				}
			}
		}

		// Token: 0x04001BAB RID: 7083
		public List<ParticleSystem> effects;
	}
}
