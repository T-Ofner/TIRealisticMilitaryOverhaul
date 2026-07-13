using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x0200058F RID: 1423
	[ComVisible(true)]
	[Serializable]
	public sealed class GacIdentityPermission : CodeAccessPermission, IBuiltInPermission
	{
		// Token: 0x06003FB6 RID: 16310 RVA: 0x000E3416 File Offset: 0x000E1616
		public GacIdentityPermission()
		{
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x000E3FA0 File Offset: 0x000E21A0
		public GacIdentityPermission(PermissionState state)
		{
			CodeAccessPermission.CheckPermissionState(state, false);
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x000DF0AE File Offset: 0x000DD2AE
		public override IPermission Copy()
		{
			return new GacIdentityPermission();
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x000E3FB0 File Offset: 0x000E21B0
		public override IPermission Intersect(IPermission target)
		{
			if (this.Cast(target) == null)
			{
				return null;
			}
			return this.Copy();
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x000E3FC3 File Offset: 0x000E21C3
		public override bool IsSubsetOf(IPermission target)
		{
			return this.Cast(target) != null;
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x000E3FCF File Offset: 0x000E21CF
		public override IPermission Union(IPermission target)
		{
			this.Cast(target);
			return this.Copy();
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x000E3FDF File Offset: 0x000E21DF
		public override void FromXml(SecurityElement securityElement)
		{
			CodeAccessPermission.CheckSecurityElement(securityElement, "securityElement", 1, 1);
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x000E3FEF File Offset: 0x000E21EF
		public override SecurityElement ToXml()
		{
			return base.Element(1);
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x0003B2DF File Offset: 0x000394DF
		int IBuiltInPermission.GetTokenIndex()
		{
			return 15;
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x000E3FF8 File Offset: 0x000E21F8
		private GacIdentityPermission Cast(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			GacIdentityPermission gacIdentityPermission = target as GacIdentityPermission;
			if (gacIdentityPermission == null)
			{
				CodeAccessPermission.ThrowInvalidPermission(target, typeof(GacIdentityPermission));
			}
			return gacIdentityPermission;
		}

		// Token: 0x04002047 RID: 8263
		private const int version = 1;
	}
}
