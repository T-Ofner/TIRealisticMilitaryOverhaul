using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ModestTree;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000797 RID: 1943
	public class SimulatedCombat
	{
		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06003E3B RID: 15931 RVA: 0x00191B99 File Offset: 0x0018FD99
		public IEnumerable<SimulatedCombat.SimulatedShip> AllShips
		{
			get
			{
				return this.ShipsA.Concat<SimulatedCombat.SimulatedShip>(this.ShipsB);
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06003E3C RID: 15932 RVA: 0x00191BAC File Offset: 0x0018FDAC
		public IEnumerable<SimulatedCombat.SimulatedCombatant> CombatantsA
		{
			get
			{
				IEnumerable<SimulatedCombat.SimulatedCombatant> enumerable = this.ShipsA;
				if (this.HabSupportsA)
				{
					enumerable = enumerable.Concat<SimulatedCombat.SimulatedCombatant>(this.CombatHabModules);
				}
				return enumerable;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06003E3D RID: 15933 RVA: 0x00191BD8 File Offset: 0x0018FDD8
		public IEnumerable<SimulatedCombat.SimulatedCombatant> CombatantsB
		{
			get
			{
				IEnumerable<SimulatedCombat.SimulatedCombatant> enumerable = this.ShipsB;
				if (!this.HabSupportsA)
				{
					enumerable = enumerable.Concat<SimulatedCombat.SimulatedCombatant>(this.CombatHabModules);
				}
				return enumerable;
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06003E3E RID: 15934 RVA: 0x00191C02 File Offset: 0x0018FE02
		public IEnumerable<SimulatedCombat.SimulatedCombatant> AllCombatants
		{
			get
			{
				return this.CombatantsA.Concat<SimulatedCombat.SimulatedCombatant>(this.CombatantsB);
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06003E3F RID: 15935 RVA: 0x00191C18 File Offset: 0x0018FE18
		public IEnumerable<TIFactionState> Factions
		{
			get
			{
				return (from x in this.AllCombatants
					select x.GetFaction() into x
					where x != null
					select x).Distinct<TIFactionState>();
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06003E40 RID: 15936 RVA: 0x00191C78 File Offset: 0x0018FE78
		public Dictionary<TISpaceShipState, List<TIOfficerState>> DeadSimulatedOfficers
		{
			get
			{
				return this.AllShips.ToDictionary<SimulatedCombat.SimulatedShip, TISpaceShipState, List<TIOfficerState>>((SimulatedCombat.SimulatedShip x) => x.CopyShip, (SimulatedCombat.SimulatedShip x) => x.DeadSimulatedOfficers.ToList<TIOfficerState>());
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06003E41 RID: 15937 RVA: 0x00191CD0 File Offset: 0x0018FED0
		public Dictionary<TIFactionState, List<string>> SimulatedOfficerDeathsRecord
		{
			get
			{
				return (from x in this.DeadSimulatedOfficers
					group x by x.Key.faction).ToDictionary<IGrouping<TIFactionState, KeyValuePair<TISpaceShipState, List<TIOfficerState>>>, TIFactionState, List<string>>((IGrouping<TIFactionState, KeyValuePair<TISpaceShipState, List<TIOfficerState>>> x) => x.Key, (IGrouping<TIFactionState, KeyValuePair<TISpaceShipState, List<TIOfficerState>>> x) => x.SelectMany<KeyValuePair<TISpaceShipState, List<TIOfficerState>>, string>((KeyValuePair<TISpaceShipState, List<TIOfficerState>> y) => y.Value.Select<TIOfficerState, string>((TIOfficerState z) => z.DisplayNameAndShipAndJob)).ToList<string>());
			}
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x00191D4C File Offset: 0x0018FF4C
		public SimulatedCombat(IEnumerable<TISpaceShipState> shipsA, IEnumerable<TISpaceShipState> shipsB, float maxDuration_s, TIHabState hab = null)
		{
			this.ShipsA.UnionWith(shipsA.Select<TISpaceShipState, SimulatedCombat.SimulatedShip>((TISpaceShipState x) => new SimulatedCombat.SimulatedShip(this, x)));
			SimulatedCombat.SimulatedFormation simulatedFormation = new SimulatedCombat.SimulatedFormation(this, this.ShipsA);
			this.Formations.Add(simulatedFormation);
			this.ShipsB.UnionWith(shipsB.Select<TISpaceShipState, SimulatedCombat.SimulatedShip>((TISpaceShipState x) => new SimulatedCombat.SimulatedShip(this, x)));
			SimulatedCombat.SimulatedFormation simulatedFormation2 = new SimulatedCombat.SimulatedFormation(this, this.ShipsB);
			this.Formations.Add(simulatedFormation2);
			SimulatedCombat.SimulatedFormation simulatedFormation3 = null;
			if (hab != null)
			{
				this.Hab = hab;
				this.CombatHabModules.UnionWith(from x in hab.ActiveCombatModules()
					select new SimulatedCombat.SimulatedCombatHabModule(this, x));
				simulatedFormation3 = new SimulatedCombat.SimulatedFormation(this, this.CombatHabModules);
				this.Formations.Add(simulatedFormation3);
				if (this.ShipsA.Count > 0)
				{
					this.HabSupportsA = hab.faction.permanentAlly(this.ShipsA.First<SimulatedCombat.SimulatedShip>().GetFaction());
				}
				else
				{
					this.HabSupportsA = !hab.faction.permanentAlly(this.ShipsB.First<SimulatedCombat.SimulatedShip>().GetFaction());
				}
			}
			this.MaxDuration_s = maxDuration_s;
			this.SetupFormationDistances(simulatedFormation, simulatedFormation2, simulatedFormation3);
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x00191EB4 File Offset: 0x001900B4
		public SimulatedCombat(IEnumerable<TISpaceShipTemplate> shipsA, IEnumerable<TISpaceShipTemplate> shipsB, float maxDuration_s)
		{
			this.ShipsA.UnionWith(shipsA.Select<TISpaceShipTemplate, SimulatedCombat.SimulatedShip>((TISpaceShipTemplate x) => new SimulatedCombat.SimulatedShip(this, x)));
			this.Formations.Add(new SimulatedCombat.SimulatedFormation(this, this.ShipsA));
			this.ShipsB.UnionWith(shipsB.Select<TISpaceShipTemplate, SimulatedCombat.SimulatedShip>((TISpaceShipTemplate x) => new SimulatedCombat.SimulatedShip(this, x)));
			this.Formations.Add(new SimulatedCombat.SimulatedFormation(this, this.ShipsB));
			this.MaxDuration_s = maxDuration_s;
		}

		// Token: 0x06003E44 RID: 15940 RVA: 0x00191F64 File Offset: 0x00190164
		private void SetupFormationDistances(SimulatedCombat.SimulatedFormation shipsAFormation, SimulatedCombat.SimulatedFormation shipsBFormation, SimulatedCombat.SimulatedFormation habFormation = null)
		{
			float largestOffensiveRange_km = this.GetLargestOffensiveRange_km();
			shipsAFormation.AddStartingDistance(shipsBFormation, largestOffensiveRange_km);
			if (habFormation != null)
			{
				float num = largestOffensiveRange_km;
				if (this.ShipsA.Count > 0 && this.ShipsB.Count > 0)
				{
					num += 500f;
				}
				if (this.HabSupportsA)
				{
					habFormation.AddStartingDistance(shipsBFormation, num);
					return;
				}
				habFormation.AddStartingDistance(shipsAFormation, num);
			}
		}

		// Token: 0x06003E45 RID: 15941 RVA: 0x00191FC4 File Offset: 0x001901C4
		private float GetLargestOffensiveRange_km()
		{
			return (from x in this.AllCombatants.SelectMany<SimulatedCombat.SimulatedCombatant, SimulatedCombat.SimulatedWeapon>((SimulatedCombat.SimulatedCombatant x) => x.Weapons)
				where x.IsAttacking
				select x).Max<SimulatedCombat.SimulatedWeapon>((SimulatedCombat.SimulatedWeapon x) => x.Template.targetingRange_km);
		}

		// Token: 0x06003E46 RID: 15942 RVA: 0x00192044 File Offset: 0x00190244
		public CombatRecord GetCombatRecord(CombatRecord prologue = default(CombatRecord))
		{
			CombatRecord combatRecord = prologue.Copy();
			combatRecord.faction1 = this.Factions.First<TIFactionState>();
			combatRecord.faction2 = this.Factions.Second<TIFactionState>();
			foreach (SimulatedCombat.SimulatedShip simulatedShip in this.ShipsA.Concat<SimulatedCombat.SimulatedShip>(this.ShipsB))
			{
				if (simulatedShip.isDestroyed)
				{
					TISpaceShipState copyShip = simulatedShip.CopyShip;
					SimulatedCombat.SimulatedCombatant destroyer = simulatedShip.Destroyer;
					TIGameState tigameState = ((destroyer != null) ? destroyer.OriginalGameState : null);
					SimulatedCombat.SimulatedWeapon destroyerWeapon = simulatedShip.DestroyerWeapon;
					combatRecord.AddAssetDestroyedRecord(copyShip, tigameState, (destroyerWeapon != null) ? destroyerWeapon.Template : null);
				}
				else
				{
					combatRecord.AddAssetSurvivedRecord(simulatedShip.CopyShip, false, SingleAssetCombatOutcome.None);
				}
			}
			if (this.Hab != null)
			{
				SingleAssetCombatOutcome singleAssetCombatOutcome;
				if (this.CombatHabModules.Count > 0)
				{
					if (this.CombatHabModules.All<SimulatedCombat.SimulatedCombatHabModule>((SimulatedCombat.SimulatedCombatHabModule x) => x.isDestroyed))
					{
						singleAssetCombatOutcome = SingleAssetCombatOutcome.HabDisabled;
					}
					else
					{
						singleAssetCombatOutcome = SingleAssetCombatOutcome.Undamaged;
					}
				}
				else
				{
					singleAssetCombatOutcome = SingleAssetCombatOutcome.HabNoncombatant;
				}
				combatRecord.AddAssetSurvivedRecord(this.Hab, false, singleAssetCombatOutcome);
			}
			return combatRecord;
		}

		// Token: 0x06003E47 RID: 15943 RVA: 0x00192170 File Offset: 0x00190370
		public static DamageSource GetDamageSource(TIFactionState attackerFaction, CombatWeaponCarrierState attacker, TIShipWeaponTemplate weaponTemplate, IDamageable target, Vector3 hitPosition, ArmorFacing armorFacingHit, float distance_km, float finalVelocity_kps)
		{
			Vector3 vector = hitPosition.normalized * -finalVelocity_kps;
			TILaserWeaponTemplate tilaserWeaponTemplate = weaponTemplate as TILaserWeaponTemplate;
			if (tilaserWeaponTemplate != null)
			{
				return new BeamWeapon.Beam(target, distance_km, hitPosition, tilaserWeaponTemplate, attacker);
			}
			TIParticleWeaponTemplate tiparticleWeaponTemplate = weaponTemplate as TIParticleWeaponTemplate;
			if (tiparticleWeaponTemplate != null)
			{
				return new BeamWeapon.Beam(target, distance_km, hitPosition, tiparticleWeaponTemplate, attacker);
			}
			TIPlasmaWeaponTemplate tiplasmaWeaponTemplate = weaponTemplate as TIPlasmaWeaponTemplate;
			if (tiplasmaWeaponTemplate != null)
			{
				return new BallisticProjectileController.ProjectileDamage(vector, hitPosition, attacker, target, tiplasmaWeaponTemplate, attackerFaction, tiplasmaWeaponTemplate.warheadMass_kg);
			}
			TIMagneticGunTemplate timagneticGunTemplate = weaponTemplate as TIMagneticGunTemplate;
			if (timagneticGunTemplate != null)
			{
				return new BallisticProjectileController.ProjectileDamage(vector, hitPosition, attacker, target, timagneticGunTemplate, attackerFaction, timagneticGunTemplate.warheadMass_kg);
			}
			TIGunTemplate tigunTemplate = weaponTemplate as TIGunTemplate;
			if (tigunTemplate != null)
			{
				return new BallisticProjectileController.ProjectileDamage(vector, hitPosition, attacker, target, tigunTemplate, attackerFaction, tigunTemplate.warheadMass_kg);
			}
			TIMissileTemplate timissileTemplate = weaponTemplate as TIMissileTemplate;
			if (timissileTemplate == null)
			{
				return null;
			}
			return new MissileController.MissileDamage(vector, hitPosition, attacker, target, timissileTemplate, attackerFaction, timissileTemplate.warheadMass_kg);
		}

		// Token: 0x06003E48 RID: 15944 RVA: 0x00192240 File Offset: 0x00190440
		public static SimulatedCombat Simulate(TISpaceCombatState combat, float maxDuration_s, Action<SimulatedCombat> Callback = null)
		{
			SimulatedCombat.<>c__DisplayClass36_0 CS$<>8__locals1 = new SimulatedCombat.<>c__DisplayClass36_0();
			CS$<>8__locals1.combat = combat;
			TISpaceFleetState tispaceFleetState = CS$<>8__locals1.combat.fleets[0];
			IEnumerable<TISpaceShipState> enumerable = ((tispaceFleetState != null) ? tispaceFleetState.ships.Where<TISpaceShipState>(new Func<TISpaceShipState, bool>(CS$<>8__locals1.<Simulate>g__IsShipInCombat|0)) : null) ?? Enumerable.Empty<TISpaceShipState>();
			TISpaceFleetState tispaceFleetState2 = CS$<>8__locals1.combat.fleets[1];
			SimulatedCombat simulatedCombat = new SimulatedCombat(enumerable, ((tispaceFleetState2 != null) ? tispaceFleetState2.ships.Where<TISpaceShipState>(new Func<TISpaceShipState, bool>(CS$<>8__locals1.<Simulate>g__IsShipInCombat|0)) : null) ?? Enumerable.Empty<TISpaceShipState>(), maxDuration_s, CS$<>8__locals1.combat.hab);
			CoroutineDummy.Singleton.StartCoroutine(simulatedCombat.Simulate(Callback));
			return simulatedCombat;
		}

		// Token: 0x06003E49 RID: 15945 RVA: 0x001922E5 File Offset: 0x001904E5
		public IEnumerator Simulate(Action<SimulatedCombat> Callback = null)
		{
			SimulatedCombat.<>c__DisplayClass37_0 CS$<>8__locals1 = new SimulatedCombat.<>c__DisplayClass37_0();
			CS$<>8__locals1.<>4__this = this;
			yield return null;
			IEnumerable<SimulatedCombat.SimulatedCombatant> enumerable = this.CombatantsA.Concat<SimulatedCombat.SimulatedCombatant>(this.CombatantsB);
			foreach (TISpaceShipState tispaceShipState in from x in this.ShipsA.Concat<SimulatedCombat.SimulatedShip>(this.ShipsB)
				select x.CopyShip)
			{
				if (tispaceShipState.canEverRetractRadiators)
				{
					tispaceShipState.RetractRadiators();
				}
			}
			CS$<>8__locals1.remainingCombatants = new HashSet<SimulatedCombat.SimulatedCombatant>(enumerable.Where<SimulatedCombat.SimulatedCombatant>((SimulatedCombat.SimulatedCombatant x) => !x.isDestroyed));
			CS$<>8__locals1.remainingCombatantsA = this.CombatantsA.Intersect<SimulatedCombat.SimulatedCombatant>(CS$<>8__locals1.remainingCombatants);
			CS$<>8__locals1.remainingCombatantsB = this.CombatantsB.Intersect<SimulatedCombat.SimulatedCombatant>(CS$<>8__locals1.remainingCombatants);
			CS$<>8__locals1.combatantsToDefensiveWeapons = enumerable.ToDictionary<SimulatedCombat.SimulatedCombatant, SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedWeapon>>((SimulatedCombat.SimulatedCombatant x) => x, (SimulatedCombat.SimulatedCombatant x) => new HashSet<SimulatedCombat.SimulatedWeapon>(from x in x.Weapons
				where x.IsDefending
				select x into y
				where y.CanFire()
				select y));
			CS$<>8__locals1.combatantsToOffensiveWeapons = enumerable.ToDictionary<SimulatedCombat.SimulatedCombatant, SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedWeapon>>((SimulatedCombat.SimulatedCombatant x) => x, (SimulatedCombat.SimulatedCombatant x) => new HashSet<SimulatedCombat.SimulatedWeapon>(from x in x.Weapons
				where x.IsAttacking
				select x into y
				where y.CanFire()
				select y));
			CS$<>8__locals1.totalOffensiveWeaponFrequency_InRange = 0f;
			CS$<>8__locals1.<Simulate>g__RecalculateTotalOffensiveWeaponFrequency_InRange|7();
			IEnumerable<SimulatedCombat.SimulatedWeapon> enumerable2 = CS$<>8__locals1.combatantsToOffensiveWeapons.Values.SelectMany<HashSet<SimulatedCombat.SimulatedWeapon>, SimulatedCombat.SimulatedWeapon>((HashSet<SimulatedCombat.SimulatedWeapon> x) => x);
			if (enumerable2.Any<SimulatedCombat.SimulatedWeapon>())
			{
				enumerable2.Max<SimulatedCombat.SimulatedWeapon>((SimulatedCombat.SimulatedWeapon x) => x.Template.targetingRange_km);
			}
			CS$<>8__locals1.combtantantToOffensiveWeaponsCollection = null;
			CS$<>8__locals1.attackerQueue = new Queue<ValueTuple<SimulatedCombat.SimulatedCombatant, SimulatedCombat.SimulatedWeapon>>();
			CS$<>8__locals1.<Simulate>g__UpdateOffensiveWeaponData|10();
			CS$<>8__locals1.damageTaken = enumerable.ToDictionary<SimulatedCombat.SimulatedCombatant, SimulatedCombat.SimulatedCombatant, float>((SimulatedCombat.SimulatedCombatant x) => x, (SimulatedCombat.SimulatedCombatant x) => 0f);
			CS$<>8__locals1.projectilesTargetingCombatants = new Dictionary<SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedAttack>>();
			CS$<>8__locals1.attacks = new HashSet<SimulatedCombat.SimulatedAttack>();
			SimulatedCombat.SimulatedAttack instantAttack = null;
			GameControl.eventManager.TriggerEvent(new CombatSimulationUpdated(this, 0f), null, Array.Empty<object>());
			yield return null;
			CS$<>8__locals1.lastCombatProgressUpdateFrame = TIFrameCounter.FrameCount;
			int cyclesSinceLastYield = 0;
			int attackUpdatesSinceLastYield = 0;
			int cyclesSinceLastOffenseFrequencyUpdate = 0;
			float lowestDefensiveWeaponFrequency = 0f;
			int cyclesSinceLastDefenseFrequencyUpdate = 0;
			float cyclesBetweenAttackUpdates = 1f;
			int cyclesSinceLastAttackUpdate = 0;
			float lastDamageControlUpdateTime_s = 0f;
			int cycleCount = 0;
			int attackUpdateCount = 0;
			while (CS$<>8__locals1.<Simulate>g__ShouldKeepSimulating|19())
			{
				SimulatedCombat.<>c__DisplayClass37_4 CS$<>8__locals2 = new SimulatedCombat.<>c__DisplayClass37_4();
				while (CoroutineDummy.Singleton.pauseAll)
				{
					yield return null;
				}
				int num = cycleCount;
				cycleCount = num + 1;
				if (instantAttack != null)
				{
					CS$<>8__locals1.<Simulate>g__TryHit|16(instantAttack);
					instantAttack = null;
				}
				num = cyclesSinceLastAttackUpdate + 1;
				cyclesSinceLastAttackUpdate = num;
				if ((float)num >= cyclesBetweenAttackUpdates)
				{
					num = attackUpdateCount;
					attackUpdateCount = num + 1;
					bool flag = false;
					IEnumerable<SimulatedCombat.SimulatedAttack> attacks = CS$<>8__locals1.attacks;
					Func<SimulatedCombat.SimulatedAttack, bool> func;
					if ((func = CS$<>8__locals1.<>9__44) == null)
					{
						func = (CS$<>8__locals1.<>9__44 = (SimulatedCombat.SimulatedAttack x) => !CS$<>8__locals1.remainingCombatants.Contains(x.Target));
					}
					foreach (SimulatedCombat.SimulatedAttack simulatedAttack in attacks.Where<SimulatedCombat.SimulatedAttack>(func).ToList<SimulatedCombat.SimulatedAttack>())
					{
						CS$<>8__locals1.attacks.Remove(simulatedAttack);
						CS$<>8__locals1.projectilesTargetingCombatants[simulatedAttack.Target].Remove(simulatedAttack);
					}
					List<ValueTuple<SimulatedCombat.SimulatedAttack, float>> list = (from x in CS$<>8__locals1.attacks
						select new ValueTuple<SimulatedCombat.SimulatedAttack, float>(x, x.DistanceToTarget_km) into x
						orderby x.Item2
						select x).ToList<ValueTuple<SimulatedCombat.SimulatedAttack, float>>();
					float num2 = 0f;
					float num3 = 0f;
					int num4 = 0;
					int num5 = 0;
					bool flag2 = false;
					bool flag3 = false;
					foreach (SimulatedCombat.SimulatedAttack simulatedAttack2 in from x in list
						select x.Item1 into x
						where x.Weapon.Template.isPointDefenseTargetable
						select x)
					{
						if (flag2 && flag3)
						{
							break;
						}
						if ((!flag2 || !this.CombatantsA.Contains(simulatedAttack2.Target)) && (!flag3 || !this.CombatantsB.Contains(simulatedAttack2.Target)))
						{
							float num6;
							if (!CS$<>8__locals1.<Simulate>g__TryShootDown|15(simulatedAttack2, out num6))
							{
								if (this.CombatantsA.Contains(simulatedAttack2.Target))
								{
									flag2 = true;
								}
								else
								{
									flag3 = true;
								}
							}
							else
							{
								if (this.CombatantsA.Contains(simulatedAttack2.Target))
								{
									num2 += num6;
									num4++;
								}
								else if (this.CombatantsB.Contains(simulatedAttack2.Target))
								{
									num3 += num6;
									num5++;
								}
								CS$<>8__locals1.attacks.Remove(simulatedAttack2);
								CS$<>8__locals1.projectilesTargetingCombatants[simulatedAttack2.Target].Remove(simulatedAttack2);
								flag = true;
							}
						}
					}
					if (flag)
					{
						float num7 = ((num4 > 0) ? (num2 / (float)num4) : 0f);
						float num8 = ((num5 > 0) ? (num3 / (float)num5) : 0f);
						float num9 = CS$<>8__locals1.<Simulate>g__GetAverageCooldown|52(this.CombatantsA);
						float num10 = CS$<>8__locals1.<Simulate>g__GetAverageCooldown|52(this.CombatantsB);
						float num11 = Mathf.Max(num7 / num9, num8 / num10);
						if (num11 > 0.1f)
						{
							if (num11 > 1f)
							{
								cyclesBetweenAttackUpdates = 1f;
							}
							else if (num11 > 0.4f)
							{
								cyclesBetweenAttackUpdates *= 0.7f;
							}
							else
							{
								cyclesBetweenAttackUpdates *= 0.9f;
							}
						}
						else
						{
							cyclesBetweenAttackUpdates *= 1.1f;
						}
					}
					else
					{
						cyclesBetweenAttackUpdates = (cyclesBetweenAttackUpdates + 10f) * 1.4f;
					}
					if (list.Count > 0)
					{
						float num12 = list.Take_Random<ValueTuple<SimulatedCombat.SimulatedAttack, float>>(Mathf.Max(10, list.Count / 20)).Append(list.First<ValueTuple<SimulatedCombat.SimulatedAttack, float>>()).Distinct<ValueTuple<SimulatedCombat.SimulatedAttack, float>>()
							.Min<ValueTuple<SimulatedCombat.SimulatedAttack, float>>(([TupleElementNames(new string[] { "x", "DistanceToTarget_km" })] ValueTuple<SimulatedCombat.SimulatedAttack, float> x) => x.Item1.GetTimeRequiredToTravelGivenDistance_s(x.Item2));
						CS$<>8__locals1.<Simulate>g__RecalculateTotalOffensiveWeaponFrequency_InRange|7();
						cyclesSinceLastOffenseFrequencyUpdate = 0;
						int num13 = Mathf.Max(num12 * CS$<>8__locals1.totalOffensiveWeaponFrequency_InRange, 1f).RoundUp();
						cyclesBetweenAttackUpdates = Mathf.Min(cyclesBetweenAttackUpdates, (float)num13);
					}
					IEnumerable<ValueTuple<SimulatedCombat.SimulatedAttack, float>> enumerable3 = list;
					Func<ValueTuple<SimulatedCombat.SimulatedAttack, float>, bool> func2;
					if ((func2 = CS$<>8__locals1.<>9__47) == null)
					{
						func2 = (CS$<>8__locals1.<>9__47 = ([TupleElementNames(new string[] { "x", "DistanceToTarget_km" })] ValueTuple<SimulatedCombat.SimulatedAttack, float> x) => CS$<>8__locals1.attacks.Contains(x.Item1));
					}
					foreach (SimulatedCombat.SimulatedAttack simulatedAttack3 in (from x in enumerable3.Where<ValueTuple<SimulatedCombat.SimulatedAttack, float>>(func2)
						where x.Item2 <= 0f
						select x.Item1).ToList<SimulatedCombat.SimulatedAttack>())
					{
						if (CS$<>8__locals1.remainingCombatants.Contains(simulatedAttack3.Target))
						{
							CS$<>8__locals1.<Simulate>g__TryHit|16(simulatedAttack3);
						}
						CS$<>8__locals1.attacks.Remove(simulatedAttack3);
						CS$<>8__locals1.projectilesTargetingCombatants[simulatedAttack3.Target].Remove(simulatedAttack3);
					}
					cyclesSinceLastAttackUpdate = 0;
					if (CS$<>8__locals1.<Simulate>g__ShouldYield|17(ref attackUpdatesSinceLastYield, 12))
					{
						yield return null;
					}
				}
				num = cyclesSinceLastOffenseFrequencyUpdate + 1;
				cyclesSinceLastOffenseFrequencyUpdate = num;
				if (num >= 25)
				{
					float totalOffensiveWeaponFrequency_InRange = CS$<>8__locals1.totalOffensiveWeaponFrequency_InRange;
					CS$<>8__locals1.<Simulate>g__RecalculateTotalOffensiveWeaponFrequency_InRange|7();
					cyclesSinceLastOffenseFrequencyUpdate = 0;
					float num14 = CS$<>8__locals1.totalOffensiveWeaponFrequency_InRange / totalOffensiveWeaponFrequency_InRange;
					if (num14 < 1f)
					{
						cyclesBetweenAttackUpdates = (float)(cyclesBetweenAttackUpdates * num14).RoundDown();
					}
				}
				num = cyclesSinceLastDefenseFrequencyUpdate + 1;
				cyclesSinceLastDefenseFrequencyUpdate = num;
				if (num >= 25 || lowestDefensiveWeaponFrequency <= 0f)
				{
					if (CS$<>8__locals1.combatantsToDefensiveWeapons.Any<KeyValuePair<SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedWeapon>>>((KeyValuePair<SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedWeapon>> x) => x.Value.Count > 0))
					{
						lowestDefensiveWeaponFrequency = CS$<>8__locals1.combatantsToDefensiveWeapons.Where<KeyValuePair<SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedWeapon>>>((KeyValuePair<SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedWeapon>> x) => x.Value.Count > 0).Min<KeyValuePair<SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedWeapon>>>((KeyValuePair<SimulatedCombat.SimulatedCombatant, HashSet<SimulatedCombat.SimulatedWeapon>> x) => x.Value.Min<SimulatedCombat.SimulatedWeapon>((SimulatedCombat.SimulatedWeapon y) => y.Frequency));
					}
					cyclesSinceLastDefenseFrequencyUpdate = 0;
				}
				if (CS$<>8__locals1.totalOffensiveWeaponFrequency_InRange <= 0f && lowestDefensiveWeaponFrequency <= 0f)
				{
					this.ElapsedTime_s += 1f;
				}
				else
				{
					if (TIUtilities.RandomFloatValue() >= CS$<>8__locals1.totalOffensiveWeaponFrequency_InRange / lowestDefensiveWeaponFrequency)
					{
						this.ElapsedTime_s += 1f / lowestDefensiveWeaponFrequency;
						continue;
					}
					this.ElapsedTime_s += CS$<>8__locals1.<Simulate>g__GetTimeElapsedPerAttack|13();
				}
				ValueTuple<SimulatedCombat.SimulatedCombatant, SimulatedCombat.SimulatedWeapon> valueTuple = CS$<>8__locals1.<Simulate>g__GetNextAttacker|14();
				SimulatedCombat.SimulatedCombatant item = valueTuple.Item1;
				CS$<>8__locals2.weapon = valueTuple.Item2;
				if (item != null && TIUtilities.RandomFloatValue() <= item.Function)
				{
					List<SimulatedCombat.SimulatedCombatant> list2;
					if (this.CombatantsA.Contains(item))
					{
						list2 = CS$<>8__locals1.remainingCombatantsB.ToList<SimulatedCombat.SimulatedCombatant>();
					}
					else
					{
						list2 = CS$<>8__locals1.remainingCombatantsA.ToList<SimulatedCombat.SimulatedCombatant>();
					}
					list2 = list2.Where<SimulatedCombat.SimulatedCombatant>((SimulatedCombat.SimulatedCombatant x) => CS$<>8__locals2.weapon.IsInRange(x)).ToList<SimulatedCombat.SimulatedCombatant>();
					if (list2.Any<SimulatedCombat.SimulatedCombatant>())
					{
						IEnumerable<SimulatedCombat.SimulatedCombatant> enumerable4 = list2;
						Func<SimulatedCombat.SimulatedCombatant, float> func3;
						if ((func3 = CS$<>8__locals1.<>9__43) == null)
						{
							func3 = (CS$<>8__locals1.<>9__43 = delegate(SimulatedCombat.SimulatedCombatant x)
							{
								HashSet<SimulatedCombat.SimulatedAttack> hashSet2;
								CS$<>8__locals1.projectilesTargetingCombatants.TryGetValue(x, out hashSet2);
								int num16 = ((hashSet2 != null) ? hashSet2.Count : 0);
								float num17 = 0.3f + 1f / (float)(num16 + 1);
								float num18;
								if (x.isShip())
								{
									num18 = (float)x.ref_shipCarrier().hull.structuralIntegrity;
								}
								else
								{
									num18 = 3f;
								}
								float num19 = 0.001f;
								if (x.Weapons.Any<SimulatedCombat.SimulatedWeapon>())
								{
									num19 = Mathf.Max((float)x.Weapons.Count<SimulatedCombat.SimulatedWeapon>((SimulatedCombat.SimulatedWeapon y) => y.CanFire()) / (float)x.Weapons.Count<SimulatedCombat.SimulatedWeapon>(), 0.001f);
								}
								return x.Function * num19 * num17 * Mathf.Pow(num18, 0.5f);
							});
						}
						SimulatedCombat.SimulatedCombatant simulatedCombatant = enumerable4.SelectRandomWeightedItem<SimulatedCombat.SimulatedCombatant>(func3, -1f, 1E-37f);
						SimulatedCombat.SimulatedAttack simulatedAttack4 = CS$<>8__locals2.weapon.Fire(simulatedCombatant);
						if (!CS$<>8__locals2.weapon.CanFire())
						{
							CS$<>8__locals1.combatantsToOffensiveWeapons[item].Remove(CS$<>8__locals2.weapon);
							CS$<>8__locals1.<Simulate>g__UpdateOffensiveWeaponData|10();
							if (CS$<>8__locals2.weapon.IsDefending)
							{
								CS$<>8__locals1.combatantsToDefensiveWeapons[item].Remove(CS$<>8__locals2.weapon);
							}
						}
						if (simulatedAttack4 != null)
						{
							if (simulatedAttack4.IsInstant)
							{
								instantAttack = simulatedAttack4;
							}
							else
							{
								CS$<>8__locals1.attacks.Add(simulatedAttack4);
								HashSet<SimulatedCombat.SimulatedAttack> hashSet;
								if (!CS$<>8__locals1.projectilesTargetingCombatants.TryGetValue(simulatedCombatant, out hashSet))
								{
									hashSet = (CS$<>8__locals1.projectilesTargetingCombatants[simulatedCombatant] = new HashSet<SimulatedCombat.SimulatedAttack>());
								}
								hashSet.Add(simulatedAttack4);
							}
							SimulatedCombat.SimulatedShip simulatedShip = simulatedCombatant as SimulatedCombat.SimulatedShip;
							if (simulatedShip != null)
							{
								float num15;
								ArmorFacing struckFacing = simulatedShip.GetStruckFacing(simulatedAttack4.DamageSource, out num15);
								TISpaceCombatState.CurrentActiveCombat.combatLog.AddAttack(new TIFactionState.CombatLog.Attack
								{
									WeaponDataName = CS$<>8__locals2.weapon.Template.dataName,
									Range_km = simulatedAttack4.Damage.range_km,
									ArmorFacing = struckFacing,
									Angle = num15,
									TargetingBonus = item.GetTargetingBonus(CS$<>8__locals2.weapon)
								});
							}
							if (this.ElapsedTime_s - lastDamageControlUpdateTime_s >= 15f)
							{
								foreach (SimulatedCombat.SimulatedCombatant simulatedCombatant2 in CS$<>8__locals1.remainingCombatants)
								{
									SimulatedCombat.SimulatedShip simulatedShip2 = simulatedCombatant2 as SimulatedCombat.SimulatedShip;
									if (simulatedShip2 != null)
									{
										List<SimulatedCombat.SimulatedWeapon> list3 = simulatedShip2.Weapons.Where<SimulatedCombat.SimulatedWeapon>((SimulatedCombat.SimulatedWeapon x) => x.IsDamaged && !x.CanFire()).ToList<SimulatedCombat.SimulatedWeapon>();
										simulatedShip2.CopyShip.DamageControl();
										foreach (SimulatedCombat.SimulatedWeapon simulatedWeapon in list3)
										{
											if (simulatedWeapon.CanFire())
											{
												if (simulatedWeapon.IsDefending)
												{
													CS$<>8__locals1.combatantsToDefensiveWeapons[simulatedCombatant2].Add(simulatedWeapon);
												}
												if (simulatedWeapon.IsAttacking)
												{
													CS$<>8__locals1.combatantsToOffensiveWeapons[simulatedCombatant2].Add(simulatedWeapon);
													CS$<>8__locals1.<Simulate>g__UpdateOffensiveWeaponData|10();
												}
											}
										}
									}
								}
								lastDamageControlUpdateTime_s = this.ElapsedTime_s;
							}
							if (CS$<>8__locals1.<Simulate>g__ShouldYield|17(ref cyclesSinceLastYield, 200))
							{
								yield return null;
							}
							CS$<>8__locals2 = null;
						}
					}
				}
			}
			this.ElapsedTime_s += 300f;
			foreach (SimulatedCombat.SimulatedCombatant simulatedCombatant3 in CS$<>8__locals1.remainingCombatants)
			{
				simulatedCombatant3.SimulatePassageOfCombatTime(this.ElapsedTime_s);
			}
			if (Callback != null)
			{
				Callback(this);
			}
			yield break;
		}

		// Token: 0x06003E4A RID: 15946 RVA: 0x001922FB File Offset: 0x001904FB
		private static float GetDistanceTraveled_m(float startingVelocity_mps, float acceleration_mps2, float time_s)
		{
			return startingVelocity_mps * time_s + 0.5f * acceleration_mps2 * time_s * time_s;
		}

		// Token: 0x06003E4B RID: 15947 RVA: 0x0019230C File Offset: 0x0019050C
		private static float GetDistance_m(float startingDistance_m, float startingVelocity_mps, float accelerationA_mps2, float deltaVelocityA_mps, float accelerationB_mps2, float deltaVelocityB_mps, float time_s)
		{
			if (accelerationA_mps2 == 0f)
			{
				deltaVelocityA_mps = float.PositiveInfinity;
			}
			if (accelerationB_mps2 == 0f)
			{
				deltaVelocityB_mps = float.PositiveInfinity;
			}
			float num = 0f;
			float num2;
			if (accelerationA_mps2 == 0f)
			{
				num2 = float.PositiveInfinity;
			}
			else
			{
				num2 = deltaVelocityA_mps / accelerationA_mps2;
			}
			float num3;
			if (accelerationB_mps2 == 0f)
			{
				num3 = float.PositiveInfinity;
			}
			else
			{
				num3 = deltaVelocityB_mps / accelerationB_mps2;
			}
			bool flag = num2 > num3;
			float num4 = accelerationA_mps2 + accelerationB_mps2;
			float num5 = Mathf.Min(new float[] { num2, num3, time_s });
			num += SimulatedCombat.GetDistanceTraveled_m(startingVelocity_mps, num4, num5);
			if (num5 < time_s)
			{
				float num6 = startingVelocity_mps + num5 * num4;
				float num7 = (flag ? accelerationA_mps2 : accelerationB_mps2);
				float num8 = (flag ? (num2 - num3) : (num3 - num2));
				num8 = Mathf.Min(time_s - num5, num8);
				num += SimulatedCombat.GetDistanceTraveled_m(num6, num7, num8);
				if (time_s > num5 + num8)
				{
					float num9 = num6 + num8 * num7;
					float num10 = 0f;
					float num11 = time_s - (num5 + num8);
					num += SimulatedCombat.GetDistanceTraveled_m(num9, num10, num11);
				}
			}
			return Mathf.Max(0f, startingDistance_m - num);
		}

		// Token: 0x06003E4C RID: 15948 RVA: 0x00192421 File Offset: 0x00190621
		private static float GetDistance_km(float startingDistance_km, float startingVelocity_kps, float accelerationA_mps2, float deltaVelocityA_kps, float accelerationB_mps2, float deltaVelocityB_kps, float time_s)
		{
			return SimulatedCombat.GetDistance_m(startingDistance_km * 1000f, startingVelocity_kps * 1000f, accelerationA_mps2, deltaVelocityA_kps * 1000f, accelerationB_mps2, deltaVelocityB_kps * 1000f, time_s) / 1000f;
		}

		// Token: 0x04002687 RID: 9863
		public HashSet<SimulatedCombat.SimulatedShip> ShipsA = new HashSet<SimulatedCombat.SimulatedShip>();

		// Token: 0x04002688 RID: 9864
		public HashSet<SimulatedCombat.SimulatedShip> ShipsB = new HashSet<SimulatedCombat.SimulatedShip>();

		// Token: 0x04002689 RID: 9865
		public TIHabState Hab;

		// Token: 0x0400268A RID: 9866
		public HashSet<SimulatedCombat.SimulatedCombatHabModule> CombatHabModules = new HashSet<SimulatedCombat.SimulatedCombatHabModule>();

		// Token: 0x0400268B RID: 9867
		public bool HabSupportsA;

		// Token: 0x0400268C RID: 9868
		public List<SimulatedCombat.SimulatedFormation> Formations = new List<SimulatedCombat.SimulatedFormation>();

		// Token: 0x0400268D RID: 9869
		private float MaxDuration_s;

		// Token: 0x0400268E RID: 9870
		public float ElapsedTime_s;

		// Token: 0x02000EC2 RID: 3778
		public class SimulatedAttack
		{
			// Token: 0x170011AF RID: 4527
			// (get) Token: 0x0600792E RID: 31022 RVA: 0x00311D21 File Offset: 0x0030FF21
			public Damage Damage
			{
				get
				{
					return this.DamageSource.damage;
				}
			}

			// Token: 0x170011B0 RID: 4528
			// (get) Token: 0x0600792F RID: 31023 RVA: 0x00311D2E File Offset: 0x0030FF2E
			public bool IsInstant
			{
				get
				{
					return !this.Weapon.Template.isProjectileWeapon;
				}
			}

			// Token: 0x170011B1 RID: 4529
			// (get) Token: 0x06007930 RID: 31024 RVA: 0x00311D43 File Offset: 0x0030FF43
			public float Acceleration_mps2
			{
				get
				{
					if (this.Weapon.Template.isMissileWeapon)
					{
						return this.Weapon.Template.ref_missileWeapon.acceleration_mps2 * 0.85f;
					}
					return 0f;
				}
			}

			// Token: 0x170011B2 RID: 4530
			// (get) Token: 0x06007931 RID: 31025 RVA: 0x00311D78 File Offset: 0x0030FF78
			public float DeltaVelocity_kps
			{
				get
				{
					if (this.Weapon.Template.isMissileWeapon)
					{
						return this.Weapon.Template.ref_missileWeapon.deltaV_kps * 0.9f;
					}
					return 0f;
				}
			}

			// Token: 0x170011B3 RID: 4531
			// (get) Token: 0x06007932 RID: 31026 RVA: 0x00311DAD File Offset: 0x0030FFAD
			public float DistanceToTarget_km
			{
				get
				{
					return this.GetDistanceFromEnemyCombatant(this.Target);
				}
			}

			// Token: 0x06007933 RID: 31027 RVA: 0x00311DBC File Offset: 0x0030FFBC
			public SimulatedAttack(SimulatedCombat.SimulatedCombatant attacker, SimulatedCombat.SimulatedCombatant target, SimulatedCombat.SimulatedWeapon weapon)
			{
				this.Attacker = attacker;
				this.Target = target;
				this.Weapon = weapon;
				this.SpawnTime = attacker.Combat.ElapsedTime_s;
				this.SpawnDistance_km = attacker.GetDistance_km(target);
				this.SpawnVelocity_kps = attacker.GetClosingVelocity(target) + weapon.MuzzleVelocity_kps;
				this.DamageSource = this.GetDamageSource();
			}

			// Token: 0x06007934 RID: 31028 RVA: 0x00311E24 File Offset: 0x00310024
			public float GetCurrentVelocity_kps(float currentTime)
			{
				float num = Mathf.Max(currentTime - this.SpawnTime, 0f) * this.Acceleration_mps2 / 1000f;
				return this.SpawnVelocity_kps + Mathf.Min(num, this.DeltaVelocity_kps);
			}

			// Token: 0x06007935 RID: 31029 RVA: 0x00311E64 File Offset: 0x00310064
			public float GetCurrentVelocity_mps(float currentTime)
			{
				return this.GetCurrentVelocity_kps(currentTime) * 1000f;
			}

			// Token: 0x06007936 RID: 31030 RVA: 0x00311E74 File Offset: 0x00310074
			public float GetDistanceFromEnemyCombatant(SimulatedCombat.SimulatedCombatant enemyCombatant)
			{
				return SimulatedCombat.GetDistance_km(this.SpawnDistance_km, this.SpawnVelocity_kps, this.Acceleration_mps2, this.DeltaVelocity_kps, enemyCombatant.ExpectedAcceleration_mps2, float.PositiveInfinity, this.Attacker.Combat.ElapsedTime_s - this.SpawnTime);
			}

			// Token: 0x06007937 RID: 31031 RVA: 0x00311EC0 File Offset: 0x003100C0
			public float GetTimeRequiredToTravelGivenDistance_s(float distance_km)
			{
				float num = distance_km * 1000f;
				float currentVelocity_mps = this.GetCurrentVelocity_mps(this.Attacker.Combat.ElapsedTime_s);
				if (this.Acceleration_mps2 == 0f)
				{
					return num / currentVelocity_mps;
				}
				return (Mathf.Sqrt(2f * this.Acceleration_mps2 * num + Mathf.Pow(currentVelocity_mps, 2f)) - currentVelocity_mps) / this.Acceleration_mps2;
			}

			// Token: 0x06007938 RID: 31032 RVA: 0x00311F28 File Offset: 0x00310128
			public float GetChanceToHit()
			{
				if (this.IsInstant)
				{
					return 1f;
				}
				float chanceToEvade = this.Target.GetChanceToEvade(this);
				float ecmvalue = this.Target.GetECMValue();
				float targetingBonus = this.Attacker.GetTargetingBonus(this.Weapon);
				return (1f - chanceToEvade) * (1f - Mathf.Clamp01(ecmvalue - targetingBonus));
			}

			// Token: 0x06007939 RID: 31033 RVA: 0x00311F84 File Offset: 0x00310184
			private ArmorFacing GetArmorFacingHit()
			{
				Dictionary<ArmorFacing, float> dictionary = new Dictionary<ArmorFacing, float>();
				dictionary[ArmorFacing.Nose] = 0.9275f;
				dictionary[ArmorFacing.Tail] = 0.0025f;
				dictionary[ArmorFacing.Left] = 0.035f;
				dictionary[ArmorFacing.Right] = 0.035f;
				return dictionary.SelectRandomWeightedItem<KeyValuePair<ArmorFacing, float>>((KeyValuePair<ArmorFacing, float> x) => x.Value, -1f, 1E-37f).Key;
			}

			// Token: 0x0600793A RID: 31034 RVA: 0x00311FFC File Offset: 0x003101FC
			private DamageSource GetDamageSource()
			{
				SimulatedCombat.SimulatedCombatant attacker = this.Attacker;
				TIFactionState tifactionState = ((attacker != null) ? attacker.GetFaction() : null);
				ArmorFacing armorFacingHit = this.GetArmorFacingHit();
				Vector3 surfaceNormal = armorFacingHit.GetSurfaceNormal();
				Vector3 vector = Quaternion.AngleAxis(armorFacingHit.GenerateAngleOfIncidence_deg(), Vector3.up) * surfaceNormal;
				float num = 0f;
				if (this.Attacker != null)
				{
					num = (this.Attacker.ExpectedAcceleration_mps2 + this.Target.ExpectedAcceleration_mps2) * this.Attacker.Combat.ElapsedTime_s * (0.95f + TIUtilities.RandomFloatValue() * 0.1f) / 1000f;
				}
				float num2 = num + this.Weapon.ImpactVelocity_kps;
				return SimulatedCombat.GetDamageSource(tifactionState, this.Attacker, this.Weapon.Template, this.Target, vector, armorFacingHit, this.DistanceToTarget_km, num2);
			}

			// Token: 0x0600793B RID: 31035 RVA: 0x003120C4 File Offset: 0x003102C4
			public override string ToString()
			{
				string[] array = new string[5];
				int num = 0;
				SimulatedCombat.SimulatedCombatant attacker = this.Attacker;
				array[num] = ((attacker != null) ? attacker.ToString() : null);
				array[1] = "'s attack on ";
				int num2 = 2;
				SimulatedCombat.SimulatedCombatant target = this.Target;
				array[num2] = ((target != null) ? target.ToString() : null);
				array[3] = " with ";
				array[4] = this.Weapon.Template.dataName;
				return string.Concat(array);
			}

			// Token: 0x040059DF RID: 23007
			public SimulatedCombat.SimulatedCombatant Attacker;

			// Token: 0x040059E0 RID: 23008
			public SimulatedCombat.SimulatedCombatant Target;

			// Token: 0x040059E1 RID: 23009
			public SimulatedCombat.SimulatedWeapon Weapon;

			// Token: 0x040059E2 RID: 23010
			public DamageSource DamageSource;

			// Token: 0x040059E3 RID: 23011
			public float SpawnTime;

			// Token: 0x040059E4 RID: 23012
			public float SpawnDistance_km;

			// Token: 0x040059E5 RID: 23013
			public float SpawnVelocity_kps;
		}

		// Token: 0x02000EC3 RID: 3779
		public abstract class SimulatedWeapon
		{
			// Token: 0x170011B4 RID: 4532
			// (get) Token: 0x0600793C RID: 31036 RVA: 0x00312129 File Offset: 0x00310329
			// (set) Token: 0x0600793D RID: 31037 RVA: 0x00312131 File Offset: 0x00310331
			public SimulatedCombat.SimulatedCombatant Combatant { get; private set; }

			// Token: 0x170011B5 RID: 4533
			// (get) Token: 0x0600793E RID: 31038 RVA: 0x0031213A File Offset: 0x0031033A
			// (set) Token: 0x0600793F RID: 31039 RVA: 0x00312142 File Offset: 0x00310342
			public TIShipWeaponTemplate Template { get; private set; }

			// Token: 0x170011B6 RID: 4534
			// (get) Token: 0x06007940 RID: 31040 RVA: 0x0031214B File Offset: 0x0031034B
			// (set) Token: 0x06007941 RID: 31041 RVA: 0x00312153 File Offset: 0x00310353
			public FireMode FireMode { get; private set; }

			// Token: 0x170011B7 RID: 4535
			// (get) Token: 0x06007942 RID: 31042 RVA: 0x0031215C File Offset: 0x0031035C
			public bool UsesAmmo
			{
				get
				{
					return this.Template.isProjectileWeapon;
				}
			}

			// Token: 0x170011B8 RID: 4536
			// (get) Token: 0x06007943 RID: 31043
			// (set) Token: 0x06007944 RID: 31044
			public abstract int Ammo { get; protected set; }

			// Token: 0x170011B9 RID: 4537
			// (get) Token: 0x06007945 RID: 31045
			public abstract bool IsDamaged { get; }

			// Token: 0x170011BA RID: 4538
			// (get) Token: 0x06007946 RID: 31046 RVA: 0x00312169 File Offset: 0x00310369
			public bool IsDefending
			{
				get
				{
					return this.FireMode == FireMode.Defense || this.FireMode == FireMode.Guardian;
				}
			}

			// Token: 0x170011BB RID: 4539
			// (get) Token: 0x06007947 RID: 31047 RVA: 0x0031217F File Offset: 0x0031037F
			public bool IsAttacking
			{
				get
				{
					return this.FireMode == FireMode.Offense || this.FireMode == FireMode.Guardian;
				}
			}

			// Token: 0x170011BC RID: 4540
			// (get) Token: 0x06007948 RID: 31048 RVA: 0x00312195 File Offset: 0x00310395
			// (set) Token: 0x06007949 RID: 31049 RVA: 0x0031219D File Offset: 0x0031039D
			public float AverageCooldown { get; protected set; }

			// Token: 0x170011BD RID: 4541
			// (get) Token: 0x0600794A RID: 31050 RVA: 0x003121A6 File Offset: 0x003103A6
			public float Frequency
			{
				get
				{
					return 1f / this.AverageCooldown;
				}
			}

			// Token: 0x170011BE RID: 4542
			// (get) Token: 0x0600794B RID: 31051 RVA: 0x003121B4 File Offset: 0x003103B4
			// (set) Token: 0x0600794C RID: 31052 RVA: 0x003121BC File Offset: 0x003103BC
			public float CooldownMoment { get; private set; }

			// Token: 0x170011BF RID: 4543
			// (get) Token: 0x0600794D RID: 31053 RVA: 0x003121C5 File Offset: 0x003103C5
			public bool IsOnCooldown
			{
				get
				{
					return this.CooldownMoment > this.Combatant.Combat.ElapsedTime_s;
				}
			}

			// Token: 0x170011C0 RID: 4544
			// (get) Token: 0x0600794E RID: 31054 RVA: 0x003121E0 File Offset: 0x003103E0
			public float MuzzleVelocity_kps
			{
				get
				{
					TIGunTypeWeaponTemplate tigunTypeWeaponTemplate = this.Template as TIGunTypeWeaponTemplate;
					if (tigunTypeWeaponTemplate != null)
					{
						return tigunTypeWeaponTemplate.muzzleVelocity_kps;
					}
					return 0f;
				}
			}

			// Token: 0x170011C1 RID: 4545
			// (get) Token: 0x0600794F RID: 31055 RVA: 0x00312208 File Offset: 0x00310408
			public float ImpactVelocity_kps
			{
				get
				{
					TIProjectileWeaponTemplate tiprojectileWeaponTemplate = this.Template as TIProjectileWeaponTemplate;
					if (tiprojectileWeaponTemplate != null)
					{
						return tiprojectileWeaponTemplate.EstimatedImpactVelocity_kps;
					}
					return 0f;
				}
			}

			// Token: 0x06007950 RID: 31056 RVA: 0x00312230 File Offset: 0x00310430
			public SimulatedWeapon(SimulatedCombat.SimulatedCombatant combatant, TIShipWeaponTemplate template, FireMode fireMode)
			{
				this.Combatant = combatant;
				this.Template = template;
				this.FireMode = fireMode;
				this.AverageCooldown = this.ComputeAverageCooldown();
			}

			// Token: 0x06007951 RID: 31057 RVA: 0x00312259 File Offset: 0x00310459
			public virtual bool CanFire()
			{
				return true;
			}

			// Token: 0x06007952 RID: 31058 RVA: 0x0031225C File Offset: 0x0031045C
			public virtual bool TryFire(SimulatedCombat.SimulatedCombatant target, out SimulatedCombat.SimulatedAttack attack)
			{
				attack = null;
				if (!this.CanFire())
				{
					return false;
				}
				this.CooldownMoment = this.Combatant.Combat.ElapsedTime_s + this.AverageCooldown;
				if (target != null)
				{
					attack = new SimulatedCombat.SimulatedAttack(this.Combatant, target, this);
				}
				return true;
			}

			// Token: 0x06007953 RID: 31059 RVA: 0x0031229C File Offset: 0x0031049C
			public SimulatedCombat.SimulatedAttack Fire(SimulatedCombat.SimulatedCombatant target = null)
			{
				SimulatedCombat.SimulatedAttack simulatedAttack;
				if (this.TryFire(target, out simulatedAttack))
				{
					return simulatedAttack;
				}
				return null;
			}

			// Token: 0x06007954 RID: 31060 RVA: 0x003122B7 File Offset: 0x003104B7
			protected virtual float ComputeAverageCooldown()
			{
				return this.Template.averageCooldown_s;
			}

			// Token: 0x06007955 RID: 31061 RVA: 0x003122C4 File Offset: 0x003104C4
			public bool IsInRange(SimulatedCombat.SimulatedCombatant enemyCombatant)
			{
				return this.Combatant.GetDistance_km(enemyCombatant) <= this.Template.targetingRange_km;
			}
		}

		// Token: 0x02000EC4 RID: 3780
		public class SimulatedHabWeapon : SimulatedCombat.SimulatedWeapon
		{
			// Token: 0x170011C2 RID: 4546
			// (get) Token: 0x06007956 RID: 31062 RVA: 0x003122E2 File Offset: 0x003104E2
			// (set) Token: 0x06007957 RID: 31063 RVA: 0x003122E5 File Offset: 0x003104E5
			public override int Ammo
			{
				get
				{
					return 0;
				}
				protected set
				{
				}
			}

			// Token: 0x170011C3 RID: 4547
			// (get) Token: 0x06007958 RID: 31064 RVA: 0x003122E7 File Offset: 0x003104E7
			public override bool IsDamaged
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06007959 RID: 31065 RVA: 0x003122EA File Offset: 0x003104EA
			public SimulatedHabWeapon(SimulatedCombat.SimulatedCombatant combatant, TIShipWeaponTemplate template, FireMode fireMode)
				: base(combatant, template, fireMode)
			{
			}
		}

		// Token: 0x02000EC5 RID: 3781
		public class SimulatedShipWeapon : SimulatedCombat.SimulatedWeapon
		{
			// Token: 0x170011C4 RID: 4548
			// (get) Token: 0x0600795A RID: 31066 RVA: 0x003122F5 File Offset: 0x003104F5
			public SimulatedCombat.SimulatedShip Ship
			{
				get
				{
					return base.Combatant as SimulatedCombat.SimulatedShip;
				}
			}

			// Token: 0x170011C5 RID: 4549
			// (get) Token: 0x0600795B RID: 31067 RVA: 0x00312302 File Offset: 0x00310502
			// (set) Token: 0x0600795C RID: 31068 RVA: 0x0031230A File Offset: 0x0031050A
			public ModuleDataEntry Module { get; private set; }

			// Token: 0x170011C6 RID: 4550
			// (get) Token: 0x0600795D RID: 31069 RVA: 0x00312313 File Offset: 0x00310513
			// (set) Token: 0x0600795E RID: 31070 RVA: 0x0031233A File Offset: 0x0031053A
			public override int Ammo
			{
				get
				{
					if (!base.UsesAmmo)
					{
						return 0;
					}
					return this.Ship.CopyShip.ammo[this.Module];
				}
				protected set
				{
					if (!base.UsesAmmo)
					{
						return;
					}
					this.Ship.CopyShip.ammo[this.Module] = value;
				}
			}

			// Token: 0x170011C7 RID: 4551
			// (get) Token: 0x0600795F RID: 31071 RVA: 0x00312361 File Offset: 0x00310561
			public override bool IsDamaged
			{
				get
				{
					return this.Ship.CopyShip.WeaponDamaged(this.Module);
				}
			}

			// Token: 0x06007960 RID: 31072 RVA: 0x00312379 File Offset: 0x00310579
			public SimulatedShipWeapon(SimulatedCombat.SimulatedShip ship, ModuleDataEntry module, FireMode fireMode)
				: base(ship, module.weaponTemplate, fireMode)
			{
				this.Module = module;
			}

			// Token: 0x06007961 RID: 31073 RVA: 0x00312390 File Offset: 0x00310590
			public override bool CanFire()
			{
				return base.CanFire() && (!base.UsesAmmo || this.Ammo > 0) && !this.IsDamaged;
			}

			// Token: 0x06007962 RID: 31074 RVA: 0x003123B8 File Offset: 0x003105B8
			public override bool TryFire(SimulatedCombat.SimulatedCombatant target, out SimulatedCombat.SimulatedAttack attack)
			{
				if (!base.TryFire(target, out attack))
				{
					return false;
				}
				int num;
				if (this.Ship.CopyShip.ammo.TryGetValue(this.Module, out num) && num > 0)
				{
					this.Ship.CopyShip.ammo[this.Module] = num - 1;
				}
				return true;
			}

			// Token: 0x06007963 RID: 31075 RVA: 0x00312414 File Offset: 0x00310614
			protected override float ComputeAverageCooldown()
			{
				float num;
				float num2;
				float num3;
				Weapon.GetAdjustedCooldownValues(base.Combatant, base.Template, out num, out num2, out num3);
				if (base.IsDefending)
				{
					num = num2;
				}
				int num4 = Mathf.Max(base.Template.salvo_shots, 1);
				return (num + num3 * (float)(num4 - 1)) / (float)num4;
			}
		}

		// Token: 0x02000EC6 RID: 3782
		public class SimulatedFormation
		{
			// Token: 0x170011C8 RID: 4552
			// (get) Token: 0x06007964 RID: 31076 RVA: 0x0031245F File Offset: 0x0031065F
			// (set) Token: 0x06007965 RID: 31077 RVA: 0x00312467 File Offset: 0x00310667
			public SimulatedCombat Combat { get; private set; }

			// Token: 0x170011C9 RID: 4553
			// (get) Token: 0x06007966 RID: 31078 RVA: 0x00312470 File Offset: 0x00310670
			public float Acceleration
			{
				get
				{
					return this.Combatants.Average<SimulatedCombat.SimulatedCombatant>((SimulatedCombat.SimulatedCombatant x) => x.ExpectedAcceleration_mps2);
				}
			}

			// Token: 0x06007967 RID: 31079 RVA: 0x0031249C File Offset: 0x0031069C
			public SimulatedFormation(SimulatedCombat combat, IEnumerable<SimulatedCombat.SimulatedCombatant> combatants)
			{
				this.Combat = combat;
				this.Combatants = new HashSet<SimulatedCombat.SimulatedCombatant>(combatants);
			}

			// Token: 0x06007968 RID: 31080 RVA: 0x003124D0 File Offset: 0x003106D0
			public void AddStartingDistance(SimulatedCombat.SimulatedFormation otherFormation, float startingDistance)
			{
				Dictionary<SimulatedCombat.SimulatedFormation, float> dictionary = this.formationStartingDistances;
				otherFormation.formationStartingDistances[this] = startingDistance;
				dictionary[otherFormation] = startingDistance;
			}

			// Token: 0x06007969 RID: 31081 RVA: 0x003124FC File Offset: 0x003106FC
			public float GetDistance_km(SimulatedCombat.SimulatedFormation otherFormation)
			{
				if (otherFormation == this)
				{
					return 0f;
				}
				if (this.Combat.ElapsedTime_s >= this.clearCacheMoment)
				{
					this.cachedFormationDistances.Clear();
					this.clearCacheMoment += 10f;
				}
				float num;
				if (!this.cachedFormationDistances.TryGetValue(otherFormation, out num))
				{
					float num2;
					if (!this.formationStartingDistances.TryGetValue(otherFormation, out num2))
					{
						throw new Exception("SimulatedCombat : Tried to find distance to formation that does not have a starting distance entry");
					}
					num = (this.cachedFormationDistances[otherFormation] = Mathf.Max(100f, SimulatedCombat.GetDistance_km(num2, 0.2f, this.Acceleration, float.PositiveInfinity, otherFormation.Acceleration, float.PositiveInfinity, this.Combat.ElapsedTime_s)));
				}
				return num;
			}

			// Token: 0x0600796A RID: 31082 RVA: 0x003125B4 File Offset: 0x003107B4
			public bool IsAlly(SimulatedCombat.SimulatedFormation otherFormation)
			{
				if (this.Combatants.Count == 0 || otherFormation.Combatants.Count == 0)
				{
					return false;
				}
				SimulatedCombat.SimulatedCombatant simulatedCombatant = this.Combatants.First<SimulatedCombat.SimulatedCombatant>();
				SimulatedCombat.SimulatedCombatant simulatedCombatant2 = otherFormation.Combatants.First<SimulatedCombat.SimulatedCombatant>();
				return simulatedCombatant.IsAlly(simulatedCombatant2);
			}

			// Token: 0x0600796B RID: 31083 RVA: 0x003125FA File Offset: 0x003107FA
			public bool IsEnemy(SimulatedCombat.SimulatedFormation otherFormation)
			{
				return !this.IsAlly(otherFormation);
			}

			// Token: 0x040059ED RID: 23021
			public HashSet<SimulatedCombat.SimulatedCombatant> Combatants;

			// Token: 0x040059EE RID: 23022
			private Dictionary<SimulatedCombat.SimulatedFormation, float> formationStartingDistances = new Dictionary<SimulatedCombat.SimulatedFormation, float>();

			// Token: 0x040059EF RID: 23023
			private Dictionary<SimulatedCombat.SimulatedFormation, float> cachedFormationDistances = new Dictionary<SimulatedCombat.SimulatedFormation, float>();

			// Token: 0x040059F0 RID: 23024
			private float clearCacheMoment;

			// Token: 0x040059F1 RID: 23025
			public const float AssumedStartingRelativeVelocity_kps = 0.2f;
		}

		// Token: 0x02000EC7 RID: 3783
		public abstract class SimulatedCombatant : IDamageable, CombatWeaponCarrierState
		{
			// Token: 0x170011CA RID: 4554
			// (get) Token: 0x0600796C RID: 31084 RVA: 0x00312606 File Offset: 0x00310806
			// (set) Token: 0x0600796D RID: 31085 RVA: 0x0031260E File Offset: 0x0031080E
			public SimulatedCombat Combat { get; private set; }

			// Token: 0x170011CB RID: 4555
			// (get) Token: 0x0600796E RID: 31086
			public abstract TIGameState OriginalGameState { get; }

			// Token: 0x0600796F RID: 31087
			public abstract TIFactionState GetFaction();

			// Token: 0x170011CC RID: 4556
			// (get) Token: 0x06007970 RID: 31088 RVA: 0x00312617 File Offset: 0x00310817
			public SimulatedCombat.SimulatedFormation Formation
			{
				get
				{
					if (this.formation == null)
					{
						this.formation = this.Combat.Formations.FirstOrDefault<SimulatedCombat.SimulatedFormation>((SimulatedCombat.SimulatedFormation x) => x.Combatants.Contains(this));
					}
					return this.formation;
				}
			}

			// Token: 0x170011CD RID: 4557
			// (get) Token: 0x06007971 RID: 31089 RVA: 0x0031264C File Offset: 0x0031084C
			public TIHabState AlliedHab
			{
				get
				{
					if (!this.alliedHabWasSet)
					{
						this.alliedHab = ((this.Combat.CombatantsA.Contains(this) == this.Combat.HabSupportsA) ? this.Combat.Hab : null);
						this.alliedHabWasSet = true;
					}
					return this.alliedHab;
				}
			}

			// Token: 0x170011CE RID: 4558
			// (get) Token: 0x06007972 RID: 31090
			public abstract float Acceleration_mps2 { get; }

			// Token: 0x170011CF RID: 4559
			// (get) Token: 0x06007973 RID: 31091 RVA: 0x003126A0 File Offset: 0x003108A0
			public float ExpectedAcceleration_mps2
			{
				get
				{
					return this.Acceleration_mps2 * 0.2f;
				}
			}

			// Token: 0x170011D0 RID: 4560
			// (get) Token: 0x06007974 RID: 31092 RVA: 0x003126AE File Offset: 0x003108AE
			public bool IsMobile
			{
				get
				{
					return this.Acceleration_mps2 > 0f;
				}
			}

			// Token: 0x170011D1 RID: 4561
			// (get) Token: 0x06007975 RID: 31093
			public abstract float Function { get; }

			// Token: 0x170011D2 RID: 4562
			// (get) Token: 0x06007976 RID: 31094
			public abstract bool isDestroyed { get; }

			// Token: 0x170011D3 RID: 4563
			// (get) Token: 0x06007977 RID: 31095 RVA: 0x003126BD File Offset: 0x003108BD
			// (set) Token: 0x06007978 RID: 31096 RVA: 0x003126C5 File Offset: 0x003108C5
			public SimulatedCombat.SimulatedWeapon DestroyerWeapon { get; set; }

			// Token: 0x170011D4 RID: 4564
			// (get) Token: 0x06007979 RID: 31097 RVA: 0x003126CE File Offset: 0x003108CE
			public SimulatedCombat.SimulatedCombatant Destroyer
			{
				get
				{
					SimulatedCombat.SimulatedWeapon destroyerWeapon = this.DestroyerWeapon;
					if (destroyerWeapon == null)
					{
						return null;
					}
					return destroyerWeapon.Combatant;
				}
			}

			// Token: 0x170011D5 RID: 4565
			// (get) Token: 0x0600797A RID: 31098
			public abstract IEnumerable<SimulatedCombat.SimulatedWeapon> Weapons { get; }

			// Token: 0x170011D6 RID: 4566
			// (get) Token: 0x0600797B RID: 31099
			public abstract float ExpectedCombatRange_km { get; }

			// Token: 0x0600797C RID: 31100 RVA: 0x003126E1 File Offset: 0x003108E1
			public SimulatedCombatant(SimulatedCombat combat)
			{
				this.Combat = combat;
			}

			// Token: 0x0600797D RID: 31101 RVA: 0x003126F0 File Offset: 0x003108F0
			public SimulatedCombatant()
			{
			}

			// Token: 0x0600797E RID: 31102 RVA: 0x003126F8 File Offset: 0x003108F8
			public bool IsAlly(SimulatedCombat.SimulatedCombatant otherCombatant)
			{
				return this.Combat.CombatantsA.Contains(this) == this.Combat.CombatantsA.Contains(otherCombatant);
			}

			// Token: 0x0600797F RID: 31103 RVA: 0x0031271E File Offset: 0x0031091E
			public bool IsEnemy(SimulatedCombat.SimulatedCombatant otherCombatant)
			{
				return !this.IsAlly(otherCombatant);
			}

			// Token: 0x06007980 RID: 31104
			public abstract float GetChanceToEvade(SimulatedCombat.SimulatedAttack attack);

			// Token: 0x06007981 RID: 31105
			public abstract float GetECMValue();

			// Token: 0x06007982 RID: 31106 RVA: 0x0031272A File Offset: 0x0031092A
			public float GetTargetingBonus(SimulatedCombat.SimulatedWeapon weapon)
			{
				return this.TargetingBonus(weapon.Template, this.AlliedHab);
			}

			// Token: 0x06007983 RID: 31107 RVA: 0x0031273E File Offset: 0x0031093E
			public float GetDistance_km(SimulatedCombat.SimulatedCombatant otherCombatant)
			{
				return this.Formation.GetDistance_km(otherCombatant.Formation);
			}

			// Token: 0x06007984 RID: 31108 RVA: 0x00312751 File Offset: 0x00310951
			public float GetClosingVelocity(SimulatedCombat.SimulatedCombatant enemyCombatant)
			{
				return 0.2f + (this.ExpectedAcceleration_mps2 + enemyCombatant.ExpectedAcceleration_mps2) * this.Combat.ElapsedTime_s / 1000f;
			}

			// Token: 0x06007985 RID: 31109
			public abstract float ApplyDamage(DamageSource source);

			// Token: 0x06007986 RID: 31110
			public abstract float GetCrossSectionalArea_m2(float angle = 3.4028235E+38f);

			// Token: 0x06007987 RID: 31111 RVA: 0x00312778 File Offset: 0x00310978
			public virtual void SimulatePassageOfCombatTime(float time_s)
			{
			}

			// Token: 0x170011D7 RID: 4567
			// (get) Token: 0x06007988 RID: 31112 RVA: 0x0031277A File Offset: 0x0031097A
			public Vector3 position
			{
				get
				{
					return Vector3.zero;
				}
			}

			// Token: 0x170011D8 RID: 4568
			// (get) Token: 0x06007989 RID: 31113 RVA: 0x00312781 File Offset: 0x00310981
			public Vector3 velocityVector
			{
				get
				{
					return Vector3.zero;
				}
			}

			// Token: 0x170011D9 RID: 4569
			// (get) Token: 0x0600798A RID: 31114 RVA: 0x00312788 File Offset: 0x00310988
			public Vector3 velocityVector_kps
			{
				get
				{
					return Vector3.zero;
				}
			}

			// Token: 0x170011DA RID: 4570
			// (get) Token: 0x0600798B RID: 31115 RVA: 0x0031278F File Offset: 0x0031098F
			public Vector3 accelerationVector
			{
				get
				{
					return Vector3.zero;
				}
			}

			// Token: 0x170011DB RID: 4571
			// (get) Token: 0x0600798C RID: 31116 RVA: 0x00312796 File Offset: 0x00310996
			public Vector3 accelerationVector_kps
			{
				get
				{
					return Vector3.zero;
				}
			}

			// Token: 0x170011DC RID: 4572
			// (get) Token: 0x0600798D RID: 31117
			public abstract IDamageableType damageableType { get; }

			// Token: 0x170011DD RID: 4573
			// (get) Token: 0x0600798E RID: 31118 RVA: 0x0031279D File Offset: 0x0031099D
			public List<Collider> hitColliders
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x170011DE RID: 4574
			// (get) Token: 0x0600798F RID: 31119 RVA: 0x003127A4 File Offset: 0x003109A4
			public CombatTargetableState combatTargetableState
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x170011DF RID: 4575
			// (get) Token: 0x06007990 RID: 31120 RVA: 0x003127AB File Offset: 0x003109AB
			public TISpaceCombatProjectileState ref_projectile
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x170011E0 RID: 4576
			// (get) Token: 0x06007991 RID: 31121 RVA: 0x003127B2 File Offset: 0x003109B2
			public Transform damageableTransform
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x170011E1 RID: 4577
			// (get) Token: 0x06007992 RID: 31122 RVA: 0x003127B9 File Offset: 0x003109B9
			public Transform transform
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x06007993 RID: 31123 RVA: 0x003127C0 File Offset: 0x003109C0
			public Vector3 positionAtTime(DateTime timeToProject)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06007994 RID: 31124 RVA: 0x003127D2 File Offset: 0x003109D2
			public bool isShip()
			{
				return this.ref_shipCarrier() != null;
			}

			// Token: 0x06007995 RID: 31125 RVA: 0x003127E0 File Offset: 0x003109E0
			public bool isHabModule()
			{
				return this is SimulatedCombat.SimulatedCombatHabModule;
			}

			// Token: 0x06007996 RID: 31126
			public abstract TISpaceShipState ref_shipCarrier();

			// Token: 0x06007997 RID: 31127
			public abstract TIHabModuleState ref_habModuleCarrier();

			// Token: 0x06007998 RID: 31128
			public abstract bool WeaponIsOperable(ModuleDataEntry module);

			// Token: 0x06007999 RID: 31129 RVA: 0x003127EB File Offset: 0x003109EB
			public virtual bool WeaponCanFire(ModuleDataEntry module)
			{
				return this.WeaponIsOperable(module);
			}

			// Token: 0x0600799A RID: 31130
			public abstract float FireControlFunction();

			// Token: 0x0600799B RID: 31131
			public abstract float TargetingBonus(TIShipWeaponTemplate weapon, TIHabState alliedHab);

			// Token: 0x0600799C RID: 31132 RVA: 0x003127F4 File Offset: 0x003109F4
			public TIGameState GetTargetableState()
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600799D RID: 31133 RVA: 0x003127FB File Offset: 0x003109FB
			public void FireWeapon(ModuleDataEntry module, TISpaceCombatProjectileState targetedProjectile = null)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600799E RID: 31134 RVA: 0x00312802 File Offset: 0x00310A02
			public void AddTargetedProjectile(TISpaceCombatProjectileState projectile)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600799F RID: 31135 RVA: 0x00312809 File Offset: 0x00310A09
			public override string ToString()
			{
				return this.GetFaction().displayName + "." + this.OriginalGameState.displayName + (this.isDestroyed ? "(Dead)" : "");
			}

			// Token: 0x040059F3 RID: 23027
			private SimulatedCombat.SimulatedFormation formation;

			// Token: 0x040059F4 RID: 23028
			private TIHabState alliedHab;

			// Token: 0x040059F5 RID: 23029
			private bool alliedHabWasSet;
		}

		// Token: 0x02000EC8 RID: 3784
		public class SimulatedCombatHabModule : SimulatedCombat.SimulatedCombatant
		{
			// Token: 0x170011E2 RID: 4578
			// (get) Token: 0x060079A1 RID: 31137 RVA: 0x0031284D File Offset: 0x00310A4D
			// (set) Token: 0x060079A2 RID: 31138 RVA: 0x00312855 File Offset: 0x00310A55
			public TIHabModuleState Module { get; private set; }

			// Token: 0x170011E3 RID: 4579
			// (get) Token: 0x060079A3 RID: 31139 RVA: 0x0031285E File Offset: 0x00310A5E
			public override TIGameState OriginalGameState
			{
				get
				{
					return this.Module;
				}
			}

			// Token: 0x060079A4 RID: 31140 RVA: 0x00312866 File Offset: 0x00310A66
			public override TISpaceShipState ref_shipCarrier()
			{
				return null;
			}

			// Token: 0x060079A5 RID: 31141 RVA: 0x00312869 File Offset: 0x00310A69
			public override TIHabModuleState ref_habModuleCarrier()
			{
				return this.Module;
			}

			// Token: 0x170011E4 RID: 4580
			// (get) Token: 0x060079A6 RID: 31142 RVA: 0x00312871 File Offset: 0x00310A71
			public override IDamageableType damageableType
			{
				get
				{
					return IDamageableType.StationModule;
				}
			}

			// Token: 0x060079A7 RID: 31143 RVA: 0x00312874 File Offset: 0x00310A74
			public SimulatedCombatHabModule(SimulatedCombat combat, TIHabModuleState combatHabModule)
				: base(combat)
			{
				this.Module = combatHabModule;
				this.faction = this.Module.ref_faction;
				this.moduleTemplate = this.Module.moduleTemplate;
				this.armorTemplate = this.Module.armorTemplate;
				this.remainingHitPoints = (this.hitPoints = (float)this.Module.moduleTemplate.BaseStationModuleHitPoints(this.Module.ref_faction, this.Module.hab));
				this.remainingArmor = this.Module.StationModuleArmorPoints;
				this.irradiatedMultiplier = this.Module.hab.irradiatedMultiplier;
				this.weapons = new List<SimulatedCombat.SimulatedHabWeapon>
				{
					new SimulatedCombat.SimulatedHabWeapon(this, this.Module.PointDefenseWeaponTemplate, FireMode.Defense),
					new SimulatedCombat.SimulatedHabWeapon(this, this.Module.defenseWeaponTemplate, FireMode.Offense),
					new SimulatedCombat.SimulatedHabWeapon(this, this.Module.defenseWeaponTemplate_gun, FireMode.Offense)
				};
				if (this.Module.defenseWeaponTemplate_plasma != null)
				{
					this.weapons.Add(new SimulatedCombat.SimulatedHabWeapon(this, this.Module.defenseWeaponTemplate_plasma, FireMode.Offense));
				}
			}

			// Token: 0x060079A8 RID: 31144 RVA: 0x0031299C File Offset: 0x00310B9C
			public SimulatedCombatHabModule(TIFactionState faction, TIHabModuleTemplate template, TIShipArmorTemplate armor, float hitPoints, float armorPoints, float irradiatedMultiplier, IEnumerable<TIShipWeaponTemplate> weaponTemplates)
			{
				this.faction = faction;
				this.moduleTemplate = template;
				this.armorTemplate = armor;
				this.hitPoints = hitPoints;
				this.remainingHitPoints = hitPoints;
				this.remainingArmor = armorPoints;
				this.irradiatedMultiplier = irradiatedMultiplier;
				this.weapons = weaponTemplates.Select<TIShipWeaponTemplate, SimulatedCombat.SimulatedHabWeapon>((TIShipWeaponTemplate x) => new SimulatedCombat.SimulatedHabWeapon(this, x, x.isLaserWeapon ? FireMode.Defense : FireMode.Offense)).ToList<SimulatedCombat.SimulatedHabWeapon>();
			}

			// Token: 0x170011E5 RID: 4581
			// (get) Token: 0x060079A9 RID: 31145 RVA: 0x00312A03 File Offset: 0x00310C03
			public override float Acceleration_mps2
			{
				get
				{
					return 0f;
				}
			}

			// Token: 0x170011E6 RID: 4582
			// (get) Token: 0x060079AA RID: 31146 RVA: 0x00312A0A File Offset: 0x00310C0A
			public override float Function
			{
				get
				{
					return 1f;
				}
			}

			// Token: 0x170011E7 RID: 4583
			// (get) Token: 0x060079AB RID: 31147 RVA: 0x00312A11 File Offset: 0x00310C11
			public override bool isDestroyed
			{
				get
				{
					return this.remainingHitPoints <= 0f;
				}
			}

			// Token: 0x170011E8 RID: 4584
			// (get) Token: 0x060079AC RID: 31148 RVA: 0x00312A23 File Offset: 0x00310C23
			public override IEnumerable<SimulatedCombat.SimulatedWeapon> Weapons
			{
				get
				{
					return this.weapons;
				}
			}

			// Token: 0x170011E9 RID: 4585
			// (get) Token: 0x060079AD RID: 31149 RVA: 0x00312A2B File Offset: 0x00310C2B
			public override float ExpectedCombatRange_km
			{
				get
				{
					return 800f;
				}
			}

			// Token: 0x060079AE RID: 31150 RVA: 0x00312A34 File Offset: 0x00310C34
			public override float ApplyDamage(DamageSource source)
			{
				float num;
				return CombatHabModuleController.ApplyDamage(this.moduleTemplate, source, this.armorTemplate, this.hitPoints, this.irradiatedMultiplier, ref this.remainingArmor, ref this.remainingHitPoints, out num, null);
			}

			// Token: 0x060079AF RID: 31151 RVA: 0x00312A6E File Offset: 0x00310C6E
			public override float GetCrossSectionalArea_m2(float angle = 3.4028235E+38f)
			{
				return this.moduleTemplate.GetCrossSectionalArea_m2(angle);
			}

			// Token: 0x060079B0 RID: 31152 RVA: 0x00312A7C File Offset: 0x00310C7C
			public override float GetChanceToEvade(SimulatedCombat.SimulatedAttack attack)
			{
				return 0f;
			}

			// Token: 0x060079B1 RID: 31153 RVA: 0x00312A83 File Offset: 0x00310C83
			public override float GetECMValue()
			{
				return this.moduleTemplate.ECMValue(this.GetFaction(), base.AlliedHab);
			}

			// Token: 0x060079B2 RID: 31154 RVA: 0x00312A9C File Offset: 0x00310C9C
			public override float TargetingBonus(TIShipWeaponTemplate weaponTemplate, TIHabState alliedHab)
			{
				return this.moduleTemplate.TargetingBonus(this.GetFaction(), alliedHab);
			}

			// Token: 0x060079B3 RID: 31155 RVA: 0x00312AB0 File Offset: 0x00310CB0
			public override bool WeaponIsOperable(ModuleDataEntry module)
			{
				return true;
			}

			// Token: 0x060079B4 RID: 31156 RVA: 0x00312AB3 File Offset: 0x00310CB3
			public override float FireControlFunction()
			{
				return 1f;
			}

			// Token: 0x060079B5 RID: 31157 RVA: 0x00312ABA File Offset: 0x00310CBA
			public override TIFactionState GetFaction()
			{
				return this.faction;
			}

			// Token: 0x060079B6 RID: 31158 RVA: 0x00312AC2 File Offset: 0x00310CC2
			public override string ToString()
			{
				return "Combat Hab Module";
			}

			// Token: 0x040059F7 RID: 23031
			private List<SimulatedCombat.SimulatedHabWeapon> weapons;

			// Token: 0x040059F8 RID: 23032
			private TIFactionState faction;

			// Token: 0x040059F9 RID: 23033
			private TIHabModuleTemplate moduleTemplate;

			// Token: 0x040059FA RID: 23034
			private TIShipArmorTemplate armorTemplate;

			// Token: 0x040059FB RID: 23035
			private float hitPoints;

			// Token: 0x040059FC RID: 23036
			private float remainingHitPoints;

			// Token: 0x040059FD RID: 23037
			private float remainingArmor;

			// Token: 0x040059FE RID: 23038
			private float irradiatedMultiplier;
		}

		// Token: 0x02000EC9 RID: 3785
		public class SimulatedShip : SimulatedCombat.SimulatedCombatant
		{
			// Token: 0x170011EA RID: 4586
			// (get) Token: 0x060079B8 RID: 31160 RVA: 0x00312ADE File Offset: 0x00310CDE
			public override TIGameState OriginalGameState
			{
				get
				{
					return this.OriginalShip;
				}
			}

			// Token: 0x060079B9 RID: 31161 RVA: 0x00312AE6 File Offset: 0x00310CE6
			public override TISpaceShipState ref_shipCarrier()
			{
				return this.CopyShip;
			}

			// Token: 0x060079BA RID: 31162 RVA: 0x00312AEE File Offset: 0x00310CEE
			public override TIHabModuleState ref_habModuleCarrier()
			{
				return null;
			}

			// Token: 0x170011EB RID: 4587
			// (get) Token: 0x060079BB RID: 31163 RVA: 0x00312AF1 File Offset: 0x00310CF1
			public override IDamageableType damageableType
			{
				get
				{
					return IDamageableType.Ship;
				}
			}

			// Token: 0x170011EC RID: 4588
			// (get) Token: 0x060079BC RID: 31164 RVA: 0x00312AF4 File Offset: 0x00310CF4
			public override float Acceleration_mps2
			{
				get
				{
					return this.CopyShip.combatAcceleration_mps2;
				}
			}

			// Token: 0x170011ED RID: 4589
			// (get) Token: 0x060079BD RID: 31165 RVA: 0x00312B01 File Offset: 0x00310D01
			public override float Function
			{
				get
				{
					if (!this.CopyShip.PartDestroyed(this.CopyShip.radiatorModule))
					{
						return 1f;
					}
					return 0.33f;
				}
			}

			// Token: 0x170011EE RID: 4590
			// (get) Token: 0x060079BE RID: 31166 RVA: 0x00312B26 File Offset: 0x00310D26
			public override bool isDestroyed
			{
				get
				{
					return this.CopyShip.ShipDestroyed();
				}
			}

			// Token: 0x170011EF RID: 4591
			// (get) Token: 0x060079BF RID: 31167 RVA: 0x00312B33 File Offset: 0x00310D33
			public IEnumerable<TIOfficerState> DeadSimulatedOfficers
			{
				get
				{
					if (this.isDestroyed)
					{
						return this.SimulatedOfficersToRealOfficers.Keys;
					}
					return this.SimulatedOfficersToRealOfficers.Keys.Where<TIOfficerState>((TIOfficerState x) => !this.CopyShip.officers.Contains(x));
				}
			}

			// Token: 0x170011F0 RID: 4592
			// (get) Token: 0x060079C0 RID: 31168 RVA: 0x00312B68 File Offset: 0x00310D68
			public override IEnumerable<SimulatedCombat.SimulatedWeapon> Weapons
			{
				get
				{
					if (this.weapons == null)
					{
						List<ModuleDataEntry> list = this.CopyShip.AllWeaponModuleData();
						List<ModuleDataEntry> list2 = list.Where<ModuleDataEntry>((ModuleDataEntry x) => x.weaponTemplate.attackMode).ToList<ModuleDataEntry>();
						IEnumerable<ModuleDataEntry> enumerable = list.Where<ModuleDataEntry>((ModuleDataEntry x) => !x.weaponTemplate.defenseMode);
						if (enumerable.Any<ModuleDataEntry>())
						{
							list2 = enumerable.ToList<ModuleDataEntry>();
						}
						list2.MaxBy<ModuleDataEntry, float>((ModuleDataEntry x) => x.weaponTemplate.EstimateDPS(this.ExpectedCombatRange_km, null, true));
						this.weapons = new List<SimulatedCombat.SimulatedShipWeapon>();
						foreach (ModuleDataEntry moduleDataEntry in list)
						{
							TIShipWeaponTemplate weaponTemplate = moduleDataEntry.weaponTemplate;
							FireMode fireMode = FireMode.Offense;
							if (weaponTemplate.guardianMode)
							{
								fireMode = FireMode.Guardian;
							}
							else if (weaponTemplate.defenseMode)
							{
								fireMode = FireMode.Defense;
							}
							this.weapons.Add(new SimulatedCombat.SimulatedShipWeapon(this, moduleDataEntry, fireMode));
						}
					}
					return this.weapons;
				}
			}

			// Token: 0x170011F1 RID: 4593
			// (get) Token: 0x060079C1 RID: 31169 RVA: 0x00312C84 File Offset: 0x00310E84
			public override float ExpectedCombatRange_km
			{
				get
				{
					return this.CopyShip.role.GetExpectedCombatRange_km();
				}
			}

			// Token: 0x060079C2 RID: 31170 RVA: 0x00312C98 File Offset: 0x00310E98
			public SimulatedShip(SimulatedCombat combat, TISpaceShipState ship)
				: base(combat)
			{
				this.OriginalShip = ship;
				this.CopyShip = ship.template.CreateDummyShip();
				this.CopyShip.BecomeCopyOf(ship);
				foreach (TIOfficerState tiofficerState in this.OriginalShip.officers)
				{
					this.SimulatedOfficersToRealOfficers[tiofficerState.CreateDummy(this.CopyShip)] = tiofficerState;
				}
				this.CopyShip.fleet = this.OriginalShip.fleet;
				this.dummyHull = StrategyShipController.CreateHull(this.CopyShip);
			}

			// Token: 0x060079C3 RID: 31171 RVA: 0x00312D60 File Offset: 0x00310F60
			public SimulatedShip(SimulatedCombat combat, TISpaceShipTemplate shipTemplate)
				: base(combat)
			{
				this.CopyShip = shipTemplate.CreateDummyShip();
				this.dummyHull = StrategyShipController.CreateHull(this.CopyShip);
			}

			// Token: 0x060079C4 RID: 31172 RVA: 0x00312D94 File Offset: 0x00310F94
			public override void SimulatePassageOfCombatTime(float time_s)
			{
				float num = 0.0003f;
				float num2 = Mathf.Min(new float[]
				{
					base.Combat.ElapsedTime_s * num,
					this.CopyShip.AvailableDeltaVForCombat_kps(),
					Mathf.Max(this.CopyShip.currentDeltaV_kps / 2f, this.CopyShip.currentDeltaV_kps - 10f)
				});
				this.CopyShip.ConsumeDeltaV(num2, false);
			}

			// Token: 0x060079C5 RID: 31173 RVA: 0x00312E08 File Offset: 0x00311008
			public override TIFactionState GetFaction()
			{
				return this.OriginalShip.GetFaction();
			}

			// Token: 0x060079C6 RID: 31174 RVA: 0x00312E15 File Offset: 0x00311015
			public override float GetChanceToEvade(SimulatedCombat.SimulatedAttack attack)
			{
				return 1f - attack.Weapon.Template.EstimateChanceToHit(0f, this.CopyShip, null, -1f);
			}

			// Token: 0x060079C7 RID: 31175 RVA: 0x00312E3E File Offset: 0x0031103E
			public override float GetECMValue()
			{
				return this.CopyShip.ECMValue(this.GetFaction(), base.AlliedHab);
			}

			// Token: 0x060079C8 RID: 31176 RVA: 0x00312E57 File Offset: 0x00311057
			public override float TargetingBonus(TIShipWeaponTemplate weaponTemplate, TIHabState alliedHab)
			{
				return this.CopyShip.TargetingBonus(weaponTemplate, alliedHab);
			}

			// Token: 0x060079C9 RID: 31177 RVA: 0x00312E66 File Offset: 0x00311066
			public ArmorFacing GetStruckFacing(DamageSource source, out float struckAngle)
			{
				return this.dummyHull.StruckFacing(source, Vector3.zero, Vector3.forward, out struckAngle);
			}

			// Token: 0x060079CA RID: 31178 RVA: 0x00312E80 File Offset: 0x00311080
			public ArmorFacing GetStruckFacing(DamageSource source)
			{
				float num;
				return this.GetStruckFacing(source, out num);
			}

			// Token: 0x060079CB RID: 31179 RVA: 0x00312E98 File Offset: 0x00311098
			public override float ApplyDamage(DamageSource source)
			{
				float num;
				ArmorFacing struckFacing = this.GetStruckFacing(source, out num);
				float num2;
				float num3;
				this.CopyShip.ApplyDamage(source.damage.weapon, struckFacing, source.damage.range_km, source.damage.amount, source.damage.chippingAmount, source.damage.type, num, source.attacker.GetFaction(), out num2, out num3, source.damage.shreddingAmount);
				return num2;
			}

			// Token: 0x060079CC RID: 31180 RVA: 0x00312F26 File Offset: 0x00311126
			public override float GetCrossSectionalArea_m2(float angle = 3.4028235E+38f)
			{
				return this.CopyShip.GetCrossSectionalArea_m2(angle);
			}

			// Token: 0x060079CD RID: 31181 RVA: 0x00312F34 File Offset: 0x00311134
			public override bool WeaponIsOperable(ModuleDataEntry module)
			{
				return this.weapons.First<SimulatedCombat.SimulatedShipWeapon>((SimulatedCombat.SimulatedShipWeapon x) => x.Module == module).CanFire();
			}

			// Token: 0x060079CE RID: 31182 RVA: 0x00312F6A File Offset: 0x0031116A
			public override float FireControlFunction()
			{
				return this.CopyShip.GetSystemFunction(ShipSystem.FireControl);
			}

			// Token: 0x04005A00 RID: 23040
			private Hull dummyHull;

			// Token: 0x04005A01 RID: 23041
			private List<SimulatedCombat.SimulatedShipWeapon> weapons;

			// Token: 0x04005A02 RID: 23042
			public TISpaceShipState CopyShip;

			// Token: 0x04005A03 RID: 23043
			public TISpaceShipState OriginalShip;

			// Token: 0x04005A04 RID: 23044
			public Dictionary<TIOfficerState, TIOfficerState> SimulatedOfficersToRealOfficers = new Dictionary<TIOfficerState, TIOfficerState>();
		}
	}
}
