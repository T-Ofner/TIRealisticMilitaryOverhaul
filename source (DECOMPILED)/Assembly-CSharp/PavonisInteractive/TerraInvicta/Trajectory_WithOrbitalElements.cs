using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007C1 RID: 1985
	public abstract class Trajectory_WithOrbitalElements : Trajectory
	{
		// Token: 0x0600471A RID: 18202 RVA: 0x001CF7C8 File Offset: 0x001CD9C8
		public override bool HasOrbitalElements()
		{
			return true;
		}

		// Token: 0x040028F1 RID: 10481
		public OrbitalElementsState transferOrbit;
	}
}
