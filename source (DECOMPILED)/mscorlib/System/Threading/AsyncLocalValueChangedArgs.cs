using System;

namespace System.Threading
{
	// Token: 0x0200046D RID: 1133
	public struct AsyncLocalValueChangedArgs<T>
	{
		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060035C1 RID: 13761 RVA: 0x000C6FEE File Offset: 0x000C51EE
		// (set) Token: 0x060035C2 RID: 13762 RVA: 0x000C6FF6 File Offset: 0x000C51F6
		public T PreviousValue { get; private set; }

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060035C3 RID: 13763 RVA: 0x000C6FFF File Offset: 0x000C51FF
		// (set) Token: 0x060035C4 RID: 13764 RVA: 0x000C7007 File Offset: 0x000C5207
		public T CurrentValue { get; private set; }

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060035C5 RID: 13765 RVA: 0x000C7010 File Offset: 0x000C5210
		// (set) Token: 0x060035C6 RID: 13766 RVA: 0x000C7018 File Offset: 0x000C5218
		public bool ThreadContextChanged { get; private set; }

		// Token: 0x060035C7 RID: 13767 RVA: 0x000C7021 File Offset: 0x000C5221
		internal AsyncLocalValueChangedArgs(T previousValue, T currentValue, bool contextChanged)
		{
			this = default(AsyncLocalValueChangedArgs<T>);
			this.PreviousValue = previousValue;
			this.CurrentValue = currentValue;
			this.ThreadContextChanged = contextChanged;
		}
	}
}
