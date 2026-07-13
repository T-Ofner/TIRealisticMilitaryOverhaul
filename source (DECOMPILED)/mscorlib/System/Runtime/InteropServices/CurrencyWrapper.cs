using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008DB RID: 2267
	[ComVisible(true)]
	[Serializable]
	public sealed class CurrencyWrapper
	{
		// Token: 0x0600555D RID: 21853 RVA: 0x00128F95 File Offset: 0x00127195
		public CurrencyWrapper(decimal obj)
		{
			this.m_WrappedObject = obj;
		}

		// Token: 0x0600555E RID: 21854 RVA: 0x00128FA4 File Offset: 0x001271A4
		public CurrencyWrapper(object obj)
		{
			if (!(obj is decimal))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Decimal."), "obj");
			}
			this.m_WrappedObject = (decimal)obj;
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x0600555F RID: 21855 RVA: 0x00128FD5 File Offset: 0x001271D5
		public decimal WrappedObject
		{
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x04002CCF RID: 11471
		private decimal m_WrappedObject;
	}
}
