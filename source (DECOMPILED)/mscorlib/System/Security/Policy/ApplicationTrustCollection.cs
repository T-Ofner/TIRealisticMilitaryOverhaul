using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200055A RID: 1370
	[ComVisible(true)]
	public sealed class ApplicationTrustCollection : ICollection, IEnumerable
	{
		// Token: 0x06003D9B RID: 15771 RVA: 0x000DD5E1 File Offset: 0x000DB7E1
		internal ApplicationTrustCollection()
		{
			this._list = new ArrayList();
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06003D9C RID: 15772 RVA: 0x000DD5F4 File Offset: 0x000DB7F4
		public int Count
		{
			[SecuritySafeCritical]
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06003D9D RID: 15773 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsSynchronized
		{
			[SecuritySafeCritical]
			get
			{
				return false;
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06003D9E RID: 15774 RVA: 0x00002119 File Offset: 0x00000319
		public object SyncRoot
		{
			[SecuritySafeCritical]
			get
			{
				return this;
			}
		}

		// Token: 0x17000A1A RID: 2586
		public ApplicationTrust this[int index]
		{
			get
			{
				return (ApplicationTrust)this._list[index];
			}
		}

		// Token: 0x17000A1B RID: 2587
		public ApplicationTrust this[string appFullName]
		{
			get
			{
				for (int i = 0; i < this._list.Count; i++)
				{
					ApplicationTrust applicationTrust = this._list[i] as ApplicationTrust;
					if (applicationTrust.ApplicationIdentity.FullName == appFullName)
					{
						return applicationTrust;
					}
				}
				return null;
			}
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x000DD65F File Offset: 0x000DB85F
		public int Add(ApplicationTrust trust)
		{
			if (trust == null)
			{
				throw new ArgumentNullException("trust");
			}
			if (trust.ApplicationIdentity == null)
			{
				throw new ArgumentException(Locale.GetText("ApplicationTrust.ApplicationIdentity can't be null."), "trust");
			}
			return this._list.Add(trust);
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x000DD698 File Offset: 0x000DB898
		public void AddRange(ApplicationTrust[] trusts)
		{
			if (trusts == null)
			{
				throw new ArgumentNullException("trusts");
			}
			foreach (ApplicationTrust applicationTrust in trusts)
			{
				if (applicationTrust.ApplicationIdentity == null)
				{
					throw new ArgumentException(Locale.GetText("ApplicationTrust.ApplicationIdentity can't be null."), "trust");
				}
				this._list.Add(applicationTrust);
			}
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x000DD6F4 File Offset: 0x000DB8F4
		public void AddRange(ApplicationTrustCollection trusts)
		{
			if (trusts == null)
			{
				throw new ArgumentNullException("trusts");
			}
			foreach (ApplicationTrust applicationTrust in trusts)
			{
				if (applicationTrust.ApplicationIdentity == null)
				{
					throw new ArgumentException(Locale.GetText("ApplicationTrust.ApplicationIdentity can't be null."), "trust");
				}
				this._list.Add(applicationTrust);
			}
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x000DD751 File Offset: 0x000DB951
		public void Clear()
		{
			this._list.Clear();
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x000DD75E File Offset: 0x000DB95E
		public void CopyTo(ApplicationTrust[] array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x000DD75E File Offset: 0x000DB95E
		void ICollection.CopyTo(Array array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x000DD770 File Offset: 0x000DB970
		public ApplicationTrustCollection Find(ApplicationIdentity applicationIdentity, ApplicationVersionMatch versionMatch)
		{
			if (applicationIdentity == null)
			{
				throw new ArgumentNullException("applicationIdentity");
			}
			string text = applicationIdentity.FullName;
			if (versionMatch != ApplicationVersionMatch.MatchExactVersion)
			{
				if (versionMatch != ApplicationVersionMatch.MatchAllVersions)
				{
					throw new ArgumentException("versionMatch");
				}
				int num = text.IndexOf(", Version=");
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
			}
			ApplicationTrustCollection applicationTrustCollection = new ApplicationTrustCollection();
			foreach (object obj in this._list)
			{
				ApplicationTrust applicationTrust = (ApplicationTrust)obj;
				if (applicationTrust.ApplicationIdentity.FullName.StartsWith(text))
				{
					applicationTrustCollection.Add(applicationTrust);
				}
			}
			return applicationTrustCollection;
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x000DD82C File Offset: 0x000DBA2C
		public ApplicationTrustEnumerator GetEnumerator()
		{
			return new ApplicationTrustEnumerator(this);
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x000DD82C File Offset: 0x000DBA2C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ApplicationTrustEnumerator(this);
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x000DD834 File Offset: 0x000DBA34
		public void Remove(ApplicationTrust trust)
		{
			if (trust == null)
			{
				throw new ArgumentNullException("trust");
			}
			if (trust.ApplicationIdentity == null)
			{
				throw new ArgumentException(Locale.GetText("ApplicationTrust.ApplicationIdentity can't be null."), "trust");
			}
			this.RemoveAllInstances(trust);
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x000DD868 File Offset: 0x000DBA68
		public void Remove(ApplicationIdentity applicationIdentity, ApplicationVersionMatch versionMatch)
		{
			foreach (ApplicationTrust applicationTrust in this.Find(applicationIdentity, versionMatch))
			{
				this.RemoveAllInstances(applicationTrust);
			}
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x000DD89C File Offset: 0x000DBA9C
		public void RemoveRange(ApplicationTrust[] trusts)
		{
			if (trusts == null)
			{
				throw new ArgumentNullException("trusts");
			}
			foreach (ApplicationTrust applicationTrust in trusts)
			{
				this.RemoveAllInstances(applicationTrust);
			}
		}

		// Token: 0x06003DAD RID: 15789 RVA: 0x000DD8D4 File Offset: 0x000DBAD4
		public void RemoveRange(ApplicationTrustCollection trusts)
		{
			if (trusts == null)
			{
				throw new ArgumentNullException("trusts");
			}
			foreach (ApplicationTrust applicationTrust in trusts)
			{
				this.RemoveAllInstances(applicationTrust);
			}
		}

		// Token: 0x06003DAE RID: 15790 RVA: 0x000DD910 File Offset: 0x000DBB10
		internal void RemoveAllInstances(ApplicationTrust trust)
		{
			for (int i = this._list.Count - 1; i >= 0; i--)
			{
				if (trust.Equals(this._list[i]))
				{
					this._list.RemoveAt(i);
				}
			}
		}

		// Token: 0x04001FA4 RID: 8100
		private ArrayList _list;
	}
}
