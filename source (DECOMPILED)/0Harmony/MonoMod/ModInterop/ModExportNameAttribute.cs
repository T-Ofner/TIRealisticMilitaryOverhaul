using System;
using System.Runtime.CompilerServices;

namespace MonoMod.ModInterop
{
	// Token: 0x020007E7 RID: 2023
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class)]
	internal sealed class ModExportNameAttribute : Attribute
	{
		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600261D RID: 9757 RVA: 0x000838E6 File Offset: 0x00081AE6
		public string Name { get; }

		// Token: 0x0600261E RID: 9758 RVA: 0x000838EE File Offset: 0x00081AEE
		public ModExportNameAttribute(string name)
		{
			this.Name = name;
		}
	}
}
