using System;
using System.Collections.Generic;
using System.Linq;
using FullSerializer;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200076A RID: 1898
	public abstract class TIRegionSpaceFacilityState : TIRegionEntityState
	{
		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x060039A3 RID: 14755 RVA: 0x00153CDB File Offset: 0x00151EDB
		// (set) Token: 0x060039A4 RID: 14756 RVA: 0x00153CE3 File Offset: 0x00151EE3
		public SpaceFacilityType spaceFacilityType { get; private set; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x060039A5 RID: 14757 RVA: 0x00153CEC File Offset: 0x00151EEC
		public override bool isRegionSpaceFacility
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x060039A6 RID: 14758 RVA: 0x00153CEF File Offset: 0x00151EEF
		public override TIFactionState ref_faction
		{
			get
			{
				return base.region.nation.TotalOwningFaction;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060039A7 RID: 14759 RVA: 0x00153D01 File Offset: 0x00151F01
		public override List<TIFactionState> ref_factions
		{
			get
			{
				return base.region.nation.FactionsWithControlPoint;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060039A8 RID: 14760 RVA: 0x00153D13 File Offset: 0x00151F13
		public override TIRegionSpaceFacilityState ref_regionSpaceFacility
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060039A9 RID: 14761
		public abstract float GetAIValuation();

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x060039AA RID: 14762 RVA: 0x00153D16 File Offset: 0x00151F16
		public TIRegionTemplate template
		{
			get
			{
				return this.GetMyTemplate<TIRegionTemplate>();
			}
		}

		// Token: 0x060039AB RID: 14763 RVA: 0x00153D20 File Offset: 0x00151F20
		public void InitWithRegionState(SpaceFacilityType facilityType, TIRegionState regionState)
		{
			if (!this.gameStateSubjectCreated)
			{
				TIRegionTemplate template = regionState.template;
				this.templateName = template.dataName;
				base.region = regionState;
				this.spaceFacilityType = facilityType;
				this.gameStateSubjectCreated = true;
				this.displayName = this.GetDisplayName(null);
			}
		}

		// Token: 0x060039AC RID: 14764
		public abstract int GetSize();

		// Token: 0x060039AD RID: 14765 RVA: 0x00153D6A File Offset: 0x00151F6A
		public bool UnderArmyAssault()
		{
			return base.region.armies.Any<TIArmyState>((TIArmyState x) => x.CurrentOperations().Any<OperationData>() && x.CurrentOperations()[0].target == this && x.CurrentOperations()[0].operation is AssaultSpaceFacilityOperation);
		}

		// Token: 0x040024F8 RID: 9464
		[fsIgnore]
		public FacilityMarkerController FacilityMarkerController;
	}
}
