using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006F9 RID: 1785
	public struct CouncilorName : INamelistKey<CouncilorName>, INamelistKey, IEquatable<CouncilorName>
	{
		// Token: 0x06002A44 RID: 10820 RVA: 0x000E5918 File Offset: 0x000E3B18
		public CouncilorName(string group, string segment, string gender)
		{
			this.group = group;
			this.gender = gender;
			this.segment = segment;
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x000E592F File Offset: 0x000E3B2F
		public bool Equals(CouncilorName key)
		{
			return this.group == key.group && this.gender == key.gender && this.segment == key.segment;
		}

		// Token: 0x06002A46 RID: 10822 RVA: 0x000E596A File Offset: 0x000E3B6A
		public CouncilorName Any()
		{
			return new CouncilorName("any", this.segment, this.gender);
		}

		// Token: 0x0400202C RID: 8236
		public string group;

		// Token: 0x0400202D RID: 8237
		public string gender;

		// Token: 0x0400202E RID: 8238
		public string segment;
	}
}
