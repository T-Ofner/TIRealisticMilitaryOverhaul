using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using Mono.Security;

namespace System.Security.Policy
{
	// Token: 0x02000582 RID: 1410
	[ComVisible(true)]
	[Serializable]
	public sealed class UrlMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IConstantMembershipCondition
	{
		// Token: 0x06003F28 RID: 16168 RVA: 0x000E2294 File Offset: 0x000E0494
		public UrlMembershipCondition(string url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			this.CheckUrl(url);
			this.userUrl = url;
			this.url = new Url(url);
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x000E22CB File Offset: 0x000E04CB
		internal UrlMembershipCondition(Url url, string userUrl)
		{
			this.url = (Url)url.Copy();
			this.userUrl = userUrl;
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06003F2A RID: 16170 RVA: 0x000E22F2 File Offset: 0x000E04F2
		// (set) Token: 0x06003F2B RID: 16171 RVA: 0x000E2313 File Offset: 0x000E0513
		public string Url
		{
			get
			{
				if (this.userUrl == null)
				{
					this.userUrl = this.url.Value;
				}
				return this.userUrl;
			}
			set
			{
				this.url = new Url(value);
			}
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x000E2324 File Offset: 0x000E0524
		public bool Check(Evidence evidence)
		{
			if (evidence == null)
			{
				return false;
			}
			string value = this.url.Value;
			int num = value.LastIndexOf("*");
			if (num == -1)
			{
				num = value.Length;
			}
			IEnumerator hostEnumerator = evidence.GetHostEnumerator();
			while (hostEnumerator.MoveNext())
			{
				if (hostEnumerator.Current is Url && string.Compare(value, 0, (hostEnumerator.Current as Url).Value, 0, num, true, CultureInfo.InvariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x000E239B File Offset: 0x000E059B
		public IMembershipCondition Copy()
		{
			return new UrlMembershipCondition(this.url, this.userUrl);
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x000E23B0 File Offset: 0x000E05B0
		public override bool Equals(object o)
		{
			UrlMembershipCondition urlMembershipCondition = o as UrlMembershipCondition;
			if (o == null)
			{
				return false;
			}
			string value = this.url.Value;
			int num = value.Length;
			if (value[num - 1] == '*')
			{
				num--;
				if (value[num - 1] == '/')
				{
					num--;
				}
			}
			return string.Compare(value, 0, urlMembershipCondition.Url, 0, num, true, CultureInfo.InvariantCulture) == 0;
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x000E2416 File Offset: 0x000E0616
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003F30 RID: 16176 RVA: 0x000E2420 File Offset: 0x000E0620
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
			string text = e.Attribute("Url");
			if (text != null)
			{
				this.CheckUrl(text);
				this.url = new Url(text);
			}
			else
			{
				this.url = null;
			}
			this.userUrl = text;
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x000E2477 File Offset: 0x000E0677
		public override int GetHashCode()
		{
			return this.url.GetHashCode();
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x000E2484 File Offset: 0x000E0684
		public override string ToString()
		{
			return "Url - " + this.Url;
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x000E2496 File Offset: 0x000E0696
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x000E249F File Offset: 0x000E069F
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = MembershipConditionHelper.Element(typeof(UrlMembershipCondition), this.version);
			securityElement.AddAttribute("Url", this.userUrl);
			return securityElement;
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x000E24C8 File Offset: 0x000E06C8
		internal void CheckUrl(string url)
		{
			if (new Uri((url.IndexOf(Uri.SchemeDelimiter) < 0) ? ("file://" + url) : url, false, false).Host.IndexOf('*') >= 1)
			{
				throw new ArgumentException(Locale.GetText("Invalid * character in url"), "name");
			}
		}

		// Token: 0x04002014 RID: 8212
		private readonly int version = 1;

		// Token: 0x04002015 RID: 8213
		private Url url;

		// Token: 0x04002016 RID: 8214
		private string userUrl;
	}
}
