using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200017D RID: 381
public class TIFactionTemplate : TIDataTemplate
{
	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001A49C File Offset: 0x0001869C
	public HabPreferences AdjustedHabPreferences
	{
		get
		{
			if (this.adjustedHabPreferences == null)
			{
				if (this.habPreferences != null)
				{
					this.adjustedHabPreferences = this.habPreferences.Copy();
				}
				else
				{
					this.adjustedHabPreferences = new HabPreferences();
				}
				HabPreferences habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.Research] = habPreferences[HabMetric.Research] * this.AIValues[0].gatherScience;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.Operations] = habPreferences[HabMetric.Operations] * this.AIValues[0].gatherOps;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.Influence] = habPreferences[HabMetric.Influence] * this.AIValues[0].gatherInfluence;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.Money] = habPreferences[HabMetric.Money] * this.AIValues[0].gatherMoney;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.Boost] = habPreferences[HabMetric.Boost] * this.AIValues[0].wantSpaceFacilities;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.MissionControl] = habPreferences[HabMetric.MissionControl] * this.AIValues[0].wantSpaceFacilities;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.SpaceResources] = habPreferences[HabMetric.SpaceResources] * this.AIValues[0].wantSpaceFacilities;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.Shipbuilding] = habPreferences[HabMetric.Shipbuilding] * this.AIValues[0].wantSpaceWarCapability;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.LEO] = habPreferences[HabMetric.LEO] * this.AIValues[0].wantSpaceFacilities;
				habPreferences = this.adjustedHabPreferences;
				habPreferences[HabMetric.Defense] = habPreferences[HabMetric.Defense] * this.AIValues[0].wantSpaceWarCapability;
				this.adjustedHabPreferences = this.adjustedHabPreferences.Normalized();
			}
			return this.adjustedHabPreferences;
		}
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x0001A67C File Offset: 0x0001887C
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TIFactionState>();
		}
		return tigameState;
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001A6A0 File Offset: 0x000188A0
	public Color brightColor
	{
		get
		{
			float num = (this.color.r + this.color.g + this.color.b) / 3f;
			if (num >= 0.6f)
			{
				return this.color;
			}
			return Color.Lerp(this.color, Color.white, (0.6f - num) / (1f - num));
		}
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001A705 File Offset: 0x00018905
	public string inlineColorString
	{
		get
		{
			return TIUtilities.GetColorString(this.color);
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0001A712 File Offset: 0x00018912
	public string brightInlineColorString
	{
		get
		{
			return TIUtilities.GetColorString(this.brightColor);
		}
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001A71F File Offset: 0x0001891F
	public string capitalizedFactionName
	{
		get
		{
			return Utilities.Capitalize(this.displayName);
		}
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060005AA RID: 1450 RVA: 0x0001A72C File Offset: 0x0001892C
	public string capitalizedFactionNameCurrent
	{
		get
		{
			return Utilities.Capitalize(base.displayNameCurrentForStartScreen());
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001A739 File Offset: 0x00018939
	public string adjective
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.adjective.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x060005AC RID: 1452 RVA: 0x0001A75A File Offset: 0x0001895A
	public string leaderAddress
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.leaderAddress.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001A77B File Offset: 0x0001897B
	public string campaignPlayerIntroPath
	{
		get
		{
			return new StringBuilder("TIFactionTemplate.CampaignStart.").Append(base.dataName).ToString();
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x060005AE RID: 1454 RVA: 0x0001A797 File Offset: 0x00018997
	public string campaignStartHeadline
	{
		get
		{
			return new StringBuilder("TIFactionTemplate.CampaignStartHeadline.").Append(base.dataName).ToString();
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001A7B3 File Offset: 0x000189B3
	public string leaderName
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.leader.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0001A7D4 File Offset: 0x000189D4
	public string leaderBorn
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.leader.born.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001A7F5 File Offset: 0x000189F5
	public string leaderBackground
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.leader.background.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0001A818 File Offset: 0x00018A18
	public string introduction
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.Introduction.").Append(base.dataName).ToString(), new object[]
			{
				this.displayName,
				this.adjective,
				this.leaderAddress,
				new StringBuilder("<align=\"right\">").Append(this.leaderName).ToString(),
				new StringBuilder("<align=\"right\">").Append(this.quote)
			});
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001A89A File Offset: 0x00018A9A
	public string goal
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.Goal.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0001A8BB File Offset: 0x00018ABB
	public string victory
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.Victory.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001A8DC File Offset: 0x00018ADC
	public string quote
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.Quote.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0001A900 File Offset: 0x00018B00
	public string victoryAnnouncement
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.VictoryNotification.").Append(base.dataName).ToString(), new object[]
			{
				this.leaderAddress,
				this.leaderName,
				this.displayName,
				GameStateManager.AlienFaction().leaderName
			});
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001A95A File Offset: 0x00018B5A
	public string winIllustration
	{
		get
		{
			return new StringBuilder("illustrations/Victory_").Append(base.dataName).ToString();
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0001A976 File Offset: 0x00018B76
	public string fleetNameBase
	{
		get
		{
			return Loc.T(new StringBuilder("TIFactionTemplate.Fleet.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001A997 File Offset: 0x00018B97
	public TICouncilorAppearanceTemplate leaderAppearance
	{
		get
		{
			return TemplateManager.Find<TICouncilorAppearanceTemplate>(this.leaderDataname, false);
		}
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x0001A9A8 File Offset: 0x00018BA8
	public float GetStartingResource(FactionResource resource)
	{
		return this.startingResources.Where<ResourceValue>((ResourceValue item) => item.resource == resource).Sum<ResourceValue>((ResourceValue item2) => item2.value);
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x060005BB RID: 1467 RVA: 0x0001A9FD File Offset: 0x00018BFD
	public string fleetIcon1Resource
	{
		get
		{
			return new StringBuilder(this.fleetIcon).Append("_LVL_1").ToString();
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001AA19 File Offset: 0x00018C19
	public string fleetIcon2Resource
	{
		get
		{
			return new StringBuilder(this.fleetIcon).Append("_LVL_2").ToString();
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x060005BD RID: 1469 RVA: 0x0001AA35 File Offset: 0x00018C35
	public string fleetIcon3Resource
	{
		get
		{
			return new StringBuilder(this.fleetIcon).Append("_LVL_3").ToString();
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x060005BE RID: 1470 RVA: 0x0001AA54 File Offset: 0x00018C54
	public string leaderDescription
	{
		get
		{
			if (GameControl.control.scenarioTemplate.scenarioPrefix != null)
			{
				string text = new StringBuilder("TIFactionTemplate.leader.description.").Append(GameControl.control.scenarioTemplate.scenarioPrefix).Append(base.dataName).ToString();
				string text2 = Loc.T(text);
				if (text2 != text)
				{
					return text2;
				}
			}
			return Loc.T(new StringBuilder("TIFactionTemplate.leader.description.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x0001AAD4 File Offset: 0x00018CD4
	public static string GetShipMaterialSuffix(TIFactionState designingFaction)
	{
		string text = designingFaction.template.hullSkinBase;
		if (designingFaction.IsAlienFaction)
		{
			text = GameStateManager.AlienProxy().template.hullSkinBase;
		}
		else
		{
			string text2 = designingFaction.template.shipMaterialBundlePath;
			foreach (TIFactionTemplate tifactionTemplate in TemplateManager.IterateByClass<TIFactionTemplate>(true))
			{
				if (text2.Contains(tifactionTemplate.hullSkinBase))
				{
					text = tifactionTemplate.hullSkinBase;
					break;
				}
			}
		}
		return text;
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x0001AB64 File Offset: 0x00018D64
	public string GetShipMaterialBundlePath(int hullIndex)
	{
		if (hullIndex < 2)
		{
			return this.shipMaterialBundlePath;
		}
		if (hullIndex == 2)
		{
			return this.shipMaterialBundlePath + TIUtilities.GetContentBundleSuffix(hullIndex);
		}
		return this.shipMaterialBundlePath;
	}

	// Token: 0x040005A5 RID: 1445
	public Color color;

	// Token: 0x040005A6 RID: 1446
	public float colorIntensity;

	// Token: 0x040005A7 RID: 1447
	public string backgroundColor;

	// Token: 0x040005A8 RID: 1448
	public string ideologyName;

	// Token: 0x040005A9 RID: 1449
	public bool isAlien;

	// Token: 0x040005AA RID: 1450
	public bool activePlayerAllowed;

	// Token: 0x040005AB RID: 1451
	public bool tutorialAllowed;

	// Token: 0x040005AC RID: 1452
	public bool allowedSoleAntiAlien;

	// Token: 0x040005AD RID: 1453
	public bool defaultAntiAlien;

	// Token: 0x040005AE RID: 1454
	public string victoryTemplateName;

	// Token: 0x040005AF RID: 1455
	public string spaceOrg;

	// Token: 0x040005B0 RID: 1456
	public string winningOrg;

	// Token: 0x040005B1 RID: 1457
	public string hullSkinBase;

	// Token: 0x040005B2 RID: 1458
	public string armySkinBase;

	// Token: 0x040005B3 RID: 1459
	public string leaderDataname;

	// Token: 0x040005B4 RID: 1460
	public string defaultPresetName;

	// Token: 0x040005B5 RID: 1461
	public int difficulty;

	// Token: 0x040005B6 RID: 1462
	public int playerMood;

	// Token: 0x040005B7 RID: 1463
	public int encMood;

	// Token: 0x040005B8 RID: 1464
	public int hullIndex_default;

	// Token: 0x040005B9 RID: 1465
	public int hullIndex_chem;

	// Token: 0x040005BA RID: 1466
	public int hullIndex_electric;

	// Token: 0x040005BB RID: 1467
	public int hullIndex_fission;

	// Token: 0x040005BC RID: 1468
	public int hullIndex_fusion;

	// Token: 0x040005BD RID: 1469
	public int hullIndex_amat;

	// Token: 0x040005BE RID: 1470
	public string councilIcon64;

	// Token: 0x040005BF RID: 1471
	public string councilIcon64_ui;

	// Token: 0x040005C0 RID: 1472
	public string councilIcon128;

	// Token: 0x040005C1 RID: 1473
	public string councilIcon128_ui;

	// Token: 0x040005C2 RID: 1474
	public string councilIcon256;

	// Token: 0x040005C3 RID: 1475
	public string councilIcon256_ui;

	// Token: 0x040005C4 RID: 1476
	public string fleetIcon;

	// Token: 0x040005C5 RID: 1477
	public string stationIcon;

	// Token: 0x040005C6 RID: 1478
	public string baseIcon;

	// Token: 0x040005C7 RID: 1479
	public string genericCouncilorIcon;

	// Token: 0x040005C8 RID: 1480
	public string habSectorIcon;

	// Token: 0x040005C9 RID: 1481
	public string cursorPath;

	// Token: 0x040005CA RID: 1482
	public string cinematicsPath;

	// Token: 0x040005CB RID: 1483
	public string gradientPath;

	// Token: 0x040005CC RID: 1484
	public string winMissionPath;

	// Token: 0x040005CD RID: 1485
	public string fanfarePath;

	// Token: 0x040005CE RID: 1486
	public string shipMaterialBundlePath;

	// Token: 0x040005CF RID: 1487
	public List<ResourceValue> startingResources = new List<ResourceValue>();

	// Token: 0x040005D0 RID: 1488
	public List<ResourceValue> baseAnnualIncomes = new List<ResourceValue>();

	// Token: 0x040005D1 RID: 1489
	public List<AIValues> AIValues = new List<AIValues>();

	// Token: 0x040005D2 RID: 1490
	public string smallShipNameListIdx = "Alien1";

	// Token: 0x040005D3 RID: 1491
	public string mediumShipNameListIdx = "Alien1";

	// Token: 0x040005D4 RID: 1492
	public string largeShipNameListIdx = "Alien1";

	// Token: 0x040005D5 RID: 1493
	public string habNameListIdx = "Alien1";

	// Token: 0x040005D6 RID: 1494
	public List<List<string>> guaranteedMissions = new List<List<string>>();

	// Token: 0x040005D7 RID: 1495
	public List<string> firstTechNames = new List<string>();

	// Token: 0x040005D8 RID: 1496
	public List<string> winnerTechNames = new List<string>();

	// Token: 0x040005D9 RID: 1497
	public HabPreferences habPreferences;

	// Token: 0x040005DA RID: 1498
	private HabPreferences adjustedHabPreferences;
}
