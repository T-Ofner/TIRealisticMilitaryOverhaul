using System;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace System.Security.Cryptography
{
	// Token: 0x0200069A RID: 1690
	[ComVisible(true)]
	public sealed class CspKeyContainerInfo
	{
		// Token: 0x06004859 RID: 18521 RVA: 0x00103114 File Offset: 0x00101314
		public CspKeyContainerInfo(CspParameters parameters)
		{
			this._params = parameters;
			this._random = true;
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x0600485A RID: 18522 RVA: 0x00003B29 File Offset: 0x00001D29
		public bool Accessible
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x0600485B RID: 18523 RVA: 0x0000A42E File Offset: 0x0000862E
		public CryptoKeySecurity CryptoKeySecurity
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x0600485C RID: 18524 RVA: 0x00003B29 File Offset: 0x00001D29
		public bool Exportable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x0600485D RID: 18525 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool HardwareDevice
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x0600485E RID: 18526 RVA: 0x0010312A File Offset: 0x0010132A
		public string KeyContainerName
		{
			get
			{
				return this._params.KeyContainerName;
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x0600485F RID: 18527 RVA: 0x00103137 File Offset: 0x00101337
		public KeyNumber KeyNumber
		{
			get
			{
				return (KeyNumber)this._params.KeyNumber;
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06004860 RID: 18528 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool MachineKeyStore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06004861 RID: 18529 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool Protected
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06004862 RID: 18530 RVA: 0x00103144 File Offset: 0x00101344
		public string ProviderName
		{
			get
			{
				return this._params.ProviderName;
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06004863 RID: 18531 RVA: 0x00103151 File Offset: 0x00101351
		public int ProviderType
		{
			get
			{
				return this._params.ProviderType;
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06004864 RID: 18532 RVA: 0x0010315E File Offset: 0x0010135E
		public bool RandomlyGenerated
		{
			get
			{
				return this._random;
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06004865 RID: 18533 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool Removable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06004866 RID: 18534 RVA: 0x00103166 File Offset: 0x00101366
		public string UniqueKeyContainerName
		{
			get
			{
				return this._params.ProviderName + "\\" + this._params.KeyContainerName;
			}
		}

		// Token: 0x040025DD RID: 9693
		private CspParameters _params;

		// Token: 0x040025DE RID: 9694
		internal bool _random;
	}
}
