using System;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008DC RID: 2268
	[ComVisible(true)]
	[Serializable]
	public sealed class DispatchWrapper
	{
		// Token: 0x06005560 RID: 21856 RVA: 0x00128FDD File Offset: 0x001271DD
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public DispatchWrapper(object obj)
		{
			if (obj != null)
			{
				Marshal.Release(Marshal.GetIDispatchForObject(obj));
			}
			this.m_WrappedObject = obj;
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06005561 RID: 21857 RVA: 0x00128FFB File Offset: 0x001271FB
		public object WrappedObject
		{
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x04002CD0 RID: 11472
		private object m_WrappedObject;
	}
}
