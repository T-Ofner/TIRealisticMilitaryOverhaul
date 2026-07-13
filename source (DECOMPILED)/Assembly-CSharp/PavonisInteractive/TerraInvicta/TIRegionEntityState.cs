using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000769 RID: 1897
	public abstract class TIRegionEntityState : TIGameState
	{
		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x00153C47 File Offset: 0x00151E47
		// (set) Token: 0x06003993 RID: 14739 RVA: 0x00153C4F File Offset: 0x00151E4F
		public TIRegionState region { get; protected set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06003994 RID: 14740 RVA: 0x00153C58 File Offset: 0x00151E58
		public override TIRegionState ref_region
		{
			get
			{
				return this.region;
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06003995 RID: 14741 RVA: 0x00153C60 File Offset: 0x00151E60
		public override TINationState ref_nation
		{
			get
			{
				return this.region.nation;
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06003996 RID: 14742 RVA: 0x00153C6D File Offset: 0x00151E6D
		public override bool hasMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06003997 RID: 14743 RVA: 0x00153C70 File Offset: 0x00151E70
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				return this.region.spaceBody;
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06003998 RID: 14744 RVA: 0x00153C7D File Offset: 0x00151E7D
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				return this.region.spaceBody;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06003999 RID: 14745 RVA: 0x00153C8A File Offset: 0x00151E8A
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				return this.region.spaceBody;
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600399A RID: 14746 RVA: 0x00153C97 File Offset: 0x00151E97
		public override bool hasEarthMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600399B RID: 14747
		public abstract bool Extant();

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600399C RID: 14748
		public abstract string descriptor { get; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600399D RID: 14749
		public abstract string description { get; }

		// Token: 0x0600399E RID: 14750
		public abstract string GetIllustrationPath(TIFactionState faction);

		// Token: 0x0600399F RID: 14751 RVA: 0x00153C9A File Offset: 0x00151E9A
		public virtual Sprite GetIcon(TIFactionState faction)
		{
			return GameControl.assetLoader.LoadAsset<Sprite>(this.GetIconResourcePath(faction));
		}

		// Token: 0x060039A0 RID: 14752
		public abstract string GetIconResourcePath(TIFactionState faction);

		// Token: 0x060039A1 RID: 14753 RVA: 0x00153CAD File Offset: 0x00151EAD
		public void SetRegionEntityDataDirty()
		{
			GameControl.eventManager.TriggerEvent(new RegionEntityUpdated(this), null, new object[] { this, this.region });
		}

		// Token: 0x040024F6 RID: 9462
		[SerializeField]
		protected bool gameStateSubjectCreated;
	}
}
