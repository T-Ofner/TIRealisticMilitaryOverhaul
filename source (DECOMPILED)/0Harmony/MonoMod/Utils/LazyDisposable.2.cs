using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x020008A3 RID: 2211
	internal sealed class LazyDisposable<[Nullable(2)] T> : IDisposable
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06002D5C RID: 11612 RVA: 0x0009CA6C File Offset: 0x0009AC6C
		// (remove) Token: 0x06002D5D RID: 11613 RVA: 0x0009CAA4 File Offset: 0x0009ACA4
		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public event Action<T> OnDispose;

		// Token: 0x06002D5E RID: 11614 RVA: 0x0009CAD9 File Offset: 0x0009ACD9
		[NullableContext(1)]
		public LazyDisposable(T instance)
		{
			this.Instance = instance;
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x0009CAE8 File Offset: 0x0009ACE8
		[NullableContext(1)]
		public LazyDisposable(T instance, Action<T> a)
			: this(instance)
		{
			this.OnDispose += a;
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x0009CAF8 File Offset: 0x0009ACF8
		public void Dispose()
		{
			Action<T> onDispose = this.OnDispose;
			if (onDispose != null)
			{
				onDispose(this.Instance);
			}
			this.Instance = default(T);
		}

		// Token: 0x04003A74 RID: 14964
		[Nullable(2)]
		private T Instance;
	}
}
