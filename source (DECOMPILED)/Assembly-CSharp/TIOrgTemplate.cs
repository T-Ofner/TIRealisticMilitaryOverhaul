using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200028D RID: 653
public class TIOrgTemplate : TIDataTemplate
{
	// Token: 0x060008F6 RID: 2294 RVA: 0x0002A804 File Offset: 0x00028A04
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TIOrgState>();
		}
		return tigameState;
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0002A828 File Offset: 0x00028A28
	public override bool IsValid(out string error)
	{
		error = string.Empty;
		if (this.orgType == OrgType.Any)
		{
			error = "Must set orgType for " + base.dataName;
			return false;
		}
		return true;
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0002A84E File Offset: 0x00028A4E
	public TITechTemplate requiredTechTemplate
	{
		get
		{
			if (!string.IsNullOrEmpty(this.requiredTechName))
			{
				return TemplateManager.Find<TITechTemplate>(this.requiredTechName, false);
			}
			return null;
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x060008F9 RID: 2297 RVA: 0x0002A86B File Offset: 0x00028A6B
	public TIProjectTemplate projectGranted
	{
		get
		{
			if (!string.IsNullOrEmpty(this.projectGrantedName))
			{
				return TemplateManager.Find<TIProjectTemplate>(this.projectGrantedName, false);
			}
			return null;
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x060008FA RID: 2298 RVA: 0x0002A888 File Offset: 0x00028A88
	public List<TITraitTemplate> requiredTraitTemplates
	{
		get
		{
			List<TITraitTemplate> list = new List<TITraitTemplate>();
			foreach (string text in this.requiredOwnerTraits)
			{
				if (!string.IsNullOrEmpty(text))
				{
					TITraitTemplate titraitTemplate = TemplateManager.Find<TITraitTemplate>(text, false);
					if (titraitTemplate != null)
					{
						list.Add(titraitTemplate);
					}
					else
					{
						Log.Error("Bad traitName " + text + " in requiredTraitTemplates in " + base.dataName, Array.Empty<object>());
					}
				}
			}
			return list;
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x060008FB RID: 2299 RVA: 0x0002A8F4 File Offset: 0x00028AF4
	public List<TITraitTemplate> prohibitedTraitTemplates
	{
		get
		{
			List<TITraitTemplate> list = new List<TITraitTemplate>();
			foreach (string text in this.prohibitedOwnerTraits)
			{
				if (!string.IsNullOrEmpty(text))
				{
					TITraitTemplate titraitTemplate = TemplateManager.Find<TITraitTemplate>(text, false);
					if (titraitTemplate != null)
					{
						list.Add(titraitTemplate);
					}
					else
					{
						Log.Error("Bad traitName " + text + " in prohibitedOwnerTraits in " + base.dataName, Array.Empty<object>());
					}
				}
			}
			return list;
		}
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x060008FC RID: 2300 RVA: 0x0002A960 File Offset: 0x00028B60
	public string displayNameWithArticle
	{
		get
		{
			string text = new StringBuilder("TIOrgTemplate.displayNameWithArticle.").Append(base.dataName).ToString();
			string text2 = Loc.T(text);
			if (!(text2 == text))
			{
				return text2;
			}
			return this.displayName;
		}
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x0002A9A0 File Offset: 0x00028BA0
	public bool CanSpawn()
	{
		return this.requiredTechTemplate == null || (this.requiredTechTemplate != null && GameStateManager.GlobalResearch().IsTechFinished(this.requiredTechTemplate));
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x060008FE RID: 2302 RVA: 0x0002A9C8 File Offset: 0x00028BC8
	public List<TIMissionTemplate> missionsGranted
	{
		get
		{
			List<TIMissionTemplate> list = new List<TIMissionTemplate>();
			foreach (string text in this.missionsGrantedNames)
			{
				if (!string.IsNullOrEmpty(text))
				{
					TIMissionTemplate timissionTemplate = TemplateManager.Find<TIMissionTemplate>(text, false);
					if (timissionTemplate != null)
					{
						if (!list.Contains(timissionTemplate))
						{
							list.Add(timissionTemplate);
						}
					}
					else
					{
						Log.Error("Bad mission entry " + text + " in " + base.dataName, Array.Empty<object>());
					}
				}
			}
			return list;
		}
	}

	// Token: 0x04000659 RID: 1625
	public bool randomized;

	// Token: 0x0400065A RID: 1626
	public OrgType orgType;

	// Token: 0x0400065B RID: 1627
	public int tier;

	// Token: 0x0400065C RID: 1628
	public float takeoverDefense;

	// Token: 0x0400065D RID: 1629
	public string homeRegionMapTemplateName;

	// Token: 0x0400065E RID: 1630
	public bool requiresNationality;

	// Token: 0x0400065F RID: 1631
	public string[] requiredOwnerTraits = new string[0];

	// Token: 0x04000660 RID: 1632
	public string[] prohibitedOwnerTraits = new string[0];

	// Token: 0x04000661 RID: 1633
	public string requiredTechName;

	// Token: 0x04000662 RID: 1634
	public bool allowedOnMarket;

	// Token: 0x04000663 RID: 1635
	public List<FactionIdeology> affinities = new List<FactionIdeology>();

	// Token: 0x04000664 RID: 1636
	public List<FactionIdeology> restricted = new List<FactionIdeology>();

	// Token: 0x04000665 RID: 1637
	public float costMoney;

	// Token: 0x04000666 RID: 1638
	public int randCostMoney;

	// Token: 0x04000667 RID: 1639
	public float costInfluence;

	// Token: 0x04000668 RID: 1640
	public int randCostInfluence;

	// Token: 0x04000669 RID: 1641
	public float costOps;

	// Token: 0x0400066A RID: 1642
	public int randCostOps;

	// Token: 0x0400066B RID: 1643
	public float costBoost;

	// Token: 0x0400066C RID: 1644
	public int randCostBoost;

	// Token: 0x0400066D RID: 1645
	public float chanceIncomeMoney;

	// Token: 0x0400066E RID: 1646
	public float incomeMoney;

	// Token: 0x0400066F RID: 1647
	public int randIncomeMoney;

	// Token: 0x04000670 RID: 1648
	public float chanceIncomeInfluence;

	// Token: 0x04000671 RID: 1649
	public float incomeInfluence;

	// Token: 0x04000672 RID: 1650
	public int randIncomeInfluence;

	// Token: 0x04000673 RID: 1651
	public float chanceIncomeOps;

	// Token: 0x04000674 RID: 1652
	public float incomeOps;

	// Token: 0x04000675 RID: 1653
	public int randIncomeOps;

	// Token: 0x04000676 RID: 1654
	public float chanceIncomeBoost;

	// Token: 0x04000677 RID: 1655
	public float incomeBoost;

	// Token: 0x04000678 RID: 1656
	public int randIncomeBoost;

	// Token: 0x04000679 RID: 1657
	public float chanceIncomeMissionControl;

	// Token: 0x0400067A RID: 1658
	public float incomeMissionControl;

	// Token: 0x0400067B RID: 1659
	public int randIncomeMissionControl;

	// Token: 0x0400067C RID: 1660
	public float chanceIncomeResearch;

	// Token: 0x0400067D RID: 1661
	public float incomeResearch;

	// Token: 0x0400067E RID: 1662
	public int randIncomeResearch;

	// Token: 0x0400067F RID: 1663
	public int projectsGranted;

	// Token: 0x04000680 RID: 1664
	public float XPModifier;

	// Token: 0x04000681 RID: 1665
	public float chancePersuasion;

	// Token: 0x04000682 RID: 1666
	public int persuasion;

	// Token: 0x04000683 RID: 1667
	public int randPersuasion;

	// Token: 0x04000684 RID: 1668
	public float chanceCommand;

	// Token: 0x04000685 RID: 1669
	public int command;

	// Token: 0x04000686 RID: 1670
	public int randCommand;

	// Token: 0x04000687 RID: 1671
	public float chanceInvestigation;

	// Token: 0x04000688 RID: 1672
	public int investigation;

	// Token: 0x04000689 RID: 1673
	public int randInvestigation;

	// Token: 0x0400068A RID: 1674
	public float chanceEspionage;

	// Token: 0x0400068B RID: 1675
	public int espionage;

	// Token: 0x0400068C RID: 1676
	public int randEspionage;

	// Token: 0x0400068D RID: 1677
	public float chanceAdministration;

	// Token: 0x0400068E RID: 1678
	public int administration;

	// Token: 0x0400068F RID: 1679
	public int randAdministration;

	// Token: 0x04000690 RID: 1680
	public float chanceScience;

	// Token: 0x04000691 RID: 1681
	public int science;

	// Token: 0x04000692 RID: 1682
	public int randScience;

	// Token: 0x04000693 RID: 1683
	public float chanceSecurity;

	// Token: 0x04000694 RID: 1684
	public int security;

	// Token: 0x04000695 RID: 1685
	public int randSecurity;

	// Token: 0x04000696 RID: 1686
	public float chanceEconomyBonus;

	// Token: 0x04000697 RID: 1687
	public float economyBonus;

	// Token: 0x04000698 RID: 1688
	public float randEconomyBonus;

	// Token: 0x04000699 RID: 1689
	public float chanceWelfareBonus;

	// Token: 0x0400069A RID: 1690
	public float welfareBonus;

	// Token: 0x0400069B RID: 1691
	public float randWelfareBonus;

	// Token: 0x0400069C RID: 1692
	public float chanceEnvironmentBonus;

	// Token: 0x0400069D RID: 1693
	public float environmentBonus;

	// Token: 0x0400069E RID: 1694
	public float randEnvironmentBonus;

	// Token: 0x0400069F RID: 1695
	public float chanceKnowledgeBonus;

	// Token: 0x040006A0 RID: 1696
	public float knowledgeBonus;

	// Token: 0x040006A1 RID: 1697
	public float randKnowledgeBonus;

	// Token: 0x040006A2 RID: 1698
	public float chanceGovernmentBonus;

	// Token: 0x040006A3 RID: 1699
	public float governmentBonus;

	// Token: 0x040006A4 RID: 1700
	public float randGovernmentBonus;

	// Token: 0x040006A5 RID: 1701
	public float chanceUnityBonus;

	// Token: 0x040006A6 RID: 1702
	public float unityBonus;

	// Token: 0x040006A7 RID: 1703
	public float randUnityBonus;

	// Token: 0x040006A8 RID: 1704
	public float chanceMilitaryBonus;

	// Token: 0x040006A9 RID: 1705
	public float militaryBonus;

	// Token: 0x040006AA RID: 1706
	public float randMilitaryBonus;

	// Token: 0x040006AB RID: 1707
	public float chanceOppressionBonus;

	// Token: 0x040006AC RID: 1708
	public float oppressionBonus;

	// Token: 0x040006AD RID: 1709
	public float randOppressionBonus;

	// Token: 0x040006AE RID: 1710
	public float chanceSpoilsBonus;

	// Token: 0x040006AF RID: 1711
	public float spoilsBonus;

	// Token: 0x040006B0 RID: 1712
	public float randSpoilsBonus;

	// Token: 0x040006B1 RID: 1713
	public float chanceSpaceDevBonus;

	// Token: 0x040006B2 RID: 1714
	public float spaceDevBonus;

	// Token: 0x040006B3 RID: 1715
	public float randSpaceDevBonus;

	// Token: 0x040006B4 RID: 1716
	public float chanceSpaceflightBonus;

	// Token: 0x040006B5 RID: 1717
	public float spaceflightBonus;

	// Token: 0x040006B6 RID: 1718
	public float randSpaceflightBonus;

	// Token: 0x040006B7 RID: 1719
	public float chanceMCBonus;

	// Token: 0x040006B8 RID: 1720
	public float MCBonus;

	// Token: 0x040006B9 RID: 1721
	public float randMCBonus;

	// Token: 0x040006BA RID: 1722
	public float chanceMiningBonus;

	// Token: 0x040006BB RID: 1723
	public float miningBonus;

	// Token: 0x040006BC RID: 1724
	public float randMiningBonus;

	// Token: 0x040006BD RID: 1725
	public TechBonus[] techBonuses = new TechBonus[0];

	// Token: 0x040006BE RID: 1726
	public string[] missionsGrantedNames = new string[0];

	// Token: 0x040006BF RID: 1727
	public bool grantsMarked;

	// Token: 0x040006C0 RID: 1728
	public string projectGrantedName;

	// Token: 0x040006C1 RID: 1729
	public string iconResource;
}
