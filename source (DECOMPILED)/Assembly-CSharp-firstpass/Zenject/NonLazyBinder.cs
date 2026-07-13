using System;

namespace Zenject
{
	// Token: 0x0200005A RID: 90
	public class NonLazyBinder
	{
		// Token: 0x0600027A RID: 634 RVA: 0x00006F00 File Offset: 0x00005100
		public NonLazyBinder(BindInfo bindInfo)
		{
			this.BindInfo = bindInfo;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00006F0F File Offset: 0x0000510F
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00006F17 File Offset: 0x00005117
		private protected BindInfo BindInfo { protected get; private set; }

		// Token: 0x0600027D RID: 637 RVA: 0x00006F20 File Offset: 0x00005120
		public void NonLazy()
		{
			this.BindInfo.NonLazy = true;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00006F2E File Offset: 0x0000512E
		public void Lazy()
		{
			this.BindInfo.NonLazy = false;
		}
	}
}
