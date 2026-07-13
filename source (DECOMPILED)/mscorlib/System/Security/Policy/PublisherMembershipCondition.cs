using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.Cryptography;

namespace System.Security.Policy
{
	// Token: 0x02000579 RID: 1401
	[ComVisible(true)]
	[Serializable]
	public sealed class PublisherMembershipCondition : IConstantMembershipCondition, IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable
	{
		// Token: 0x06003EC2 RID: 16066 RVA: 0x000E1357 File Offset: 0x000DF557
		internal PublisherMembershipCondition()
		{
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x000E1366 File Offset: 0x000DF566
		public PublisherMembershipCondition(X509Certificate certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (certificate.GetHashCode() == 0)
			{
				throw new ArgumentException("certificate");
			}
			this.x509 = certificate;
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06003EC4 RID: 16068 RVA: 0x000E139D File Offset: 0x000DF59D
		// (set) Token: 0x06003EC5 RID: 16069 RVA: 0x000E13A5 File Offset: 0x000DF5A5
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
					throw new ArgumentNullException("value");
				}
				this.x509 = value;
			}
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x000E13BC File Offset: 0x000DF5BC
		public bool Check(Evidence evidence)
		{
			if (evidence == null)
			{
				return false;
			}
			IEnumerator hostEnumerator = evidence.GetHostEnumerator();
			while (hostEnumerator.MoveNext())
			{
				if (hostEnumerator.Current is Publisher && this.x509.Equals((hostEnumerator.Current as Publisher).Certificate))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x000E140C File Offset: 0x000DF60C
		public IMembershipCondition Copy()
		{
			return new PublisherMembershipCondition(this.x509);
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x000E141C File Offset: 0x000DF61C
		public override bool Equals(object o)
		{
			PublisherMembershipCondition publisherMembershipCondition = o as PublisherMembershipCondition;
			return publisherMembershipCondition != null && this.x509.Equals(publisherMembershipCondition.Certificate);
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x000E1446 File Offset: 0x000DF646
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003ECA RID: 16074 RVA: 0x000E1450 File Offset: 0x000DF650
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
			string text = e.Attribute("X509Certificate");
			if (text != null)
			{
				byte[] array = CryptoConvert.FromHex(text);
				this.x509 = new X509Certificate(array);
			}
		}

		// Token: 0x06003ECB RID: 16075 RVA: 0x000E1497 File Offset: 0x000DF697
		public override int GetHashCode()
		{
			return this.x509.GetHashCode();
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x000E14A4 File Offset: 0x000DF6A4
		public override string ToString()
		{
			return "Publisher - " + this.x509.GetPublicKeyString();
		}

		// Token: 0x06003ECD RID: 16077 RVA: 0x000E14BB File Offset: 0x000DF6BB
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003ECE RID: 16078 RVA: 0x000E14C4 File Offset: 0x000DF6C4
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = MembershipConditionHelper.Element(typeof(PublisherMembershipCondition), this.version);
			securityElement.AddAttribute("X509Certificate", this.x509.GetRawCertDataString());
			return securityElement;
		}

		// Token: 0x04001FFD RID: 8189
		private readonly int version = 1;

		// Token: 0x04001FFE RID: 8190
		private X509Certificate x509;
	}
}
