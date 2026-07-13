using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.IO.IsolatedStorage
{
	// Token: 0x020003E9 RID: 1001
	[ComVisible(true)]
	public abstract class IsolatedStorage : MarshalByRefObject
	{
		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002F07 RID: 12039 RVA: 0x000A8664 File Offset: 0x000A6864
		[ComVisible(false)]
		[MonoTODO("Does not currently use the manifest support")]
		public object ApplicationIdentity
		{
			[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
			get
			{
				if ((this.storage_scope & IsolatedStorageScope.Application) == IsolatedStorageScope.None)
				{
					throw new InvalidOperationException(Locale.GetText("Invalid Isolation Scope."));
				}
				if (this._applicationIdentity == null)
				{
					throw new InvalidOperationException(Locale.GetText("Identity unavailable."));
				}
				throw new NotImplementedException(Locale.GetText("CAS related"));
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002F08 RID: 12040 RVA: 0x000A86B3 File Offset: 0x000A68B3
		public object AssemblyIdentity
		{
			[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
			get
			{
				if ((this.storage_scope & IsolatedStorageScope.Assembly) == IsolatedStorageScope.None)
				{
					throw new InvalidOperationException(Locale.GetText("Invalid Isolation Scope."));
				}
				if (this._assemblyIdentity == null)
				{
					throw new InvalidOperationException(Locale.GetText("Identity unavailable."));
				}
				return this._assemblyIdentity;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002F09 RID: 12041 RVA: 0x000A86ED File Offset: 0x000A68ED
		[Obsolete]
		[CLSCompliant(false)]
		public virtual ulong CurrentSize
		{
			get
			{
				throw new InvalidOperationException(Locale.GetText("IsolatedStorage does not have a preset CurrentSize."));
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06002F0A RID: 12042 RVA: 0x000A86FE File Offset: 0x000A68FE
		public object DomainIdentity
		{
			[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
			get
			{
				if ((this.storage_scope & IsolatedStorageScope.Domain) == IsolatedStorageScope.None)
				{
					throw new InvalidOperationException(Locale.GetText("Invalid Isolation Scope."));
				}
				if (this._domainIdentity == null)
				{
					throw new InvalidOperationException(Locale.GetText("Identity unavailable."));
				}
				return this._domainIdentity;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06002F0B RID: 12043 RVA: 0x000A8738 File Offset: 0x000A6938
		[Obsolete]
		[CLSCompliant(false)]
		public virtual ulong MaximumSize
		{
			get
			{
				throw new InvalidOperationException(Locale.GetText("IsolatedStorage does not have a preset MaximumSize."));
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002F0C RID: 12044 RVA: 0x000A8749 File Offset: 0x000A6949
		public IsolatedStorageScope Scope
		{
			get
			{
				return this.storage_scope;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002F0D RID: 12045 RVA: 0x000A8751 File Offset: 0x000A6951
		[ComVisible(false)]
		public virtual long AvailableFreeSpace
		{
			get
			{
				throw new InvalidOperationException("This property is not defined for this store.");
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002F0E RID: 12046 RVA: 0x000A8751 File Offset: 0x000A6951
		[ComVisible(false)]
		public virtual long Quota
		{
			get
			{
				throw new InvalidOperationException("This property is not defined for this store.");
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002F0F RID: 12047 RVA: 0x000A8751 File Offset: 0x000A6951
		[ComVisible(false)]
		public virtual long UsedSize
		{
			get
			{
				throw new InvalidOperationException("This property is not defined for this store.");
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06002F10 RID: 12048 RVA: 0x000A875D File Offset: 0x000A695D
		protected virtual char SeparatorExternal
		{
			get
			{
				return Path.DirectorySeparatorChar;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06002F11 RID: 12049 RVA: 0x000A8764 File Offset: 0x000A6964
		protected virtual char SeparatorInternal
		{
			get
			{
				return '.';
			}
		}

		// Token: 0x06002F12 RID: 12050
		protected abstract IsolatedStoragePermission GetPermission(PermissionSet ps);

		// Token: 0x06002F13 RID: 12051 RVA: 0x000A8768 File Offset: 0x000A6968
		protected void InitStore(IsolatedStorageScope scope, Type domainEvidenceType, Type assemblyEvidenceType)
		{
			if (scope == (IsolatedStorageScope.User | IsolatedStorageScope.Assembly) || scope == (IsolatedStorageScope.User | IsolatedStorageScope.Domain | IsolatedStorageScope.Assembly))
			{
				throw new NotImplementedException(scope.ToString());
			}
			throw new ArgumentException(scope.ToString());
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x000A8797 File Offset: 0x000A6997
		[MonoTODO("requires manifest support")]
		protected void InitStore(IsolatedStorageScope scope, Type appEvidenceType)
		{
			if (AppDomain.CurrentDomain.ApplicationIdentity == null)
			{
				throw new IsolatedStorageException(Locale.GetText("No ApplicationIdentity available for AppDomain."));
			}
			appEvidenceType == null;
			this.storage_scope = scope;
		}

		// Token: 0x06002F15 RID: 12053
		public abstract void Remove();

		// Token: 0x06002F16 RID: 12054 RVA: 0x00015ED5 File Offset: 0x000140D5
		[ComVisible(false)]
		public virtual bool IncreaseQuotaTo(long newQuotaSize)
		{
			return false;
		}

		// Token: 0x04001857 RID: 6231
		internal IsolatedStorageScope storage_scope;

		// Token: 0x04001858 RID: 6232
		internal object _assemblyIdentity;

		// Token: 0x04001859 RID: 6233
		internal object _domainIdentity;

		// Token: 0x0400185A RID: 6234
		internal object _applicationIdentity;
	}
}
