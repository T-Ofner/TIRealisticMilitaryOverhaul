using System;
using Unity;

namespace System.Security.Cryptography
{
	// Token: 0x02000640 RID: 1600
	public sealed class RSASignaturePadding : IEquatable<RSASignaturePadding>
	{
		// Token: 0x06004589 RID: 17801 RVA: 0x000F4CE9 File Offset: 0x000F2EE9
		private RSASignaturePadding(RSASignaturePaddingMode mode)
		{
			this._mode = mode;
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x000F4CF8 File Offset: 0x000F2EF8
		public static RSASignaturePadding Pkcs1
		{
			get
			{
				return RSASignaturePadding.s_pkcs1;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x0600458B RID: 17803 RVA: 0x000F4CFF File Offset: 0x000F2EFF
		public static RSASignaturePadding Pss
		{
			get
			{
				return RSASignaturePadding.s_pss;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600458C RID: 17804 RVA: 0x000F4D06 File Offset: 0x000F2F06
		public RSASignaturePaddingMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x0600458D RID: 17805 RVA: 0x000F4D10 File Offset: 0x000F2F10
		public override int GetHashCode()
		{
			return this._mode.GetHashCode();
		}

		// Token: 0x0600458E RID: 17806 RVA: 0x000F4D31 File Offset: 0x000F2F31
		public override bool Equals(object obj)
		{
			return this.Equals(obj as RSASignaturePadding);
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x000F4D3F File Offset: 0x000F2F3F
		public bool Equals(RSASignaturePadding other)
		{
			return other != null && this._mode == other._mode;
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x000F4D5A File Offset: 0x000F2F5A
		public static bool operator ==(RSASignaturePadding left, RSASignaturePadding right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x000F4D6B File Offset: 0x000F2F6B
		public static bool operator !=(RSASignaturePadding left, RSASignaturePadding right)
		{
			return !(left == right);
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x000F4D78 File Offset: 0x000F2F78
		public override string ToString()
		{
			return this._mode.ToString();
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal RSASignaturePadding()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040023C9 RID: 9161
		private static readonly RSASignaturePadding s_pkcs1 = new RSASignaturePadding(RSASignaturePaddingMode.Pkcs1);

		// Token: 0x040023CA RID: 9162
		private static readonly RSASignaturePadding s_pss = new RSASignaturePadding(RSASignaturePaddingMode.Pss);

		// Token: 0x040023CB RID: 9163
		private readonly RSASignaturePaddingMode _mode;
	}
}
