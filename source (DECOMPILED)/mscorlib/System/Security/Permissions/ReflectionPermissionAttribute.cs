using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005AA RID: 1450
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class ReflectionPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06004091 RID: 16529 RVA: 0x000E3028 File Offset: 0x000E1228
		public ReflectionPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06004092 RID: 16530 RVA: 0x000E62D0 File Offset: 0x000E44D0
		// (set) Token: 0x06004093 RID: 16531 RVA: 0x000E62D8 File Offset: 0x000E44D8
		public ReflectionPermissionFlag Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
				this.memberAccess = (this.flags & ReflectionPermissionFlag.MemberAccess) == ReflectionPermissionFlag.MemberAccess;
				this.reflectionEmit = (this.flags & ReflectionPermissionFlag.ReflectionEmit) == ReflectionPermissionFlag.ReflectionEmit;
				this.typeInfo = (this.flags & ReflectionPermissionFlag.TypeInformation) == ReflectionPermissionFlag.TypeInformation;
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06004094 RID: 16532 RVA: 0x000E6314 File Offset: 0x000E4514
		// (set) Token: 0x06004095 RID: 16533 RVA: 0x000E631C File Offset: 0x000E451C
		public bool MemberAccess
		{
			get
			{
				return this.memberAccess;
			}
			set
			{
				if (value)
				{
					this.flags |= ReflectionPermissionFlag.MemberAccess;
				}
				else
				{
					this.flags -= 2;
				}
				this.memberAccess = value;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06004096 RID: 16534 RVA: 0x000E6346 File Offset: 0x000E4546
		// (set) Token: 0x06004097 RID: 16535 RVA: 0x000E634E File Offset: 0x000E454E
		[Obsolete]
		public bool ReflectionEmit
		{
			get
			{
				return this.reflectionEmit;
			}
			set
			{
				if (value)
				{
					this.flags |= ReflectionPermissionFlag.ReflectionEmit;
				}
				else
				{
					this.flags -= 4;
				}
				this.reflectionEmit = value;
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06004098 RID: 16536 RVA: 0x000E6378 File Offset: 0x000E4578
		// (set) Token: 0x06004099 RID: 16537 RVA: 0x000E6385 File Offset: 0x000E4585
		public bool RestrictedMemberAccess
		{
			get
			{
				return (this.flags & ReflectionPermissionFlag.RestrictedMemberAccess) == ReflectionPermissionFlag.RestrictedMemberAccess;
			}
			set
			{
				if (value)
				{
					this.flags |= ReflectionPermissionFlag.RestrictedMemberAccess;
					return;
				}
				this.flags -= 8;
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x0600409A RID: 16538 RVA: 0x000E63A7 File Offset: 0x000E45A7
		// (set) Token: 0x0600409B RID: 16539 RVA: 0x000E63AF File Offset: 0x000E45AF
		[Obsolete("not enforced in 2.0+")]
		public bool TypeInformation
		{
			get
			{
				return this.typeInfo;
			}
			set
			{
				if (value)
				{
					this.flags |= ReflectionPermissionFlag.TypeInformation;
				}
				else
				{
					this.flags--;
				}
				this.typeInfo = value;
			}
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x000E63DC File Offset: 0x000E45DC
		public override IPermission CreatePermission()
		{
			ReflectionPermission reflectionPermission;
			if (base.Unrestricted)
			{
				reflectionPermission = new ReflectionPermission(PermissionState.Unrestricted);
			}
			else
			{
				reflectionPermission = new ReflectionPermission(this.flags);
			}
			return reflectionPermission;
		}

		// Token: 0x040020B2 RID: 8370
		private ReflectionPermissionFlag flags;

		// Token: 0x040020B3 RID: 8371
		private bool memberAccess;

		// Token: 0x040020B4 RID: 8372
		private bool reflectionEmit;

		// Token: 0x040020B5 RID: 8373
		private bool typeInfo;
	}
}
