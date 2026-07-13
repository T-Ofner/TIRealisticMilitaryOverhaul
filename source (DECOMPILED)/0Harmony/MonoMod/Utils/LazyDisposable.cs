using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x020008A2 RID: 2210
	[NullableContext(2)]
	[Nullable(0)]
	internal sealed class LazyDisposable : IDisposable
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06002D57 RID: 11607 RVA: 0x0009C9DC File Offset: 0x0009ABDC
		// (remove) Token: 0x06002D58 RID: 11608 RVA: 0x0009CA14 File Offset: 0x0009AC14
		public event Action OnDispose;

		// Token: 0x06002D59 RID: 11609 RVA: 0x00002B15 File Offset: 0x00000D15
		public LazyDisposable()
		{
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x0009CA49 File Offset: 0x0009AC49
		[NullableContext(1)]
		public LazyDisposable(Action a)
			: this()
		{
			this.OnDispose += a;
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x0009CA58 File Offset: 0x0009AC58
		public void Dispose()
		{
			Action onDispose = this.OnDispose;
			if (onDispose == null)
			{
				return;
			}
			onDispose();
		}
	}
}
