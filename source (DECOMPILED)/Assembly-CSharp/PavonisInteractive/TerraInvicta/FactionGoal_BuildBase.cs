using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200073F RID: 1855
	public abstract class FactionGoal_BuildBase : FactionGoal_BuildHab
	{
		// Token: 0x06002F6E RID: 12142 RVA: 0x00102B69 File Offset: 0x00100D69
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x00102B7E File Offset: 0x00100D7E
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.hab == null || base.hab.archived || base.hab.faction != this.faction;
		}
	}
}
