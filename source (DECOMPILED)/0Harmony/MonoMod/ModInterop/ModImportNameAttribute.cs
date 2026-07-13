using System;
using System.Runtime.CompilerServices;

namespace MonoMod.ModInterop
{
	// Token: 0x020007E8 RID: 2024
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Field)]
	internal sealed class ModImportNameAttribute : Attribute
	{
		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x000838FD File Offset: 0x00081AFD
		public string Name { get; }

		// Token: 0x06002620 RID: 9760 RVA: 0x00083905 File Offset: 0x00081B05
		public ModImportNameAttribute(string name)
		{
			this.Name = name;
		}
	}
}
