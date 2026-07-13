using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x02000228 RID: 552
	[ComVisible(true)]
	[Serializable]
	public sealed class OperatingSystem : ICloneable, ISerializable
	{
		// Token: 0x06001A53 RID: 6739 RVA: 0x0006395C File Offset: 0x00061B5C
		public OperatingSystem(PlatformID platform, Version version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this._platform = platform;
			this._version = version;
			if (platform == PlatformID.Win32NT && version.Revision != 0)
			{
				this._servicePack = "Service Pack " + (version.Revision >> 16);
			}
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000639C8 File Offset: 0x00061BC8
		private OperatingSystem(SerializationInfo information, StreamingContext context)
		{
			this._platform = (PlatformID)information.GetValue("_platform", typeof(PlatformID));
			this._version = (Version)information.GetValue("_version", typeof(Version));
			this._servicePack = information.GetString("_servicePack");
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x00063A37 File Offset: 0x00061C37
		public PlatformID Platform
		{
			get
			{
				return this._platform;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001A56 RID: 6742 RVA: 0x00063A3F File Offset: 0x00061C3F
		public Version Version
		{
			get
			{
				return this._version;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x00063A47 File Offset: 0x00061C47
		public string ServicePack
		{
			get
			{
				return this._servicePack;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x0003D958 File Offset: 0x0003BB58
		public string VersionString
		{
			get
			{
				return this.ToString();
			}
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x00063A4F File Offset: 0x00061C4F
		public object Clone()
		{
			return new OperatingSystem(this._platform, this._version);
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x00063A62 File Offset: 0x00061C62
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("_platform", this._platform);
			info.AddValue("_version", this._version);
			info.AddValue("_servicePack", this._servicePack);
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x00063A9C File Offset: 0x00061C9C
		public override string ToString()
		{
			int platform = (int)this._platform;
			string text;
			switch (platform)
			{
			case 0:
				text = "Microsoft Win32S";
				goto IL_0076;
			case 1:
				text = "Microsoft Windows 98";
				goto IL_0076;
			case 2:
				text = "Microsoft Windows NT";
				goto IL_0076;
			case 3:
				text = "Microsoft Windows CE";
				goto IL_0076;
			case 4:
				break;
			case 5:
				text = "XBox";
				goto IL_0076;
			case 6:
				text = "OSX";
				goto IL_0076;
			default:
				if (platform != 128)
				{
					text = Locale.GetText("<unknown>");
					goto IL_0076;
				}
				break;
			}
			text = "Unix";
			IL_0076:
			string text2 = "";
			if (this.ServicePack != string.Empty)
			{
				text2 = " " + this.ServicePack;
			}
			return text + " " + this._version.ToString() + text2;
		}

		// Token: 0x04000D11 RID: 3345
		private PlatformID _platform;

		// Token: 0x04000D12 RID: 3346
		private Version _version;

		// Token: 0x04000D13 RID: 3347
		private string _servicePack = string.Empty;
	}
}
