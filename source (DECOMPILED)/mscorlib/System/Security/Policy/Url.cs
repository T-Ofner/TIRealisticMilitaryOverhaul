using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Mono.Security;

namespace System.Security.Policy
{
	// Token: 0x02000581 RID: 1409
	[ComVisible(true)]
	[Serializable]
	public sealed class Url : EvidenceBase, IIdentityPermissionFactory, IBuiltInEvidence
	{
		// Token: 0x06003F1C RID: 16156 RVA: 0x000E20CC File Offset: 0x000E02CC
		public Url(string name)
			: this(name, false)
		{
		}

		// Token: 0x06003F1D RID: 16157 RVA: 0x000E20D6 File Offset: 0x000E02D6
		internal Url(string name, bool validated)
		{
			this.origin_url = (validated ? name : this.Prepare(name));
		}

		// Token: 0x06003F1E RID: 16158 RVA: 0x000E20F1 File Offset: 0x000E02F1
		public object Copy()
		{
			return new Url(this.origin_url, true);
		}

		// Token: 0x06003F1F RID: 16159 RVA: 0x000E20FF File Offset: 0x000E02FF
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new UrlIdentityPermission(this.origin_url);
		}

		// Token: 0x06003F20 RID: 16160 RVA: 0x000E210C File Offset: 0x000E030C
		public override bool Equals(object o)
		{
			Url url = o as Url;
			if (url == null)
			{
				return false;
			}
			string text = url.Value;
			string text2 = this.origin_url;
			if (text.IndexOf(Uri.SchemeDelimiter) < 0)
			{
				text = "file://" + text;
			}
			if (text2.IndexOf(Uri.SchemeDelimiter) < 0)
			{
				text2 = "file://" + text2;
			}
			return string.Compare(text, text2, true, CultureInfo.InvariantCulture) == 0;
		}

		// Token: 0x06003F21 RID: 16161 RVA: 0x000E2178 File Offset: 0x000E0378
		public override int GetHashCode()
		{
			string text = this.origin_url;
			if (text.IndexOf(Uri.SchemeDelimiter) < 0)
			{
				text = "file://" + text;
			}
			return text.GetHashCode();
		}

		// Token: 0x06003F22 RID: 16162 RVA: 0x000E21AC File Offset: 0x000E03AC
		public override string ToString()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.Url");
			securityElement.AddAttribute("version", "1");
			securityElement.AddChild(new SecurityElement("Url", this.origin_url));
			return securityElement.ToString();
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06003F23 RID: 16163 RVA: 0x000E21E3 File Offset: 0x000E03E3
		public string Value
		{
			get
			{
				return this.origin_url;
			}
		}

		// Token: 0x06003F24 RID: 16164 RVA: 0x000E21EB File Offset: 0x000E03EB
		int IBuiltInEvidence.GetRequiredSize(bool verbose)
		{
			return (verbose ? 3 : 1) + this.origin_url.Length;
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.InitFromBuffer(char[] buffer, int position)
		{
			return 0;
		}

		// Token: 0x06003F26 RID: 16166 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.OutputToBuffer(char[] buffer, int position, bool verbose)
		{
			return 0;
		}

		// Token: 0x06003F27 RID: 16167 RVA: 0x000E2200 File Offset: 0x000E0400
		private string Prepare(string url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("Url");
			}
			if (url == string.Empty)
			{
				throw new FormatException(Locale.GetText("Invalid (empty) Url"));
			}
			if (url.IndexOf(Uri.SchemeDelimiter) > 0)
			{
				if (url.StartsWith("file://"))
				{
					url = "file://" + url.Substring(7);
				}
				url = new Uri(url, false, false).ToString();
			}
			int num = url.Length - 1;
			if (url[num] == '/')
			{
				url = url.Substring(0, num);
			}
			return url;
		}

		// Token: 0x04002013 RID: 8211
		private string origin_url;
	}
}
