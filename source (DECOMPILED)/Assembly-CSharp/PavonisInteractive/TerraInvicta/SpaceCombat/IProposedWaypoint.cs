using System;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009DE RID: 2526
	public interface IProposedWaypoint : IWaypoint
	{
		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06005FA6 RID: 24486
		// (set) Token: 0x06005FA7 RID: 24487
		bool RotationAllowed { get; set; }

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06005FA8 RID: 24488
		bool IsPositionLocked { get; }
	}
}
