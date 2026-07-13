using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E4 RID: 2532
	public interface IMovableWaypoint : IWaypoint
	{
		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06005FC7 RID: 24519
		// (set) Token: 0x06005FC8 RID: 24520
		bool IsInputLocked { get; set; }

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06005FC9 RID: 24521
		// (remove) Token: 0x06005FCA RID: 24522
		event Action OnPositionRotationChange;

		// Token: 0x06005FCB RID: 24523
		bool ProposePlacement(Vector3 position, AccelerationConstraints overrideConstraints = null, bool preserveRoll = false, float forceAcceleration = -1f);

		// Token: 0x06005FCC RID: 24524
		bool ProposeHeading(Vector3 heading);

		// Token: 0x06005FCD RID: 24525
		void ResetNextWaypointSequence();

		// Token: 0x06005FCE RID: 24526
		bool RequestRemoval();
	}
}
