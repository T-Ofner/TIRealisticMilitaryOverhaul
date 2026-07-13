using System;

namespace Mono.Cecil
{
	// Token: 0x0200023E RID: 574
	internal class MarshalInfo
	{
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0002A573 File Offset: 0x00028773
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x0002A57B File Offset: 0x0002877B
		public NativeType NativeType
		{
			get
			{
				return this.native;
			}
			set
			{
				this.native = value;
			}
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0002A584 File Offset: 0x00028784
		public MarshalInfo(NativeType native)
		{
			this.native = native;
		}

		// Token: 0x04000375 RID: 885
		internal NativeType native;
	}
}
