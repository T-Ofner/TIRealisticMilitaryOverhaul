using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Mono.Security;

namespace System.Security.Policy
{
	// Token: 0x02000583 RID: 1411
	[ComVisible(true)]
	[Serializable]
	public sealed class Zone : EvidenceBase, IIdentityPermissionFactory, IBuiltInEvidence
	{
		// Token: 0x06003F36 RID: 16182 RVA: 0x000E251C File Offset: 0x000E071C
		public Zone(SecurityZone zone)
		{
			if (!Enum.IsDefined(typeof(SecurityZone), zone))
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid zone {0}."), zone), "zone");
			}
			this.zone = zone;
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06003F37 RID: 16183 RVA: 0x000E256D File Offset: 0x000E076D
		public SecurityZone SecurityZone
		{
			get
			{
				return this.zone;
			}
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x000E2575 File Offset: 0x000E0775
		public object Copy()
		{
			return new Zone(this.zone);
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x000E2582 File Offset: 0x000E0782
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new ZoneIdentityPermission(this.zone);
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x000E2590 File Offset: 0x000E0790
		[MonoTODO("Not user configurable yet")]
		public static Zone CreateFromUrl(string url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			SecurityZone securityZone = SecurityZone.NoZone;
			if (url.Length == 0)
			{
				return new Zone(securityZone);
			}
			Uri uri = null;
			try
			{
				uri = new Uri(url);
			}
			catch
			{
				return new Zone(securityZone);
			}
			if (securityZone == SecurityZone.NoZone)
			{
				if (uri.IsFile)
				{
					if (File.Exists(uri.LocalPath))
					{
						securityZone = SecurityZone.MyComputer;
					}
					else if (string.Compare("FILE://", 0, url, 0, 7, true, CultureInfo.InvariantCulture) == 0)
					{
						securityZone = SecurityZone.Intranet;
					}
					else
					{
						securityZone = SecurityZone.Internet;
					}
				}
				else if (uri.IsLoopback)
				{
					securityZone = SecurityZone.Intranet;
				}
				else
				{
					securityZone = SecurityZone.Internet;
				}
			}
			return new Zone(securityZone);
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x000E2634 File Offset: 0x000E0834
		public override bool Equals(object o)
		{
			Zone zone = o as Zone;
			return zone != null && zone.zone == this.zone;
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x000E256D File Offset: 0x000E076D
		public override int GetHashCode()
		{
			return (int)this.zone;
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x000E265C File Offset: 0x000E085C
		public override string ToString()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.Zone");
			securityElement.AddAttribute("version", "1");
			securityElement.AddChild(new SecurityElement("Zone", this.zone.ToString()));
			return securityElement.ToString();
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x00028538 File Offset: 0x00026738
		int IBuiltInEvidence.GetRequiredSize(bool verbose)
		{
			return 3;
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x000E26A9 File Offset: 0x000E08A9
		int IBuiltInEvidence.InitFromBuffer(char[] buffer, int position)
		{
			char c = buffer[position++];
			char c2 = buffer[position++];
			return position;
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x000E26BE File Offset: 0x000E08BE
		int IBuiltInEvidence.OutputToBuffer(char[] buffer, int position, bool verbose)
		{
			buffer[position++] = '\u0003';
			buffer[position++] = (char)(this.zone >> 16);
			buffer[position++] = (char)(this.zone & (SecurityZone)65535);
			return position;
		}

		// Token: 0x04002017 RID: 8215
		private SecurityZone zone;
	}
}
