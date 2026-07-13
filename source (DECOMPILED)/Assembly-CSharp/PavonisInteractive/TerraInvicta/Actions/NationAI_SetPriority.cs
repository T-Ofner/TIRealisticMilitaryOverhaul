using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000AA1 RID: 2721
	public class NationAI_SetPriority : SimulationAction
	{
		// Token: 0x06006531 RID: 25905 RVA: 0x002F2173 File Offset: 0x002F0373
		public NationAI_SetPriority(TIControlPoint controlPoint, PriorityType priority, int value, bool onlyIfHigher)
		{
			this.controlPointID = controlPoint.ID;
			this.priority = priority;
			this.onlyIfHigher = onlyIfHigher;
			this.value = value;
		}

		// Token: 0x06006532 RID: 25906 RVA: 0x002F21A0 File Offset: 0x002F03A0
		public override void Execute()
		{
			TIControlPoint state = this.controlPointID.GetState<TIControlPoint>(false);
			if (state.faction == null)
			{
				if (this.onlyIfHigher)
				{
					int controlPointPriority = state.GetControlPointPriority(this.priority, false);
					this.value = ((this.value > controlPointPriority) ? this.value : controlPointPriority);
				}
				state.SetControlPointPriority(this.priority, this.value, false, false, false);
			}
		}

		// Token: 0x04004764 RID: 18276
		private GameStateID controlPointID;

		// Token: 0x04004765 RID: 18277
		private PriorityType priority;

		// Token: 0x04004766 RID: 18278
		private bool onlyIfHigher;

		// Token: 0x04004767 RID: 18279
		private int value;
	}
}
