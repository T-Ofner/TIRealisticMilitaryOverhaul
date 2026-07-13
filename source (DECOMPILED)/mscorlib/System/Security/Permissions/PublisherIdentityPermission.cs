using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.Cryptography;

namespace System.Security.Permissions
{
	// Token: 0x020005A7 RID: 1447
	[ComVisible(true)]
	[Serializable]
	public sealed class PublisherIdentityPermission : CodeAccessPermission, IBuiltInPermission
	{
		// Token: 0x06004070 RID: 16496 RVA: 0x000E3FA0 File Offset: 0x000E21A0
		public PublisherIdentityPermission(PermissionState state)
		{
			CodeAccessPermission.CheckPermissionState(state, false);
		}

		// Token: 0x06004071 RID: 16497 RVA: 0x000E5CC1 File Offset: 0x000E3EC1
		public PublisherIdentityPermission(X509Certificate certificate)
		{
			this.Certificate = certificate;
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06004072 RID: 16498 RVA: 0x000E5CD0 File Offset: 0x000E3ED0
		// (set) Token: 0x06004073 RID: 16499 RVA: 0x000E5CD8 File Offset: 0x000E3ED8
		public X509Certificate Certificate
		{
			get
			{
				return this.x509;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("X509Certificate");
				}
				this.x509 = value;
			}
		}

		// Token: 0x06004074 RID: 16500 RVA: 0x000E5CF0 File Offset: 0x000E3EF0
		public override IPermission Copy()
		{
			PublisherIdentityPermission publisherIdentityPermission = new PublisherIdentityPermission(PermissionState.None);
			if (this.x509 != null)
			{
				publisherIdentityPermission.Certificate = this.x509;
			}
			return publisherIdentityPermission;
		}

		// Token: 0x06004075 RID: 16501 RVA: 0x000E5D1C File Offset: 0x000E3F1C
		public override void FromXml(SecurityElement esd)
		{
			CodeAccessPermission.CheckSecurityElement(esd, "esd", 1, 1);
			string text = esd.Attributes["X509v3Certificate"] as string;
			if (text != null)
			{
				byte[] array = CryptoConvert.FromHex(text);
				this.x509 = new X509Certificate(array);
			}
		}

		// Token: 0x06004076 RID: 16502 RVA: 0x000E5D64 File Offset: 0x000E3F64
		public override IPermission Intersect(IPermission target)
		{
			PublisherIdentityPermission publisherIdentityPermission = this.Cast(target);
			if (publisherIdentityPermission == null)
			{
				return null;
			}
			if (this.x509 != null && publisherIdentityPermission.x509 != null && this.x509.GetRawCertDataString() == publisherIdentityPermission.x509.GetRawCertDataString())
			{
				return new PublisherIdentityPermission(publisherIdentityPermission.x509);
			}
			return null;
		}

		// Token: 0x06004077 RID: 16503 RVA: 0x000E5DB8 File Offset: 0x000E3FB8
		public override bool IsSubsetOf(IPermission target)
		{
			PublisherIdentityPermission publisherIdentityPermission = this.Cast(target);
			return publisherIdentityPermission != null && (this.x509 == null || (publisherIdentityPermission.x509 != null && this.x509.GetRawCertDataString() == publisherIdentityPermission.x509.GetRawCertDataString()));
		}

		// Token: 0x06004078 RID: 16504 RVA: 0x000E5E04 File Offset: 0x000E4004
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = base.Element(1);
			if (this.x509 != null)
			{
				securityElement.AddAttribute("X509v3Certificate", this.x509.GetRawCertDataString());
			}
			return securityElement;
		}

		// Token: 0x06004079 RID: 16505 RVA: 0x000E5E38 File Offset: 0x000E4038
		public override IPermission Union(IPermission target)
		{
			PublisherIdentityPermission publisherIdentityPermission = this.Cast(target);
			if (publisherIdentityPermission == null)
			{
				return this.Copy();
			}
			if (this.x509 != null && publisherIdentityPermission.x509 != null)
			{
				if (this.x509.GetRawCertDataString() == publisherIdentityPermission.x509.GetRawCertDataString())
				{
					return new PublisherIdentityPermission(this.x509);
				}
			}
			else
			{
				if (this.x509 == null && publisherIdentityPermission.x509 != null)
				{
					return new PublisherIdentityPermission(publisherIdentityPermission.x509);
				}
				if (this.x509 != null && publisherIdentityPermission.x509 == null)
				{
					return new PublisherIdentityPermission(this.x509);
				}
			}
			return null;
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x00059083 File Offset: 0x00057283
		int IBuiltInPermission.GetTokenIndex()
		{
			return 10;
		}

		// Token: 0x0600407B RID: 16507 RVA: 0x000E5EC9 File Offset: 0x000E40C9
		private PublisherIdentityPermission Cast(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			PublisherIdentityPermission publisherIdentityPermission = target as PublisherIdentityPermission;
			if (publisherIdentityPermission == null)
			{
				CodeAccessPermission.ThrowInvalidPermission(target, typeof(PublisherIdentityPermission));
			}
			return publisherIdentityPermission;
		}

		// Token: 0x040020AB RID: 8363
		private const int version = 1;

		// Token: 0x040020AC RID: 8364
		private X509Certificate x509;
	}
}
