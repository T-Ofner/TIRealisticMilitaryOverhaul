using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000721 RID: 1825
	public abstract class FactionGoal_Nation : FactionGoal_Earth
	{
		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002D3F RID: 11583 RVA: 0x000F8914 File Offset: 0x000F6B14
		// (set) Token: 0x06002D40 RID: 11584 RVA: 0x000F891C File Offset: 0x000F6B1C
		public TINationState nation { get; protected set; }

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002D41 RID: 11585
		public abstract Dictionary<PriorityType, int> prioritiesAsNation { get; }

		// Token: 0x06002D42 RID: 11586 RVA: 0x000F8925 File Offset: 0x000F6B25
		public override bool PoliciesAsNationGoal()
		{
			return true;
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x000F8928 File Offset: 0x000F6B28
		public override bool PoliciesAtTargetNationGoal()
		{
			return true;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x000F892B File Offset: 0x000F6B2B
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x000F892E File Offset: 0x000F6B2E
		public override void ChangeTarget(TIGameState newTarget)
		{
			if (newTarget != null && newTarget.isNationState)
			{
				this.nation = newTarget.ref_nation;
				return;
			}
			this.nation = null;
		}
	}
}
