using System;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E0 RID: 2528
	public interface IPreviousTrajectory : ITrajectory, IPathDetail, IWaypoint
	{
		// Token: 0x06005FAB RID: 24491
		void SetNextTrajectory(ITrajectory nextTrajectory);
	}
}
