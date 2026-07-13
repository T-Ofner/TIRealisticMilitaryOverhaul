using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Actions;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000761 RID: 1889
	public class TIMegafaunaArmyState : TIArmyState
	{
		// Token: 0x0600366F RID: 13935 RVA: 0x0013BB00 File Offset: 0x00139D00
		public void SpawnArmy(TIRegionState startingRegion)
		{
			this.createdFromTemplate = false;
			this.deploymentType = DeploymentType.Standard;
			this.controlPointIdx = -1;
			base.currentRegion = startingRegion;
			this.homeRegion = startingRegion;
			base.NewArmy(ArmyType.AlienMegafauna, 0, 1f);
			this.homeNation.AddArmy(this);
			base.AssignToFaction(GameStateManager.AlienFaction(), false);
			base.MoveArmyToRegion(startingRegion, true);
			if (TIUtilities.RandomFloatValue() < 0.5f)
			{
				TIRegionState armyDestination = TIArmyState.GetArmyDestination(this, AIArmyDestination.RandomAdjacentRegion, 4);
				if (armyDestination != null && armyDestination != base.currentRegion)
				{
					this.faction.playerControl.StartAction(new ConfirmOperationAction(this, armyDestination, new DeployArmyOperation_OpenTarget(false), null, null));
				}
			}
			TIFactionState[] array = GameStateManager.AllHumanFactions();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].CompleteMilestone(CampaignMilestone.AlienMegafaunaSpawns);
			}
			base.SetGameStateCreated();
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06003670 RID: 13936 RVA: 0x0013BBCC File Offset: 0x00139DCC
		public override float techLevel
		{
			get
			{
				return Mathf.Min(2f + (float)GameStateManager.AlienFaction().abductions / 100f + this.bonusTechLevel, 6f + this.bonusTechLevel);
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06003671 RID: 13937 RVA: 0x0013BC00 File Offset: 0x00139E00
		public override bool InFriendlyRegion
		{
			get
			{
				if (this.faction.IsAlienFaction)
				{
					return base.currentNation.alienNation || (TIEffectsState.CheckForAnyEffectInContext(Context.MegafaunaRepellent, base.currentNation.executiveFaction) && base.GetEnemyArmiesInRegion().Count == 0);
				}
				using (List<TIArmyState>.Enumerator enumerator = base.currentRegion.FactionArmiesPresent(this.faction, true, true, true, false).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.homeNation.IsAtWarWith(base.currentNation))
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x0013BCB4 File Offset: 0x00139EB4
		public override bool IsAttacking()
		{
			return base.InBattleWithArmies();
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x0013BCBC File Offset: 0x00139EBC
		public override bool LegalRegion(TIRegionState region)
		{
			return true;
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06003674 RID: 13940 RVA: 0x0013BCBF File Offset: 0x00139EBF
		public override bool CanTakeOffensiveAction
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06003675 RID: 13941 RVA: 0x0013BCC2 File Offset: 0x00139EC2
		public override float adjustedTechLevel
		{
			get
			{
				return this.techLevel;
			}
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x0013BCCA File Offset: 0x00139ECA
		public override bool OccupyingRegion(bool includeLiberation)
		{
			return false;
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06003677 RID: 13943 RVA: 0x0013BCCD File Offset: 0x00139ECD
		public override TINationState homeNation
		{
			get
			{
				return GameStateManager.AlienNation();
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06003678 RID: 13944 RVA: 0x0013BCD4 File Offset: 0x00139ED4
		public override float investmentArmyFactor
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06003679 RID: 13945 RVA: 0x0013BCDB File Offset: 0x00139EDB
		public override float investmentNavyFactor
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x0013BCE2 File Offset: 0x00139EE2
		public override bool InBattleWithArmies()
		{
			return base.InBattleWithArmies() || !this.InFriendlyRegion;
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x0013BCF7 File Offset: 0x00139EF7
		public override bool CanHeal()
		{
			return this.strength > 0f && this.strength < 1f && this.CanHealInRegion(base.currentRegion);
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x0600367C RID: 13948 RVA: 0x0013BD21 File Offset: 0x00139F21
		public override string AnimatorResource
		{
			get
			{
				return "AlienFaunaArmyBase";
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x0600367D RID: 13949 RVA: 0x0013BD28 File Offset: 0x00139F28
		public override string FightingSpriteSheet
		{
			get
			{
				return "SpriteSheet_Fauna_army_att_";
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x0600367E RID: 13950 RVA: 0x0013BD2F File Offset: 0x00139F2F
		public override string MovingSpriteSheet
		{
			get
			{
				return "SpriteSheet_Fauna_army_def_";
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600367F RID: 13951 RVA: 0x0013BD36 File Offset: 0x00139F36
		public override string GetIconForegroundResource
		{
			get
			{
				return TemplateManager.global.pathAlienMegafaunaArmy;
			}
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x0013BD42 File Offset: 0x00139F42
		public override Sprite GetForegroundIcon()
		{
			return AssetCacheManager.alienMegafaunaArmy;
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x0013BD49 File Offset: 0x00139F49
		public override string GetModelResource()
		{
			return "3dearthmodels/Hydra_Fauna";
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06003682 RID: 13954 RVA: 0x0013BD50 File Offset: 0x00139F50
		public override bool HumanArmy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06003683 RID: 13955 RVA: 0x0013BD53 File Offset: 0x00139F53
		public override bool AlienMegafaunaArmy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06003684 RID: 13956 RVA: 0x0013BD56 File Offset: 0x00139F56
		public override TIMegafaunaArmyState ref_megafaunaArmyState
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06003685 RID: 13957 RVA: 0x0013BD59 File Offset: 0x00139F59
		public override TIControlPoint ref_controlPoint
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x0013BD5C File Offset: 0x00139F5C
		public bool CanHealInRegion(TIRegionState region)
		{
			return (region.xenoforming.xenoformingLevel >= TIRegionXenoformingState.stage3Xenoforming || base.currentNation.alienNation) && !base.InBattleWithArmies() && base.CurrentOperations().Count == 0;
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06003687 RID: 13959 RVA: 0x0013BD98 File Offset: 0x00139F98
		public override float dailyHealRate
		{
			get
			{
				return 1f / (60f * (float)Mathf.Max(1, base.currentRegion.armies.Count<TIArmyState>((TIArmyState x) => x.AlienMegafaunaArmy && x.strength < 1f)));
			}
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x0013BDE8 File Offset: 0x00139FE8
		public void MergeWithOtherXenofauna(TIMegafaunaArmyState armyToMergeWith)
		{
			float num = armyToMergeWith.AttemptRepair(this.strength);
			armyToMergeWith.bonusTechLevel += (this.techLevel - 6f + 0.1f) * (1f - num);
			base.SetStrength(0f);
			base.Disband();
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x0013BE3C File Offset: 0x0013A03C
		public bool AI_DesiredRegion(TIRegionState region)
		{
			if (!base.InBattleWithArmies())
			{
				bool flag = this.strength < 1f;
				bool flag2 = this.CanHealInRegion(region);
				if (flag && flag2)
				{
					return true;
				}
				if ((from x in region.MegafaunaArmiesPresent()
					where !x.IsMoving
					select x).Count<TIArmyState>() > 1)
				{
					return false;
				}
				if (region.nation.alienNation && this.faction.IsAlienFaction)
				{
					return region.nation.atWar && region.FilteredArmiesPresent(false, false, true, true, false).Count > 0;
				}
				if (TIEffectsState.CheckForAnyEffectInContext(Context.MegafaunaRepellent, base.currentRegion.nation.executiveFaction))
				{
					return false;
				}
				if (TIEffectsState.CheckForAnyEffectInContext(Context.AlienRelationsEstablished, base.currentRegion.nation.executiveFaction) && (GameStateManager.AlienFaction().councilors.Any<TICouncilorState>((TICouncilorState x) => x.location == region) || region.hasAlienFacility || TIEffectsState.CheckForAnyEffectInContext(Context.ManyAliensOnEarth, this.faction)))
				{
					return false;
				}
				if (region.regionalPerCapitaGDP < 1000.0 && region.xenoforming.xenoformingLevel >= TIRegionXenoformingState.stage3Xenoforming)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x0013BFA4 File Offset: 0x0013A1A4
		public override void EngageLocalForcesAndOccupy(bool regionReturnFireOnly = false)
		{
			if (!regionReturnFireOnly)
			{
				float num = this.adjustedTechLevel * this.strength / 2000f;
				num += TIEffectsState.SumEffectsModifiers(Context.MegafaunaDamageMitigation, base.currentNation.executiveFaction, num, null);
				base.currentRegion.ApplyDamageToRegion(num, this.faction, null, false, false, false, false);
			}
			float num2 = base.LocalForcesBaseDefenseLevel(true, null);
			float combatSuccessChance = base.GetCombatSuccessChance(num2, this.adjustedTechLevel);
			if (TIUtilities.RandomFloatValue() < combatSuccessChance)
			{
				float num3 = num2 / 300f;
				num3 += TIEffectsState.SumEffectsModifiers(Context.ArmyDamageBonustoAllArmies, base.currentRegion.nation.executiveFaction, num3, null);
				num3 += TIEffectsState.SumEffectsModifiers(Context.ArmyDamageBonustoMegafauna, base.currentRegion.nation.executiveFaction, num3, null);
				base.TakeDamage(num3, base.currentRegion.ref_faction, null, false);
			}
		}

		// Token: 0x040023F6 RID: 9206
		public float bonusTechLevel;

		// Token: 0x040023F7 RID: 9207
		private const float BASE_MEGAFAUNA_TECH_LEVEL = 6f;

		// Token: 0x040023F8 RID: 9208
		public const float MILTECH_BONUS_ON_MERGE = 0.1f;

		// Token: 0x040023F9 RID: 9209
		private const float MEGAFAUNA_HEALING_FACTOR = 60f;
	}
}
