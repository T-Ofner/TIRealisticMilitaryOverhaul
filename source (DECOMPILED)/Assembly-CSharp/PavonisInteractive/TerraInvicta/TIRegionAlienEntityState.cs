using System;
using System.Text;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000766 RID: 1894
	public abstract class TIRegionAlienEntityState : TIRegionEntityState
	{
		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x0600396E RID: 14702 RVA: 0x001534D2 File Offset: 0x001516D2
		public override string descriptor
		{
			get
			{
				return Loc.T("TIRegionAlienEntityState.BasicDescriptor");
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600396F RID: 14703 RVA: 0x001534DE File Offset: 0x001516DE
		public override string description
		{
			get
			{
				return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString());
			}
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x00153504 File Offset: 0x00151704
		public virtual bool VisibleToFaction(TIFactionState faction)
		{
			return this.Extant() && faction.GetIntel(this) > 0f;
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x0015351E File Offset: 0x0015171E
		public override string GetDisplayName(TIFactionState faction)
		{
			return Loc.T("TIRegionAlienEntityState.displayNameWithLocation", new object[]
			{
				this.displayName,
				base.region.displayName
			});
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06003972 RID: 14706 RVA: 0x00153547 File Offset: 0x00151747
		public override bool isRegionAlienEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06003973 RID: 14707 RVA: 0x0015354A File Offset: 0x0015174A
		public override TIFactionState ref_faction
		{
			get
			{
				return GameStateManager.AlienFaction();
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06003974 RID: 14708 RVA: 0x00153551 File Offset: 0x00151751
		public override TIRegionAlienEntityState ref_regionAlienEntity
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003975 RID: 14709 RVA: 0x00153554 File Offset: 0x00151754
		public override bool Initialize()
		{
			this.displayName = Loc.T(new StringBuilder(base.GetType().Name).Append(".displayName").ToString());
			return base.Initialize();
		}
	}
}
