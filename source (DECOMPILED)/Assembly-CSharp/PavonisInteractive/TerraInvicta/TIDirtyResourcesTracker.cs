using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200070D RID: 1805
	public class TIDirtyResourcesTracker
	{
		// Token: 0x06002B28 RID: 11048 RVA: 0x000EB264 File Offset: 0x000E9464
		public bool IsResourceRevenueDirty(FactionResource factionResource)
		{
			bool flag;
			return !this.resourceRevenueDirty.TryGetValue(factionResource, out flag) || flag;
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x000EB284 File Offset: 0x000E9484
		public bool IsResourceIncomeDirty(FactionResource factionResource)
		{
			bool flag;
			return !this.resourceIncomeDirty.TryGetValue(factionResource, out flag) || flag;
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x000EB2A4 File Offset: 0x000E94A4
		public void SetResourceDirty(FactionResource factionResource)
		{
			this.resourceIncomeDirty[factionResource] = true;
			this.resourceRevenueDirty[factionResource] = true;
			if (factionResource == FactionResource.MissionControl)
			{
				this.resourceIncomeDirty[FactionResource.Money] = true;
				this.resourceIncomeDirty[FactionResource.Research] = true;
				this.resourceRevenueDirty[FactionResource.Money] = true;
				this.resourceRevenueDirty[FactionResource.Research] = true;
			}
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x000EB303 File Offset: 0x000E9503
		public void MarkResourceIncomeUpdated(FactionResource factionResource)
		{
			this.resourceIncomeDirty[factionResource] = false;
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x000EB312 File Offset: 0x000E9512
		public void MarkResourceRevenueUpdated(FactionResource factionResource)
		{
			this.resourceRevenueDirty[factionResource] = false;
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x000EB324 File Offset: 0x000E9524
		public void SetAllResourcesDirty()
		{
			this.resourceIncomeDirty.Keys.ToList<FactionResource>().ForEach(delegate(FactionResource x)
			{
				this.resourceIncomeDirty[x] = true;
			});
			this.resourceRevenueDirty.Keys.ToList<FactionResource>().ForEach(delegate(FactionResource x)
			{
				this.resourceRevenueDirty[x] = true;
			});
		}

		// Token: 0x040020D2 RID: 8402
		private Dictionary<FactionResource, bool> resourceIncomeDirty = new Dictionary<FactionResource, bool>();

		// Token: 0x040020D3 RID: 8403
		private Dictionary<FactionResource, bool> resourceRevenueDirty = new Dictionary<FactionResource, bool>();
	}
}
