using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200067F RID: 1663
	[ComVisible(true)]
	public class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter
	{
		// Token: 0x06004779 RID: 18297 RVA: 0x000FEDDC File Offset: 0x000FCFDC
		public RSAOAEPKeyExchangeFormatter()
		{
		}

		// Token: 0x0600477A RID: 18298 RVA: 0x000FEDE4 File Offset: 0x000FCFE4
		public RSAOAEPKeyExchangeFormatter(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x0600477B RID: 18299 RVA: 0x000FEE06 File Offset: 0x000FD006
		// (set) Token: 0x0600477C RID: 18300 RVA: 0x000FEE22 File Offset: 0x000FD022
		public byte[] Parameter
		{
			get
			{
				if (this.ParameterValue != null)
				{
					return (byte[])this.ParameterValue.Clone();
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this.ParameterValue = (byte[])value.Clone();
					return;
				}
				this.ParameterValue = null;
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x0600477D RID: 18301 RVA: 0x0000A42E File Offset: 0x0000862E
		public override string Parameters
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x0600477E RID: 18302 RVA: 0x000FEE40 File Offset: 0x000FD040
		// (set) Token: 0x0600477F RID: 18303 RVA: 0x000FEE48 File Offset: 0x000FD048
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

		// Token: 0x06004780 RID: 18304 RVA: 0x000FEE51 File Offset: 0x000FD051
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
			this._rsaOverridesEncrypt = null;
		}

		// Token: 0x06004781 RID: 18305 RVA: 0x000FEE7C File Offset: 0x000FD07C
		[SecuritySafeCritical]
		public override byte[] CreateKeyExchange(byte[] rgbData)
		{
			if (this._rsaKey == null)
			{
				throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("No asymmetric key object has been associated with this formatter object."));
			}
			if (this.OverridesEncrypt)
			{
				return this._rsaKey.Encrypt(rgbData, RSAEncryptionPadding.OaepSHA1);
			}
			return Utils.RsaOaepEncrypt(this._rsaKey, SHA1.Create(), new PKCS1MaskGenerationMethod(), RandomNumberGenerator.Create(), rgbData);
		}

		// Token: 0x06004782 RID: 18306 RVA: 0x000FEED6 File Offset: 0x000FD0D6
		public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType)
		{
			return this.CreateKeyExchange(rgbData);
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06004783 RID: 18307 RVA: 0x000FEEE0 File Offset: 0x000FD0E0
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

		// Token: 0x040024AA RID: 9386
		private byte[] ParameterValue;

		// Token: 0x040024AB RID: 9387
		private RSA _rsaKey;

		// Token: 0x040024AC RID: 9388
		private bool? _rsaOverridesEncrypt;

		// Token: 0x040024AD RID: 9389
		private RandomNumberGenerator RngValue;
	}
}
