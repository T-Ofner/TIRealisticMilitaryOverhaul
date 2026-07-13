using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000521 RID: 1313
	public class UnobservedTaskExceptionEventArgs : EventArgs
	{
		// Token: 0x06003BFA RID: 15354 RVA: 0x000D8DA8 File Offset: 0x000D6FA8
		public UnobservedTaskExceptionEventArgs(AggregateException exception)
		{
			this.m_exception = exception;
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x000D8DB7 File Offset: 0x000D6FB7
		public void SetObserved()
		{
			this.m_observed = true;
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06003BFC RID: 15356 RVA: 0x000D8DC0 File Offset: 0x000D6FC0
		public bool Observed
		{
			get
			{
				return this.m_observed;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06003BFD RID: 15357 RVA: 0x000D8DC8 File Offset: 0x000D6FC8
		public AggregateException Exception
		{
			get
			{
				return this.m_exception;
			}
		}

		// Token: 0x04001F18 RID: 7960
		private AggregateException m_exception;

		// Token: 0x04001F19 RID: 7961
		internal bool m_observed;
	}
}
