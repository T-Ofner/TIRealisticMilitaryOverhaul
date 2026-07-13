using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MonoMod.Core
{
	// Token: 0x020004BB RID: 1211
	[NullableContext(1)]
	[CLSCompliant(true)]
	internal interface ICoreDetour : ICoreDetourBase, IDisposable
	{
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001A74 RID: 6772
		MethodBase Source { get; }

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001A75 RID: 6773
		MethodBase Target { get; }
	}
}
