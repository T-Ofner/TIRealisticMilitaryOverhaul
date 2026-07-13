using System;
using System.Runtime.Serialization;

namespace System.Security.AccessControl
{
	// Token: 0x02000606 RID: 1542
	[Serializable]
	public sealed class PrivilegeNotHeldException : UnauthorizedAccessException, ISerializable
	{
		// Token: 0x06004393 RID: 17299 RVA: 0x000ED6B0 File Offset: 0x000EB8B0
		public PrivilegeNotHeldException()
		{
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x000ED6B8 File Offset: 0x000EB8B8
		public PrivilegeNotHeldException(string privilege)
			: base(privilege)
		{
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x000ED6C1 File Offset: 0x000EB8C1
		public PrivilegeNotHeldException(string privilege, Exception inner)
			: base(privilege, inner)
		{
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06004396 RID: 17302 RVA: 0x0002126B File Offset: 0x0001F46B
		public string PrivilegeName
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}
	}
}
