using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x0200069C RID: 1692
	[ComVisible(true)]
	public sealed class DSACryptoServiceProvider : DSA, ICspAsymmetricAlgorithm
	{
		// Token: 0x06004870 RID: 18544 RVA: 0x00103902 File Offset: 0x00101B02
		public DSACryptoServiceProvider()
			: this(1024)
		{
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x0010390F File Offset: 0x00101B0F
		public DSACryptoServiceProvider(CspParameters parameters)
			: this(1024, parameters)
		{
		}

		// Token: 0x06004872 RID: 18546 RVA: 0x0010391D File Offset: 0x00101B1D
		public DSACryptoServiceProvider(int dwKeySize)
		{
			this.privateKeyExportable = true;
			base..ctor();
			this.Common(dwKeySize, false);
		}

		// Token: 0x06004873 RID: 18547 RVA: 0x00103934 File Offset: 0x00101B34
		public DSACryptoServiceProvider(int dwKeySize, CspParameters parameters)
		{
			this.privateKeyExportable = true;
			base..ctor();
			bool flag = parameters != null;
			this.Common(dwKeySize, flag);
			if (flag)
			{
				this.Common(parameters);
			}
		}

		// Token: 0x06004874 RID: 18548 RVA: 0x00103968 File Offset: 0x00101B68
		private void Common(int dwKeySize, bool parameters)
		{
			this.LegalKeySizesValue = new KeySizes[1];
			this.LegalKeySizesValue[0] = new KeySizes(512, 1024, 64);
			this.KeySize = dwKeySize;
			this.dsa = new DSAManaged(dwKeySize);
			this.dsa.KeyGenerated += this.OnKeyGenerated;
			this.persistKey = parameters;
			if (parameters)
			{
				return;
			}
			CspParameters cspParameters = new CspParameters(13);
			if (DSACryptoServiceProvider.useMachineKeyStore)
			{
				cspParameters.Flags |= CspProviderFlags.UseMachineKeyStore;
			}
			this.store = new KeyPairPersistence(cspParameters);
		}

		// Token: 0x06004875 RID: 18549 RVA: 0x001039F8 File Offset: 0x00101BF8
		private void Common(CspParameters parameters)
		{
			this.store = new KeyPairPersistence(parameters);
			this.store.Load();
			if (this.store.KeyValue != null)
			{
				this.persisted = true;
				this.FromXmlString(this.store.KeyValue);
			}
			this.privateKeyExportable = (parameters.Flags & CspProviderFlags.UseNonExportableKey) == CspProviderFlags.NoFlags;
		}

		// Token: 0x06004876 RID: 18550 RVA: 0x00103A54 File Offset: 0x00101C54
		~DSACryptoServiceProvider()
		{
			this.Dispose(false);
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06004877 RID: 18551 RVA: 0x0000A42E File Offset: 0x0000862E
		public override string KeyExchangeAlgorithm
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06004878 RID: 18552 RVA: 0x00103A84 File Offset: 0x00101C84
		public override int KeySize
		{
			get
			{
				return this.dsa.KeySize;
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06004879 RID: 18553 RVA: 0x00103A91 File Offset: 0x00101C91
		// (set) Token: 0x0600487A RID: 18554 RVA: 0x00103A99 File Offset: 0x00101C99
		public bool PersistKeyInCsp
		{
			get
			{
				return this.persistKey;
			}
			set
			{
				this.persistKey = value;
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x0600487B RID: 18555 RVA: 0x00103AA2 File Offset: 0x00101CA2
		[ComVisible(false)]
		public bool PublicOnly
		{
			get
			{
				return this.dsa.PublicOnly;
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x0600487C RID: 18556 RVA: 0x0001B331 File Offset: 0x00019531
		public override string SignatureAlgorithm
		{
			get
			{
				return "http://www.w3.org/2000/09/xmldsig#dsa-sha1";
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x0600487D RID: 18557 RVA: 0x00103AAF File Offset: 0x00101CAF
		// (set) Token: 0x0600487E RID: 18558 RVA: 0x00103AB6 File Offset: 0x00101CB6
		public static bool UseMachineKeyStore
		{
			get
			{
				return DSACryptoServiceProvider.useMachineKeyStore;
			}
			set
			{
				DSACryptoServiceProvider.useMachineKeyStore = value;
			}
		}

		// Token: 0x0600487F RID: 18559 RVA: 0x00103ABE File Offset: 0x00101CBE
		public override DSAParameters ExportParameters(bool includePrivateParameters)
		{
			if (includePrivateParameters && !this.privateKeyExportable)
			{
				throw new CryptographicException(Locale.GetText("Cannot export private key"));
			}
			return this.dsa.ExportParameters(includePrivateParameters);
		}

		// Token: 0x06004880 RID: 18560 RVA: 0x00103AE7 File Offset: 0x00101CE7
		public override void ImportParameters(DSAParameters parameters)
		{
			this.dsa.ImportParameters(parameters);
		}

		// Token: 0x06004881 RID: 18561 RVA: 0x00103AF5 File Offset: 0x00101CF5
		public override byte[] CreateSignature(byte[] rgbHash)
		{
			return this.dsa.CreateSignature(rgbHash);
		}

		// Token: 0x06004882 RID: 18562 RVA: 0x00103B04 File Offset: 0x00101D04
		public byte[] SignData(byte[] buffer)
		{
			byte[] array = SHA1.Create().ComputeHash(buffer);
			return this.dsa.CreateSignature(array);
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x00103B2C File Offset: 0x00101D2C
		public byte[] SignData(byte[] buffer, int offset, int count)
		{
			byte[] array = SHA1.Create().ComputeHash(buffer, offset, count);
			return this.dsa.CreateSignature(array);
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x00103B54 File Offset: 0x00101D54
		public byte[] SignData(Stream inputStream)
		{
			byte[] array = SHA1.Create().ComputeHash(inputStream);
			return this.dsa.CreateSignature(array);
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x00103B79 File Offset: 0x00101D79
		public byte[] SignHash(byte[] rgbHash, string str)
		{
			if (string.Compare(str, "SHA1", true, CultureInfo.InvariantCulture) != 0)
			{
				throw new CryptographicException(Locale.GetText("Only SHA1 is supported."));
			}
			return this.dsa.CreateSignature(rgbHash);
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x00103BAC File Offset: 0x00101DAC
		public bool VerifyData(byte[] rgbData, byte[] rgbSignature)
		{
			byte[] array = SHA1.Create().ComputeHash(rgbData);
			return this.dsa.VerifySignature(array, rgbSignature);
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x00103BD2 File Offset: 0x00101DD2
		public bool VerifyHash(byte[] rgbHash, string str, byte[] rgbSignature)
		{
			if (str == null)
			{
				str = "SHA1";
			}
			if (string.Compare(str, "SHA1", true, CultureInfo.InvariantCulture) != 0)
			{
				throw new CryptographicException(Locale.GetText("Only SHA1 is supported."));
			}
			return this.dsa.VerifySignature(rgbHash, rgbSignature);
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x00103C0E File Offset: 0x00101E0E
		public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature)
		{
			return this.dsa.VerifySignature(rgbHash, rgbSignature);
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x00103C20 File Offset: 0x00101E20
		protected override byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm)
		{
			if (hashAlgorithm != HashAlgorithmName.SHA1)
			{
				throw new CryptographicException(Environment.GetResourceString("'{0}' is not a known hash algorithm.", new object[] { hashAlgorithm.Name }));
			}
			return HashAlgorithm.Create(hashAlgorithm.Name).ComputeHash(data, offset, count);
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x00103C70 File Offset: 0x00101E70
		protected override byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm)
		{
			if (hashAlgorithm != HashAlgorithmName.SHA1)
			{
				throw new CryptographicException(Environment.GetResourceString("'{0}' is not a known hash algorithm.", new object[] { hashAlgorithm.Name }));
			}
			return HashAlgorithm.Create(hashAlgorithm.Name).ComputeHash(data);
		}

		// Token: 0x0600488B RID: 18571 RVA: 0x00103CBC File Offset: 0x00101EBC
		protected override void Dispose(bool disposing)
		{
			if (!this.m_disposed)
			{
				if (this.persisted && !this.persistKey)
				{
					this.store.Remove();
				}
				if (this.dsa != null)
				{
					this.dsa.Clear();
				}
				this.m_disposed = true;
			}
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x00103CFC File Offset: 0x00101EFC
		private void OnKeyGenerated(object sender, EventArgs e)
		{
			if (this.persistKey && !this.persisted)
			{
				this.store.KeyValue = this.ToXmlString(!this.dsa.PublicOnly);
				this.store.Save();
				this.persisted = true;
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x0600488D RID: 18573 RVA: 0x0000A42E File Offset: 0x0000862E
		[MonoTODO("call into KeyPairPersistence to get details")]
		[ComVisible(false)]
		public CspKeyContainerInfo CspKeyContainerInfo
		{
			[SecuritySafeCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x0600488E RID: 18574 RVA: 0x00103D4C File Offset: 0x00101F4C
		[ComVisible(false)]
		[SecuritySafeCritical]
		public byte[] ExportCspBlob(bool includePrivateParameters)
		{
			byte[] array;
			if (includePrivateParameters)
			{
				array = CryptoConvert.ToCapiPrivateKeyBlob(this);
			}
			else
			{
				array = CryptoConvert.ToCapiPublicKeyBlob(this);
			}
			return array;
		}

		// Token: 0x0600488F RID: 18575 RVA: 0x00103D70 File Offset: 0x00101F70
		[SecuritySafeCritical]
		[ComVisible(false)]
		public void ImportCspBlob(byte[] keyBlob)
		{
			if (keyBlob == null)
			{
				throw new ArgumentNullException("keyBlob");
			}
			DSA dsa = CryptoConvert.FromCapiKeyBlobDSA(keyBlob);
			if (dsa is DSACryptoServiceProvider)
			{
				DSAParameters dsaparameters = dsa.ExportParameters(!(dsa as DSACryptoServiceProvider).PublicOnly);
				this.ImportParameters(dsaparameters);
				return;
			}
			try
			{
				DSAParameters dsaparameters2 = dsa.ExportParameters(true);
				this.ImportParameters(dsaparameters2);
			}
			catch
			{
				DSAParameters dsaparameters3 = dsa.ExportParameters(false);
				this.ImportParameters(dsaparameters3);
			}
		}

		// Token: 0x040025EC RID: 9708
		private const int PROV_DSS_DH = 13;

		// Token: 0x040025ED RID: 9709
		private KeyPairPersistence store;

		// Token: 0x040025EE RID: 9710
		private bool persistKey;

		// Token: 0x040025EF RID: 9711
		private bool persisted;

		// Token: 0x040025F0 RID: 9712
		private bool privateKeyExportable;

		// Token: 0x040025F1 RID: 9713
		private bool m_disposed;

		// Token: 0x040025F2 RID: 9714
		private DSAManaged dsa;

		// Token: 0x040025F3 RID: 9715
		private static bool useMachineKeyStore;
	}
}
