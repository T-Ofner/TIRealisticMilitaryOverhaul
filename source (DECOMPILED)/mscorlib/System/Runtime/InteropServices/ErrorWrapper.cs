using System;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008DD RID: 2269
	[ComVisible(true)]
	[Serializable]
	public sealed class ErrorWrapper
	{
		// Token: 0x06005562 RID: 21858 RVA: 0x00129003 File Offset: 0x00127203
		public ErrorWrapper(int errorCode)
		{
			this.m_ErrorCode = errorCode;
		}

		// Token: 0x06005563 RID: 21859 RVA: 0x00129012 File Offset: 0x00127212
		public ErrorWrapper(object errorCode)
		{
			if (!(errorCode is int))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Int32."), "errorCode");
			}
			this.m_ErrorCode = (int)errorCode;
		}

		// Token: 0x06005564 RID: 21860 RVA: 0x00129043 File Offset: 0x00127243
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public ErrorWrapper(Exception e)
		{
			this.m_ErrorCode = Marshal.GetHRForException(e);
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06005565 RID: 21861 RVA: 0x00129057 File Offset: 0x00127257
		public int ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
		}

		// Token: 0x04002CD1 RID: 11473
		private int m_ErrorCode;
	}
}
