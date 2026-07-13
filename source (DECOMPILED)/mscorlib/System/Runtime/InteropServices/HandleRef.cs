using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008DF RID: 2271
	[ComVisible(true)]
	public struct HandleRef
	{
		// Token: 0x0600556D RID: 21869 RVA: 0x00129143 File Offset: 0x00127343
		public HandleRef(object wrapper, IntPtr handle)
		{
			this.m_wrapper = wrapper;
			this.m_handle = handle;
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x0600556E RID: 21870 RVA: 0x00129153 File Offset: 0x00127353
		public object Wrapper
		{
			get
			{
				return this.m_wrapper;
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x0600556F RID: 21871 RVA: 0x0012915B File Offset: 0x0012735B
		public IntPtr Handle
		{
			get
			{
				return this.m_handle;
			}
		}

		// Token: 0x06005570 RID: 21872 RVA: 0x0012915B File Offset: 0x0012735B
		public static explicit operator IntPtr(HandleRef value)
		{
			return value.m_handle;
		}

		// Token: 0x06005571 RID: 21873 RVA: 0x0012915B File Offset: 0x0012735B
		public static IntPtr ToIntPtr(HandleRef value)
		{
			return value.m_handle;
		}

		// Token: 0x04002CD2 RID: 11474
		internal object m_wrapper;

		// Token: 0x04002CD3 RID: 11475
		internal IntPtr m_handle;
	}
}
