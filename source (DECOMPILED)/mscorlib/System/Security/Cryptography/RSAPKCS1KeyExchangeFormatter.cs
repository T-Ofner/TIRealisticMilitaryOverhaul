using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000681 RID: 1665
	[ComVisible(true)]
	public class RSAPKCS1KeyExchangeFormatter : AsymmetricKeyExchangeFormatter
	{
		// Token: 0x0600478D RID: 18317 RVA: 0x000FEDDC File Offset: 0x000FCFDC
		public RSAPKCS1KeyExchangeFormatter()
		{
		}

		// Token: 0x0600478E RID: 18318 RVA: 0x000FF090 File Offset: 0x000FD290
		public RSAPKCS1KeyExchangeFormatter(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x0600478F RID: 18319 RVA: 0x000FF0B2 File Offset: 0x000FD2B2
		public override string Parameters
		{
			get
			{
				return "<enc:KeyEncryptionMethod enc:Algorithm=\"http://www.microsoft.com/xml/security/algorithm/PKCS1-v1.5-KeyEx\" xmlns:enc=\"http://www.microsoft.com/xml/security/encryption/v1.0\" />";
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06004790 RID: 18320 RVA: 0x000FF0B9 File Offset: 0x000FD2B9
		// (set) Token: 0x06004791 RID: 18321 RVA: 0x000FF0C1 File Offset: 0x000FD2C1
		public RandomNumberGenerator Rng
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

		// Token: 0x06004792 RID: 18322 RVA: 0x000FF0CA File Offset: 0x000FD2CA
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
			this._rsaOverridesEncrypt = null;
		}

		// Token: 0x06004793 RID: 18323 RVA: 0x000FF0F4 File Offset: 0x000FD2F4
		public override byte[] CreateKeyExchange(byte[] rgbData)
		{
			if (rgbData == null)
			{
				throw new ArgumentNullException("rgbData");
			}
			if (this._rsaKey == null)
			{
				throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("No asymmetric key object has been associated with this formatter object."));
			}
			byte[] array;
			if (this.OverridesEncrypt)
			{
				array = this._rsaKey.Encrypt(rgbData, RSAEncryptionPadding.Pkcs1);
			}
			else
			{
				int num = this._rsaKey.KeySize / 8;
				if (rgbData.Length + 11 > num)
				{
					throw new CryptographicException(Environment.GetResourceString("The data to be encrypted exceeds the maximum for this modulus of {0} bytes.", new object[] { num - 11 }));
				}
				byte[] array2 = new byte[num];
				if (this.RngValue == null)
				{
					this.RngValue = RandomNumberGenerator.Create();
				}
				this.Rng.GetNonZeroBytes(array2);
				array2[0] = 0;
				array2[1] = 2;
				array2[num - rgbData.Length - 1] = 0;
				Buffer.InternalBlockCopy(rgbData, 0, array2, num - rgbData.Length, rgbData.Length);
				array = this._rsaKey.EncryptValue(array2);
			}
			return array;
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x000FEED6 File Offset: 0x000FD0D6
		public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType)
		{
			return this.CreateKeyExchange(rgbData);
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x06004795 RID: 18325 RVA: 0x000FF1D8 File Offset: 0x000FD3D8
		private bool OverridesEncrypt
		{
			get
			{
				if (this._rsaOverridesEncrypt == null)
				{
					this._rsaOverridesEncrypt = new bool?(Utils.DoesRsaKeyOverride(this._rsaKey, "Encrypt", new Type[]
					{
						typeof(byte[]),
						typeof(RSAEncryptionPadding)
					}));
				}
				return this._rsaOverridesEncrypt.Value;
			}
		}

		// Token: 0x040024B1 RID: 9393
		private RandomNumberGenerator RngValue;

		// Token: 0x040024B2 RID: 9394
		private RSA _rsaKey;

		// Token: 0x040024B3 RID: 9395
		private bool? _rsaOverridesEncrypt;
	}
}
