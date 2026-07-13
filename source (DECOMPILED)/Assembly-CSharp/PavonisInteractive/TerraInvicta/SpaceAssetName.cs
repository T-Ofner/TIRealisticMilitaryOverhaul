using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006FB RID: 1787
	public struct SpaceAssetName : INamelistKey<SpaceAssetName>, INamelistKey, IEquatable<SpaceAssetName>
	{
		// Token: 0x06002A4A RID: 10826 RVA: 0x000E59DF File Offset: 0x000E3BDF
		public SpaceAssetName(string assetGroup, string suggestedRegion)
		{
			this.assetGroup = assetGroup;
			this.suggestedRegion = suggestedRegion;
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x000E59EF File Offset: 0x000E3BEF
		public bool Equals(SpaceAssetName key)
		{
			return this.assetGroup == key.assetGroup;
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x000E5A02 File Offset: 0x000E3C02
		public SpaceAssetName Any()
		{
			return new SpaceAssetName(this.assetGroup, string.Empty);
		}

		// Token: 0x0400202F RID: 8239
		private readonly string assetGroup;

		// Token: 0x04002030 RID: 8240
		private readonly string suggestedRegion;
	}
}
