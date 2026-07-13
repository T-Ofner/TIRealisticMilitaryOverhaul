using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000668 RID: 1640
	public class AlienAssetTargetSelected : GameEvent
	{
		// Token: 0x06002863 RID: 10339 RVA: 0x000D978A File Offset: 0x000D798A
		public AlienAssetTargetSelected(TIRegionAlienAssetState alienAsset)
		{
			this.alienAsset = alienAsset;
		}

		// Token: 0x04001E59 RID: 7769
		public TIRegionAlienAssetState alienAsset;
	}
}
