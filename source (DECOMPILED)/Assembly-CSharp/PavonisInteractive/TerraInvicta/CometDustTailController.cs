using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000588 RID: 1416
	public class CometDustTailController : CometTailController<CometTailDustSample>
	{
		// Token: 0x060025B3 RID: 9651 RVA: 0x000CCAE5 File Offset: 0x000CACE5
		public override void LateUpdate()
		{
			if (this.DoNotDisplay)
			{
				this.ParticleSystem.Clear();
				return;
			}
			this.BaseNearParticleRadius_m = this.CometController.ComaController.DustRadius_m;
			base.LateUpdate();
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x000CCB18 File Offset: 0x000CAD18
		protected override CometTailDustSample CreateParticleSample(TIDateTime date)
		{
			Vector3d globalPositionAtTime = base.Comet.GetGlobalPositionAtTime(date);
			Vector3d velocityVectorAtTime = base.Comet.GetVelocityVectorAtTime(date);
			return new CometTailDustSample(date, globalPositionAtTime, velocityVectorAtTime, (double)base.NearParticleRadius_m, 1.0, (double)this.ExpansionVelocity_mps, 0.001);
		}
	}
}
