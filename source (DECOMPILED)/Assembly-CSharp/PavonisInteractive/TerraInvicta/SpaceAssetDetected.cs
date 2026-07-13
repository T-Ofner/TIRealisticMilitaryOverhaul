using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200064D RID: 1613
	public class SpaceAssetDetected : GameEvent
	{
		// Token: 0x06002847 RID: 10311 RVA: 0x000D9533 File Offset: 0x000D7733
		public SpaceAssetDetected(TIFactionState faction, TISpaceAssetState asset)
		{
			this.faction = faction;
			this.asset = asset;
		}

		// Token: 0x04001E3B RID: 7739
		public TIFactionState faction;

		// Token: 0x04001E3C RID: 7740
		public TISpaceAssetState asset;
	}
}
