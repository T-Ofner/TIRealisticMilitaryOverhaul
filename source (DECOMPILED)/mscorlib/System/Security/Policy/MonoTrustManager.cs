using System;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000571 RID: 1393
	internal class MonoTrustManager : IApplicationTrustManager, ISecurityEncodable
	{
		// Token: 0x06003E65 RID: 15973 RVA: 0x000DF800 File Offset: 0x000DDA00
		[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
		public ApplicationTrust DetermineApplicationTrust(ActivationContext activationContext, TrustManagerContext context)
		{
			if (activationContext == null)
			{
				throw new ArgumentNullException("activationContext");
			}
			return null;
		}

		// Token: 0x06003E66 RID: 15974 RVA: 0x000DF811 File Offset: 0x000DDA11
		public void FromXml(SecurityElement e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			if (e.Tag != "IApplicationTrustManager")
			{
				throw new ArgumentException("e", Locale.GetText("Invalid XML tag."));
			}
		}

		// Token: 0x06003E67 RID: 15975 RVA: 0x000DF848 File Offset: 0x000DDA48
		public SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("IApplicationTrustManager");
			securityElement.AddAttribute("class", typeof(MonoTrustManager).AssemblyQualifiedName);
			securityElement.AddAttribute("version", "1");
			return securityElement;
		}

		// Token: 0x04001FE5 RID: 8165
		private const string tag = "IApplicationTrustManager";
	}
}
