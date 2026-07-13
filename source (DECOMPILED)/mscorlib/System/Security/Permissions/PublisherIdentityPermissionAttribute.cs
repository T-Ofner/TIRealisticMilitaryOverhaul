using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.Cryptography;

namespace System.Security.Permissions
{
	// Token: 0x020005A8 RID: 1448
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class PublisherIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x0600407C RID: 16508 RVA: 0x000E3028 File Offset: 0x000E1228
		public PublisherIdentityPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x0600407D RID: 16509 RVA: 0x000E5EE9 File Offset: 0x000E40E9
		// (set) Token: 0x0600407E RID: 16510 RVA: 0x000E5EF1 File Offset: 0x000E40F1
		public string CertFile
		{
			get
			{
				return this.certFile;
			}
			set
			{
				this.certFile = value;
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x0600407F RID: 16511 RVA: 0x000E5EFA File Offset: 0x000E40FA
		// (set) Token: 0x06004080 RID: 16512 RVA: 0x000E5F02 File Offset: 0x000E4102
		public string SignedFile
		{
			get
			{
				return this.signedFile;
			}
			set
			{
				this.signedFile = value;
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06004081 RID: 16513 RVA: 0x000E5F0B File Offset: 0x000E410B
		// (set) Token: 0x06004082 RID: 16514 RVA: 0x000E5F13 File Offset: 0x000E4113
		public string X509Certificate
		{
			get
			{
				return this.x509data;
			}
			set
			{
				this.x509data = value;
			}
		}

		// Token: 0x06004083 RID: 16515 RVA: 0x000E5F1C File Offset: 0x000E411C
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new PublisherIdentityPermission(PermissionState.Unrestricted);
			}
			if (this.x509data != null)
			{
				return new PublisherIdentityPermission(new X509Certificate(CryptoConvert.FromHex(this.x509data)));
			}
			if (this.certFile != null)
			{
				return new PublisherIdentityPermission(global::System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromCertFile(this.certFile));
			}
			if (this.signedFile != null)
			{
				return new PublisherIdentityPermission(global::System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromSignedFile(this.signedFile));
			}
			return new PublisherIdentityPermission(PermissionState.None);
		}

		// Token: 0x040020AD RID: 8365
		private string certFile;

		// Token: 0x040020AE RID: 8366
		private string signedFile;

		// Token: 0x040020AF RID: 8367
		private string x509data;
	}
}
