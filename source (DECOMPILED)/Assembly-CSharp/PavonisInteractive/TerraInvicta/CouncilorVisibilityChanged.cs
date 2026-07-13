using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F1 RID: 1521
	public class CouncilorVisibilityChanged : GameEvent
	{
		// Token: 0x060027E9 RID: 10217 RVA: 0x000D8DFA File Offset: 0x000D6FFA
		public CouncilorVisibilityChanged(TICouncilorState councilor, TIFactionState viewingFaction)
		{
			this.councilor = councilor;
			this.viewingFaction = viewingFaction;
		}

		// Token: 0x04001DA9 RID: 7593
		public TICouncilorState councilor;

		// Token: 0x04001DAA RID: 7594
		public TIFactionState viewingFaction;
	}
}
