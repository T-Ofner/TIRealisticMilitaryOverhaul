using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005DB RID: 1499
	public class TradeToPlayerInitiated : GameEvent
	{
		// Token: 0x060027D3 RID: 10195 RVA: 0x000D8CB7 File Offset: 0x000D6EB7
		public TradeToPlayerInitiated(TIMissionState mission, TICouncilorState targetCouncilor, TIFactionState contacted_Faction)
		{
			this.mission = mission;
			this.targetCouncilor = targetCouncilor;
			this.contacted_Faction = contacted_Faction;
		}

		// Token: 0x04001D94 RID: 7572
		public TIMissionState mission;

		// Token: 0x04001D95 RID: 7573
		public TICouncilorState targetCouncilor;

		// Token: 0x04001D96 RID: 7574
		public TIFactionState contacted_Faction;
	}
}
