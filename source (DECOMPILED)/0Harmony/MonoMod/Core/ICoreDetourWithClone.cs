using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod.Core
{
	// Token: 0x020004BC RID: 1212
	[NullableContext(2)]
	internal interface ICoreDetourWithClone : ICoreDetour, ICoreDetourBase, IDisposable
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001A76 RID: 6774
		MethodInfo SourceMethodClone { get; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001A77 RID: 6775
		DynamicMethodDefinition SourceMethodCloneIL { get; }
	}
}
