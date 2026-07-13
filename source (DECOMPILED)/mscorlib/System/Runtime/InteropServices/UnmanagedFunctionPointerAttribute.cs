using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A3 RID: 2211
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	public sealed class UnmanagedFunctionPointerAttribute : Attribute
	{
		// Token: 0x060054D8 RID: 21720 RVA: 0x00128636 File Offset: 0x00126836
		public UnmanagedFunctionPointerAttribute(CallingConvention callingConvention)
		{
			this.m_callingConvention = callingConvention;
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x060054D9 RID: 21721 RVA: 0x00128645 File Offset: 0x00126845
		public CallingConvention CallingConvention
		{
			get
			{
				return this.m_callingConvention;
			}
		}

		// Token: 0x04002BF1 RID: 11249
		private CallingConvention m_callingConvention;

		// Token: 0x04002BF2 RID: 11250
		public CharSet CharSet;

		// Token: 0x04002BF3 RID: 11251
		public bool BestFitMapping;

		// Token: 0x04002BF4 RID: 11252
		public bool ThrowOnUnmappableChar;

		// Token: 0x04002BF5 RID: 11253
		public bool SetLastError;
	}
}
