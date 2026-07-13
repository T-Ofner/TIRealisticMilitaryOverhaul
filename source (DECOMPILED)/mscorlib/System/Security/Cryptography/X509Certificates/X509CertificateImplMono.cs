using System;
using System.Text;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020006B0 RID: 1712
	internal sealed class X509CertificateImplMono : X509CertificateImpl
	{
		// Token: 0x0600493B RID: 18747 RVA: 0x001075A7 File Offset: 0x001057A7
		public X509CertificateImplMono(X509Certificate x509)
		{
			this.x509 = x509;
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x0600493C RID: 18748 RVA: 0x001075B6 File Offset: 0x001057B6
		public override bool IsValid
		{
			get
			{
				return this.x509 != null;
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x0600493D RID: 18749 RVA: 0x00101F8E File Offset: 0x0010018E
		public override IntPtr Handle
		{
			get
			{
				return IntPtr.Zero;
			}
		}

		// Token: 0x0600493E RID: 18750 RVA: 0x00101F8E File Offset: 0x0010018E
		public override IntPtr GetNativeAppleCertificate()
		{
			return IntPtr.Zero;
		}

		// Token: 0x0600493F RID: 18751 RVA: 0x001075C1 File Offset: 0x001057C1
		public override X509CertificateImpl Clone()
		{
			base.ThrowIfContextInvalid();
			return new X509CertificateImplMono(this.x509);
		}

		// Token: 0x06004940 RID: 18752 RVA: 0x001075D4 File Offset: 0x001057D4
		public override string GetIssuerName(bool legacyV1Mode)
		{
			base.ThrowIfContextInvalid();
			if (legacyV1Mode)
			{
				return this.x509.IssuerName;
			}
			return X501.ToString(this.x509.GetIssuerName(), true, ", ", true);
		}

		// Token: 0x06004941 RID: 18753 RVA: 0x00107602 File Offset: 0x00105802
		public override string GetSubjectName(bool legacyV1Mode)
		{
			base.ThrowIfContextInvalid();
			if (legacyV1Mode)
			{
				return this.x509.SubjectName;
			}
			return X501.ToString(this.x509.GetSubjectName(), true, ", ", true);
		}

		// Token: 0x06004942 RID: 18754 RVA: 0x00107630 File Offset: 0x00105830
		public override byte[] GetRawCertData()
		{
			base.ThrowIfContextInvalid();
			return this.x509.RawData;
		}

		// Token: 0x06004943 RID: 18755 RVA: 0x00107643 File Offset: 0x00105843
		protected override byte[] GetCertHash(bool lazy)
		{
			base.ThrowIfContextInvalid();
			return SHA1.Create().ComputeHash(this.x509.RawData);
		}

		// Token: 0x06004944 RID: 18756 RVA: 0x00107660 File Offset: 0x00105860
		public override DateTime GetValidFrom()
		{
			base.ThrowIfContextInvalid();
			return this.x509.ValidFrom;
		}

		// Token: 0x06004945 RID: 18757 RVA: 0x00107673 File Offset: 0x00105873
		public override DateTime GetValidUntil()
		{
			base.ThrowIfContextInvalid();
			return this.x509.ValidUntil;
		}

		// Token: 0x06004946 RID: 18758 RVA: 0x00107686 File Offset: 0x00105886
		public override bool Equals(X509CertificateImpl other, out bool result)
		{
			result = false;
			return false;
		}

		// Token: 0x06004947 RID: 18759 RVA: 0x0010768C File Offset: 0x0010588C
		public override string GetKeyAlgorithm()
		{
			base.ThrowIfContextInvalid();
			return this.x509.KeyAlgorithm;
		}

		// Token: 0x06004948 RID: 18760 RVA: 0x0010769F File Offset: 0x0010589F
		public override byte[] GetKeyAlgorithmParameters()
		{
			base.ThrowIfContextInvalid();
			return this.x509.KeyAlgorithmParameters;
		}

		// Token: 0x06004949 RID: 18761 RVA: 0x001076B2 File Offset: 0x001058B2
		public override byte[] GetPublicKey()
		{
			base.ThrowIfContextInvalid();
			return this.x509.PublicKey;
		}

		// Token: 0x0600494A RID: 18762 RVA: 0x001076C5 File Offset: 0x001058C5
		public override byte[] GetSerialNumber()
		{
			base.ThrowIfContextInvalid();
			return this.x509.SerialNumber;
		}

		// Token: 0x0600494B RID: 18763 RVA: 0x001076D8 File Offset: 0x001058D8
		public override byte[] Export(X509ContentType contentType, byte[] password)
		{
			base.ThrowIfContextInvalid();
			switch (contentType)
			{
			case X509ContentType.Cert:
				return this.GetRawCertData();
			case X509ContentType.SerializedCert:
				throw new NotSupportedException();
			case X509ContentType.Pfx:
				throw new NotSupportedException();
			default:
				throw new CryptographicException(Locale.GetText("This certificate format '{0}' cannot be exported.", new object[] { contentType }));
			}
		}

		// Token: 0x0600494C RID: 18764 RVA: 0x00107734 File Offset: 0x00105934
		public override string ToString(bool full)
		{
			base.ThrowIfContextInvalid();
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("[Subject]{0}  {1}{0}{0}", newLine, this.GetSubjectName(false));
			stringBuilder.AppendFormat("[Issuer]{0}  {1}{0}{0}", newLine, this.GetIssuerName(false));
			stringBuilder.AppendFormat("[Not Before]{0}  {1}{0}{0}", newLine, this.GetValidFrom().ToLocalTime());
			stringBuilder.AppendFormat("[Not After]{0}  {1}{0}{0}", newLine, this.GetValidUntil().ToLocalTime());
			stringBuilder.AppendFormat("[Thumbprint]{0}  {1}{0}", newLine, X509Helper.ToHexString(base.GetCertHash()));
			stringBuilder.Append(newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x0600494D RID: 18765 RVA: 0x001077DF File Offset: 0x001059DF
		protected override void Dispose(bool disposing)
		{
			this.x509 = null;
		}

		// Token: 0x0400266C RID: 9836
		private X509Certificate x509;
	}
}
