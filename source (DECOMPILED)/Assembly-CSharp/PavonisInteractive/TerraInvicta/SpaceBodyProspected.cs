using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000651 RID: 1617
	public class SpaceBodyProspected : GameEvent
	{
		// Token: 0x0600284B RID: 10315 RVA: 0x000D956F File Offset: 0x000D776F
		public SpaceBodyProspected(TIFactionState faction, TISpaceBodyState spaceBody)
		{
			this.faction = faction;
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001E3F RID: 7743
		public TIFactionState faction;

		// Token: 0x04001E40 RID: 7744
		public TISpaceBodyState spaceBody;
	}
}
