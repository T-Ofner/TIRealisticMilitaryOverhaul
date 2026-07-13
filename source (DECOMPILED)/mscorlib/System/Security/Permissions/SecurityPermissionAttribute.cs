using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005B2 RID: 1458
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class SecurityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060040D7 RID: 16599 RVA: 0x000E7123 File Offset: 0x000E5323
		public SecurityPermissionAttribute(SecurityAction action)
			: base(action)
		{
			this.m_Flags = SecurityPermissionFlag.NoFlags;
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060040D8 RID: 16600 RVA: 0x000E7133 File Offset: 0x000E5333
		// (set) Token: 0x060040D9 RID: 16601 RVA: 0x000E7140 File Offset: 0x000E5340
		public bool Assertion
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.Assertion) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.Assertion;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.Assertion;
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060040DA RID: 16602 RVA: 0x000E7163 File Offset: 0x000E5363
		// (set) Token: 0x060040DB RID: 16603 RVA: 0x000E7174 File Offset: 0x000E5374
		public bool BindingRedirects
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.BindingRedirects) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.BindingRedirects;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.BindingRedirects;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060040DC RID: 16604 RVA: 0x000E719E File Offset: 0x000E539E
		// (set) Token: 0x060040DD RID: 16605 RVA: 0x000E71AF File Offset: 0x000E53AF
		public bool ControlAppDomain
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.ControlAppDomain) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.ControlAppDomain;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.ControlAppDomain;
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x060040DE RID: 16606 RVA: 0x000E71D9 File Offset: 0x000E53D9
		// (set) Token: 0x060040DF RID: 16607 RVA: 0x000E71EA File Offset: 0x000E53EA
		public bool ControlDomainPolicy
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.ControlDomainPolicy) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.ControlDomainPolicy;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.ControlDomainPolicy;
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x060040E0 RID: 16608 RVA: 0x000E7214 File Offset: 0x000E5414
		// (set) Token: 0x060040E1 RID: 16609 RVA: 0x000E7222 File Offset: 0x000E5422
		public bool ControlEvidence
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.ControlEvidence) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.ControlEvidence;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.ControlEvidence;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x060040E2 RID: 16610 RVA: 0x000E7246 File Offset: 0x000E5446
		// (set) Token: 0x060040E3 RID: 16611 RVA: 0x000E7254 File Offset: 0x000E5454
		public bool ControlPolicy
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.ControlPolicy) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.ControlPolicy;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.ControlPolicy;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060040E4 RID: 16612 RVA: 0x000E7278 File Offset: 0x000E5478
		// (set) Token: 0x060040E5 RID: 16613 RVA: 0x000E7289 File Offset: 0x000E5489
		public bool ControlPrincipal
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.ControlPrincipal) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.ControlPrincipal;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.ControlPrincipal;
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060040E6 RID: 16614 RVA: 0x000E72B3 File Offset: 0x000E54B3
		// (set) Token: 0x060040E7 RID: 16615 RVA: 0x000E72C1 File Offset: 0x000E54C1
		public bool ControlThread
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.ControlThread) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.ControlThread;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.ControlThread;
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060040E8 RID: 16616 RVA: 0x000E72E5 File Offset: 0x000E54E5
		// (set) Token: 0x060040E9 RID: 16617 RVA: 0x000E72F2 File Offset: 0x000E54F2
		public bool Execution
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.Execution) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.Execution;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.Execution;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060040EA RID: 16618 RVA: 0x000E7315 File Offset: 0x000E5515
		// (set) Token: 0x060040EB RID: 16619 RVA: 0x000E7326 File Offset: 0x000E5526
		[ComVisible(true)]
		public bool Infrastructure
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.Infrastructure) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.Infrastructure;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.Infrastructure;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060040EC RID: 16620 RVA: 0x000E7350 File Offset: 0x000E5550
		// (set) Token: 0x060040ED RID: 16621 RVA: 0x000E7361 File Offset: 0x000E5561
		public bool RemotingConfiguration
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.RemotingConfiguration) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.RemotingConfiguration;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.RemotingConfiguration;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060040EE RID: 16622 RVA: 0x000E738B File Offset: 0x000E558B
		// (set) Token: 0x060040EF RID: 16623 RVA: 0x000E739C File Offset: 0x000E559C
		public bool SerializationFormatter
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.SerializationFormatter) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.SerializationFormatter;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.SerializationFormatter;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x060040F0 RID: 16624 RVA: 0x000E73C6 File Offset: 0x000E55C6
		// (set) Token: 0x060040F1 RID: 16625 RVA: 0x000E73D3 File Offset: 0x000E55D3
		public bool SkipVerification
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.SkipVerification) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.SkipVerification;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.SkipVerification;
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060040F2 RID: 16626 RVA: 0x000E73F6 File Offset: 0x000E55F6
		// (set) Token: 0x060040F3 RID: 16627 RVA: 0x000E7403 File Offset: 0x000E5603
		public bool UnmanagedCode
		{
			get
			{
				return (this.m_Flags & SecurityPermissionFlag.UnmanagedCode) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= SecurityPermissionFlag.UnmanagedCode;
					return;
				}
				this.m_Flags &= ~SecurityPermissionFlag.UnmanagedCode;
			}
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x000E7428 File Offset: 0x000E5628
		public override IPermission CreatePermission()
		{
			SecurityPermission securityPermission;
			if (base.Unrestricted)
			{
				securityPermission = new SecurityPermission(PermissionState.Unrestricted);
			}
			else
			{
				securityPermission = new SecurityPermission(this.m_Flags);
			}
			return securityPermission;
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x060040F5 RID: 16629 RVA: 0x000E7455 File Offset: 0x000E5655
		// (set) Token: 0x060040F6 RID: 16630 RVA: 0x000E745D File Offset: 0x000E565D
		public SecurityPermissionFlag Flags
		{
			get
			{
				return this.m_Flags;
			}
			set
			{
				this.m_Flags = value;
			}
		}

		// Token: 0x040020DB RID: 8411
		private SecurityPermissionFlag m_Flags;
	}
}
