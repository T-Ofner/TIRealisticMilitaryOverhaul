using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace System.Security.Permissions
{
	// Token: 0x0200059D RID: 1437
	[ComVisible(true)]
	[Serializable]
	public sealed class KeyContainerPermissionAccessEntry
	{
		// Token: 0x0600400F RID: 16399 RVA: 0x000E4BCC File Offset: 0x000E2DCC
		public KeyContainerPermissionAccessEntry(CspParameters parameters, KeyContainerPermissionFlags flags)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			this.ProviderName = parameters.ProviderName;
			this.ProviderType = parameters.ProviderType;
			this.KeyContainerName = parameters.KeyContainerName;
			this.KeySpec = parameters.KeyNumber;
			this.Flags = flags;
		}

		// Token: 0x06004010 RID: 16400 RVA: 0x000E4C24 File Offset: 0x000E2E24
		public KeyContainerPermissionAccessEntry(string keyContainerName, KeyContainerPermissionFlags flags)
		{
			this.KeyContainerName = keyContainerName;
			this.Flags = flags;
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x000E4C3A File Offset: 0x000E2E3A
		public KeyContainerPermissionAccessEntry(string keyStore, string providerName, int providerType, string keyContainerName, int keySpec, KeyContainerPermissionFlags flags)
		{
			this.KeyStore = keyStore;
			this.ProviderName = providerName;
			this.ProviderType = providerType;
			this.KeyContainerName = keyContainerName;
			this.KeySpec = keySpec;
			this.Flags = flags;
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x000E4C6F File Offset: 0x000E2E6F
		// (set) Token: 0x06004013 RID: 16403 RVA: 0x000E4C77 File Offset: 0x000E2E77
		public KeyContainerPermissionFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				if ((value & KeyContainerPermissionFlags.AllFlags) != KeyContainerPermissionFlags.NoFlags)
				{
					throw new ArgumentException(string.Format(Locale.GetText("Invalid enum {0}"), value), "KeyContainerPermissionFlags");
				}
				this._flags = value;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06004014 RID: 16404 RVA: 0x000E4CA9 File Offset: 0x000E2EA9
		// (set) Token: 0x06004015 RID: 16405 RVA: 0x000E4CB1 File Offset: 0x000E2EB1
		public string KeyContainerName
		{
			get
			{
				return this._containerName;
			}
			set
			{
				this._containerName = value;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06004016 RID: 16406 RVA: 0x000E4CBA File Offset: 0x000E2EBA
		// (set) Token: 0x06004017 RID: 16407 RVA: 0x000E4CC2 File Offset: 0x000E2EC2
		public int KeySpec
		{
			get
			{
				return this._spec;
			}
			set
			{
				this._spec = value;
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06004018 RID: 16408 RVA: 0x000E4CCB File Offset: 0x000E2ECB
		// (set) Token: 0x06004019 RID: 16409 RVA: 0x000E4CD3 File Offset: 0x000E2ED3
		public string KeyStore
		{
			get
			{
				return this._store;
			}
			set
			{
				this._store = value;
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600401A RID: 16410 RVA: 0x000E4CDC File Offset: 0x000E2EDC
		// (set) Token: 0x0600401B RID: 16411 RVA: 0x000E4CE4 File Offset: 0x000E2EE4
		public string ProviderName
		{
			get
			{
				return this._providerName;
			}
			set
			{
				this._providerName = value;
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x000E4CED File Offset: 0x000E2EED
		// (set) Token: 0x0600401D RID: 16413 RVA: 0x000E4CF5 File Offset: 0x000E2EF5
		public int ProviderType
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x000E4D00 File Offset: 0x000E2F00
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			KeyContainerPermissionAccessEntry keyContainerPermissionAccessEntry = o as KeyContainerPermissionAccessEntry;
			return keyContainerPermissionAccessEntry != null && this._flags == keyContainerPermissionAccessEntry._flags && !(this._containerName != keyContainerPermissionAccessEntry._containerName) && !(this._store != keyContainerPermissionAccessEntry._store) && !(this._providerName != keyContainerPermissionAccessEntry._providerName) && this._type == keyContainerPermissionAccessEntry._type;
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x000E4D80 File Offset: 0x000E2F80
		public override int GetHashCode()
		{
			int num = this._type ^ this._spec ^ (int)this._flags;
			if (this._containerName != null)
			{
				num ^= this._containerName.GetHashCode();
			}
			if (this._store != null)
			{
				num ^= this._store.GetHashCode();
			}
			if (this._providerName != null)
			{
				num ^= this._providerName.GetHashCode();
			}
			return num;
		}

		// Token: 0x04002081 RID: 8321
		private KeyContainerPermissionFlags _flags;

		// Token: 0x04002082 RID: 8322
		private string _containerName;

		// Token: 0x04002083 RID: 8323
		private int _spec;

		// Token: 0x04002084 RID: 8324
		private string _store;

		// Token: 0x04002085 RID: 8325
		private string _providerName;

		// Token: 0x04002086 RID: 8326
		private int _type;
	}
}
