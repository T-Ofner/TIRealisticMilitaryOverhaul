using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005A5 RID: 1445
	public class MagBulletParticleController : MonoBehaviour
	{
		// Token: 0x06002742 RID: 10050 RVA: 0x000D7178 File Offset: 0x000D5378
		public void UpdateMass(float currentMass_kg, float massAtLaunch_kg)
		{
			if (this.mainSystem == null)
			{
				this.mainSystem = base.GetComponentInChildren<ParticleSystem>();
			}
			ParticleSystem.MainModule main = this.mainSystem.main;
			Color color = this.mainSystem.main.startColor.color;
			main.startColor = new ParticleSystem.MinMaxGradient(new Color(color.r, color.g, color.b, currentMass_kg / massAtLaunch_kg));
		}

		// Token: 0x04001CE9 RID: 7401
		[SerializeField]
		private ParticleSystem mainSystem;
	}
}
