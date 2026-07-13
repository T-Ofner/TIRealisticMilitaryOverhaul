using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using Mono.Security.Cryptography;

namespace System.Security.Policy
{
	// Token: 0x02000559 RID: 1369
	[ComVisible(true)]
	[Serializable]
	public sealed class ApplicationTrust : EvidenceBase, ISecurityEncodable
	{
		// Token: 0x06003D8A RID: 15754 RVA: 0x000DD216 File Offset: 0x000DB416
		public ApplicationTrust()
		{
			this.fullTrustAssemblies = new List<StrongName>(0);
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x000DD22A File Offset: 0x000DB42A
		public ApplicationTrust(ApplicationIdentity applicationIdentity)
			: this()
		{
			if (applicationIdentity == null)
			{
				throw new ArgumentNullException("applicationIdentity");
			}
			this._appid = applicationIdentity;
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x000DD248 File Offset: 0x000DB448
		public ApplicationTrust(PermissionSet defaultGrantSet, IEnumerable<StrongName> fullTrustAssemblies)
		{
			if (defaultGrantSet == null)
			{
				throw new ArgumentNullException("defaultGrantSet");
			}
			this._defaultPolicy = new PolicyStatement(defaultGrantSet);
			if (fullTrustAssemblies == null)
			{
				throw new ArgumentNullException("fullTrustAssemblies");
			}
			this.fullTrustAssemblies = new List<StrongName>();
			foreach (StrongName strongName in fullTrustAssemblies)
			{
				if (strongName == null)
				{
					throw new ArgumentException("fullTrustAssemblies contains an assembly that does not have a StrongName");
				}
				this.fullTrustAssemblies.Add((StrongName)strongName.Copy());
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06003D8D RID: 15757 RVA: 0x000DD2E8 File Offset: 0x000DB4E8
		// (set) Token: 0x06003D8E RID: 15758 RVA: 0x000DD2F0 File Offset: 0x000DB4F0
		public ApplicationIdentity ApplicationIdentity
		{
			get
			{
				return this._appid;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ApplicationIdentity");
				}
				this._appid = value;
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06003D8F RID: 15759 RVA: 0x000DD307 File Offset: 0x000DB507
		// (set) Token: 0x06003D90 RID: 15760 RVA: 0x000DD323 File Offset: 0x000DB523
		public PolicyStatement DefaultGrantSet
		{
			get
			{
				if (this._defaultPolicy == null)
				{
					this._defaultPolicy = this.GetDefaultGrantSet();
				}
				return this._defaultPolicy;
			}
			set
			{
				this._defaultPolicy = value;
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06003D91 RID: 15761 RVA: 0x000DD32C File Offset: 0x000DB52C
		// (set) Token: 0x06003D92 RID: 15762 RVA: 0x000DD334 File Offset: 0x000DB534
		public object ExtraInfo
		{
			get
			{
				return this._xtranfo;
			}
			set
			{
				this._xtranfo = value;
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06003D93 RID: 15763 RVA: 0x000DD33D File Offset: 0x000DB53D
		// (set) Token: 0x06003D94 RID: 15764 RVA: 0x000DD345 File Offset: 0x000DB545
		public bool IsApplicationTrustedToRun
		{
			get
			{
				return this._trustrun;
			}
			set
			{
				this._trustrun = value;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06003D95 RID: 15765 RVA: 0x000DD34E File Offset: 0x000DB54E
		// (set) Token: 0x06003D96 RID: 15766 RVA: 0x000DD356 File Offset: 0x000DB556
		public bool Persist
		{
			get
			{
				return this._persist;
			}
			set
			{
				this._persist = value;
			}
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x000DD360 File Offset: 0x000DB560
		public void FromXml(SecurityElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.Tag != "ApplicationTrust")
			{
				throw new ArgumentException("element");
			}
			string text = element.Attribute("FullName");
			if (text != null)
			{
				this._appid = new ApplicationIdentity(text);
			}
			else
			{
				this._appid = null;
			}
			this._defaultPolicy = null;
			SecurityElement securityElement = element.SearchForChildByTag("DefaultGrant");
			if (securityElement != null)
			{
				for (int i = 0; i < securityElement.Children.Count; i++)
				{
					SecurityElement securityElement2 = securityElement.Children[i] as SecurityElement;
					if (securityElement2.Tag == "PolicyStatement")
					{
						this.DefaultGrantSet.FromXml(securityElement2, null);
						break;
					}
				}
			}
			if (!bool.TryParse(element.Attribute("TrustedToRun"), out this._trustrun))
			{
				this._trustrun = false;
			}
			if (!bool.TryParse(element.Attribute("Persist"), out this._persist))
			{
				this._persist = false;
			}
			this._xtranfo = null;
			SecurityElement securityElement3 = element.SearchForChildByTag("ExtraInfo");
			if (securityElement3 != null)
			{
				text = securityElement3.Attribute("Data");
				if (text != null)
				{
					using (MemoryStream memoryStream = new MemoryStream(CryptoConvert.FromHex(text)))
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						this._xtranfo = binaryFormatter.Deserialize(memoryStream);
					}
				}
			}
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x000DD4C4 File Offset: 0x000DB6C4
		public SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("ApplicationTrust");
			securityElement.AddAttribute("version", "1");
			if (this._appid != null)
			{
				securityElement.AddAttribute("FullName", this._appid.FullName);
			}
			if (this._trustrun)
			{
				securityElement.AddAttribute("TrustedToRun", "true");
			}
			if (this._persist)
			{
				securityElement.AddAttribute("Persist", "true");
			}
			SecurityElement securityElement2 = new SecurityElement("DefaultGrant");
			securityElement2.AddChild(this.DefaultGrantSet.ToXml());
			securityElement.AddChild(securityElement2);
			if (this._xtranfo != null)
			{
				byte[] array = null;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					new BinaryFormatter().Serialize(memoryStream, this._xtranfo);
					array = memoryStream.ToArray();
				}
				SecurityElement securityElement3 = new SecurityElement("ExtraInfo");
				securityElement3.AddAttribute("Data", CryptoConvert.ToHex(array));
				securityElement.AddChild(securityElement3);
			}
			return securityElement;
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06003D99 RID: 15769 RVA: 0x000DD5CC File Offset: 0x000DB7CC
		public IList<StrongName> FullTrustAssemblies
		{
			get
			{
				return this.fullTrustAssemblies;
			}
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x000DD5D4 File Offset: 0x000DB7D4
		private PolicyStatement GetDefaultGrantSet()
		{
			return new PolicyStatement(new PermissionSet(PermissionState.None));
		}

		// Token: 0x04001F9E RID: 8094
		private ApplicationIdentity _appid;

		// Token: 0x04001F9F RID: 8095
		private PolicyStatement _defaultPolicy;

		// Token: 0x04001FA0 RID: 8096
		private object _xtranfo;

		// Token: 0x04001FA1 RID: 8097
		private bool _trustrun;

		// Token: 0x04001FA2 RID: 8098
		private bool _persist;

		// Token: 0x04001FA3 RID: 8099
		private IList<StrongName> fullTrustAssemblies;
	}
}
