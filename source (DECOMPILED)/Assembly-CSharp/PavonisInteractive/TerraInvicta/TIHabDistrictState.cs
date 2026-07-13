using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000799 RID: 1945
	public class TIHabDistrictState : TIGameState
	{
		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06003E62 RID: 15970 RVA: 0x00192931 File Offset: 0x00190B31
		// (set) Token: 0x06003E63 RID: 15971 RVA: 0x00192939 File Offset: 0x00190B39
		public TIHabState hab { get; private set; }

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06003E64 RID: 15972 RVA: 0x00192942 File Offset: 0x00190B42
		// (set) Token: 0x06003E65 RID: 15973 RVA: 0x0019294A File Offset: 0x00190B4A
		public TIFactionState faction { get; private set; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06003E66 RID: 15974 RVA: 0x00192953 File Offset: 0x00190B53
		// (set) Token: 0x06003E67 RID: 15975 RVA: 0x0019295B File Offset: 0x00190B5B
		public TIDateTime defendExpiration { get; private set; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06003E68 RID: 15976 RVA: 0x00192964 File Offset: 0x00190B64
		public override TIFactionState ref_faction
		{
			get
			{
				return this.faction;
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06003E69 RID: 15977 RVA: 0x0019296C File Offset: 0x00190B6C
		public override TIHabState ref_hab
		{
			get
			{
				return this.hab;
			}
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06003E6A RID: 15978 RVA: 0x00192974 File Offset: 0x00190B74
		public override TIOrbitState ref_orbit
		{
			get
			{
				return this.hab.ref_orbit;
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06003E6B RID: 15979 RVA: 0x00192981 File Offset: 0x00190B81
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				return this.hab.ref_spaceBody;
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06003E6C RID: 15980 RVA: 0x0019298E File Offset: 0x00190B8E
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				if (!this.hab.IsBase)
				{
					return this.hab;
				}
				return this.hab.ref_spaceBody;
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06003E6D RID: 15981 RVA: 0x001929AF File Offset: 0x00190BAF
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				if (!this.hab.IsBase)
				{
					return this.hab.barycenter;
				}
				return this.hab.ref_spaceBody;
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06003E6E RID: 15982 RVA: 0x001929D5 File Offset: 0x00190BD5
		public override TISpaceAssetState ref_spaceAsset
		{
			get
			{
				return this.hab;
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06003E6F RID: 15983 RVA: 0x001929DD File Offset: 0x00190BDD
		public override bool hasMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06003E70 RID: 15984 RVA: 0x001929E0 File Offset: 0x00190BE0
		public override bool inSpace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04002697 RID: 9879
		public bool defended;

		// Token: 0x04002699 RID: 9881
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x0400269A RID: 9882
		[SerializeField]
		private bool createdFromTemplate;
	}
}
