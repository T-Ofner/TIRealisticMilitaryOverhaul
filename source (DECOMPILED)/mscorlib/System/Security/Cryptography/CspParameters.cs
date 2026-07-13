using System;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace System.Security.Cryptography
{
	// Token: 0x02000651 RID: 1617
	[ComVisible(true)]
	public sealed class CspParameters
	{
		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x060045E5 RID: 17893 RVA: 0x000F568E File Offset: 0x000F388E
		// (set) Token: 0x060045E6 RID: 17894 RVA: 0x000F5698 File Offset: 0x000F3898
		public CspProviderFlags Flags
		{
			get
			{
				return (CspProviderFlags)this.m_flags;
			}
			set
			{
				int num = 255;
				if ((value & (CspProviderFlags)(~(CspProviderFlags)num)) != CspProviderFlags.NoFlags)
				{
					throw new ArgumentException(Environment.GetResourceString("Illegal enum value: {0}.", new object[] { (int)value }), "value");
				}
				this.m_flags = (int)value;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x060045E7 RID: 17895 RVA: 0x000F56DE File Offset: 0x000F38DE
		// (set) Token: 0x060045E8 RID: 17896 RVA: 0x000F56E6 File Offset: 0x000F38E6
		public CryptoKeySecurity CryptoKeySecurity
		{
			get
			{
				return this.m_cryptoKeySecurity;
			}
			set
			{
				this.m_cryptoKeySecurity = value;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x060045E9 RID: 17897 RVA: 0x000F56EF File Offset: 0x000F38EF
		// (set) Token: 0x060045EA RID: 17898 RVA: 0x000F56F7 File Offset: 0x000F38F7
		public SecureString KeyPassword
		{
			get
			{
				return this.m_keyPassword;
			}
			set
			{
				this.m_keyPassword = value;
				this.m_parentWindowHandle = IntPtr.Zero;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x060045EB RID: 17899 RVA: 0x000F570B File Offset: 0x000F390B
		// (set) Token: 0x060045EC RID: 17900 RVA: 0x000F5713 File Offset: 0x000F3913
		public IntPtr ParentWindowHandle
		{
			get
			{
				return this.m_parentWindowHandle;
			}
			set
			{
				this.m_parentWindowHandle = value;
				this.m_keyPassword = null;
			}
		}

		// Token: 0x060045ED RID: 17901 RVA: 0x000F5723 File Offset: 0x000F3923
		public CspParameters()
			: this(1, null, null)
		{
		}

		// Token: 0x060045EE RID: 17902 RVA: 0x000F572E File Offset: 0x000F392E
		public CspParameters(int dwTypeIn)
			: this(dwTypeIn, null, null)
		{
		}

		// Token: 0x060045EF RID: 17903 RVA: 0x000F5739 File Offset: 0x000F3939
		public CspParameters(int dwTypeIn, string strProviderNameIn)
			: this(dwTypeIn, strProviderNameIn, null)
		{
		}

		// Token: 0x060045F0 RID: 17904 RVA: 0x000F5744 File Offset: 0x000F3944
		public CspParameters(int dwTypeIn, string strProviderNameIn, string strContainerNameIn)
			: this(dwTypeIn, strProviderNameIn, strContainerNameIn, CspProviderFlags.NoFlags)
		{
		}

		// Token: 0x060045F1 RID: 17905 RVA: 0x000F5750 File Offset: 0x000F3950
		public CspParameters(int providerType, string providerName, string keyContainerName, CryptoKeySecurity cryptoKeySecurity, SecureString keyPassword)
			: this(providerType, providerName, keyContainerName)
		{
			this.m_cryptoKeySecurity = cryptoKeySecurity;
			this.m_keyPassword = keyPassword;
		}

		// Token: 0x060045F2 RID: 17906 RVA: 0x000F576B File Offset: 0x000F396B
		public CspParameters(int providerType, string providerName, string keyContainerName, CryptoKeySecurity cryptoKeySecurity, IntPtr parentWindowHandle)
			: this(providerType, providerName, keyContainerName)
		{
			this.m_cryptoKeySecurity = cryptoKeySecurity;
			this.m_parentWindowHandle = parentWindowHandle;
		}

		// Token: 0x060045F3 RID: 17907 RVA: 0x000F5786 File Offset: 0x000F3986
		internal CspParameters(int providerType, string providerName, string keyContainerName, CspProviderFlags flags)
		{
			this.ProviderType = providerType;
			this.ProviderName = providerName;
			this.KeyContainerName = keyContainerName;
			this.KeyNumber = -1;
			this.Flags = flags;
		}

		// Token: 0x060045F4 RID: 17908 RVA: 0x000F57B4 File Offset: 0x000F39B4
		internal CspParameters(CspParameters parameters)
		{
			this.ProviderType = parameters.ProviderType;
			this.ProviderName = parameters.ProviderName;
			this.KeyContainerName = parameters.KeyContainerName;
			this.KeyNumber = parameters.KeyNumber;
			this.Flags = parameters.Flags;
			this.m_cryptoKeySecurity = parameters.m_cryptoKeySecurity;
			this.m_keyPassword = parameters.m_keyPassword;
			this.m_parentWindowHandle = parameters.m_parentWindowHandle;
		}

		// Token: 0x040023F5 RID: 9205
		public int ProviderType;

		// Token: 0x040023F6 RID: 9206
		public string ProviderName;

		// Token: 0x040023F7 RID: 9207
		public string KeyContainerName;

		// Token: 0x040023F8 RID: 9208
		public int KeyNumber;

		// Token: 0x040023F9 RID: 9209
		private int m_flags;

		// Token: 0x040023FA RID: 9210
		private CryptoKeySecurity m_cryptoKeySecurity;

		// Token: 0x040023FB RID: 9211
		private SecureString m_keyPassword;

		// Token: 0x040023FC RID: 9212
		private IntPtr m_parentWindowHandle;
	}
}
