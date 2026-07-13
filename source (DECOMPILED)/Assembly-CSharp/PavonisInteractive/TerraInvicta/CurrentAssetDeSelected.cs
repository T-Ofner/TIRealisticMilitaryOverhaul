using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200066A RID: 1642
	public class CurrentAssetDeSelected : GameEvent
	{
		// Token: 0x06002865 RID: 10341 RVA: 0x000D97A8 File Offset: 0x000D79A8
		public CurrentAssetDeSelected(TIGameState oldAsset, TIGameState newAsset = null)
		{
			this.oldAsset = oldAsset;
			this.newAsset = newAsset;
		}

		// Token: 0x04001E5B RID: 7771
		public TIGameState oldAsset;

		// Token: 0x04001E5C RID: 7772
		public TIGameState newAsset;
	}
}
