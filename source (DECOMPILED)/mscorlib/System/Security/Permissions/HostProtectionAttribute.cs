using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x02000591 RID: 1425
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Delegate, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class HostProtectionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003FC2 RID: 16322 RVA: 0x000E4018 File Offset: 0x000E2218
		public HostProtectionAttribute()
			: base(SecurityAction.LinkDemand)
		{
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x000E4021 File Offset: 0x000E2221
		public HostProtectionAttribute(SecurityAction action)
			: base(action)
		{
			if (action != SecurityAction.LinkDemand)
			{
				throw new ArgumentException(string.Format(Locale.GetText("Only {0} is accepted."), SecurityAction.LinkDemand), "action");
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06003FC4 RID: 16324 RVA: 0x000E404E File Offset: 0x000E224E
		// (set) Token: 0x06003FC5 RID: 16325 RVA: 0x000E405B File Offset: 0x000E225B
		public bool ExternalProcessMgmt
		{
			get
			{
				return (this._resources & HostProtectionResource.ExternalProcessMgmt) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.ExternalProcessMgmt;
					return;
				}
				this._resources &= ~HostProtectionResource.ExternalProcessMgmt;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06003FC6 RID: 16326 RVA: 0x000E407E File Offset: 0x000E227E
		// (set) Token: 0x06003FC7 RID: 16327 RVA: 0x000E408C File Offset: 0x000E228C
		public bool ExternalThreading
		{
			get
			{
				return (this._resources & HostProtectionResource.ExternalThreading) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.ExternalThreading;
					return;
				}
				this._resources &= ~HostProtectionResource.ExternalThreading;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06003FC8 RID: 16328 RVA: 0x000E40B0 File Offset: 0x000E22B0
		// (set) Token: 0x06003FC9 RID: 16329 RVA: 0x000E40C1 File Offset: 0x000E22C1
		public bool MayLeakOnAbort
		{
			get
			{
				return (this._resources & HostProtectionResource.MayLeakOnAbort) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.MayLeakOnAbort;
					return;
				}
				this._resources &= ~HostProtectionResource.MayLeakOnAbort;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06003FCA RID: 16330 RVA: 0x000E40EB File Offset: 0x000E22EB
		// (set) Token: 0x06003FCB RID: 16331 RVA: 0x000E40F9 File Offset: 0x000E22F9
		[ComVisible(true)]
		public bool SecurityInfrastructure
		{
			get
			{
				return (this._resources & HostProtectionResource.SecurityInfrastructure) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.SecurityInfrastructure;
					return;
				}
				this._resources &= ~HostProtectionResource.SecurityInfrastructure;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06003FCC RID: 16332 RVA: 0x000E411D File Offset: 0x000E231D
		// (set) Token: 0x06003FCD RID: 16333 RVA: 0x000E412A File Offset: 0x000E232A
		public bool SelfAffectingProcessMgmt
		{
			get
			{
				return (this._resources & HostProtectionResource.SelfAffectingProcessMgmt) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.SelfAffectingProcessMgmt;
					return;
				}
				this._resources &= ~HostProtectionResource.SelfAffectingProcessMgmt;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06003FCE RID: 16334 RVA: 0x000E414D File Offset: 0x000E234D
		// (set) Token: 0x06003FCF RID: 16335 RVA: 0x000E415B File Offset: 0x000E235B
		public bool SelfAffectingThreading
		{
			get
			{
				return (this._resources & HostProtectionResource.SelfAffectingThreading) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.SelfAffectingThreading;
					return;
				}
				this._resources &= ~HostProtectionResource.SelfAffectingThreading;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06003FD0 RID: 16336 RVA: 0x000E417F File Offset: 0x000E237F
		// (set) Token: 0x06003FD1 RID: 16337 RVA: 0x000E418C File Offset: 0x000E238C
		public bool SharedState
		{
			get
			{
				return (this._resources & HostProtectionResource.SharedState) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.SharedState;
					return;
				}
				this._resources &= ~HostProtectionResource.SharedState;
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06003FD2 RID: 16338 RVA: 0x000E41AF File Offset: 0x000E23AF
		// (set) Token: 0x06003FD3 RID: 16339 RVA: 0x000E41BC File Offset: 0x000E23BC
		public bool Synchronization
		{
			get
			{
				return (this._resources & HostProtectionResource.Synchronization) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.Synchronization;
					return;
				}
				this._resources &= ~HostProtectionResource.Synchronization;
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06003FD4 RID: 16340 RVA: 0x000E41DF File Offset: 0x000E23DF
		// (set) Token: 0x06003FD5 RID: 16341 RVA: 0x000E41F0 File Offset: 0x000E23F0
		public bool UI
		{
			get
			{
				return (this._resources & HostProtectionResource.UI) > HostProtectionResource.None;
			}
			set
			{
				if (value)
				{
					this._resources |= HostProtectionResource.UI;
					return;
				}
				this._resources &= ~HostProtectionResource.UI;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06003FD6 RID: 16342 RVA: 0x000E421A File Offset: 0x000E241A
		// (set) Token: 0x06003FD7 RID: 16343 RVA: 0x000E4222 File Offset: 0x000E2422
		public HostProtectionResource Resources
		{
			get
			{
				return this._resources;
			}
			set
			{
				this._resources = value;
			}
		}

		// Token: 0x06003FD8 RID: 16344 RVA: 0x000E422B File Offset: 0x000E242B
		public override IPermission CreatePermission()
		{
			return new HostProtectionPermission(this._resources);
		}

		// Token: 0x04002048 RID: 8264
		private HostProtectionResource _resources;
	}
}
