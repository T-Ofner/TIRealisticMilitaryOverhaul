using System;
using Unity;

namespace System.Security.Cryptography
{
	// Token: 0x0200063E RID: 1598
	public sealed class RSAEncryptionPadding : IEquatable<RSAEncryptionPadding>
	{
		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06004577 RID: 17783 RVA: 0x000F4B71 File Offset: 0x000F2D71
		public static RSAEncryptionPadding Pkcs1
		{
			get
			{
				return RSAEncryptionPadding.s_pkcs1;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06004578 RID: 17784 RVA: 0x000F4B78 File Offset: 0x000F2D78
		public static RSAEncryptionPadding OaepSHA1
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA1;
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06004579 RID: 17785 RVA: 0x000F4B7F File Offset: 0x000F2D7F
		public static RSAEncryptionPadding OaepSHA256
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA256;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x0600457A RID: 17786 RVA: 0x000F4B86 File Offset: 0x000F2D86
		public static RSAEncryptionPadding OaepSHA384
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA384;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x0600457B RID: 17787 RVA: 0x000F4B8D File Offset: 0x000F2D8D
		public static RSAEncryptionPadding OaepSHA512
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA512;
			}
		}

		// Token: 0x0600457C RID: 17788 RVA: 0x000F4B94 File Offset: 0x000F2D94
		private RSAEncryptionPadding(RSAEncryptionPaddingMode mode, HashAlgorithmName oaepHashAlgorithm)
		{
			this._mode = mode;
			this._oaepHashAlgorithm = oaepHashAlgorithm;
		}

		// Token: 0x0600457D RID: 17789 RVA: 0x000F4BAA File Offset: 0x000F2DAA
		public static RSAEncryptionPadding CreateOaep(HashAlgorithmName hashAlgorithm)
		{
			if (string.IsNullOrEmpty(hashAlgorithm.Name))
			{
				throw new ArgumentException(Environment.GetResourceString("The hash algorithm name cannot be null or empty."), "hashAlgorithm");
			}
			return new RSAEncryptionPadding(RSAEncryptionPaddingMode.Oaep, hashAlgorithm);
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x0600457E RID: 17790 RVA: 0x000F4BD6 File Offset: 0x000F2DD6
		public RSAEncryptionPaddingMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x0600457F RID: 17791 RVA: 0x000F4BDE File Offset: 0x000F2DDE
		public HashAlgorithmName OaepHashAlgorithm
		{
			get
			{
				return this._oaepHashAlgorithm;
			}
		}

		// Token: 0x06004580 RID: 17792 RVA: 0x000F4BE6 File Offset: 0x000F2DE6
		public override int GetHashCode()
		{
			return RSAEncryptionPadding.CombineHashCodes(this._mode.GetHashCode(), this._oaepHashAlgorithm.GetHashCode());
		}

		// Token: 0x06004581 RID: 17793 RVA: 0x000224D3 File Offset: 0x000206D3
		private static int CombineHashCodes(int h1, int h2)
		{
			return ((h1 << 5) + h1) ^ h2;
		}

		// Token: 0x06004582 RID: 17794 RVA: 0x000F4C0F File Offset: 0x000F2E0F
		public override bool Equals(object obj)
		{
			return this.Equals(obj as RSAEncryptionPadding);
		}

		// Token: 0x06004583 RID: 17795 RVA: 0x000F4C1D File Offset: 0x000F2E1D
		public bool Equals(RSAEncryptionPadding other)
		{
			return other != null && this._mode == other._mode && this._oaepHashAlgorithm == other._oaepHashAlgorithm;
		}

		// Token: 0x06004584 RID: 17796 RVA: 0x000F4C49 File Offset: 0x000F2E49
		public static bool operator ==(RSAEncryptionPadding left, RSAEncryptionPadding right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x06004585 RID: 17797 RVA: 0x000F4C5A File Offset: 0x000F2E5A
		public static bool operator !=(RSAEncryptionPadding left, RSAEncryptionPadding right)
		{
			return !(left == right);
		}

		// Token: 0x06004586 RID: 17798 RVA: 0x000F4C66 File Offset: 0x000F2E66
		public override string ToString()
		{
			return this._mode.ToString() + this._oaepHashAlgorithm.Name;
		}

		// Token: 0x06004588 RID: 17800 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal RSAEncryptionPadding()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040023BF RID: 9151
		private static readonly RSAEncryptionPadding s_pkcs1 = new RSAEncryptionPadding(RSAEncryptionPaddingMode.Pkcs1, default(HashAlgorithmName));

		// Token: 0x040023C0 RID: 9152
		private static readonly RSAEncryptionPadding s_oaepSHA1 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA1);

		// Token: 0x040023C1 RID: 9153
		private static readonly RSAEncryptionPadding s_oaepSHA256 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA256);

		// Token: 0x040023C2 RID: 9154
		private static readonly RSAEncryptionPadding s_oaepSHA384 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA384);

		// Token: 0x040023C3 RID: 9155
		private static readonly RSAEncryptionPadding s_oaepSHA512 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA512);

		// Token: 0x040023C4 RID: 9156
		private RSAEncryptionPaddingMode _mode;

		// Token: 0x040023C5 RID: 9157
		private HashAlgorithmName _oaepHashAlgorithm;
	}
}
