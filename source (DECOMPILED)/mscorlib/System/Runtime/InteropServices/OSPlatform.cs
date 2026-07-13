using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A0 RID: 2208
	public struct OSPlatform : IEquatable<OSPlatform>
	{
		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x060054C1 RID: 21697 RVA: 0x00128474 File Offset: 0x00126674
		public static OSPlatform Linux { get; } = new OSPlatform("LINUX");

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x060054C2 RID: 21698 RVA: 0x0012847B File Offset: 0x0012667B
		public static OSPlatform OSX { get; } = new OSPlatform("OSX");

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x060054C3 RID: 21699 RVA: 0x00128482 File Offset: 0x00126682
		public static OSPlatform Windows { get; } = new OSPlatform("WINDOWS");

		// Token: 0x060054C4 RID: 21700 RVA: 0x00128489 File Offset: 0x00126689
		private OSPlatform(string osPlatform)
		{
			if (osPlatform == null)
			{
				throw new ArgumentNullException("osPlatform");
			}
			if (osPlatform.Length == 0)
			{
				throw new ArgumentException("Value cannot be empty.", "osPlatform");
			}
			this._osPlatform = osPlatform;
		}

		// Token: 0x060054C5 RID: 21701 RVA: 0x001284B8 File Offset: 0x001266B8
		public static OSPlatform Create(string osPlatform)
		{
			return new OSPlatform(osPlatform);
		}

		// Token: 0x060054C6 RID: 21702 RVA: 0x001284C0 File Offset: 0x001266C0
		public bool Equals(OSPlatform other)
		{
			return this.Equals(other._osPlatform);
		}

		// Token: 0x060054C7 RID: 21703 RVA: 0x001284CE File Offset: 0x001266CE
		internal bool Equals(string other)
		{
			return string.Equals(this._osPlatform, other, StringComparison.Ordinal);
		}

		// Token: 0x060054C8 RID: 21704 RVA: 0x001284DD File Offset: 0x001266DD
		public override bool Equals(object obj)
		{
			return obj is OSPlatform && this.Equals((OSPlatform)obj);
		}

		// Token: 0x060054C9 RID: 21705 RVA: 0x001284F5 File Offset: 0x001266F5
		public override int GetHashCode()
		{
			if (this._osPlatform != null)
			{
				return this._osPlatform.GetHashCode();
			}
			return 0;
		}

		// Token: 0x060054CA RID: 21706 RVA: 0x0012850C File Offset: 0x0012670C
		public override string ToString()
		{
			return this._osPlatform ?? string.Empty;
		}

		// Token: 0x060054CB RID: 21707 RVA: 0x0012851D File Offset: 0x0012671D
		public static bool operator ==(OSPlatform left, OSPlatform right)
		{
			return left.Equals(right);
		}

		// Token: 0x060054CC RID: 21708 RVA: 0x00128527 File Offset: 0x00126727
		public static bool operator !=(OSPlatform left, OSPlatform right)
		{
			return !(left == right);
		}

		// Token: 0x04002BE8 RID: 11240
		private readonly string _osPlatform;
	}
}
