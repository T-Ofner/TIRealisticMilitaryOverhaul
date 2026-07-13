using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000558 RID: 1368
	[ComVisible(true)]
	public static class ApplicationSecurityManager
	{
		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06003D87 RID: 15751 RVA: 0x000DD1C5 File Offset: 0x000DB3C5
		public static IApplicationTrustManager ApplicationTrustManager
		{
			[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
			get
			{
				if (ApplicationSecurityManager._appTrustManager == null)
				{
					ApplicationSecurityManager._appTrustManager = new MonoTrustManager();
				}
				return ApplicationSecurityManager._appTrustManager;
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06003D88 RID: 15752 RVA: 0x000DD1DD File Offset: 0x000DB3DD
		public static ApplicationTrustCollection UserApplicationTrusts
		{
			get
			{
				if (ApplicationSecurityManager._userAppTrusts == null)
				{
					ApplicationSecurityManager._userAppTrusts = new ApplicationTrustCollection();
				}
				return ApplicationSecurityManager._userAppTrusts;
			}
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x000DD1F5 File Offset: 0x000DB3F5
		[MonoTODO("Missing application manifest support")]
		[SecurityPermission(SecurityAction.Demand, ControlPolicy = true, ControlEvidence = true)]
		public static bool DetermineApplicationTrust(ActivationContext activationContext, TrustManagerContext context)
		{
			if (activationContext == null)
			{
				throw new NullReferenceException("activationContext");
			}
			return ApplicationSecurityManager.ApplicationTrustManager.DetermineApplicationTrust(activationContext, context).IsApplicationTrustedToRun;
		}

		// Token: 0x04001F9C RID: 8092
		private static IApplicationTrustManager _appTrustManager;

		// Token: 0x04001F9D RID: 8093
		private static ApplicationTrustCollection _userAppTrusts;
	}
}
