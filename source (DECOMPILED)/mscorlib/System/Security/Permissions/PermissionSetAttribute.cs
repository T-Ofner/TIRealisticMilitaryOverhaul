using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using Mono.Security.Cryptography;
using Mono.Xml;

namespace System.Security.Permissions
{
	// Token: 0x020005A2 RID: 1442
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class PermissionSetAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06004043 RID: 16451 RVA: 0x000E3028 File Offset: 0x000E1228
		public PermissionSetAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06004044 RID: 16452 RVA: 0x000E508C File Offset: 0x000E328C
		// (set) Token: 0x06004045 RID: 16453 RVA: 0x000E5094 File Offset: 0x000E3294
		public string File
		{
			get
			{
				return this.file;
			}
			set
			{
				this.file = value;
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06004046 RID: 16454 RVA: 0x000E509D File Offset: 0x000E329D
		// (set) Token: 0x06004047 RID: 16455 RVA: 0x000E50A5 File Offset: 0x000E32A5
		public string Hex
		{
			get
			{
				return this.hex;
			}
			set
			{
				this.hex = value;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06004048 RID: 16456 RVA: 0x000E50AE File Offset: 0x000E32AE
		// (set) Token: 0x06004049 RID: 16457 RVA: 0x000E50B6 File Offset: 0x000E32B6
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x0600404A RID: 16458 RVA: 0x000E50BF File Offset: 0x000E32BF
		// (set) Token: 0x0600404B RID: 16459 RVA: 0x000E50C7 File Offset: 0x000E32C7
		public bool UnicodeEncoded
		{
			get
			{
				return this.isUnicodeEncoded;
			}
			set
			{
				this.isUnicodeEncoded = value;
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x0600404C RID: 16460 RVA: 0x000E50D0 File Offset: 0x000E32D0
		// (set) Token: 0x0600404D RID: 16461 RVA: 0x000E50D8 File Offset: 0x000E32D8
		public string XML
		{
			get
			{
				return this.xml;
			}
			set
			{
				this.xml = value;
			}
		}

		// Token: 0x0600404E RID: 16462 RVA: 0x0000A42E File Offset: 0x0000862E
		public override IPermission CreatePermission()
		{
			return null;
		}

		// Token: 0x0600404F RID: 16463 RVA: 0x000E50E4 File Offset: 0x000E32E4
		private PermissionSet CreateFromXml(string xml)
		{
			SecurityParser securityParser = new SecurityParser();
			try
			{
				securityParser.LoadXml(xml);
			}
			catch (SmallXmlParserException ex)
			{
				throw new XmlSyntaxException(ex.Line, ex.ToString());
			}
			SecurityElement securityElement = securityParser.ToXml();
			string text = securityElement.Attribute("class");
			if (text == null)
			{
				return null;
			}
			PermissionState permissionState = PermissionState.None;
			if (CodeAccessPermission.IsUnrestricted(securityElement))
			{
				permissionState = PermissionState.Unrestricted;
			}
			if (text.EndsWith("NamedPermissionSet"))
			{
				NamedPermissionSet namedPermissionSet = new NamedPermissionSet(securityElement.Attribute("Name"), permissionState);
				namedPermissionSet.FromXml(securityElement);
				return namedPermissionSet;
			}
			if (text.EndsWith("PermissionSet"))
			{
				PermissionSet permissionSet = new PermissionSet(permissionState);
				permissionSet.FromXml(securityElement);
				return permissionSet;
			}
			return null;
		}

		// Token: 0x06004050 RID: 16464 RVA: 0x000E518C File Offset: 0x000E338C
		public PermissionSet CreatePermissionSet()
		{
			PermissionSet permissionSet = null;
			if (base.Unrestricted)
			{
				permissionSet = new PermissionSet(PermissionState.Unrestricted);
			}
			else
			{
				permissionSet = new PermissionSet(PermissionState.None);
				if (this.name != null)
				{
					return PolicyLevel.CreateAppDomainLevel().GetNamedPermissionSet(this.name);
				}
				if (this.file != null)
				{
					Encoding encoding = (this.isUnicodeEncoded ? Encoding.Unicode : Encoding.ASCII);
					using (StreamReader streamReader = new StreamReader(this.file, encoding))
					{
						return this.CreateFromXml(streamReader.ReadToEnd());
					}
				}
				if (this.xml != null)
				{
					permissionSet = this.CreateFromXml(this.xml);
				}
				else if (this.hex != null)
				{
					Encoding ascii = Encoding.ASCII;
					byte[] array = CryptoConvert.FromHex(this.hex);
					permissionSet = this.CreateFromXml(ascii.GetString(array, 0, array.Length));
				}
			}
			return permissionSet;
		}

		// Token: 0x0400209B RID: 8347
		private string file;

		// Token: 0x0400209C RID: 8348
		private string name;

		// Token: 0x0400209D RID: 8349
		private bool isUnicodeEncoded;

		// Token: 0x0400209E RID: 8350
		private string xml;

		// Token: 0x0400209F RID: 8351
		private string hex;
	}
}
