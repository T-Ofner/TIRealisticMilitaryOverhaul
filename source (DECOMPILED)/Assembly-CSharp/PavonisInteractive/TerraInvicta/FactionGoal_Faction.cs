using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200072C RID: 1836
	public abstract class FactionGoal_Faction : FactionGoal_Earth
	{
		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x000FAC12 File Offset: 0x000F8E12
		public override bool PoliciesAsFactionActor
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x000FAC15 File Offset: 0x000F8E15
		// (set) Token: 0x06002E21 RID: 11809 RVA: 0x000FAC1D File Offset: 0x000F8E1D
		public TIFactionState targetFaction { get; protected set; }

		// Token: 0x06002E22 RID: 11810 RVA: 0x000FAC26 File Offset: 0x000F8E26
		public override void ChangeTarget(TIGameState newTarget)
		{
			this.targetFaction = ((newTarget != null) ? newTarget.ref_faction : null);
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x000FAC3A File Offset: 0x000F8E3A
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}
	}
}
