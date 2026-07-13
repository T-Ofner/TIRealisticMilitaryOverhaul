using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200073B RID: 1851
	public abstract class FactionGoal_BuildStation : FactionGoal_BuildHab
	{
		// Token: 0x06002F4A RID: 12106 RVA: 0x0010267C File Offset: 0x0010087C
		public override GoalType GetGoalType()
		{
			return GoalType.BuildFullStation;
		}
	}
}
