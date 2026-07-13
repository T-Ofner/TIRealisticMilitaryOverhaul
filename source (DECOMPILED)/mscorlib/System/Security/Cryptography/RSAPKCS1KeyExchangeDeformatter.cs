using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000680 RID: 1664
	[ComVisible(true)]
	public class RSAPKCS1KeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
	{
		// Token: 0x06004784 RID: 18308 RVA: 0x000FECD0 File Offset: 0x000FCED0
		public RSAPKCS1KeyExchangeDeformatter()
		{
		}

		// Token: 0x06004785 RID: 18309 RVA: 0x000FEF40 File Offset: 0x000FD140
		public RSAPKCS1KeyExchangeDeformatter(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06004786 RID: 18310 RVA: 0x000FEF62 File Offset: 0x000FD162
		// (set) Token: 0x06004787 RID: 18311 RVA: 0x000FEF6A File Offset: 0x000FD16A
		public RandomNumberGenerator RNG
		{
			get
			{
				return this.RngValue;
			}
			set
			{
				this.RngValue = value;
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06004788 RID: 18312 RVA: 0x0000A42E File Offset: 0x0000862E
		// (set) Token: 0x06004789 RID: 18313 RVA: 0x00002194 File Offset: 0x00000394
		public override string Parameters
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x0600478A RID: 18314 RVA: 0x000FEF74 File Offset: 0x000FD174
		public override byte[] DecryptKeyExchange(byte[] rgbIn)
		{
			if (this._rsaKey == null)
			{
				throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("No asymmetric key object has been associated with this formatter object."));
			}
			byte[] array;
			if (this.OverridesDecrypt)
			{
				array = this._rsaKey.Decrypt(rgbIn, RSAEncryptionPadding.Pkcs1);
			}
			else
			{
				byte[] array2 = this._rsaKey.DecryptValue(rgbIn);
				int num = 2;
				while (num < array2.Length && array2[num] != 0)
				{
					num++;
				}
				if (num >= array2.Length)
				{
					throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("Error occurred while decoding PKCS1 padding."));
				}
				num++;
				array = new byte[array2.Length - num];
				Buffer.InternalBlockCopy(array2, num, array, 0, array.Length);
			}
			return array;
		}

		// Token: 0x0600478B RID: 18315 RVA: 0x000FF008 File Offset: 0x000FD208
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
			this._rsaOverridesDecrypt = null;
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x0600478C RID: 18316 RVA: 0x000FF030 File Offset: 0x000FD230
		private bool OverridesDecrypt
		{
			get
			{
				if (this._rsaOverridesDecrypt == null)
				{
					this._rsaOverridesDecrypt = new bool?(Utils.DoesRsaKeyOverride(this._rsaKey, "Decrypt", new Type[]
					{
						typeof(byte[]),
						typeof(RSAEncryptionPadding)
					}));
				}
				return this._rsaOverridesDecrypt.Value;
			}
		}

		// Token: 0x040024AE RID: 9390
		private RSA _rsaKey;

		// Token: 0x040024AF RID: 9391
		private bool? _rsaOverridesDecrypt;

		// Token: 0x040024B0 RID: 9392
		private RandomNumberGenerator RngValue;
	}
}
