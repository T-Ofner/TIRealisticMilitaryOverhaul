using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Mono.Security.Authenticode;
using Unity;

namespace System.Security.Policy
{
	// Token: 0x02000562 RID: 1378
	[MonoTODO("Serialization format not compatible with .NET")]
	[ComVisible(true)]
	[Serializable]
	public sealed class Evidence : ICollection, IEnumerable
	{
		// Token: 0x06003DEE RID: 15854 RVA: 0x00002111 File Offset: 0x00000311
		public Evidence()
		{
		}

		// Token: 0x06003DEF RID: 15855 RVA: 0x000DE6B2 File Offset: 0x000DC8B2
		public Evidence(Evidence evidence)
		{
			if (evidence != null)
			{
				this.Merge(evidence);
			}
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x000DE6C4 File Offset: 0x000DC8C4
		[Obsolete]
		public Evidence(object[] hostEvidence, object[] assemblyEvidence)
		{
			if (hostEvidence != null)
			{
				this.HostEvidenceList.AddRange(hostEvidence);
			}
			if (assemblyEvidence != null)
			{
				this.AssemblyEvidenceList.AddRange(assemblyEvidence);
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06003DF1 RID: 15857 RVA: 0x000DE6EC File Offset: 0x000DC8EC
		[Obsolete]
		public int Count
		{
			get
			{
				int num = 0;
				if (this.hostEvidenceList != null)
				{
					num += this.hostEvidenceList.Count;
				}
				if (this.assemblyEvidenceList != null)
				{
					num += this.assemblyEvidenceList.Count;
				}
				return num;
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06003DF2 RID: 15858 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06003DF3 RID: 15859 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06003DF4 RID: 15860 RVA: 0x000DE728 File Offset: 0x000DC928
		// (set) Token: 0x06003DF5 RID: 15861 RVA: 0x000DE730 File Offset: 0x000DC930
		public bool Locked
		{
			get
			{
				return this._locked;
			}
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true)]
			set
			{
				this._locked = value;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06003DF6 RID: 15862 RVA: 0x00002119 File Offset: 0x00000319
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06003DF7 RID: 15863 RVA: 0x000DE739 File Offset: 0x000DC939
		internal ArrayList HostEvidenceList
		{
			get
			{
				if (this.hostEvidenceList == null)
				{
					this.hostEvidenceList = ArrayList.Synchronized(new ArrayList());
				}
				return this.hostEvidenceList;
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06003DF8 RID: 15864 RVA: 0x000DE759 File Offset: 0x000DC959
		internal ArrayList AssemblyEvidenceList
		{
			get
			{
				if (this.assemblyEvidenceList == null)
				{
					this.assemblyEvidenceList = ArrayList.Synchronized(new ArrayList());
				}
				return this.assemblyEvidenceList;
			}
		}

		// Token: 0x06003DF9 RID: 15865 RVA: 0x000DE779 File Offset: 0x000DC979
		[Obsolete]
		public void AddAssembly(object id)
		{
			this.AssemblyEvidenceList.Add(id);
		}

		// Token: 0x06003DFA RID: 15866 RVA: 0x000DE788 File Offset: 0x000DC988
		[Obsolete]
		public void AddHost(object id)
		{
			if (this._locked && SecurityManager.SecurityEnabled)
			{
				new SecurityPermission(SecurityPermissionFlag.ControlEvidence).Demand();
			}
			this.HostEvidenceList.Add(id);
		}

		// Token: 0x06003DFB RID: 15867 RVA: 0x000DE7B2 File Offset: 0x000DC9B2
		[ComVisible(false)]
		public void Clear()
		{
			if (this.hostEvidenceList != null)
			{
				this.hostEvidenceList.Clear();
			}
			if (this.assemblyEvidenceList != null)
			{
				this.assemblyEvidenceList.Clear();
			}
		}

		// Token: 0x06003DFC RID: 15868 RVA: 0x000DE7DA File Offset: 0x000DC9DA
		[ComVisible(false)]
		public Evidence Clone()
		{
			return new Evidence(this);
		}

		// Token: 0x06003DFD RID: 15869 RVA: 0x000DE7E4 File Offset: 0x000DC9E4
		[Obsolete]
		public void CopyTo(Array array, int index)
		{
			int num = 0;
			if (this.hostEvidenceList != null)
			{
				num = this.hostEvidenceList.Count;
				if (num > 0)
				{
					this.hostEvidenceList.CopyTo(array, index);
				}
			}
			if (this.assemblyEvidenceList != null && this.assemblyEvidenceList.Count > 0)
			{
				this.assemblyEvidenceList.CopyTo(array, index + num);
			}
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x000DE840 File Offset: 0x000DCA40
		[Obsolete]
		public IEnumerator GetEnumerator()
		{
			IEnumerator enumerator = null;
			if (this.hostEvidenceList != null)
			{
				enumerator = this.hostEvidenceList.GetEnumerator();
			}
			IEnumerator enumerator2 = null;
			if (this.assemblyEvidenceList != null)
			{
				enumerator2 = this.assemblyEvidenceList.GetEnumerator();
			}
			return new Evidence.EvidenceEnumerator(enumerator, enumerator2);
		}

		// Token: 0x06003DFF RID: 15871 RVA: 0x000DE880 File Offset: 0x000DCA80
		public IEnumerator GetAssemblyEnumerator()
		{
			return this.AssemblyEvidenceList.GetEnumerator();
		}

		// Token: 0x06003E00 RID: 15872 RVA: 0x000DE88D File Offset: 0x000DCA8D
		public IEnumerator GetHostEnumerator()
		{
			return this.HostEvidenceList.GetEnumerator();
		}

		// Token: 0x06003E01 RID: 15873 RVA: 0x000DE89C File Offset: 0x000DCA9C
		public void Merge(Evidence evidence)
		{
			if (evidence != null && evidence.Count > 0)
			{
				if (evidence.hostEvidenceList != null)
				{
					foreach (object obj in evidence.hostEvidenceList)
					{
						this.AddHost(obj);
					}
				}
				if (evidence.assemblyEvidenceList != null)
				{
					foreach (object obj2 in evidence.assemblyEvidenceList)
					{
						this.AddAssembly(obj2);
					}
				}
			}
		}

		// Token: 0x06003E02 RID: 15874 RVA: 0x000DE954 File Offset: 0x000DCB54
		[ComVisible(false)]
		public void RemoveType(Type t)
		{
			for (int i = this.hostEvidenceList.Count; i >= 0; i--)
			{
				if (this.hostEvidenceList.GetType() == t)
				{
					this.hostEvidenceList.RemoveAt(i);
				}
			}
			for (int j = this.assemblyEvidenceList.Count; j >= 0; j--)
			{
				if (this.assemblyEvidenceList.GetType() == t)
				{
					this.assemblyEvidenceList.RemoveAt(j);
				}
			}
		}

		// Token: 0x06003E03 RID: 15875
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsAuthenticodePresent(Assembly a);

		// Token: 0x06003E04 RID: 15876 RVA: 0x000DE9CC File Offset: 0x000DCBCC
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static Evidence GetDefaultHostEvidence(Assembly a)
		{
			Evidence evidence = new Evidence();
			string escapedCodeBase = a.EscapedCodeBase;
			evidence.AddHost(Zone.CreateFromUrl(escapedCodeBase));
			evidence.AddHost(new Url(escapedCodeBase));
			evidence.AddHost(new Hash(a));
			if (string.Compare("FILE://", 0, escapedCodeBase, 0, 7, true, CultureInfo.InvariantCulture) != 0)
			{
				evidence.AddHost(Site.CreateFromUrl(escapedCodeBase));
			}
			AssemblyName name = a.GetName();
			byte[] publicKey = name.GetPublicKey();
			if (publicKey != null && publicKey.Length != 0)
			{
				StrongNamePublicKeyBlob strongNamePublicKeyBlob = new StrongNamePublicKeyBlob(publicKey);
				evidence.AddHost(new StrongName(strongNamePublicKeyBlob, name.Name, name.Version));
			}
			if (Evidence.IsAuthenticodePresent(a))
			{
				AuthenticodeDeformatter authenticodeDeformatter = new AuthenticodeDeformatter(a.Location);
				if (authenticodeDeformatter.SigningCertificate != null)
				{
					X509Certificate x509Certificate = new X509Certificate(authenticodeDeformatter.SigningCertificate.RawData);
					if (x509Certificate.GetHashCode() != 0)
					{
						evidence.AddHost(new Publisher(x509Certificate));
					}
				}
			}
			if (a.GlobalAssemblyCache)
			{
				evidence.AddHost(new GacInstalled());
			}
			AppDomainManager domainManager = AppDomain.CurrentDomain.DomainManager;
			if (domainManager != null && (domainManager.HostSecurityManager.Flags & HostSecurityManagerOptions.HostAssemblyEvidence) == HostSecurityManagerOptions.HostAssemblyEvidence)
			{
				evidence = domainManager.HostSecurityManager.ProvideAssemblyEvidence(a, evidence);
			}
			return evidence;
		}

		// Token: 0x06003E05 RID: 15877 RVA: 0x0001FB35 File Offset: 0x0001DD35
		public Evidence(EvidenceBase[] hostEvidence, EvidenceBase[] assemblyEvidence)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06003E06 RID: 15878 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[ComVisible(false)]
		public void AddAssemblyEvidence<T>(T evidence)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06003E07 RID: 15879 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[ComVisible(false)]
		public void AddHostEvidence<T>(T evidence)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06003E08 RID: 15880 RVA: 0x000DEAF0 File Offset: 0x000DCCF0
		[ComVisible(false)]
		public T GetAssemblyEvidence<T>()
		{
			ThrowStub.ThrowNotSupportedException();
			return default(T);
		}

		// Token: 0x06003E09 RID: 15881 RVA: 0x000DEB0C File Offset: 0x000DCD0C
		[ComVisible(false)]
		public T GetHostEvidence<T>()
		{
			ThrowStub.ThrowNotSupportedException();
			return default(T);
		}

		// Token: 0x04001FD5 RID: 8149
		private bool _locked;

		// Token: 0x04001FD6 RID: 8150
		private ArrayList hostEvidenceList;

		// Token: 0x04001FD7 RID: 8151
		private ArrayList assemblyEvidenceList;

		// Token: 0x02000563 RID: 1379
		private class EvidenceEnumerator : IEnumerator
		{
			// Token: 0x06003E0A RID: 15882 RVA: 0x000DEB27 File Offset: 0x000DCD27
			public EvidenceEnumerator(IEnumerator hostenum, IEnumerator assemblyenum)
			{
				this.hostEnum = hostenum;
				this.assemblyEnum = assemblyenum;
				this.currentEnum = this.hostEnum;
			}

			// Token: 0x06003E0B RID: 15883 RVA: 0x000DEB4C File Offset: 0x000DCD4C
			public bool MoveNext()
			{
				if (this.currentEnum == null)
				{
					return false;
				}
				bool flag = this.currentEnum.MoveNext();
				if (!flag && this.hostEnum == this.currentEnum && this.assemblyEnum != null)
				{
					this.currentEnum = this.assemblyEnum;
					flag = this.assemblyEnum.MoveNext();
				}
				return flag;
			}

			// Token: 0x06003E0C RID: 15884 RVA: 0x000DEBA4 File Offset: 0x000DCDA4
			public void Reset()
			{
				if (this.hostEnum != null)
				{
					this.hostEnum.Reset();
					this.currentEnum = this.hostEnum;
				}
				else
				{
					this.currentEnum = this.assemblyEnum;
				}
				if (this.assemblyEnum != null)
				{
					this.assemblyEnum.Reset();
				}
			}

			// Token: 0x17000A36 RID: 2614
			// (get) Token: 0x06003E0D RID: 15885 RVA: 0x000DEBF1 File Offset: 0x000DCDF1
			public object Current
			{
				get
				{
					return this.currentEnum.Current;
				}
			}

			// Token: 0x04001FD8 RID: 8152
			private IEnumerator currentEnum;

			// Token: 0x04001FD9 RID: 8153
			private IEnumerator hostEnum;

			// Token: 0x04001FDA RID: 8154
			private IEnumerator assemblyEnum;
		}
	}
}
