using System;
using System.Reflection;
using System.Runtime.Hosting;
using System.Runtime.InteropServices;
using System.Security.Policy;
using Unity;

namespace System.Security
{
	// Token: 0x0200053D RID: 1341
	[ComVisible(true)]
	[Serializable]
	public class HostSecurityManager
	{
		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06003C76 RID: 15478 RVA: 0x0000A42E File Offset: 0x0000862E
		public virtual PolicyLevel DomainPolicy
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06003C77 RID: 15479 RVA: 0x000D9ACB File Offset: 0x000D7CCB
		public virtual HostSecurityManagerOptions Flags
		{
			get
			{
				return HostSecurityManagerOptions.AllFlags;
			}
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x000D9AD0 File Offset: 0x000D7CD0
		public virtual ApplicationTrust DetermineApplicationTrust(Evidence applicationEvidence, Evidence activatorEvidence, TrustManagerContext context)
		{
			if (applicationEvidence == null)
			{
				throw new ArgumentNullException("applicationEvidence");
			}
			ActivationArguments activationArguments = null;
			foreach (object obj in applicationEvidence)
			{
				activationArguments = obj as ActivationArguments;
				if (activationArguments != null)
				{
					break;
				}
			}
			if (activationArguments == null)
			{
				throw new ArgumentException(string.Format(Locale.GetText("No {0} found in {1}."), "ActivationArguments", "Evidence"), "applicationEvidence");
			}
			if (activationArguments.ActivationContext == null)
			{
				throw new ArgumentException(string.Format(Locale.GetText("No {0} found in {1}."), "ActivationContext", "ActivationArguments"), "applicationEvidence");
			}
			if (!ApplicationSecurityManager.DetermineApplicationTrust(activationArguments.ActivationContext, context))
			{
				return null;
			}
			if (activationArguments.ApplicationIdentity == null)
			{
				return new ApplicationTrust();
			}
			return new ApplicationTrust(activationArguments.ApplicationIdentity);
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x0000213D File Offset: 0x0000033D
		public virtual Evidence ProvideAppDomainEvidence(Evidence inputEvidence)
		{
			return inputEvidence;
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x0006F4ED File Offset: 0x0006D6ED
		public virtual Evidence ProvideAssemblyEvidence(Assembly loadedAssembly, Evidence inputEvidence)
		{
			return inputEvidence;
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x000D9BB0 File Offset: 0x000D7DB0
		public virtual PermissionSet ResolvePolicy(Evidence evidence)
		{
			if (evidence == null)
			{
				throw new NullReferenceException("evidence");
			}
			return SecurityManager.ResolvePolicy(evidence);
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x00032521 File Offset: 0x00030721
		public virtual EvidenceBase GenerateAppDomainEvidence(Type evidenceType)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x00032521 File Offset: 0x00030721
		public virtual EvidenceBase GenerateAssemblyEvidence(Type evidenceType, Assembly assembly)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x00032521 File Offset: 0x00030721
		public virtual Type[] GetHostSuppliedAppDomainEvidenceTypes()
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06003C7F RID: 15487 RVA: 0x00032521 File Offset: 0x00030721
		public virtual Type[] GetHostSuppliedAssemblyEvidenceTypes(Assembly assembly)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
