using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200075E RID: 1886
	public class TIControlPoint : TIGameState
	{
		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06003601 RID: 13825 RVA: 0x001399CE File Offset: 0x00137BCE
		// (set) Token: 0x06003602 RID: 13826 RVA: 0x001399D6 File Offset: 0x00137BD6
		public TINationState nation { get; private set; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06003603 RID: 13827 RVA: 0x001399DF File Offset: 0x00137BDF
		// (set) Token: 0x06003604 RID: 13828 RVA: 0x001399E7 File Offset: 0x00137BE7
		public TIFactionState faction { get; private set; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06003605 RID: 13829 RVA: 0x001399F0 File Offset: 0x00137BF0
		// (set) Token: 0x06003606 RID: 13830 RVA: 0x001399F8 File Offset: 0x00137BF8
		public bool benefitsDisabled { get; private set; }

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06003607 RID: 13831 RVA: 0x00139A01 File Offset: 0x00137C01
		// (set) Token: 0x06003608 RID: 13832 RVA: 0x00139A09 File Offset: 0x00137C09
		public bool defended { get; private set; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06003609 RID: 13833 RVA: 0x00139A12 File Offset: 0x00137C12
		// (set) Token: 0x0600360A RID: 13834 RVA: 0x00139A1A File Offset: 0x00137C1A
		public TIDateTime crackdownExpiration { get; private set; }

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x0600360B RID: 13835 RVA: 0x00139A23 File Offset: 0x00137C23
		// (set) Token: 0x0600360C RID: 13836 RVA: 0x00139A2B File Offset: 0x00137C2B
		public TIDateTime defendExpiration { get; private set; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x0600360D RID: 13837 RVA: 0x00139A34 File Offset: 0x00137C34
		// (set) Token: 0x0600360E RID: 13838 RVA: 0x00139A3C File Offset: 0x00137C3C
		public ControlPointType controlPointType { get; private set; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x0600360F RID: 13839 RVA: 0x00139A45 File Offset: 0x00137C45
		public override bool isControlPointState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06003610 RID: 13840 RVA: 0x00139A48 File Offset: 0x00137C48
		public override TIFactionState ref_faction
		{
			get
			{
				return this.faction;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06003611 RID: 13841 RVA: 0x00139A50 File Offset: 0x00137C50
		public override TINationState ref_nation
		{
			get
			{
				return this.nation;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x00139A58 File Offset: 0x00137C58
		public override TIRegionState ref_region
		{
			get
			{
				return this.nation.capital;
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06003613 RID: 13843 RVA: 0x00139A65 File Offset: 0x00137C65
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				return this.ref_region.spaceBody;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06003614 RID: 13844 RVA: 0x00139A72 File Offset: 0x00137C72
		public override TIControlPoint ref_controlPoint
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06003615 RID: 13845 RVA: 0x00139A75 File Offset: 0x00137C75
		public override bool hasMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06003616 RID: 13846 RVA: 0x00139A78 File Offset: 0x00137C78
		public bool owned
		{
			get
			{
				return this.faction != null;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06003617 RID: 13847 RVA: 0x00139A86 File Offset: 0x00137C86
		public bool executive
		{
			get
			{
				return this.positionInNation == this.nation.maxControlPointIndex;
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06003618 RID: 13848 RVA: 0x00139A9B File Offset: 0x00137C9B
		public string description
		{
			get
			{
				return this.controlPointTypeDisplayName;
			}
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x00139AA3 File Offset: 0x00137CA3
		public bool EnemyFactionControlPoint(TIFactionState otherFaction)
		{
			return this.owned && !this.faction.permanentAlly(otherFaction);
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x0600361A RID: 13850 RVA: 0x00139ABE File Offset: 0x00137CBE
		public bool nextOpenControlPoint
		{
			get
			{
				return this.nation.FirstNativeControlPoint() == this;
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600361B RID: 13851 RVA: 0x00139AD1 File Offset: 0x00137CD1
		public bool ExecutiveImmunity
		{
			get
			{
				return this.executive && this.nation.numControlPoints > 1;
			}
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x00139AEB File Offset: 0x00137CEB
		public bool CanBeAttacked(TIFactionState faction)
		{
			return !this.executive || this.nation.maxControlPointIndex == 0 || this.nation.FactionsWithControlPoint.Contains(faction);
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x00139B18 File Offset: 0x00137D18
		public bool CanBeEnthralled()
		{
			return (!this.executive || this.nation.maxControlPointIndex == 0 || this.nation.FactionsWithControlPoint.Contains(GameStateManager.AlienProxy())) && !this.faction.permanentAlly(GameStateManager.AlienFaction());
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x00139B68 File Offset: 0x00137D68
		public bool CanBeTerrorized()
		{
			return (!this.executive || this.nation.maxControlPointIndex == 0) && (this.faction == null || (!this.faction.IsAlienProxy && !this.faction.isAlienAppeaser && !this.faction.IsAlienFaction));
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600361F RID: 13855 RVA: 0x00139BC6 File Offset: 0x00137DC6
		public List<TIArmyState> armies
		{
			get
			{
				return this.nation.armies.Where<TIArmyState>((TIArmyState army) => army.controlPointIdx == this.positionInNation).ToList<TIArmyState>();
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06003620 RID: 13856 RVA: 0x00139BE9 File Offset: 0x00137DE9
		public int numArmies
		{
			get
			{
				return this.armies.Count;
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06003621 RID: 13857 RVA: 0x00139BF6 File Offset: 0x00137DF6
		public FactionIdeology ideology
		{
			get
			{
				TIFactionState faction = this.faction;
				if (faction == null)
				{
					return GameStateManager.UndecidedIdeology().ideology;
				}
				return faction.ideology.ideology;
			}
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x00139C18 File Offset: 0x00137E18
		public void InitWithNationState(TINationState nation, int position)
		{
			if (!this.gameStateSubjectCreated)
			{
				TINationTemplate template = nation.template;
				this.templateName = template.dataName;
				this.positionInNation = position;
				this.nation = nation;
				this.controlPointPriorities = new Dictionary<PriorityType, int>(Enums.PriorityTypes.Length);
				for (int i = 0; i < Enums.PriorityTypes.Length; i++)
				{
					this.SetControlPointPriority(Enums.PriorityTypes[i], 0, true, true, false);
				}
				this.SetControlPointType();
			}
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x00139C9C File Offset: 0x00137E9C
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			TIFactionState initialFaction = this.nation.template.initialFaction;
			if (initialFaction != null)
			{
				this.SetFaction(initialFaction, true);
			}
			if (TIGlobalValuesState.Customizations.usingCustomizations && TIGlobalValuesState.Customizations.customFactionStartingNationGroup.Count > 0)
			{
				foreach (KeyValuePair<string, int> keyValuePair in TIGlobalValuesState.Customizations.customFactionStartingNationGroup)
				{
					if (this.nation.template.group == keyValuePair.Value)
					{
						this.SetFaction(GameStateManager.FindByTemplate<TIFactionState>(keyValuePair.Key, false), true);
						this.ResolveDefendControlPointEffect(TIGlobalConfig.globalConfig.defendInterestDistributableDuration_days / this.nation.numControlPoints);
					}
				}
			}
			if (TemplateManager.global.debug_advancedFactionStart)
			{
				if (this.nation.templateName == "USA")
				{
					this.SetFaction(GameStateManager.FindByTemplate<TIFactionState>("ExploitCouncil", false), false);
				}
				if (this.nation.templateName == "EUA" || this.nation.templateName == "DEU")
				{
					this.SetFaction(GameStateManager.FindByTemplate<TIFactionState>("CooperateCouncil", false), false);
				}
				if (this.nation.templateName == "RUS" || this.nation.templateName == "BLR" || this.nation.templateName == "KAZ")
				{
					this.SetFaction(GameStateManager.FindByTemplate<TIFactionState>("AppeaseCouncil", false), false);
				}
				if (this.nation.templateName == "CHN")
				{
					this.SetFaction(GameStateManager.FindByTemplate<TIFactionState>("SubmitCouncil", false), false);
				}
				if (this.nation.templateName == "JPN" || this.nation.templateName == "KOR" || this.nation.templateName == "TWN" || this.nation.templateName == "SGP")
				{
					this.SetFaction(GameStateManager.FindByTemplate<TIFactionState>("DestroyCouncil", false), false);
				}
				if (this.nation.templateName == "GBR" || this.nation.templateName == "AUS" || this.nation.templateName == "CAN" || this.nation.templateName == "NZL")
				{
					this.SetFaction(GameStateManager.FindByTemplate<TIFactionState>("ResistCouncil", false), false);
				}
				if (this.nation.templateName == "IND" || this.nation.templateName == "IDN")
				{
					this.SetFaction(GameStateManager.FindByTemplate<TIFactionState>("EscapeCouncil", false), false);
				}
			}
			this.gameStateSubjectCreated = true;
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x00139F94 File Offset: 0x00138194
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			if (this.nation == null)
			{
				this.RemoveControlPointFromNation();
				return;
			}
			if (this.controlPointPriorities == null)
			{
				this.controlPointPriorities = new Dictionary<PriorityType, int>(Enums.PriorityTypes.Length);
				for (int i = 0; i < Enums.PriorityTypes.Length; i++)
				{
					this.controlPointPriorities[Enums.PriorityTypes[i]] = Mathf.Clamp(0, 0, 3);
				}
				return;
			}
			foreach (PriorityType priorityType in Enums.PriorityTypes)
			{
				if (!this.controlPointPriorities.ContainsKey(priorityType))
				{
					this.controlPointPriorities.Add(priorityType, 0);
				}
			}
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x0013A044 File Offset: 0x00138244
		public override void PostVisualizerCreationInit_6()
		{
			if (this.defended && this.defendExpiration < this.gameTime.currentTime)
			{
				this.EndControlPointDefense();
			}
			if (this.benefitsDisabled && this.crackdownExpiration < this.gameTime.currentTime)
			{
				this.EnableBenefits();
			}
			this.RepairOwnership();
			this.SetDisplayName();
			this.RecordAndFixControlPointValues(false);
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x0013A0B0 File Offset: 0x001382B0
		private void RepairOwnership()
		{
			foreach (TIFactionState tifactionState in from x in GameStateManager.AllFactions()
				where x.controlPoints.Contains(this)
				select x)
			{
				if (tifactionState != this.faction)
				{
					if (tifactionState != null)
					{
						tifactionState.controlPoints.Remove(this);
					}
					Log.Error("CP owner record out of sync with faction: " + ((tifactionState != null) ? tifactionState.displayName : null), Array.Empty<object>());
				}
			}
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x0013A144 File Offset: 0x00138344
		public void SetFaction(TIFactionState newFaction, bool newCampaign = false)
		{
			if (newFaction != this.faction)
			{
				TIFactionState faction = this.faction;
				if (faction != null)
				{
					faction.controlPoints.Remove(this);
					if (!faction.lostControlPoints.ContainsKey(this))
					{
						faction.lostControlPoints.Add(this, TITimeState.Now());
					}
					else
					{
						faction.lostControlPoints[this] = TITimeState.Now();
					}
					faction.ValidateAllOrgs(false);
				}
				this.faction = newFaction;
				GameControl.eventManager.TriggerEvent(new NationControlPointOwnerChanged(this.nation, this), null, new object[]
				{
					this,
					this.nation.capital,
					faction
				}.Where<object>((object x) => x != null).ToArray<object>());
				TIFactionState faction2 = this.faction;
				if (faction2 != null)
				{
					faction2.controlPoints.Add(this);
				}
			}
			if (!newCampaign)
			{
				this.RecordAndFixControlPointValues(false);
				AIDailyFactionPlanner.AIReaction(AIReactionEvent.CheckForCPTrouble, this, newFaction);
			}
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x0013A248 File Offset: 0x00138448
		public List<TIArmyState> RemoveControlPointFromNation()
		{
			List<TIArmyState> armies = this.armies;
			foreach (TIMissionState timissionState in GameStateManager.AllActiveMissions())
			{
				if (timissionState.target == this)
				{
					timissionState.ResolveMission(TIMissionState.AbortReason.ControlPointRemoved, "");
				}
			}
			this.SetFaction(null, false);
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				if (tifactionState.lostControlPoints.ContainsKey(this))
				{
					tifactionState.lostControlPoints.Remove(this);
				}
			}
			this.nation.RemoveControlPointFromNation(this);
			this.nation = null;
			base.ArchiveState(true);
			GameStateManager.RemoveGameState<TIControlPoint>(base.ID, false);
			return armies;
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x0013A320 File Offset: 0x00138520
		public void SetControlPointType()
		{
			int num = this.nation.numControlPoints - this.positionInNation - 1;
			if (this.nation.alienNation)
			{
				this.controlPointType = ControlPointType.Alien;
				return;
			}
			switch (num)
			{
			case 0:
				this.controlPointType = ControlPointType.Executive;
				return;
			case 1:
				if (this.nation.democracy >= 5f)
				{
					this.controlPointType = ControlPointType.Legislature;
					return;
				}
				if (this.nation.education >= 6f && this.nation.cohesion >= 7f)
				{
					this.controlPointType = ControlPointType.TheParty;
					return;
				}
				if (this.nation.education >= 6f && this.nation.cohesion < 7f)
				{
					this.controlPointType = ControlPointType.Oligarchs;
					return;
				}
				this.controlPointType = ControlPointType.Aristocracy;
				return;
			case 2:
				if (this.nation.democracy < 5f)
				{
					this.controlPointType = ControlPointType.SecurityApparatus;
					return;
				}
				if (this.nation.education >= 7f)
				{
					this.controlPointType = ControlPointType.MassMedia;
					return;
				}
				this.controlPointType = ControlPointType.Religion;
				return;
			case 3:
				if (this.nation.democracy < 4f)
				{
					this.controlPointType = ControlPointType.NationalIndustries;
					return;
				}
				if ((double)this.nation.inequality < 3.5 && ((this.nation.perCapitaGDP > 10000f) & (this.nation.education > 7f)))
				{
					this.controlPointType = ControlPointType.TradeUnions;
					return;
				}
				this.controlPointType = ControlPointType.Corporations;
				return;
			case 4:
				if (this.nation.cohesion > 6f)
				{
					this.controlPointType = ControlPointType.Bureaucracy;
					return;
				}
				if (this.nation.cohesion > 3f)
				{
					this.controlPointType = ControlPointType.RegionalAuthorities;
					return;
				}
				if (this.nation.cohesion > 1f || this.nation.unrest < 7f)
				{
					this.controlPointType = ControlPointType.IdentityBlocs;
					return;
				}
				this.controlPointType = ControlPointType.Warlords;
				return;
			case 5:
				if (this.nation.democracy > 9f && this.nation.education > 9f)
				{
					this.controlPointType = ControlPointType.KnowledgeSector;
					return;
				}
				if (this.nation.cohesion > 6f && this.nation.enemies.Any<TINationState>((TINationState x) => x.numControlPoints >= this.nation.numControlPoints))
				{
					this.controlPointType = ControlPointType.DefenseSector;
					return;
				}
				if (this.nation.democracy > 6f && this.nation.education > 7f)
				{
					this.controlPointType = ControlPointType.FinancialSector;
					return;
				}
				if (this.nation.resourceRegions > 0)
				{
					this.controlPointType = ControlPointType.ExtractiveSector;
					return;
				}
				this.controlPointType = ControlPointType.AgriculturalSector;
				return;
			default:
				return;
			}
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x0013A5BE File Offset: 0x001387BE
		public void SetDisplayName()
		{
			this.displayName = Loc.T("UI.Nation.CP.FullName", new object[]
			{
				this.nation.displayName,
				this.controlPointTypeDisplayName
			});
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x0600362B RID: 13867 RVA: 0x0013A5F0 File Offset: 0x001387F0
		public string controlPointTypeDisplayName
		{
			get
			{
				return Loc.T(new StringBuilder("UI.Nation.CP.").Append(this.controlPointType.ToString()).ToString());
			}
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x0013A62A File Offset: 0x0013882A
		public static TIDateTime FindMissionPhaseAfter(TIDateTime inputDate)
		{
			return GameStateManager.FindByTemplate<TITimeEvent>("CouncilorMissionUpdate", false).GetNextEventTime(inputDate);
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x0013A640 File Offset: 0x00138840
		public TIDateTime ResolveCrackdownEffect(int duration_months, TIFactionState crackingFaction, bool voluntary = false, bool skipLogging = false, float hate = 0f)
		{
			this.EndControlPointDefense();
			if (this.benefitsDisabled && TITimeState.Now() > this.crackdownExpiration)
			{
				this.EnableBenefits();
			}
			if (this.nation.alienNation)
			{
				return null;
			}
			TIDateTime tidateTime = TITimeState.Now();
			tidateTime.AddMonths(TemplateManager.global.selfDisableControlPointDuration_months);
			TIDateTime tidateTime2;
			if (this.benefitsDisabled && (!voluntary || this.crackdownExpiration >= tidateTime))
			{
				tidateTime2 = this.crackdownExpiration;
			}
			else
			{
				tidateTime2 = TITimeState.Now();
			}
			tidateTime2.AddMonths(duration_months);
			this.SetCrackdownExpiry(tidateTime2);
			this.benefitsDisabled = true;
			TIFactionState faction = this.faction;
			if (faction != null)
			{
				faction.SetResourceIncomeDataDirty(TINationState.NationalResources);
			}
			GameControl.eventManager.TriggerEvent(new ControlPointDataUpdated(this), null, new object[]
			{
				this.nation,
				this.nation.capital
			});
			if (!voluntary || skipLogging)
			{
				TINotificationQueueState.LogMyControlPointCrackedDown(this, tidateTime2, crackingFaction, hate);
			}
			return this.crackdownExpiration;
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x0013A734 File Offset: 0x00138934
		public void ReenableBenefits()
		{
			TIFactionState faction = this.faction;
			bool flag = faction != null && faction.permaAbandonedNations.Contains(this.nation);
			if (this.benefitsDisabled && this.owned)
			{
				if (flag)
				{
					this.nation.SelfDisableControlPoints(this.faction);
				}
				else
				{
					TINotificationQueueState.LogCrackdownExpires(this);
				}
				AIDailyFactionPlanner.AIReaction(AIReactionEvent.CheckForCPTrouble, this, this.faction);
			}
			if (!flag)
			{
				this.EnableBenefits();
			}
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x0013A7A4 File Offset: 0x001389A4
		public void EnableBenefits()
		{
			if (this.benefitsDisabled)
			{
				this.benefitsDisabled = false;
				TIFactionState faction = this.faction;
				if (faction != null)
				{
					faction.SetResourceIncomeDataDirty(TINationState.NationalResources);
				}
				GameControl.eventManager.TriggerEvent(new NationDataUpdated(this.nation), null, new object[] { this.nation });
				GameControl.eventManager.TriggerEvent(new ControlPointDataUpdated(this), null, new object[]
				{
					this.nation,
					this.nation.capital
				});
			}
			this.crackdownExpiration = null;
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x0013A830 File Offset: 0x00138A30
		private void SetCrackdownExpiry(TIDateTime expiry)
		{
			this.crackdownExpiration = TIControlPoint.FindMissionPhaseAfter(expiry);
			this.crackdownExpiration.AddSeconds(-60.0);
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x0013A854 File Offset: 0x00138A54
		public string ResolveDefendControlPointEffect(int duration_days)
		{
			if (this.defended && TITimeState.Now() >= this.defendExpiration)
			{
				this.EndControlPointDefense();
			}
			TIDateTime tidateTime;
			if (!this.defended || this.defendExpiration == null)
			{
				tidateTime = TITimeState.Now();
			}
			else
			{
				tidateTime = this.defendExpiration;
			}
			this.defended = true;
			tidateTime.AddDays((float)duration_days);
			TITimeEvent titimeEvent = GameStateManager.FindByTemplate<TITimeEvent>("CouncilorMissionUpdate", false);
			this.defendExpiration = titimeEvent.GetNextEventTime(tidateTime);
			this.defendExpiration.AddSeconds(-60.0);
			GameControl.eventManager.TriggerEvent(new ControlPointDataUpdated(this), null, new object[]
			{
				this.nation,
				this.nation.capital
			});
			return this.defendExpiration.ToCustomDateString();
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x0013A91C File Offset: 0x00138B1C
		public void ExpireDefense()
		{
			if (this.owned && this.defended)
			{
				if (this.nation.controlPoints.Where<TIControlPoint>((TIControlPoint x) => x.faction == this.faction && x.defendExpiration == this.defendExpiration).ToList<TIControlPoint>().MaxBy<TIControlPoint, int>((TIControlPoint x) => x.positionInNation) == this)
				{
					TINotificationQueueState.LogControlPointDefenseExpires(this);
				}
			}
			this.EndControlPointDefense();
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x0013A994 File Offset: 0x00138B94
		public void EndControlPointDefense()
		{
			if (this.defended)
			{
				this.defended = false;
				GameControl.eventManager.TriggerEvent(new ControlPointDataUpdated(this), null, new object[]
				{
					this.nation,
					this.nation.capital
				});
			}
			this.defendExpiration = null;
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06003634 RID: 13876 RVA: 0x0013A9E5 File Offset: 0x00138BE5
		public float BaselineMaintenanceCost
		{
			get
			{
				return this.nation.ControlPointMaintenanceCost;
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06003635 RID: 13877 RVA: 0x0013A9F2 File Offset: 0x00138BF2
		public float CurrentMaintenanceCost
		{
			get
			{
				if (!this.benefitsDisabled)
				{
					return this.BaselineMaintenanceCost;
				}
				return 0f;
			}
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x0013AA08 File Offset: 0x00138C08
		public int GetControlPointPriority(PriorityType priority, bool checkValid)
		{
			if (!checkValid || this.nation.ValidPriority(priority))
			{
				return this.controlPointPriorities[priority];
			}
			return 0;
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06003637 RID: 13879 RVA: 0x0013AA29 File Offset: 0x00138C29
		// (set) Token: 0x06003638 RID: 13880 RVA: 0x0013AA31 File Offset: 0x00138C31
		public int totalWeightsForControlPoint { get; private set; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06003639 RID: 13881 RVA: 0x0013AA3A File Offset: 0x00138C3A
		// (set) Token: 0x0600363A RID: 13882 RVA: 0x0013AA42 File Offset: 0x00138C42
		public int numPrioritiesWithWeight { get; private set; }

		// Token: 0x0600363B RID: 13883 RVA: 0x0013AA4C File Offset: 0x00138C4C
		public void SyncAllPriorities(TIControlPoint sourceCP)
		{
			int num = Enums.PriorityTypes.Length - 1;
			for (int i = 0; i < Enums.PriorityTypes.Length; i++)
			{
				PriorityType priorityType = Enums.PriorityTypes[i];
				this.controlPointPriorities[priorityType] = this.SetControlPointPriority(priorityType, sourceCP.GetControlPointPriority(priorityType, false), i == num, true, false);
			}
			this.RecordAndFixControlPointValues(false);
			GameControl.eventManager.TriggerEvent(new ControlPointDataUpdated(this), null, new object[] { this.nation });
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x0013AAC8 File Offset: 0x00138CC8
		public void RecordAndFixControlPointValues(bool alertReset)
		{
			this.totalWeightsForControlPoint = this.controlPointPriorities.Sum<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => this.GetControlPointPriority(x.Key, true));
			this.numPrioritiesWithWeight = this.controlPointPriorities.Count<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => this.GetControlPointPriority(x.Key, true) > 0);
			if (this.totalWeightsForControlPoint == 0)
			{
				this.controlPointPriorities[PriorityType.Economy] = 1;
				this.totalWeightsForControlPoint = 1;
				this.numPrioritiesWithWeight = 1;
				if (alertReset)
				{
					TINotificationQueueState.LogNationsCPPrioritiesReset(this, PriorityType.Economy);
				}
			}
			if (this.numPrioritiesWithWeight > 1)
			{
				foreach (PriorityType priorityType in Enums.PriorityTypes)
				{
					this.diversityBonus[priorityType] = 0f;
					foreach (PriorityType priorityType2 in TIControlPoint.priorityDiversityBonus.Keys)
					{
						if (priorityType2 != priorityType)
						{
							Dictionary<PriorityType, float> dictionary = this.diversityBonus;
							PriorityType priorityType3 = priorityType;
							dictionary[priorityType3] += TIControlPoint.priorityDiversityBonus[priorityType2] * (float)this.GetControlPointPriority(priorityType2, true) / (float)this.totalWeightsForControlPoint;
						}
					}
				}
				return;
			}
			this.diversityBonus = Enums.PriorityTypes.ToDictionary<PriorityType, PriorityType, float>((PriorityType x) => x, (PriorityType x) => 0f);
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x0013AC4C File Offset: 0x00138E4C
		public int SetControlPointPriority(PriorityType priority, int value, bool skipUpdate = false, bool bulkUpdate = false, bool alertReset = false)
		{
			this.controlPointPriorities[priority] = Mathf.Clamp(value, 0, 3);
			if (!bulkUpdate)
			{
				this.RecordAndFixControlPointValues(!skipUpdate && alertReset);
			}
			if (!skipUpdate)
			{
				GameControl.eventManager.TriggerEvent(new ControlPointDataUpdated(this), null, new object[] { this.nation });
			}
			return this.controlPointPriorities[priority];
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x0013ACB0 File Offset: 0x00138EB0
		private void ChangeControlPointPriority(PriorityType priority, int delta, bool cycle)
		{
			if (cycle)
			{
				if (this.controlPointPriorities[priority] + delta > 3)
				{
					this.SetControlPointPriority(priority, 0, false, false, false);
					return;
				}
				if (this.controlPointPriorities[priority] + delta < 0)
				{
					this.SetControlPointPriority(priority, 3, false, false, false);
					return;
				}
			}
			this.SetControlPointPriority(priority, this.controlPointPriorities[priority] + delta, false, false, false);
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x0013AD15 File Offset: 0x00138F15
		public void IncrementControlPointPriority(PriorityType priority)
		{
			if (!this.controlPointPriorities.ContainsKey(priority))
			{
				this.controlPointPriorities[priority] = 0;
			}
			this.ChangeControlPointPriority(priority, 1, true);
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x0013AD3B File Offset: 0x00138F3B
		public void DecrementControlPointPriority(PriorityType priority)
		{
			if (!this.controlPointPriorities.ContainsKey(priority))
			{
				this.controlPointPriorities[priority] = 0;
			}
			this.ChangeControlPointPriority(priority, -1, true);
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x0013AD61 File Offset: 0x00138F61
		public string GetIconPath(bool small64)
		{
			if (!this.owned)
			{
				return TemplateManager.global.pathEmptyControlPoint;
			}
			if (small64)
			{
				return this.faction.factionIcon64path;
			}
			return this.faction.factionIcon128path;
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x0013AD90 File Offset: 0x00138F90
		public Sprite GetIcon(bool forUI, bool largeUI)
		{
			if (!this.owned)
			{
				return AssetCacheManager.controlPointCircle;
			}
			if (!forUI)
			{
				return this.faction.factionIcon128;
			}
			if (!largeUI)
			{
				return this.faction.factionIcon64;
			}
			return this.faction.factionIcon256;
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x0013ADCC File Offset: 0x00138FCC
		public string GetIllustrationPath()
		{
			string text = TemplateManager.global.illus_controlPointPaths[(int)this.controlPointType];
			if (string.IsNullOrEmpty(text))
			{
				return "illustrations/ControlPoint_TheParty";
			}
			return text;
		}

		// Token: 0x040023DC RID: 9180
		public const int minPriorityValue = 0;

		// Token: 0x040023DD RID: 9181
		public const int maxPriorityValue = 3;

		// Token: 0x040023DE RID: 9182
		public int positionInNation;

		// Token: 0x040023E1 RID: 9185
		public Dictionary<PriorityType, int> controlPointPriorities = new Dictionary<PriorityType, int>();

		// Token: 0x040023E7 RID: 9191
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x040023E8 RID: 9192
		private GameTimeManager gameTime;

		// Token: 0x040023EB RID: 9195
		[fsIgnore]
		public Dictionary<PriorityType, float> diversityBonus = new Dictionary<PriorityType, float>();

		// Token: 0x040023EC RID: 9196
		public static readonly Dictionary<PriorityType, float> priorityDiversityBonus = new Dictionary<PriorityType, float>
		{
			{
				PriorityType.Economy,
				0.5f
			},
			{
				PriorityType.Welfare,
				0.2f
			},
			{
				PriorityType.Environment,
				0.2f
			},
			{
				PriorityType.Knowledge,
				0.2f
			},
			{
				PriorityType.Government,
				0.2f
			},
			{
				PriorityType.Unity,
				0.2f
			},
			{
				PriorityType.Military,
				0.2f
			}
		};
	}
}
