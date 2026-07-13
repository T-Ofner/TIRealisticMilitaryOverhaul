using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000715 RID: 1813
	public struct CouncilorView
	{
		// Token: 0x06002BB4 RID: 11188 RVA: 0x000EF1A6 File Offset: 0x000ED3A6
		public CouncilorView(TICouncilorState councilor, TIFactionState playerCouncil)
		{
			this.councilor = councilor;
			this.playerCouncil = playerCouncil;
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06002BB5 RID: 11189 RVA: 0x000EF1B6 File Offset: 0x000ED3B6
		public bool isEnemy
		{
			get
			{
				return this.councilor.faction != this.playerCouncil;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06002BB6 RID: 11190 RVA: 0x000EF1CE File Offset: 0x000ED3CE
		public bool playerCouncilAgent
		{
			get
			{
				return this.councilor.turned && this.councilor.agentForFaction == this.playerCouncil;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06002BB7 RID: 11191 RVA: 0x000EF1F5 File Offset: 0x000ED3F5
		public TIFactionState agentForFaction
		{
			get
			{
				if (!this.councilor.turned || !this.playerCouncil.HasIntelOnCouncilorSecrets(this.councilor))
				{
					return null;
				}
				return this.councilor.agentForFaction;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06002BB8 RID: 11192 RVA: 0x000EF224 File Offset: 0x000ED424
		public bool turned
		{
			get
			{
				return this.playerCouncilAgent || (this.councilor.turned && this.playerCouncil.HasIntelOnCouncilorSecrets(this.councilor));
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x000EF250 File Offset: 0x000ED450
		public bool detained
		{
			get
			{
				return this.councilor.detainingFaction == this.playerCouncil || (this.councilor.detained && this.playerCouncil.HasIntelOnCouncilorDetails(this.councilor));
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06002BBA RID: 11194 RVA: 0x000EF28C File Offset: 0x000ED48C
		public string displayNameMemory
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return this.councilor.displayName;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x000EF2B7 File Offset: 0x000ED4B7
		public string displayNameMemorySentence
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return Loc.T("UI.CouncilorView.UnknownSentence");
				}
				return this.councilor.displayName;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x000EF2E2 File Offset: 0x000ED4E2
		public string displayNameCurrent
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return this.councilor.displayName;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x000EF30D File Offset: 0x000ED50D
		public string displayNameCurrentSentence
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return Loc.T("UI.CouncilorView.UnknownSentence");
				}
				return this.councilor.displayName;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x000EF338 File Offset: 0x000ED538
		public TIFactionState factionMemory
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return null;
				}
				return this.councilor.faction;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x000EF35A File Offset: 0x000ED55A
		public TIFactionState factionCurrent
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return null;
				}
				return this.councilor.faction;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06002BC0 RID: 11200 RVA: 0x000EF37C File Offset: 0x000ED57C
		public string factionIcon64Memory
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return string.Empty;
				}
				return this.councilor.faction.factionIcon64path;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x000EF3A7 File Offset: 0x000ED5A7
		public string factionIcon128Memory
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return string.Empty;
				}
				return this.councilor.faction.factionIcon128path;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06002BC2 RID: 11202 RVA: 0x000EF3D2 File Offset: 0x000ED5D2
		public string factionIcon256Memory
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return string.Empty;
				}
				return this.councilor.faction.factionIcon256path;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x000EF3FD File Offset: 0x000ED5FD
		public string factionIcon64Current
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return TemplateManager.global.pathGeoscapeUnidentifiedCouncilor;
				}
				return this.councilor.faction.factionIcon64path;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x000EF42D File Offset: 0x000ED62D
		public Sprite councilorActionIcon64CurrentSprite
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return AssetCacheManager.unidentifiedCouncilor;
				}
				return this.councilor.faction.factionIcon64;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x000EF458 File Offset: 0x000ED658
		public TICouncilorTypeTemplate councilorJobMemory
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return null;
				}
				return this.councilor.typeTemplate;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06002BC6 RID: 11206 RVA: 0x000EF47A File Offset: 0x000ED67A
		public string councilorJobStringMemory
		{
			get
			{
				if (this.councilorJobMemory == null)
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return this.councilorJobMemory.displayName;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x000EF49A File Offset: 0x000ED69A
		public TICouncilorTypeTemplate councilorJobCurrent
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return null;
				}
				return this.councilor.typeTemplate;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06002BC8 RID: 11208 RVA: 0x000EF4BC File Offset: 0x000ED6BC
		public string councilorJobStringCurrent
		{
			get
			{
				if (this.councilorJobCurrent == null)
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return this.councilorJobCurrent.displayName;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x000EF4DC File Offset: 0x000ED6DC
		public string mapIconResourcePathMemory
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return TemplateManager.global.pathGeoscapeUnidentifiedCouncilor;
				}
				return this.councilor.iconResource;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06002BCA RID: 11210 RVA: 0x000EF507 File Offset: 0x000ED707
		public string mapIconResourcePathCurrent
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return TemplateManager.global.pathGeoscapeUnidentifiedCouncilor;
				}
				return this.councilor.iconResource;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06002BCB RID: 11211 RVA: 0x000EF532 File Offset: 0x000ED732
		public string genericIconResourcePath
		{
			get
			{
				if (this.councilor.isAlien || !this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return TemplateManager.global.pathGeoscapeUnidentifiedCouncilor;
				}
				return this.councilor.genericIconPath;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x000EF56A File Offset: 0x000ED76A
		public string portraitPath
		{
			get
			{
				if (!this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return string.Empty;
				}
				return this.councilor.portraitResource;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x000EF590 File Offset: 0x000ED790
		public CouncilorIllustrationData missionPhaseIllustrationData
		{
			get
			{
				if (!TIMissionPhaseState.InMissionPhase() || !(this.councilor.faction != this.playerCouncil))
				{
					return this.councilor.GetIllustrationData();
				}
				return this.councilor.SetIllustrationData(this.councilor.preMissionPhaseLocation, false, false);
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x000EF5E0 File Offset: 0x000ED7E0
		public string councilorAge
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return this.councilor.age.ToString("N0");
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x000EF623 File Offset: 0x000ED823
		public string councilorHomeTown
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return TIUtilities.GetLocationString(this.councilor.homeRegion, true, false);
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06002BD0 RID: 11216 RVA: 0x000EF655 File Offset: 0x000ED855
		public bool isKnownAlien
		{
			get
			{
				TIFactionState factionCurrent = this.factionCurrent;
				return factionCurrent != null && factionCurrent.IsAlienFaction;
			}
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x000EF668 File Offset: 0x000ED868
		public string factionStringMemory(bool capitalize)
		{
			if (this.factionMemory == null)
			{
				if (!capitalize)
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return Utilities.Capitalize(Loc.T("UI.CouncilorView.Unknown"));
			}
			else
			{
				if (!capitalize)
				{
					return this.factionMemory.displayName;
				}
				return this.factionMemory.displayNameCapitalized;
			}
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x000EF6BC File Offset: 0x000ED8BC
		public string factionStringCurrentKnowledge(bool capitalize, bool color = false)
		{
			if (!(this.factionCurrent == null))
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (color)
				{
					stringBuilder.Append(this.factionCurrent.template.inlineColorString);
				}
				if (!capitalize)
				{
					stringBuilder.Append(this.factionCurrent.displayName);
				}
				else
				{
					stringBuilder.Append(this.factionCurrent.displayNameCapitalized);
				}
				if (color)
				{
					stringBuilder.Append("</color>");
				}
				return stringBuilder.ToString();
			}
			if (!capitalize)
			{
				return Loc.T("UI.CouncilorView.Unknown");
			}
			return Utilities.Capitalize(Loc.T("UI.CouncilorView.Unknown"));
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x000EF754 File Offset: 0x000ED954
		public float EstimateAttributeFromJob(TICouncilorState councilor, CouncilorAttribute attribute)
		{
			switch (attribute)
			{
			case CouncilorAttribute.Persuasion:
				return (float)(councilor.typeTemplate.basePersuasion + councilor.typeTemplate.randPersuasion / 2);
			case CouncilorAttribute.Investigation:
				return (float)(councilor.typeTemplate.baseInvestigation + councilor.typeTemplate.randInvestigation / 2);
			case CouncilorAttribute.Espionage:
				return (float)(councilor.typeTemplate.baseEspionage + councilor.typeTemplate.randEspionage / 2);
			case CouncilorAttribute.Command:
				return (float)(councilor.typeTemplate.baseCommand + councilor.typeTemplate.randCommand / 2);
			case CouncilorAttribute.Administration:
				return (float)(councilor.typeTemplate.baseAdministration + councilor.typeTemplate.randAdministration / 2);
			case CouncilorAttribute.Science:
				return (float)(councilor.typeTemplate.baseScience + councilor.typeTemplate.randScience / 2);
			case CouncilorAttribute.Security:
				return (float)(councilor.typeTemplate.baseSecurity + councilor.typeTemplate.randSecurity / 2);
			case CouncilorAttribute.Loyalty:
				return (float)(councilor.typeTemplate.baseLoyalty + councilor.typeTemplate.randLoyalty / 2);
			case CouncilorAttribute.ApparentLoyalty:
				return (float)(councilor.typeTemplate.baseLoyalty + councilor.typeTemplate.randLoyalty / 2);
			default:
				return 0f;
			}
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000EF88C File Offset: 0x000EDA8C
		public float GetAttribute(CouncilorAttribute attribute)
		{
			if (this.playerCouncil.HasIntelOnCouncilorDetails(this.councilor))
			{
				if (attribute != CouncilorAttribute.Loyalty)
				{
					return (float)this.councilor.GetAttribute(attribute, true, true, true, false, false, false);
				}
				if (this.playerCouncil.HasIntelOnCouncilorSecrets(this.councilor) || (this.councilor.transparentLoyalty && this.councilor.faction == this.playerCouncil))
				{
					return (float)this.councilor.GetAttribute(attribute, true, true, true, false, false, false);
				}
				return (float)this.councilor.GetAttribute(CouncilorAttribute.ApparentLoyalty, true, true, true, false, false, false);
			}
			else
			{
				if (this.playerCouncil.HasMemoryOnCouncilorBasicData(this.councilor))
				{
					return this.EstimateAttributeFromJob(this.councilor, attribute);
				}
				return -1f;
			}
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000EF94C File Offset: 0x000EDB4C
		public string GetAttributeString(CouncilorAttribute attribute)
		{
			float attribute2 = this.GetAttribute(attribute);
			if (attribute2 == -1f)
			{
				return Loc.T("UI.CouncilorView.UnknownSymbol");
			}
			if (!this.playerCouncil.HasIntelOnCouncilorDetails(this.councilor))
			{
				return TIUtilities.RedLine(new StringBuilder(attribute2.ToString()).Append(Loc.T("UI.CouncilorView.UnknownSymbol")).ToString());
			}
			if (attribute != CouncilorAttribute.Loyalty && attribute != CouncilorAttribute.ApparentLoyalty)
			{
				return attribute2.ToString();
			}
			if (this.playerCouncil.HasIntelOnCouncilorSecrets(this.councilor) || (this.councilor.transparentLoyalty && this.councilor.faction == this.playerCouncil))
			{
				return attribute2.ToString();
			}
			return TIUtilities.RedLine(new StringBuilder(attribute2.ToString()).Append(Loc.T("UI.CouncilorView.UnknownSymbol")).ToString());
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x000EFA28 File Offset: 0x000EDC28
		public List<TIMissionTemplate> GetMissionsList(TICouncilorState councilor)
		{
			List<TIMissionTemplate> list = new List<TIMissionTemplate>();
			if (this.playerCouncil.HasIntelOnCouncilorDetails(councilor))
			{
				list = councilor.GetPossibleMissionList(false, true, false, null, false);
			}
			else if (this.playerCouncil.HasMemoryOnCouncilorBasicData(councilor))
			{
				if (councilor.isHuman)
				{
					foreach (TIMissionTemplate timissionTemplate in TemplateManager.IterateByClass<TIMissionTemplate>(true))
					{
						if (timissionTemplate.baseMission && !timissionTemplate.disable)
						{
							list.Add(timissionTemplate);
						}
					}
				}
				foreach (TIMissionTemplate timissionTemplate2 in councilor.typeTemplate.missions)
				{
					if (!list.Contains(timissionTemplate2))
					{
						list.Add(timissionTemplate2);
					}
				}
				list = list.OrderBy<TIMissionTemplate, int>((TIMissionTemplate x) => x.sortOrder).ToList<TIMissionTemplate>();
			}
			if (councilor.faction != this.playerCouncil)
			{
				list = list.Where<TIMissionTemplate>((TIMissionTemplate x) => string.IsNullOrEmpty(x.knowledgeProject) || GameControl.control.activePlayer.finishedProjectNames.Contains(x.knowledgeProject)).ToList<TIMissionTemplate>();
			}
			return list;
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x000EFB80 File Offset: 0x000EDD80
		public string locationString(bool longform)
		{
			if (!TIGameState.Valid(this.location))
			{
				return string.Empty;
			}
			return TIUtilities.GetLocationString(this.location, longform, false);
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x000EFBA2 File Offset: 0x000EDDA2
		public string associatedLocationString
		{
			get
			{
				if (!TIGameState.Valid(this.associatedLocation))
				{
					return string.Empty;
				}
				return TIUtilities.GetLocationString(this.associatedLocation, true, false);
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x000EFBC4 File Offset: 0x000EDDC4
		public TIGameState location
		{
			get
			{
				if (this.playerCouncil == this.councilor.faction)
				{
					return this.councilor.location;
				}
				if (!this.playerCouncil.HasIntelOnCouncilorLocation(this.councilor))
				{
					return null;
				}
				if (TIMissionPhaseState.InMissionPhase())
				{
					return this.councilor.preMissionPhaseLocation;
				}
				return this.councilor.location;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x000EFC28 File Offset: 0x000EDE28
		public TIGameState associatedLocation
		{
			get
			{
				if (this.playerCouncil == this.councilor.faction)
				{
					return this.councilor.location;
				}
				if (!this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return null;
				}
				if (TIMissionPhaseState.InMissionPhase())
				{
					return this.councilor.preMissionPhaseLocation;
				}
				return this.councilor.location;
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06002BDB RID: 11227 RVA: 0x000EFC8C File Offset: 0x000EDE8C
		public bool HasMission
		{
			get
			{
				return this.GetActiveMission != null;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06002BDC RID: 11228 RVA: 0x000EFC9C File Offset: 0x000EDE9C
		public TIMissionState GetActiveMission
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorMission(this.councilor))
				{
					return null;
				}
				if (this.playerCouncil == this.councilor.faction)
				{
					return this.councilor.activeMission;
				}
				if (TIMissionPhaseState.InMissionPhase())
				{
					return null;
				}
				return this.councilor.activeMission;
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x000EFCF8 File Offset: 0x000EDEF8
		public string currentMissionResolveTime
		{
			get
			{
				if (this.playerCouncil.HasIntelOnCouncilorMission(this.councilor))
				{
					TIMissionState activeMission = this.councilor.activeMission;
					string text;
					if (activeMission == null)
					{
						text = null;
					}
					else
					{
						TIDateTime resolveTime = activeMission.resolveTime;
						text = ((resolveTime != null) ? resolveTime.ToCustomDateString() : null);
					}
					return text ?? string.Empty;
				}
				return string.Empty;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06002BDE RID: 11230 RVA: 0x000EFD4C File Offset: 0x000EDF4C
		public TIMissionState GetCompletedMission
		{
			get
			{
				if (!this.playerCouncil.HasIntelOnCouncilorMission(this.councilor))
				{
					return null;
				}
				if (this.playerCouncil == this.councilor.faction)
				{
					return this.councilor.completedMission;
				}
				if (TIMissionPhaseState.InMissionPhase())
				{
					return null;
				}
				return this.councilor.completedMission;
			}
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000EFDA6 File Offset: 0x000EDFA6
		public string GetActiveMissionIcon()
		{
			TIMissionState getActiveMission = this.GetActiveMission;
			return ((getActiveMission != null) ? getActiveMission.missionTemplate.missionIconImagePath_Off : null) ?? string.Empty;
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x000EFDC8 File Offset: 0x000EDFC8
		public TIMissionTemplate currentMissionTemplate
		{
			get
			{
				TIMissionState getActiveMission = this.GetActiveMission;
				if (getActiveMission == null)
				{
					return null;
				}
				return getActiveMission.missionTemplate;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x000EFDDB File Offset: 0x000EDFDB
		public TIGameState currentMissionTarget
		{
			get
			{
				TIMissionState getActiveMission = this.GetActiveMission;
				if (getActiveMission == null)
				{
					return null;
				}
				return getActiveMission.target;
			}
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000EFDF0 File Offset: 0x000EDFF0
		public string GetCurrentMissionString(bool includeTarget = true, bool includeResolveTime = false, bool twoLineTarget = false)
		{
			if (this.GetActiveMission != null)
			{
				if (this.playerCouncil == this.councilor.faction)
				{
					return this.councilor.GetCurrentMissionString(includeTarget, includeResolveTime, twoLineTarget);
				}
				if (this.playerCouncil.HasIntelOnCouncilorMission(this.councilor) && !TIMissionPhaseState.InMissionPhase())
				{
					if (twoLineTarget)
					{
						return Loc.T("UI.CouncilorView.MissionStringWithTarget_TwoLine", new object[] { this.currentMissionDisplayName, this.currentMissionTargetDisplayName });
					}
					return Loc.T("UI.CouncilorView.MissionStringWithTarget", new object[] { this.currentMissionDisplayName, this.currentMissionTargetDisplayName });
				}
			}
			if (this.detained)
			{
				return Loc.T("UI.Councilor.Detained");
			}
			if (!this.playerCouncil.HasIntelOnCouncilorMission(this.councilor))
			{
				return Loc.T("UI.CouncilorView.UnknownMission");
			}
			if (TIMissionPhaseState.InMissionPhase())
			{
				return Loc.T("UI.CouncilorView.NoMission");
			}
			return Loc.T("UI.CouncilorView.NoMissionPhase");
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x000EFEE5 File Offset: 0x000EE0E5
		public string currentMissionDisplayName
		{
			get
			{
				if (this.currentMissionTemplate == null)
				{
					return Loc.T("UI.CouncilorView.UnknownMission");
				}
				return this.currentMissionTemplate.displayName;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06002BE4 RID: 11236 RVA: 0x000EFF05 File Offset: 0x000EE105
		public string currentMissionTargetDisplayName
		{
			get
			{
				if (!(this.currentMissionTarget != null))
				{
					return string.Empty;
				}
				return TIUtilities.GetStateDisplayName(this.currentMissionTarget, this.playerCouncil, false, true, false, false, true);
			}
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000EFF31 File Offset: 0x000EE131
		public bool GrantsMarkedToAssassin()
		{
			return this.playerCouncil.HasIntelOnCouncilorDetails(this.councilor) && this.councilor.GrantsMarkedToAssassin();
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000EFF54 File Offset: 0x000EE154
		public float EvaluateCouncilor()
		{
			float num = 0f;
			List<TIMissionTemplate> missionsList = this.GetMissionsList(this.councilor);
			if (this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
			{
				foreach (TIMissionTemplate timissionTemplate in missionsList)
				{
					CouncilorAttribute primaryAttackerStat = timissionTemplate.primaryAttackerStat;
					num += timissionTemplate.utilityScore * ((primaryAttackerStat == CouncilorAttribute.None) ? 1f : (this.GetAttribute(primaryAttackerStat) / 6f));
				}
				if (this.playerCouncil.HasIntelOnCouncilorDetails(this.councilor))
				{
					num += this.councilor.GetMonthlyIncome(FactionResource.Money) / 100f;
					num += this.councilor.GetMonthlyIncome(FactionResource.Influence) / 50f;
					num += this.councilor.GetMonthlyIncome(FactionResource.Operations) / 50f;
					num += this.councilor.GetMonthlyIncome(FactionResource.Research) / 50f;
					num += this.councilor.GetMonthlyIncome(FactionResource.Boost) / 25f;
					num += this.councilor.GetMonthlyIncome(FactionResource.MissionControl);
					num += this.councilor.GetMonthlyIncome(FactionResource.Projects) * 2f;
				}
				else
				{
					num += 5f;
				}
			}
			else
			{
				num = 25f;
			}
			return num;
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x000F00A8 File Offset: 0x000EE2A8
		public List<TIOrgState> orgs
		{
			get
			{
				if (this.playerCouncil.HasIntelOnCouncilorDetails(this.councilor))
				{
					return this.councilor.orgs;
				}
				return new List<TIOrgState>();
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x000F00D0 File Offset: 0x000EE2D0
		public List<TITraitTemplate> traits
		{
			get
			{
				if (this.playerCouncil.HasIntelOnCouncilorDetails(this.councilor))
				{
					return this.councilor.traits;
				}
				if (this.playerCouncil.HasIntelOnCouncilorBasicData(this.councilor))
				{
					return this.councilor.traits.Where<TITraitTemplate>((TITraitTemplate x) => x.easilyVisible).ToList<TITraitTemplate>();
				}
				return new List<TITraitTemplate>();
			}
		}

		// Token: 0x040020F9 RID: 8441
		private readonly TIFactionState playerCouncil;

		// Token: 0x040020FA RID: 8442
		public readonly TICouncilorState councilor;
	}
}
