using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D0 RID: 2256
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class ComCompatibleVersionAttribute : Attribute
	{
		// Token: 0x06005539 RID: 21817 RVA: 0x00128CFF File Offset: 0x00126EFF
		public ComCompatibleVersionAttribute(int major, int minor, int build, int revision)
		{
			this._major = major;
			this._minor = minor;
			this._build = build;
			this._revision = revision;
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x0600553A RID: 21818 RVA: 0x00128D24 File Offset: 0x00126F24
		public int MajorVersion
		{
			get
			{
				return this._major;
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x0600553B RID: 21819 RVA: 0x00128D2C File Offset: 0x00126F2C
		public int MinorVersion
		{
			get
			{
				return this._minor;
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x0600553C RID: 21820 RVA: 0x00128D34 File Offset: 0x00126F34
		public int BuildNumber
		{
			get
			{
				return this._build;
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x0600553D RID: 21821 RVA: 0x00128D3C File Offset: 0x00126F3C
		public int RevisionNumber
		{
			get
			{
				return this._revision;
			}
		}

		// Token: 0x04002CB4 RID: 11444
		internal int _major;

		// Token: 0x04002CB5 RID: 11445
		internal int _minor;

		// Token: 0x04002CB6 RID: 11446
		internal int _build;

		// Token: 0x04002CB7 RID: 11447
		internal int _revision;
	}
}
