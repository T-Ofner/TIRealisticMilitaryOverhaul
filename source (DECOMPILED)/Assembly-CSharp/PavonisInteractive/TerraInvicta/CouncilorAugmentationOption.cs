using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000719 RID: 1817
	public struct CouncilorAugmentationOption
	{
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06002CF6 RID: 11510 RVA: 0x000F7B6A File Offset: 0x000F5D6A
		// (set) Token: 0x06002CF7 RID: 11511 RVA: 0x000F7B72 File Offset: 0x000F5D72
		public CouncilorAttribute stat { readonly get; private set; }

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002CF8 RID: 11512 RVA: 0x000F7B7B File Offset: 0x000F5D7B
		// (set) Token: 0x06002CF9 RID: 11513 RVA: 0x000F7B83 File Offset: 0x000F5D83
		public int statValue { readonly get; private set; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002CFA RID: 11514 RVA: 0x000F7B8C File Offset: 0x000F5D8C
		// (set) Token: 0x06002CFB RID: 11515 RVA: 0x000F7B94 File Offset: 0x000F5D94
		public TITraitTemplate traitToGain { readonly get; private set; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002CFC RID: 11516 RVA: 0x000F7B9D File Offset: 0x000F5D9D
		// (set) Token: 0x06002CFD RID: 11517 RVA: 0x000F7BA5 File Offset: 0x000F5DA5
		public TITraitTemplate traitToLose { readonly get; private set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002CFE RID: 11518 RVA: 0x000F7BAE File Offset: 0x000F5DAE
		// (set) Token: 0x06002CFF RID: 11519 RVA: 0x000F7BB6 File Offset: 0x000F5DB6
		public TIResourcesCost resourceCost { readonly get; private set; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x000F7BBF File Offset: 0x000F5DBF
		// (set) Token: 0x06002D01 RID: 11521 RVA: 0x000F7BC7 File Offset: 0x000F5DC7
		public int XPCost { readonly get; private set; }

		// Token: 0x06002D02 RID: 11522 RVA: 0x000F7BD0 File Offset: 0x000F5DD0
		public void SetAugmentationStrings(out string description1, out string description2, out string tooltipDescription, out string costString)
		{
			description1 = string.Empty;
			description2 = string.Empty;
			tooltipDescription = string.Empty;
			if (this.stat != CouncilorAttribute.None)
			{
				description1 = Loc.T("UI.Councilor.StatIncrease");
				description2 = Loc.T("UI.Councilor.StatIncreaseDetail", new object[]
				{
					TIUtilities.InlineAttributeStr(this.stat),
					this.statValue.ToString("N0"),
					TIUtilities.GetAttributeString(this.stat)
				});
				tooltipDescription = Loc.T("UI.Councilor.StatIncreaseTooltip", new object[] { TemplateManager.global.maxCouncilorAttribute });
			}
			if (this.traitToGain != null)
			{
				if (this.traitToGain.requiredProject != null)
				{
					description1 = Loc.T("UI.Councilor.CyberneticAugmentation");
				}
				else
				{
					description1 = TIUtilities.GreenLine(Loc.T("UI.Councilor.GainTrait"));
				}
				description2 = this.traitToGain.displayName;
				tooltipDescription = this.traitToGain.fullTraitSummary;
				if (this.traitToLose != null)
				{
					StringBuilder stringBuilder = new StringBuilder(tooltipDescription);
					stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.Councilor.GainWillRemoveTrait", new object[] { this.traitToLose.displayName })));
					tooltipDescription = stringBuilder.ToString();
				}
			}
			else if (this.traitToLose != null)
			{
				description1 = Loc.T("UI.Councilor.RemoveTrait");
				description2 = this.traitToLose.displayName;
				tooltipDescription = this.traitToLose.fullTraitSummary;
			}
			StringBuilder stringBuilder2 = new StringBuilder(Loc.T("UI.Councilor.AugmentationCost"));
			if (this.XPCost != 0)
			{
				stringBuilder2.Append(Loc.T("UI.Councilor.XPCost", new object[] { this.XPCost.ToString("N0") })).Append(" ");
			}
			if (this.resourceCost != null && this.resourceCost.anyDebit)
			{
				stringBuilder2.Append(this.resourceCost.ToString("Relevant", false, false, null, false, FactionResource.None));
			}
			costString = stringBuilder2.ToString().TrimEnd(Array.Empty<char>());
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000F7DC4 File Offset: 0x000F5FC4
		public CouncilorAugmentationOption(CouncilorAttribute stat, TITraitTemplate trait, float addTraitCostMultiplier, float councilorXPModifier)
		{
			this.stat = stat;
			this.traitToLose = null;
			this.traitToGain = null;
			this.XPCost = 0;
			if (stat != CouncilorAttribute.None)
			{
				this.statValue = 1;
				this.XPCost = Mathf.RoundToInt((float)TemplateManager.global.XPToLevelUp * (1f + councilorXPModifier));
			}
			else
			{
				this.statValue = 0;
			}
			this.resourceCost = new TIResourcesCost();
			if (trait != null)
			{
				if (trait.XPCost > 0 || trait.moneyCost > 0 || trait.influenceCost > 0 || trait.opsCost > 0 || trait.boostCost > 0)
				{
					this.traitToGain = trait;
					this.XPCost = Mathf.RoundToInt((float)trait.XPCost * addTraitCostMultiplier * (1f + councilorXPModifier));
					this.resourceCost.AddCost(FactionResource.Money, (float)trait.moneyCost * addTraitCostMultiplier, true);
					this.resourceCost.AddCost(FactionResource.Influence, (float)trait.influenceCost * addTraitCostMultiplier, true);
					this.resourceCost.AddCost(FactionResource.Operations, (float)trait.opsCost * addTraitCostMultiplier, true);
					this.resourceCost.AddCost(FactionResource.Boost, (float)trait.boostCost * addTraitCostMultiplier, true);
					this.traitToLose = this.traitToGain.requiredTraitForUpgrade;
					return;
				}
				if (trait.XPCost < 0 || trait.moneyCost < 0 || trait.influenceCost < 0 || trait.opsCost < 0 || trait.boostCost < 0)
				{
					this.traitToLose = trait;
					this.XPCost = Mathf.RoundToInt((float)Mathf.Abs(this.traitToLose.XPCost) * (1f + councilorXPModifier));
					this.resourceCost.AddCost(FactionResource.Money, (float)Mathf.Abs(this.traitToLose.moneyCost), true);
					this.resourceCost.AddCost(FactionResource.Influence, (float)Mathf.Abs(this.traitToLose.influenceCost), true);
					this.resourceCost.AddCost(FactionResource.Operations, (float)Mathf.Abs(this.traitToLose.opsCost), true);
					this.resourceCost.AddCost(FactionResource.Boost, (float)Mathf.Abs(this.traitToLose.boostCost), true);
				}
			}
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000F7FC4 File Offset: 0x000F61C4
		public bool CouncilorEligibleForAugmentation(TICouncilorState councilor)
		{
			TIFactionState tifactionState = ((councilor != null) ? councilor.faction : null);
			if (councilor == null || tifactionState == null)
			{
				return false;
			}
			if (this.stat != CouncilorAttribute.None && this.traitToGain == null && this.traitToLose == null && councilor.GetAttribute(this.stat, false, true, true, false, false, false) < TemplateManager.global.maxCouncilorAttribute)
			{
				return true;
			}
			if (this.traitToGain != null)
			{
				TIProjectTemplate requiredProject = this.traitToGain.requiredProject;
				if (requiredProject == null || (requiredProject != null && tifactionState.completedProjects.Count > 0 && tifactionState.completedProjects.Contains(requiredProject)))
				{
					TITraitTemplate requiredTraitForUpgrade = this.traitToGain.requiredTraitForUpgrade;
					List<TITraitTemplate> list = new List<TITraitTemplate>(councilor.traits);
					if (requiredTraitForUpgrade != null)
					{
						list.Remove(requiredTraitForUpgrade);
					}
					int traitGrouping = this.traitToGain.grouping.GetValueOrDefault();
					if ((traitGrouping == 0 || (list.Count > 0 && list.None<TITraitTemplate>(delegate(TITraitTemplate x)
					{
						int? grouping = x.grouping;
						int traitGrouping2 = traitGrouping;
						return (grouping.GetValueOrDefault() == traitGrouping2) & (grouping != null);
					}))) && (requiredProject != null || councilor.GetIndividualTraitChance(this.traitToGain, councilor.faction) > 0f || (requiredTraitForUpgrade != null && councilor.traits.Contains(requiredTraitForUpgrade))))
					{
						return this.traitToLose == null || councilor.traits.Contains(this.traitToLose);
					}
				}
			}
			else if (this.traitToLose != null)
			{
				return councilor.traits.Contains(this.traitToLose);
			}
			return false;
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000F8138 File Offset: 0x000F6338
		public bool CouncilorCanAfford(TICouncilorState councilor)
		{
			return councilor.XP >= this.XPCost && (this.resourceCost == null || this.resourceCost.CanAfford(councilor.faction, 1f, null, float.PositiveInfinity));
		}
	}
}
