using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Utils
{
	// Token: 0x020004D1 RID: 1233
	[NullableContext(1)]
	internal interface IInitialize<[Nullable(2)] T>
	{
		// Token: 0x06001B10 RID: 6928
		void Initialize(T value);
	}
}
