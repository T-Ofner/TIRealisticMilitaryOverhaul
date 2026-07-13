using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000643 RID: 1603
	[ComVisible(true)]
	public abstract class AsymmetricAlgorithm : IDisposable
	{
		// Token: 0x0600459A RID: 17818 RVA: 0x000F4E67 File Offset: 0x000F3067
		public void Dispose()
		{
			this.Clear();
		}

		// Token: 0x0600459B RID: 17819 RVA: 0x000F4E6F File Offset: 0x000F306F
		public void Clear()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600459C RID: 17820 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600459D RID: 17821 RVA: 0x000F4E7E File Offset: 0x000F307E
		// (set) Token: 0x0600459E RID: 17822 RVA: 0x000F4E88 File Offset: 0x000F3088
		public virtual int KeySize
		{
			get
			{
				return this.KeySizeValue;
			}
			set
			{
				for (int i = 0; i < this.LegalKeySizesValue.Length; i++)
				{
					if (this.LegalKeySizesValue[i].SkipSize == 0)
					{
						if (this.LegalKeySizesValue[i].MinSize == value)
						{
							this.KeySizeValue = value;
							return;
						}
					}
					else
					{
						for (int j = this.LegalKeySizesValue[i].MinSize; j <= this.LegalKeySizesValue[i].MaxSize; j += this.LegalKeySizesValue[i].SkipSize)
						{
							if (j == value)
							{
								this.KeySizeValue = value;
								return;
							}
						}
					}
				}
				throw new CryptographicException(Environment.GetResourceString("Specified key is not a valid size for this algorithm."));
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600459F RID: 17823 RVA: 0x000F4F1A File Offset: 0x000F311A
		public virtual KeySizes[] LegalKeySizes
		{
			get
			{
				return (KeySizes[])this.LegalKeySizesValue.Clone();
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x060045A0 RID: 17824 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual string SignatureAlgorithm
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x060045A1 RID: 17825 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual string KeyExchangeAlgorithm
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x000F4F2C File Offset: 0x000F312C
		public static AsymmetricAlgorithm Create()
		{
			return AsymmetricAlgorithm.Create("System.Security.Cryptography.AsymmetricAlgorithm");
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x000F4F38 File Offset: 0x000F3138
		public static AsymmetricAlgorithm Create(string algName)
		{
			return (AsymmetricAlgorithm)CryptoConfig.CreateFromName(algName);
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual void FromXmlString(string xmlString)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual string ToXmlString(bool includePrivateParameters)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040023D1 RID: 9169
		protected int KeySizeValue;

		// Token: 0x040023D2 RID: 9170
		protected KeySizes[] LegalKeySizesValue;
	}
}
