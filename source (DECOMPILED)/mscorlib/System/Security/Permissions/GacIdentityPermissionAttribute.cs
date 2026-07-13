using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x02000590 RID: 1424
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class GacIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003FC0 RID: 16320 RVA: 0x000E3028 File Offset: 0x000E1228
		public GacIdentityPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x000DF0AE File Offset: 0x000DD2AE
		public override IPermission CreatePermission()
		{
			return new GacIdentityPermission();
		}
	}
}
