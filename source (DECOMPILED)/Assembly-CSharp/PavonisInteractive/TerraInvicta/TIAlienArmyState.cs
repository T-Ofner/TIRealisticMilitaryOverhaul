using System;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200075C RID: 1884
	public class TIAlienArmyState : TIArmyState
	{
		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06003537 RID: 13623 RVA: 0x00132820 File Offset: 0x00130A20
		public override float techLevel
		{
			get
			{
				return Mathf.Min(TemplateManager.global.alienArmyTechCap, TemplateManager.global.alienArmyTechLevel + TemplateManager.global.alienArmyTechFromAbductions * (float)this.faction.abductions);
			}
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x00132853 File Offset: 0x00130A53
		public override bool LegalRegion(TIRegionState region)
		{
			return !GameStateManager.AlienNation().extant || base.LegalRegion(region);
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06003539 RID: 13625 RVA: 0x0013286A File Offset: 0x00130A6A
		public override bool CanTakeOffensiveAction
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600353A RID: 13626 RVA: 0x0013286D File Offset: 0x00130A6D
		public override float adjustedTechLevel
		{
			get
			{
				return this.techLevel;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600353B RID: 13627 RVA: 0x00132875 File Offset: 0x00130A75
		public override TINationState homeNation
		{
			get
			{
				return GameStateManager.AlienNation();
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x0600353C RID: 13628 RVA: 0x0013287C File Offset: 0x00130A7C
		public override float investmentArmyFactor
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x0600353D RID: 13629 RVA: 0x00132883 File Offset: 0x00130A83
		public override float investmentNavyFactor
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x0013288A File Offset: 0x00130A8A
		public override bool CanHeal()
		{
			return this.strength > 0f && this.strength < 1f && !this.InBattleWithArmies() && !this.OccupyingRegion(true) && base.CurrentOperations().Count == 0;
		}

		// Token: 0x0600353F RID: 13631 RVA: 0x001328C7 File Offset: 0x00130AC7
		public override string GetModelResource()
		{
			return "3dearthmodels/hydra_walker";
		}

		// Token: 0x06003540 RID: 13632 RVA: 0x001328CE File Offset: 0x00130ACE
		public override Sprite GetTransportIcon()
		{
			return AssetCacheManager.alienNavyTransportIcon;
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06003541 RID: 13633 RVA: 0x001328D5 File Offset: 0x00130AD5
		public override string AnimatorResource
		{
			get
			{
				if (!base.UseAttackingVisuals)
				{
					return "Alien_army_def_animator";
				}
				return "Alien_army_att_animator";
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x001328EA File Offset: 0x00130AEA
		public override string FightingSpriteSheet
		{
			get
			{
				if (!base.UseAttackingVisuals)
				{
					return "SpriteSheet_Alien_army_def";
				}
				return "SpriteSheet_Alien_army_att";
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06003543 RID: 13635 RVA: 0x001328FF File Offset: 0x00130AFF
		public override string MovingSpriteSheet
		{
			get
			{
				if (!base.UseAttackingVisuals)
				{
					return "SpriteSheet_Alien_army_def2";
				}
				return "SpriteSheet_Alien_army_att2";
			}
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x00132914 File Offset: 0x00130B14
		public override Sprite GetForegroundIcon()
		{
			if (!base.UseAttackingVisuals)
			{
				return AssetCacheManager.alienArmy_def;
			}
			return AssetCacheManager.alienArmy_att;
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06003545 RID: 13637 RVA: 0x00132929 File Offset: 0x00130B29
		public override string GetIconForegroundResource
		{
			get
			{
				if (!base.UseAttackingVisuals)
				{
					return TemplateManager.global.pathAlienArmy_defending;
				}
				return TemplateManager.global.pathAlienArmy_attacking;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06003546 RID: 13638 RVA: 0x00132948 File Offset: 0x00130B48
		public override bool HumanArmy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06003547 RID: 13639 RVA: 0x0013294B File Offset: 0x00130B4B
		public override bool AlienRegularArmy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06003548 RID: 13640 RVA: 0x0013294E File Offset: 0x00130B4E
		public override TIAlienArmyState ref_alienArmyState
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06003549 RID: 13641 RVA: 0x00132951 File Offset: 0x00130B51
		public override TIControlPoint ref_controlPoint
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x00132954 File Offset: 0x00130B54
		public void SpawnArmy(TIRegionState startingRegion)
		{
			this.createdFromTemplate = false;
			this.deploymentType = DeploymentType.Naval;
			this.controlPointIdx = -1;
			base.currentRegion = startingRegion;
			this.homeRegion = startingRegion;
			base.NewArmy(ArmyType.AlienInvader, 0, 0.5f);
			this.spawning = true;
			base.MoveArmyToRegion(startingRegion, true);
			base.AssignToFaction(GameStateManager.AlienFaction(), false);
			GameStateManager.AlienNation().AddArmy(this);
			EventManager eventManager = GameControl.eventManager;
			GameEvent gameEvent = new ArmyMajorStatusUpdate(this);
			string text = null;
			object[] array = new object[4];
			array[0] = this;
			array[1] = base.currentRegion;
			array[2] = this.homeRegion;
			int num = 3;
			TIRegionState homeRegion = this.homeRegion;
			array[num] = ((homeRegion != null) ? homeRegion.nation : null);
			eventManager.TriggerEvent(gameEvent, text, (from x in array.Distinct<object>()
				where x != null
				select x).ToArray<object>());
			GameControl.eventManager.TriggerEvent(new NationDataUpdated(base.currentNation), null, new object[] { base.currentNation });
			base.SetGameStateCreated();
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x00132A52 File Offset: 0x00130C52
		public override bool OccupyingRegion(bool includeLiberating = false)
		{
			return !this.spawning && base.OccupyingRegion(includeLiberating);
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x0600354C RID: 13644 RVA: 0x00132A68 File Offset: 0x00130C68
		public override float dailyHealRate
		{
			get
			{
				float num;
				if (base.currentRegion.alienLanding.Extant())
				{
					num = 1f / (float)TemplateManager.global.daysToPrepareFullArmyFromUFO;
				}
				else
				{
					num = 0.01f;
					if (base.currentRegion.xenoforming.xenoformingLevel >= TIRegionXenoformingState.stage3Xenoforming)
					{
						num += 0.005f;
					}
					if (base.currentRegion.hasAlienFacility)
					{
						num += 0.01f;
					}
					if (base.currentNation.alienNation)
					{
						num += 0.01f;
					}
					else
					{
						TIFactionState executiveFaction = base.currentNation.executiveFaction;
						if (executiveFaction != null && executiveFaction.IsAlienProxy)
						{
							num += 0.005f;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x04002392 RID: 9106
		public bool spawning;
	}
}
