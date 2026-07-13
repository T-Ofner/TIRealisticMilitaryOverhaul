using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x0200084D RID: 2125
	internal abstract class ScopeHandlerBase
	{
		// Token: 0x06002B29 RID: 11049
		[NullableContext(2)]
		public abstract void EndScope(object data);
	}
}
