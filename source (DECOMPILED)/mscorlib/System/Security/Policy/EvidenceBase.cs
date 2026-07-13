using System;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000564 RID: 1380
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	[Serializable]
	public abstract class EvidenceBase
	{
		// Token: 0x06003E0E RID: 15886 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityPermission(SecurityAction.Assert, SerializationFormatter = true)]
		public virtual EvidenceBase Clone()
		{
			throw new NotImplementedException();
		}
	}
}
