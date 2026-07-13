using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D4 RID: 1748
	public class FleetAIControlChanged : GameEvent
	{
		// Token: 0x060028D3 RID: 10451 RVA: 0x000D9F6F File Offset: 0x000D816F
		public FleetAIControlChanged(bool isAIControlEnabled, TISpaceFleetState fleet)
		{
			this.isAIControlEnabled = isAIControlEnabled;
			this.fleet = fleet;
		}

		// Token: 0x04001EF6 RID: 7926
		public bool isAIControlEnabled;

		// Token: 0x04001EF7 RID: 7927
		public TISpaceFleetState fleet;
	}
}
