using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A5F RID: 2655
	public class CyclePrioritySettingAction : PlayerAction
	{
		// Token: 0x060064A0 RID: 25760 RVA: 0x002EFBB8 File Offset: 0x002EDDB8
		public CyclePrioritySettingAction(TIControlPoint controlPoint, TIFactionState faction, PriorityType priority, bool decrement)
		{
			this.controlPointID = controlPoint.ID;
			this.factionID = faction.ID;
			this.priority = priority;
			this.decrement = decrement;
		}

		// Token: 0x060064A1 RID: 25761 RVA: 0x002EFBE8 File Offset: 0x002EDDE8
		public override void Execute()
		{
			TIControlPoint state = this.controlPointID.GetState<TIControlPoint>(false);
			TIFactionState state2 = this.factionID.GetState<TIFactionState>(false);
			if (state.faction == state2)
			{
				if (this.decrement)
				{
					state.DecrementControlPointPriority(this.priority);
					return;
				}
				state.IncrementControlPointPriority(this.priority);
			}
		}

		// Token: 0x040046AD RID: 18093
		private GameStateID controlPointID;

		// Token: 0x040046AE RID: 18094
		private GameStateID factionID;

		// Token: 0x040046AF RID: 18095
		private PriorityType priority;

		// Token: 0x040046B0 RID: 18096
		private bool decrement;
	}
}
