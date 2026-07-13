using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000578 RID: 1400
	[ComVisible(true)]
	[Serializable]
	public sealed class Publisher : EvidenceBase, IIdentityPermissionFactory, IBuiltInEvidence
	{
		// Token: 0x06003EB8 RID: 16056 RVA: 0x000E1234 File Offset: 0x000DF434
		public Publisher(X509Certificate cert)
		{
			if (cert == null)
			{
				throw new ArgumentNullException("cert");
			}
			if (cert.GetHashCode() == 0)
			{
				throw new ArgumentException("cert");
			}
			this.m_cert = cert;
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x000E1264 File Offset: 0x000DF464
		public X509Certificate Certificate
		{
			get
			{
				if (this.m_cert.GetHashCode() == 0)
				{
					throw new ArgumentException("m_cert");
				}
				return this.m_cert;
			}
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x000E1284 File Offset: 0x000DF484
		public object Copy()
		{
			return new Publisher(this.m_cert);
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x000E1291 File Offset: 0x000DF491
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new PublisherIdentityPermission(this.m_cert);
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x000E12A0 File Offset: 0x000DF4A0
		public override bool Equals(object o)
		{
			Publisher publisher = o as Publisher;
			if (publisher == null)
			{
				throw new ArgumentException("o", Locale.GetText("not a Publisher instance."));
			}
			return this.m_cert.Equals(publisher.Certificate);
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x000E12DD File Offset: 0x000DF4DD
		public override int GetHashCode()
		{
			return this.m_cert.GetHashCode();
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x000E12EC File Offset: 0x000DF4EC
		public override string ToString()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.Publisher");
			securityElement.AddAttribute("version", "1");
			SecurityElement securityElement2 = new SecurityElement("X509v3Certificate");
			string rawCertDataString = this.m_cert.GetRawCertDataString();
			if (rawCertDataString != null)
			{
				securityElement2.Text = rawCertDataString;
			}
			securityElement.AddChild(securityElement2);
			return securityElement.ToString();
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x000E1340 File Offset: 0x000DF540
		int IBuiltInEvidence.GetRequiredSize(bool verbose)
		{
			return (verbose ? 3 : 1) + this.m_cert.GetRawCertData().Length;
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.InitFromBuffer(char[] buffer, int position)
		{
			return 0;
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.OutputToBuffer(char[] buffer, int position, bool verbose)
		{
			return 0;
		}

		// Token: 0x04001FFC RID: 8188
		private X509Certificate m_cert;
	}
}
