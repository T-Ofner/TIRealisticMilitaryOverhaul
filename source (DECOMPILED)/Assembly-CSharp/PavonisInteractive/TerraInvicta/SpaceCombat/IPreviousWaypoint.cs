using System;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009DF RID: 2527
	public interface IPreviousWaypoint : IWaypoint
	{
		// Token: 0x06005FA9 RID: 24489
		void SetNextWaypoint(INextWaypoint nextWaypoint);

		// Token: 0x06005FAA RID: 24490
		void ResetNextWaypointSequence();
	}
}
