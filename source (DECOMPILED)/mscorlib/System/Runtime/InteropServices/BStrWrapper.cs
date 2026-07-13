using System;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D5 RID: 2261
	[ComVisible(true)]
	[Serializable]
	public sealed class BStrWrapper
	{
		// Token: 0x06005546 RID: 21830 RVA: 0x00128D98 File Offset: 0x00126F98
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public BStrWrapper(string value)
		{
			this.m_WrappedObject = value;
		}

		// Token: 0x06005547 RID: 21831 RVA: 0x00128DA7 File Offset: 0x00126FA7
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public BStrWrapper(object value)
		{
			this.m_WrappedObject = (string)value;
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06005548 RID: 21832 RVA: 0x00128DBB File Offset: 0x00126FBB
		public string WrappedObject
		{
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x04002CBD RID: 11453
		private string m_WrappedObject;
	}
}
