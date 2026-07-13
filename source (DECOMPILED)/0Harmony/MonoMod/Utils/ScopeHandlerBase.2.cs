using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x0200084F RID: 2127
	[NullableContext(2)]
	[Nullable(0)]
	internal abstract class ScopeHandlerBase<T> : ScopeHandlerBase
	{
		// Token: 0x06002B2E RID: 11054 RVA: 0x0008F0DA File Offset: 0x0008D2DA
		public sealed override void EndScope(object data)
		{
			this.EndScope((T)((object)data));
		}

		// Token: 0x06002B2F RID: 11055
		[NullableContext(1)]
		public abstract void EndScope(T data);
	}
}
