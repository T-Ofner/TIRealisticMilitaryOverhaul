using System;
using System.Reflection;
using System.Runtime.Hosting;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Threading;

namespace System
{
	// Token: 0x02000202 RID: 514
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.LinkDemand, Infrastructure = true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Infrastructure = true)]
	public class AppDomainManager : MarshalByRefObject
	{
		// Token: 0x060017D8 RID: 6104 RVA: 0x0005D118 File Offset: 0x0005B318
		public AppDomainManager()
		{
			this._flags = AppDomainManagerInitializationOptions.None;
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x0005D127 File Offset: 0x0005B327
		public virtual ApplicationActivator ApplicationActivator
		{
			get
			{
				if (this._activator == null)
				{
					this._activator = new ApplicationActivator();
				}
				return this._activator;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x0005D142 File Offset: 0x0005B342
		public virtual Assembly EntryAssembly
		{
			get
			{
				return Assembly.GetEntryAssembly();
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060017DB RID: 6107 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public virtual HostExecutionContextManager HostExecutionContextManager
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060017DC RID: 6108 RVA: 0x0000A42E File Offset: 0x0000862E
		public virtual HostSecurityManager HostSecurityManager
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060017DD RID: 6109 RVA: 0x0005D149 File Offset: 0x0005B349
		// (set) Token: 0x060017DE RID: 6110 RVA: 0x0005D151 File Offset: 0x0005B351
		public AppDomainManagerInitializationOptions InitializationFlags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0005D15C File Offset: 0x0005B35C
		public virtual AppDomain CreateDomain(string friendlyName, Evidence securityInfo, AppDomainSetup appDomainInfo)
		{
			this.InitializeNewDomain(appDomainInfo);
			AppDomain appDomain = AppDomainManager.CreateDomainHelper(friendlyName, securityInfo, appDomainInfo);
			if ((this.HostSecurityManager.Flags & HostSecurityManagerOptions.HostPolicyLevel) == HostSecurityManagerOptions.HostPolicyLevel)
			{
				PolicyLevel domainPolicy = this.HostSecurityManager.DomainPolicy;
				if (domainPolicy != null)
				{
					appDomain.SetAppDomainPolicy(domainPolicy);
				}
			}
			return appDomain;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void InitializeNewDomain(AppDomainSetup appDomainInfo)
		{
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool CheckSecuritySettings(SecurityState state)
		{
			return false;
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0005D1A0 File Offset: 0x0005B3A0
		protected static AppDomain CreateDomainHelper(string friendlyName, Evidence securityInfo, AppDomainSetup appDomainInfo)
		{
			return AppDomain.CreateDomain(friendlyName, securityInfo, appDomainInfo);
		}

		// Token: 0x04000C61 RID: 3169
		private ApplicationActivator _activator;

		// Token: 0x04000C62 RID: 3170
		private AppDomainManagerInitializationOptions _flags;
	}
}
