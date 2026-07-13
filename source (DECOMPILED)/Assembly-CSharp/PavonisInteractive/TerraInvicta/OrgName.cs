using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006FD RID: 1789
	public struct OrgName : INamelistKey<OrgName>, INamelistKey, IEquatable<OrgName>
	{
		// Token: 0x06002A50 RID: 10832 RVA: 0x000E5A9C File Offset: 0x000E3C9C
		public OrgName(OrgType orgType, string segment)
		{
			this.orgType = orgType;
			this.segment = segment;
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x000E5AAC File Offset: 0x000E3CAC
		public bool Equals(OrgName key)
		{
			return this.orgType == key.orgType && this.segment == key.segment;
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x000E5ACF File Offset: 0x000E3CCF
		public OrgName Any()
		{
			return new OrgName(OrgType.Any, this.segment);
		}

		// Token: 0x04002031 RID: 8241
		private readonly OrgType orgType;

		// Token: 0x04002032 RID: 8242
		private readonly string segment;
	}
}
