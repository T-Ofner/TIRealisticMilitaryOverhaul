using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200058A RID: 1418
	public class CometGasTailController : CometTailController<CometTailGasSample>
	{
		// Token: 0x060025BB RID: 9659 RVA: 0x000CCBFC File Offset: 0x000CADFC
		protected override CometTailGasSample CreateParticleSample(TIDateTime date)
		{
			Vector3d globalPositionAtTime = base.Comet.GetGlobalPositionAtTime(date);
			Vector3d velocityVectorAtTime = base.Comet.GetVelocityVectorAtTime(date);
			return new CometTailGasSample(date, globalPositionAtTime, velocityVectorAtTime, (double)base.NearParticleRadius_m, 1.0, (double)this.ExpansionVelocity_mps);
		}
	}
}
