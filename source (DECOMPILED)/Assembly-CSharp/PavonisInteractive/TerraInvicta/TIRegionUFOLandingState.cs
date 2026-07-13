using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta.Tasks;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000770 RID: 1904
	public class TIRegionUFOLandingState : TIRegionAlienAssetState
	{
		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06003ABB RID: 15035 RVA: 0x0015A1F0 File Offset: 0x001583F0
		// (set) Token: 0x06003ABC RID: 15036 RVA: 0x0015A1F8 File Offset: 0x001583F8
		public bool landingPresent { get; private set; }

		// Token: 0x06003ABD RID: 15037 RVA: 0x0015A201 File Offset: 0x00158401
		public override string GetIconResourcePath(TIFactionState faction)
		{
			return TemplateManager.global.pathGeoscapeUFOLanding;
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x0015A20D File Offset: 0x0015840D
		public override string GetIllustrationPath(TIFactionState faction)
		{
			return TemplateManager.global.illus_landedUFO;
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06003ABF RID: 15039 RVA: 0x0015A219 File Offset: 0x00158419
		public override bool isRegionLandedUFO
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06003AC0 RID: 15040 RVA: 0x0015A21C File Offset: 0x0015841C
		public override TIRegionUFOLandingState ref_UFOLanding
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x0015A21F File Offset: 0x0015841F
		public void InitWithRegionState(TIRegionState region)
		{
			if (!this.gameStateSubjectCreated)
			{
				this.templateName = region.template.dataName;
				base.region = region;
				this.gameStateSubjectCreated = true;
			}
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x0015A248 File Offset: 0x00158448
		public override void PostInitializationInit_4()
		{
			if (this.landingPresent)
			{
				if (this.deployingArmy)
				{
					GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnAlienArmyDeployed), this.deployArmyEvent, null, true, false);
				}
				if (this.supportingArmyBuildup)
				{
					GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.CompleteArmyDeployment), this.expireLandingEvent, null, true, false);
				}
			}
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x0015A2AB File Offset: 0x001584AB
		public override bool Extant()
		{
			return this.landingPresent;
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06003AC4 RID: 15044 RVA: 0x0015A2B3 File Offset: 0x001584B3
		public TINationState alienNation
		{
			get
			{
				return GameStateManager.AlienNation();
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06003AC5 RID: 15045 RVA: 0x0015A2BC File Offset: 0x001584BC
		public string deployArmyEvent
		{
			get
			{
				return new StringBuilder("Aliens Deploy Army").Append(base.ID.ToString()).ToString();
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06003AC6 RID: 15046 RVA: 0x0015A2F4 File Offset: 0x001584F4
		public string expireLandingEvent
		{
			get
			{
				return new StringBuilder("Expire Alien Landing").Append(base.ID.ToString()).ToString();
			}
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x0015A32C File Offset: 0x0015852C
		public void TriggerLanding(float overrideTime = -1f)
		{
			this.landingPresent = true;
			this.currentHP = 1200f;
			TIFactionState[] array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetIntel(this, 1f, null, false);
			}
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { base.region });
			TIDateTime tidateTime = TITimeState.Now();
			if (overrideTime <= 0f)
			{
				tidateTime.AddDays((float)TemplateManager.global.daysToFieldArmyFromUFO);
			}
			else
			{
				tidateTime.AddDays(overrideTime);
			}
			TITimeEvent.CreateNewTimeEvent(tidateTime, this, null, null, this.deployArmyEvent, true, false, TITimeQueueRepeatType.None, 1, true, false);
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnAlienArmyDeployed), this.deployArmyEvent, null, true, false);
			GameStateManager.AllFactions().ToList<TIFactionState>().ForEach(delegate(TIFactionState x)
			{
				x.CompleteMilestone(CampaignMilestone.AliensLandArmy);
			});
			TINotificationQueueState.LogUFOLanding(base.region);
			this.deployingArmy = true;
			if (!base.region.nation.alienNation && !base.region.nation.allies.Contains(this.alienNation) && !base.region.nation.wars.Contains(this.alienNation))
			{
				if (!this.alienNation.extant)
				{
					this.alienNation.SetCapital(base.region);
				}
				GameStateManager.AlienNation().DeclareFullWar(GameStateManager.AlienFaction(), base.region.nation);
			}
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x0015A4B8 File Offset: 0x001586B8
		public void OnAlienArmyDeployed(TimeEventStart e)
		{
			TIDateTime tidateTime = TITimeState.Now();
			tidateTime.AddDays((float)TemplateManager.global.daysToPrepareFullArmyFromUFO);
			TIAlienArmyState tialienArmyState = null;
			if (e.eventObject == this && this.Extant())
			{
				for (int i = 0; i < TemplateManager.global.alienArmiesFromLanding; i++)
				{
					tialienArmyState = GameStateManager.CreateNewGameState<TIAlienArmyState>();
					tialienArmyState.SpawnArmy(base.region);
				}
				TINotificationQueueState.LogAlienArmySpawned(tialienArmyState);
			}
			if (!base.region.nation.alienNation && !base.region.nation.allies.Contains(this.alienNation) && !base.region.nation.wars.Contains(this.alienNation))
			{
				if (!this.alienNation.extant)
				{
					this.alienNation.SetCapital(base.region);
				}
				GameStateManager.AlienNation().DeclareFullWar(GameStateManager.AlienFaction(), base.region.nation);
			}
			else
			{
				foreach (TINationState tinationState in base.region.nation.allies)
				{
					if (!tinationState.wars.Contains(GameStateManager.AlienNation()))
					{
						TIWarState tiwarState = base.region.nation.findWarsWith(GameStateManager.AlienNation()).FirstOrDefault<TIWarState>();
						if (tiwarState != null)
						{
							TIFactionState executiveFaction = tinationState.executiveFaction;
							if (executiveFaction != null && !executiveFaction.permanentAlly(GameStateManager.AlienFaction()))
							{
								tinationState.JoinWar(tinationState.executiveFaction, base.region.nation, tiwarState);
							}
						}
					}
				}
			}
			this.deployingArmy = false;
			this.supportingArmyBuildup = true;
			TITimeEvent.CreateNewTimeEvent(tidateTime, this, null, null, this.expireLandingEvent, true, false, TITimeQueueRepeatType.None, 1, true, false);
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.CompleteArmyDeployment), this.expireLandingEvent, null, true, false);
			GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnAlienArmyDeployed), this.deployArmyEvent);
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x0015A6C8 File Offset: 0x001588C8
		public void CompleteArmyDeployment(TimeEventStart e)
		{
			GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.CompleteArmyDeployment), this.expireLandingEvent);
			this.supportingArmyBuildup = false;
			this.ExpireUFOLandingForAll();
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x0015A6F4 File Offset: 0x001588F4
		public void ExpireUFOLandingForAll()
		{
			this.landingPresent = false;
			foreach (TIFactionState tifactionState in GameStateManager.IterateByClass<TIFactionState>(false))
			{
				tifactionState.ExpireIntel(this, true);
			}
			foreach (TIArmyState tiarmyState in base.region.armies)
			{
				using (List<OperationData>.Enumerator enumerator3 = tiarmyState.currentOperations.ToList<OperationData>().GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current.target == this)
						{
							tiarmyState.ClearOperations();
						}
					}
				}
			}
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { base.region });
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x0015A800 File Offset: 0x00158A00
		public override float GetArmyAssaultDefenseScore()
		{
			return 12f + ((base.region.terrain == TerrainType.Rugged) ? 3f : 0f);
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x0015A824 File Offset: 0x00158A24
		public override string ResolveAssault(TIGameState assaultingState, TIFactionState assaultingFaction, TIMissionOutcome outcome)
		{
			string empty = string.Empty;
			GameControl.eventManager.TriggerEvent(new TIGameStateAttacking(this), null, new object[] { assaultingState });
			GameControl.eventManager.TriggerEvent(new AlienLandingDamaged(this), null, new object[] { this });
			if (outcome >= TIMissionOutcome.Success)
			{
				TINotificationQueueState.LogUFOLandingAssaulted(assaultingState, assaultingFaction, this);
				if (assaultingFaction != null && (assaultingState.ref_councilor == assaultingState || assaultingState.ref_army == assaultingState))
				{
					foreach (CampaignMilestone campaignMilestone in this.CampaignMilestonesGrantedOnCapture(assaultingFaction, outcome))
					{
						assaultingFaction.CompleteMilestone(campaignMilestone);
					}
				}
				if (!assaultingState.isCouncilorState)
				{
					this.ref_faction.GainFactionHate(assaultingState.ref_faction, TemplateManager.global.factionHateForDestroyLandedUFO, false, "Landed UFO Assaulted", true);
				}
				if (assaultingFaction != null)
				{
					AIDailyFactionPlanner.AIReaction(AIReactionEvent.AlienCarrierDestroyed, this.ref_faction, assaultingFaction);
				}
				this.ExpireUFOLandingForAll();
				if (this.alienNation.extant)
				{
					return empty;
				}
				if (this.alienNation.armies.Count<TIArmyState>((TIArmyState x) => x.AlienRegularArmy) != 0)
				{
					return empty;
				}
				using (List<TIWarState>.Enumerator enumerator2 = this.alienNation.currentWarStates.ToList<TIWarState>().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						TIWarState tiwarState = enumerator2.Current;
						this.alienNation.WhitePeace(this.ref_faction, tiwarState, false);
					}
					return empty;
				}
			}
			if (outcome == TIMissionOutcome.Failure)
			{
				this.currentHP = Mathf.Clamp(this.currentHP - TIUtilities.RandomFloatValue() * 10f, 1f, 1200f);
			}
			return empty;
		}

		// Token: 0x06003ACD RID: 15053 RVA: 0x0015A9F8 File Offset: 0x00158BF8
		public bool Bombed(TISpaceFleetState bombingState, float damageValue)
		{
			this.currentHP -= damageValue;
			if (damageValue > 0f)
			{
				GameControl.eventManager.TriggerEvent(new AlienLandingDamaged(this), null, new object[] { this });
			}
			if (this.currentHP <= 0f)
			{
				this.ref_faction.GainFactionHate(bombingState.faction, TemplateManager.global.factionHateForDestroyLandedUFO, false, "UFO Landing Bombed", true);
				AIDailyFactionPlanner.AIReaction(AIReactionEvent.AlienCarrierDestroyed, this.ref_faction, bombingState.faction);
				TINotificationQueueState.LogUFOLandingBombed(bombingState, this);
				this.ExpireUFOLandingForAll();
				if (!this.alienNation.extant)
				{
					if (this.alienNation.armies.Count<TIArmyState>((TIArmyState x) => x.AlienRegularArmy) == 0)
					{
						foreach (TIWarState tiwarState in this.alienNation.currentWarStates.ToList<TIWarState>())
						{
							this.alienNation.WhitePeace(this.ref_faction, tiwarState, false);
						}
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x0015AB28 File Offset: 0x00158D28
		public override List<CampaignMilestone> CampaignMilestonesGrantedOnCapture(TIFactionState assaultingFaction, TIMissionOutcome outcome = TIMissionOutcome.Success)
		{
			List<CampaignMilestone> list = new List<CampaignMilestone>();
			if (outcome >= TIMissionOutcome.Success)
			{
				list.Add(CampaignMilestone.AccessAlienShip);
				list.Add(CampaignMilestone.AccessAlienTech);
				list.Add(CampaignMilestone.AccessGriffinCorpus);
				if (assaultingFaction.CanDetectAlien)
				{
					list.Add(CampaignMilestone.AccessHydraCorpus);
				}
			}
			if (outcome >= TIMissionOutcome.CriticalSuccess)
			{
				list.Add(CampaignMilestone.AccessLiveGriffin);
				if (assaultingFaction.CanCaptureAlien)
				{
					list.Add(CampaignMilestone.AccessLiveHydra);
				}
			}
			return list;
		}

		// Token: 0x04002539 RID: 9529
		[SerializeField]
		private bool deployingArmy;

		// Token: 0x0400253A RID: 9530
		[SerializeField]
		private bool supportingArmyBuildup;

		// Token: 0x0400253B RID: 9531
		private const float maxHP = 1200f;

		// Token: 0x0400253C RID: 9532
		public float currentHP;
	}
}
