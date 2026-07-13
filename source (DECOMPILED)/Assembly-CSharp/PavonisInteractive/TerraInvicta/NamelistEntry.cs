using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006F4 RID: 1780
	public struct NamelistEntry
	{
		// Token: 0x06002A3D RID: 10813 RVA: 0x000E5884 File Offset: 0x000E3A84
		public NamelistEntry(string name, int weight = 1)
		{
			this.name = name;
			this.weight = weight;
		}

		// Token: 0x0400202A RID: 8234
		public readonly int weight;

		// Token: 0x0400202B RID: 8235
		public readonly string name;
	}
}
