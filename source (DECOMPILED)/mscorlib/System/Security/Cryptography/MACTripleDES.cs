using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200066B RID: 1643
	[ComVisible(true)]
	public class MACTripleDES : KeyedHashAlgorithm
	{
		// Token: 0x06004699 RID: 18073 RVA: 0x000F879C File Offset: 0x000F699C
		public MACTripleDES()
		{
			this.KeyValue = new byte[24];
			Utils.StaticRandomNumberGenerator.GetBytes(this.KeyValue);
			this.des = TripleDES.Create();
			this.HashSizeValue = this.des.BlockSize;
			this.m_bytesPerBlock = this.des.BlockSize / 8;
			this.des.IV = new byte[this.m_bytesPerBlock];
			this.des.Padding = PaddingMode.Zeros;
			this.m_encryptor = null;
		}

		// Token: 0x0600469A RID: 18074 RVA: 0x000F8824 File Offset: 0x000F6A24
		public MACTripleDES(byte[] rgbKey)
			: this("System.Security.Cryptography.TripleDES", rgbKey)
		{
		}

		// Token: 0x0600469B RID: 18075 RVA: 0x000F8834 File Offset: 0x000F6A34
		public MACTripleDES(string strTripleDES, byte[] rgbKey)
		{
			if (rgbKey == null)
			{
				throw new ArgumentNullException("rgbKey");
			}
			if (strTripleDES == null)
			{
				this.des = TripleDES.Create();
			}
			else
			{
				this.des = TripleDES.Create(strTripleDES);
			}
			this.HashSizeValue = this.des.BlockSize;
			this.KeyValue = (byte[])rgbKey.Clone();
			this.m_bytesPerBlock = this.des.BlockSize / 8;
			this.des.IV = new byte[this.m_bytesPerBlock];
			this.des.Padding = PaddingMode.Zeros;
			this.m_encryptor = null;
		}

		// Token: 0x0600469C RID: 18076 RVA: 0x000F88CF File Offset: 0x000F6ACF
		public override void Initialize()
		{
			this.m_encryptor = null;
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x0600469D RID: 18077 RVA: 0x000F88D8 File Offset: 0x000F6AD8
		// (set) Token: 0x0600469E RID: 18078 RVA: 0x000F88E5 File Offset: 0x000F6AE5
		[ComVisible(false)]
		public PaddingMode Padding
		{
			get
			{
				return this.des.Padding;
			}
			set
			{
				if (value < PaddingMode.None || PaddingMode.ISO10126 < value)
				{
					throw new CryptographicException(Environment.GetResourceString("Specified padding mode is not valid for this algorithm."));
				}
				this.des.Padding = value;
			}
		}

		// Token: 0x0600469F RID: 18079 RVA: 0x000F890C File Offset: 0x000F6B0C
		protected override void HashCore(byte[] rgbData, int ibStart, int cbSize)
		{
			if (this.m_encryptor == null)
			{
				this.des.Key = this.Key;
				this.m_encryptor = this.des.CreateEncryptor();
				this._ts = new TailStream(this.des.BlockSize / 8);
				this._cs = new CryptoStream(this._ts, this.m_encryptor, CryptoStreamMode.Write);
			}
			this._cs.Write(rgbData, ibStart, cbSize);
		}

		// Token: 0x060046A0 RID: 18080 RVA: 0x000F8984 File Offset: 0x000F6B84
		protected override byte[] HashFinal()
		{
			if (this.m_encryptor == null)
			{
				this.des.Key = this.Key;
				this.m_encryptor = this.des.CreateEncryptor();
				this._ts = new TailStream(this.des.BlockSize / 8);
				this._cs = new CryptoStream(this._ts, this.m_encryptor, CryptoStreamMode.Write);
			}
			this._cs.FlushFinalBlock();
			return this._ts.Buffer;
		}

		// Token: 0x060046A1 RID: 18081 RVA: 0x000F8A04 File Offset: 0x000F6C04
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.des != null)
				{
					this.des.Clear();
				}
				if (this.m_encryptor != null)
				{
					this.m_encryptor.Dispose();
				}
				if (this._cs != null)
				{
					this._cs.Clear();
				}
				if (this._ts != null)
				{
					this._ts.Clear();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x04002453 RID: 9299
		private ICryptoTransform m_encryptor;

		// Token: 0x04002454 RID: 9300
		private CryptoStream _cs;

		// Token: 0x04002455 RID: 9301
		private TailStream _ts;

		// Token: 0x04002456 RID: 9302
		private const int m_bitsPerByte = 8;

		// Token: 0x04002457 RID: 9303
		private int m_bytesPerBlock;

		// Token: 0x04002458 RID: 9304
		private TripleDES des;
	}
}
