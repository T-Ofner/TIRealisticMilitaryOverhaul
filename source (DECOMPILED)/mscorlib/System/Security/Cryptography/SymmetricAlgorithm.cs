using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000691 RID: 1681
	[ComVisible(true)]
	public abstract class SymmetricAlgorithm : IDisposable
	{
		// Token: 0x060047F3 RID: 18419 RVA: 0x0010123E File Offset: 0x000FF43E
		protected SymmetricAlgorithm()
		{
			this.ModeValue = CipherMode.CBC;
			this.PaddingValue = PaddingMode.PKCS7;
		}

		// Token: 0x060047F4 RID: 18420 RVA: 0x00101254 File Offset: 0x000FF454
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060047F5 RID: 18421 RVA: 0x000F7EB2 File Offset: 0x000F60B2
		public void Clear()
		{
			((IDisposable)this).Dispose();
		}

		// Token: 0x060047F6 RID: 18422 RVA: 0x00101264 File Offset: 0x000FF464
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.KeyValue != null)
				{
					Array.Clear(this.KeyValue, 0, this.KeyValue.Length);
					this.KeyValue = null;
				}
				if (this.IVValue != null)
				{
					Array.Clear(this.IVValue, 0, this.IVValue.Length);
					this.IVValue = null;
				}
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x060047F7 RID: 18423 RVA: 0x001012BA File Offset: 0x000FF4BA
		// (set) Token: 0x060047F8 RID: 18424 RVA: 0x001012C4 File Offset: 0x000FF4C4
		public virtual int BlockSize
		{
			get
			{
				return this.BlockSizeValue;
			}
			set
			{
				for (int i = 0; i < this.LegalBlockSizesValue.Length; i++)
				{
					if (this.LegalBlockSizesValue[i].SkipSize == 0)
					{
						if (this.LegalBlockSizesValue[i].MinSize == value)
						{
							this.BlockSizeValue = value;
							this.IVValue = null;
							return;
						}
					}
					else
					{
						for (int j = this.LegalBlockSizesValue[i].MinSize; j <= this.LegalBlockSizesValue[i].MaxSize; j += this.LegalBlockSizesValue[i].SkipSize)
						{
							if (j == value)
							{
								if (this.BlockSizeValue != value)
								{
									this.BlockSizeValue = value;
									this.IVValue = null;
								}
								return;
							}
						}
					}
				}
				throw new CryptographicException(Environment.GetResourceString("Specified block size is not valid for this algorithm."));
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x060047F9 RID: 18425 RVA: 0x00101370 File Offset: 0x000FF570
		// (set) Token: 0x060047FA RID: 18426 RVA: 0x00101378 File Offset: 0x000FF578
		public virtual int FeedbackSize
		{
			get
			{
				return this.FeedbackSizeValue;
			}
			set
			{
				if (value <= 0 || value > this.BlockSizeValue || value % 8 != 0)
				{
					throw new CryptographicException(Environment.GetResourceString("Specified feedback size is invalid."));
				}
				this.FeedbackSizeValue = value;
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x060047FB RID: 18427 RVA: 0x001013A3 File Offset: 0x000FF5A3
		// (set) Token: 0x060047FC RID: 18428 RVA: 0x001013C3 File Offset: 0x000FF5C3
		public virtual byte[] IV
		{
			get
			{
				if (this.IVValue == null)
				{
					this.GenerateIV();
				}
				return (byte[])this.IVValue.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length != this.BlockSizeValue / 8)
				{
					throw new CryptographicException(Environment.GetResourceString("Specified initialization vector (IV) does not match the block size for this algorithm."));
				}
				this.IVValue = (byte[])value.Clone();
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x060047FD RID: 18429 RVA: 0x00015E72 File Offset: 0x00014072
		// (set) Token: 0x060047FE RID: 18430 RVA: 0x00101404 File Offset: 0x000FF604
		public virtual byte[] Key
		{
			get
			{
				if (this.KeyValue == null)
				{
					this.GenerateKey();
				}
				return (byte[])this.KeyValue.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!this.ValidKeySize(value.Length * 8))
				{
					throw new CryptographicException(Environment.GetResourceString("Specified key is not a valid size for this algorithm."));
				}
				this.KeyValue = (byte[])value.Clone();
				this.KeySizeValue = value.Length * 8;
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x060047FF RID: 18431 RVA: 0x00101458 File Offset: 0x000FF658
		public virtual KeySizes[] LegalBlockSizes
		{
			get
			{
				return (KeySizes[])this.LegalBlockSizesValue.Clone();
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06004800 RID: 18432 RVA: 0x0010146A File Offset: 0x000FF66A
		public virtual KeySizes[] LegalKeySizes
		{
			get
			{
				return (KeySizes[])this.LegalKeySizesValue.Clone();
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06004801 RID: 18433 RVA: 0x000F9416 File Offset: 0x000F7616
		// (set) Token: 0x06004802 RID: 18434 RVA: 0x0010147C File Offset: 0x000FF67C
		public virtual int KeySize
		{
			get
			{
				return this.KeySizeValue;
			}
			set
			{
				if (!this.ValidKeySize(value))
				{
					throw new CryptographicException(Environment.GetResourceString("Specified key is not a valid size for this algorithm."));
				}
				this.KeySizeValue = value;
				this.KeyValue = null;
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06004803 RID: 18435 RVA: 0x001014A5 File Offset: 0x000FF6A5
		// (set) Token: 0x06004804 RID: 18436 RVA: 0x001014AD File Offset: 0x000FF6AD
		public virtual CipherMode Mode
		{
			get
			{
				return this.ModeValue;
			}
			set
			{
				if (value < CipherMode.CBC || CipherMode.CFB < value)
				{
					throw new CryptographicException(Environment.GetResourceString("Specified cipher mode is not valid for this algorithm."));
				}
				this.ModeValue = value;
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06004805 RID: 18437 RVA: 0x001014CE File Offset: 0x000FF6CE
		// (set) Token: 0x06004806 RID: 18438 RVA: 0x001014D6 File Offset: 0x000FF6D6
		public virtual PaddingMode Padding
		{
			get
			{
				return this.PaddingValue;
			}
			set
			{
				if (value < PaddingMode.None || PaddingMode.ISO10126 < value)
				{
					throw new CryptographicException(Environment.GetResourceString("Specified padding mode is not valid for this algorithm."));
				}
				this.PaddingValue = value;
			}
		}

		// Token: 0x06004807 RID: 18439 RVA: 0x001014F8 File Offset: 0x000FF6F8
		public bool ValidKeySize(int bitLength)
		{
			KeySizes[] legalKeySizes = this.LegalKeySizes;
			if (legalKeySizes == null)
			{
				return false;
			}
			for (int i = 0; i < legalKeySizes.Length; i++)
			{
				if (legalKeySizes[i].SkipSize == 0)
				{
					if (legalKeySizes[i].MinSize == bitLength)
					{
						return true;
					}
				}
				else
				{
					for (int j = legalKeySizes[i].MinSize; j <= legalKeySizes[i].MaxSize; j += legalKeySizes[i].SkipSize)
					{
						if (j == bitLength)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06004808 RID: 18440 RVA: 0x0010155E File Offset: 0x000FF75E
		public static SymmetricAlgorithm Create()
		{
			return SymmetricAlgorithm.Create("System.Security.Cryptography.SymmetricAlgorithm");
		}

		// Token: 0x06004809 RID: 18441 RVA: 0x0010156A File Offset: 0x000FF76A
		public static SymmetricAlgorithm Create(string algName)
		{
			return (SymmetricAlgorithm)CryptoConfig.CreateFromName(algName);
		}

		// Token: 0x0600480A RID: 18442 RVA: 0x00101577 File Offset: 0x000FF777
		public virtual ICryptoTransform CreateEncryptor()
		{
			return this.CreateEncryptor(this.Key, this.IV);
		}

		// Token: 0x0600480B RID: 18443
		public abstract ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV);

		// Token: 0x0600480C RID: 18444 RVA: 0x0010158B File Offset: 0x000FF78B
		public virtual ICryptoTransform CreateDecryptor()
		{
			return this.CreateDecryptor(this.Key, this.IV);
		}

		// Token: 0x0600480D RID: 18445
		public abstract ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV);

		// Token: 0x0600480E RID: 18446
		public abstract void GenerateKey();

		// Token: 0x0600480F RID: 18447
		public abstract void GenerateIV();

		// Token: 0x040024CC RID: 9420
		protected int BlockSizeValue;

		// Token: 0x040024CD RID: 9421
		protected int FeedbackSizeValue;

		// Token: 0x040024CE RID: 9422
		protected byte[] IVValue;

		// Token: 0x040024CF RID: 9423
		protected byte[] KeyValue;

		// Token: 0x040024D0 RID: 9424
		protected KeySizes[] LegalBlockSizesValue;

		// Token: 0x040024D1 RID: 9425
		protected KeySizes[] LegalKeySizesValue;

		// Token: 0x040024D2 RID: 9426
		protected int KeySizeValue;

		// Token: 0x040024D3 RID: 9427
		protected CipherMode ModeValue;

		// Token: 0x040024D4 RID: 9428
		protected PaddingMode PaddingValue;
	}
}
