using System;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E5 RID: 2533
	public class ProposedWaypoint : BasicWaypoint, IProposedWaypoint, IWaypoint
	{
		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06005FCF RID: 24527 RVA: 0x002CA1DE File Offset: 0x002C83DE
		// (set) Token: 0x06005FD0 RID: 24528 RVA: 0x002CA1E6 File Offset: 0x002C83E6
		public bool RotationAllowed { get; set; } = true;

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06005FD1 RID: 24529 RVA: 0x002CA1EF File Offset: 0x002C83EF
		// (set) Token: 0x06005FD2 RID: 24530 RVA: 0x002CA1F7 File Offset: 0x002C83F7
		public bool IsPositionLocked { get; set; }
	}
}
