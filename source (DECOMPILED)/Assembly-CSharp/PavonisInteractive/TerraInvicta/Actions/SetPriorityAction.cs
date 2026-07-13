using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A8F RID: 2703
	public class SetPriorityAction : PlayerAction
	{
		// Token: 0x06006507 RID: 25863 RVA: 0x002F1895 File Offset: 0x002EFA95
		public SetPriorityAction(TIControlPoint controlPoint, TIFactionState faction, PriorityType priority, int value, bool onlyIfHigher, bool skipUpdates)
		{
			this.controlPointID = controlPoint.ID;
			this.factionID = faction.ID;
			this.priority = priority;
			this.onlyIfHigher = onlyIfHigher;
			this.value = value;
			this.skipUpdates = skipUpdates;
		}

		// Token: 0x06006508 RID: 25864 RVA: 0x002F18D4 File Offset: 0x002EFAD4
		public override void Execute()
		{
			TIControlPoint state = this.controlPointID.GetState<TIControlPoint>(false);
			TIFactionState state2 = this.factionID.GetState<TIFactionState>(false);
			if (state.faction == state2)
			{
				if (this.onlyIfHigher)
				{
					int controlPointPriority = state.GetControlPointPriority(this.priority, false);
					this.value = ((this.value > controlPointPriority) ? this.value : controlPointPriority);
				}
				state.SetControlPointPriority(this.priority, this.value, this.skipUpdates, this.skipUpdates, false);
			}
		}

		// Token: 0x04004733 RID: 18227
		private GameStateID controlPointID;

		// Token: 0x04004734 RID: 18228
		private GameStateID factionID;

		// Token: 0x04004735 RID: 18229
		private readonly PriorityType priority;

		// Token: 0x04004736 RID: 18230
		private readonly bool onlyIfHigher;

		// Token: 0x04004737 RID: 18231
		private int value;

		// Token: 0x04004738 RID: 18232
		private readonly bool skipUpdates;
	}
}
