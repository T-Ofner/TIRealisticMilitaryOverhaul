using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200067E RID: 1662
	[ComVisible(true)]
	public class RSAOAEPKeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
	{
		// Token: 0x06004772 RID: 18290 RVA: 0x000FECD0 File Offset: 0x000FCED0
		public RSAOAEPKeyExchangeDeformatter()
		{
		}

		// Token: 0x06004773 RID: 18291 RVA: 0x000FECD8 File Offset: 0x000FCED8
		public RSAOAEPKeyExchangeDeformatter(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06004774 RID: 18292 RVA: 0x0000A42E File Offset: 0x0000862E
		// (set) Token: 0x06004775 RID: 18293 RVA: 0x00002194 File Offset: 0x00000394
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

		// Token: 0x06004776 RID: 18294 RVA: 0x000FECFC File Offset: 0x000FCEFC
		[SecuritySafeCritical]
		public override byte[] DecryptKeyExchange(byte[] rgbData)
		{
			if (this._rsaKey == null)
			{
				throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("No asymmetric key object has been associated with this formatter object."));
			}
			if (this.OverridesDecrypt)
			{
				return this._rsaKey.Decrypt(rgbData, RSAEncryptionPadding.OaepSHA1);
			}
			return Utils.RsaOaepDecrypt(this._rsaKey, SHA1.Create(), new PKCS1MaskGenerationMethod(), rgbData);
		}

		// Token: 0x06004777 RID: 18295 RVA: 0x000FED51 File Offset: 0x000FCF51
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
			this._rsaOverridesDecrypt = null;
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06004778 RID: 18296 RVA: 0x000FED7C File Offset: 0x000FCF7C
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

		// Token: 0x040024A8 RID: 9384
		private RSA _rsaKey;

		// Token: 0x040024A9 RID: 9385
		private bool? _rsaOverridesDecrypt;
	}
}
