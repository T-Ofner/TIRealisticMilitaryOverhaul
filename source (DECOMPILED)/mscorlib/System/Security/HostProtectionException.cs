using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Security
{
	// Token: 0x0200053C RID: 1340
	[ComVisible(true)]
	[MonoTODO("Not supported in the runtime")]
	[Serializable]
	public class HostProtectionException : SystemException
	{
		// Token: 0x06003C6C RID: 15468 RVA: 0x000D9A84 File Offset: 0x000D7C84
		public HostProtectionException()
		{
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x000C8163 File Offset: 0x000C6363
		public HostProtectionException(string message)
			: base(message)
		{
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x000C816C File Offset: 0x000C636C
		public HostProtectionException(string message, Exception e)
			: base(message, e)
		{
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x000D9A8C File Offset: 0x000D7C8C
		public HostProtectionException(string message, HostProtectionResource protectedResources, HostProtectionResource demandedResources)
			: base(message)
		{
			this._protected = protectedResources;
			this._demanded = demandedResources;
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x000D9AA3 File Offset: 0x000D7CA3
		protected HostProtectionException(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06003C71 RID: 15473 RVA: 0x000D9AB3 File Offset: 0x000D7CB3
		public HostProtectionResource DemandedResources
		{
			get
			{
				return this._demanded;
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06003C72 RID: 15474 RVA: 0x000D9ABB File Offset: 0x000D7CBB
		public HostProtectionResource ProtectedResources
		{
			get
			{
				return this._protected;
			}
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x0005D108 File Offset: 0x0005B308
		[MonoTODO]
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x000D9AC3 File Offset: 0x000D7CC3
		[MonoTODO]
		public override string ToString()
		{
			return base.ToString();
		}

		// Token: 0x04001F43 RID: 8003
		private HostProtectionResource _protected;

		// Token: 0x04001F44 RID: 8004
		private HostProtectionResource _demanded;
	}
}
