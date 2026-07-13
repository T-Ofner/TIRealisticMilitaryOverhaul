using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007A8 RID: 1960
	[Serializable]
	public class TISpaceCombatProjectileState : TIGameState, CombatTargetableState
	{
		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06004236 RID: 16950 RVA: 0x001AABE9 File Offset: 0x001A8DE9
		// (set) Token: 0x06004237 RID: 16951 RVA: 0x001AABF1 File Offset: 0x001A8DF1
		public List<CombatWeaponCarrierState> enemiesTargetingMe { get; private set; }

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06004238 RID: 16952 RVA: 0x001AABFA File Offset: 0x001A8DFA
		public float effectiveMass_kg
		{
			get
			{
				return this.originWeapon.warheadMass_kg - this.massDamage_kg;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06004239 RID: 16953 RVA: 0x001AAC0E File Offset: 0x001A8E0E
		public override TIFactionState ref_faction
		{
			get
			{
				return this.shootingFaction;
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x0600423A RID: 16954 RVA: 0x001AAC16 File Offset: 0x001A8E16
		public override TISpaceFleetState ref_fleet
		{
			get
			{
				TISpaceShipState tispaceShipState = this.origin as TISpaceShipState;
				return ((tispaceShipState != null) ? tispaceShipState.fleet : null) ?? null;
			}
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x001AAC34 File Offset: 0x001A8E34
		public TIGameState GetTargetableState()
		{
			return this;
		}

		// Token: 0x0600423C RID: 16956 RVA: 0x001AAC37 File Offset: 0x001A8E37
		public bool IsAlien()
		{
			return this.shootingFaction.IsAlienFaction;
		}

		// Token: 0x0600423D RID: 16957 RVA: 0x001AAC44 File Offset: 0x001A8E44
		public override bool Initialize()
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.enemiesTargetingMe = new List<CombatWeaponCarrierState>();
			return base.Initialize();
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x001AAC68 File Offset: 0x001A8E68
		private void FireCommon(CombatWeaponCarrierState origin, TIDateTime launchTime, Vector3 originPosition, Vector3 originVelocity_kps, Vector3 expectedTargetPosition)
		{
			this.origin = origin;
			this.originPosition = originPosition;
			this.expectedTargetPosition = expectedTargetPosition;
			this.launchTime = new TIDateTime();
			this.launchTime.CopyDateTime(launchTime);
			this.massDamage_kg = 0f;
			this.shootingFaction = origin.GetFaction();
			this.shootingTeam = GameControl.spaceCombat.combatState.primaryCombatFaction(this.shootingFaction);
			this.position = originPosition;
			this.enemiesTargetingMe.Clear();
		}

		// Token: 0x0600423F RID: 16959 RVA: 0x001AACE8 File Offset: 0x001A8EE8
		public void Fire(CombatWeaponCarrierState origin, TIGunTypeWeaponTemplate originWeapon, TIDateTime launchTime, Vector3 originPosition, Vector3 expectedTargetPosition, Vector3 originVelocity_kps)
		{
			this.originWeapon = originWeapon;
			this.FireCommon(origin, launchTime, originPosition, originVelocity_kps, expectedTargetPosition);
			this.velocityVector_kps = originVelocity_kps + (expectedTargetPosition - originPosition).normalized * originWeapon.muzzleVelocity_kps;
			Dictionary<TIFactionState, int> liveBallistics = GameControl.spaceCombat.liveBallistics;
			TIFactionState tifactionState = this.shootingTeam;
			liveBallistics[tifactionState]++;
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x001AAD58 File Offset: 0x001A8F58
		public void Fire(CombatWeaponCarrierState origin, TIMissileTemplate originWeapon, TIDateTime launchTime, Vector3 originPosition, Vector3 expectedTargetPosition, Vector3 originVelocity_kps)
		{
			this.originWeapon = originWeapon;
			this.FireCommon(origin, launchTime, originPosition, originVelocity_kps, expectedTargetPosition);
			this.velocityVector_kps = originVelocity_kps;
			Dictionary<TIFactionState, int> liveMissiles = GameControl.spaceCombat.liveMissiles;
			TIFactionState tifactionState = this.shootingTeam;
			liveMissiles[tifactionState]++;
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x001AADA4 File Offset: 0x001A8FA4
		public float ECMValue(TIFactionState attacker, TIHabState alliedHab = null)
		{
			switch (this.originWeapon.weaponClass)
			{
			case WeaponClass.Missile:
				return TIEffectsState.SumEffectsModifiers(Context.MissileECM, this.shootingFaction, 0f, null);
			}
			return 0f;
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x001AADFC File Offset: 0x001A8FFC
		public Vector3 ProjectedLinearPositionAtTime_FromOrigin(DateTime dateTime)
		{
			float num = (float)(dateTime - this.launchTime.ExportTime()).TotalSeconds;
			return this.originPosition + num * 0.05f * this.velocityVector_kps;
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x001AAE44 File Offset: 0x001A9044
		public Vector3 ProjectedLinearPositionAtTime_FromCurrent(DateTime dateTime)
		{
			float num = (float)(dateTime - this.gameTime.currentTime.ExportTime()).TotalSeconds;
			return this.position + num * 0.05f * this.velocityVector_kps;
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x001AAE8E File Offset: 0x001A908E
		public void UpdatePosition(Vector3 position)
		{
			this.position = position;
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x001AAE97 File Offset: 0x001A9097
		public void EnemyTargetsMe(CombatWeaponCarrierState shooter)
		{
			this.enemiesTargetingMe.Add(shooter);
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x001AAEA8 File Offset: 0x001A90A8
		public void RemoveFromLiveProjectiles()
		{
			Dictionary<TIFactionState, int> dictionary;
			TIFactionState tifactionState;
			if (this.originWeapon.isMissileWeapon)
			{
				dictionary = GameControl.spaceCombat.liveMissiles;
				tifactionState = this.shootingTeam;
				dictionary[tifactionState]--;
				return;
			}
			dictionary = GameControl.spaceCombat.liveBallistics;
			tifactionState = this.shootingTeam;
			dictionary[tifactionState]--;
		}

		// Token: 0x06004247 RID: 16967 RVA: 0x001AAF07 File Offset: 0x001A9107
		public void OnDestroyed()
		{
			this.enemiesTargetingMe.Clear();
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x001AAF14 File Offset: 0x001A9114
		public static float CrossSectionalArea_m2(TIShipWeaponTemplate weaponTemplate, float angle_degrees = -3.4028235E+38f)
		{
			float num;
			if (weaponTemplate.isMissileWeapon)
			{
				if (weaponTemplate.ref_missileWeapon.ammoMass_kg < 2500f)
				{
					num = 0.3f;
				}
				else
				{
					num = 0.45f;
				}
			}
			else
			{
				num = (float)weaponTemplate.internalSize / 20f;
			}
			return 3.1415927f * num * num * 1.5f;
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x001AAF70 File Offset: 0x001A9170
		public float CrossSectionalArea_m2(float angle_degrees = -3.4028235E+38f)
		{
			return TISpaceCombatProjectileState.CrossSectionalArea_m2(this.originWeapon, angle_degrees);
		}

		// Token: 0x0600424A RID: 16970 RVA: 0x001AAF80 File Offset: 0x001A9180
		public bool WillHitSphere_Old(Vector3 targetPosition, Vector3 targetVelocity, IDamageableType targetType, CombatantController targetController)
		{
			Vector3 normalized = this.velocityVector_kps.normalized;
			float num = Vector3.Distance(targetPosition, this.position);
			Vector3 vector = normalized * num + this.position;
			float num2 = Vector3.Distance(targetPosition + targetVelocity * num, vector);
			bool flag;
			if (targetType != IDamageableType.Ship)
			{
				if (targetType != IDamageableType.StationModule)
				{
					flag = num2 <= 0.02f * GameControl.spaceCombat.modelScalingFactor;
				}
				else
				{
					flag = num2 <= targetController.ref_habModuleController.combatHitColliders[0].radius * GameControl.spaceCombat.modelScalingFactor;
				}
			}
			else
			{
				flag = num2 <= targetController.ref_shipController.ShipState.hull.length_m * GameControl.spaceCombat.modelScalingFactor;
			}
			return flag;
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x001AB044 File Offset: 0x001A9244
		public bool WillHitSphere(Vector3 targetPosition, Vector3 targetVelocity, IDamageableType targetType, CombatantController targetController)
		{
			Vector3 vector = this.velocityVector_kps * 0.05f;
			float num = targetPosition.x - this.position.x;
			float num2 = targetVelocity.x - vector.x;
			float num3 = targetPosition.y - this.position.y;
			float num4 = targetVelocity.y - vector.y;
			float num5 = targetPosition.z - this.position.z;
			float num6 = targetVelocity.z - vector.z;
			float num7 = -1f * ((num * num2 + num3 * num4 + num5 * num6) / (num2 * num2 + num4 * num4 + num6 * num6));
			if (num7 > 0f)
			{
				Vector3 vector2 = this.position + num7 * vector;
				Vector3 vector3 = targetPosition + num7 * targetVelocity;
				float num8 = Vector3.Distance(vector2, vector3);
				bool flag;
				if (targetType != IDamageableType.Ship)
				{
					if (targetType != IDamageableType.StationModule)
					{
						flag = num8 <= 0.02f * GameControl.spaceCombat.modelScalingFactor;
					}
					else
					{
						flag = num8 <= targetController.ref_habModuleController.combatHitColliders[0].radius * GameControl.spaceCombat.modelScalingFactor;
					}
				}
				else
				{
					flag = num8 <= targetController.ref_shipController.ShipState.hull.length_m * GameControl.spaceCombat.modelScalingFactor;
				}
				return flag;
			}
			return false;
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x001AB1A8 File Offset: 0x001A93A8
		public static Vector3 FirstOrderInterceptPosition(Vector3 shooterPosition, Vector3 shooterVelocity_u, float shotSpeed_u, Vector3 targetPosition, Vector3 targetVelocity_u, out bool impossible)
		{
			Vector3 vector = targetPosition - shooterPosition;
			Vector3 vector2 = targetVelocity_u - shooterVelocity_u;
			double num = TISpaceCombatProjectileState.FirstOrderInterceptTime((double)shotSpeed_u, vector, vector2);
			impossible = num <= 0.0;
			return targetPosition + (float)num * vector2;
		}

		// Token: 0x0600424D RID: 16973 RVA: 0x001AB1F0 File Offset: 0x001A93F0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static double FirstOrderInterceptTime(double shotSpeed, Vector3 targetRelativePosition, Vector3 targetRelativeVelocity)
		{
			double num = (double)targetRelativeVelocity.sqrMagnitude - shotSpeed * shotSpeed;
			if (Mathd.Abs(num) < 9.999999747378752E-06)
			{
				return Mathd.Max((double)(-(double)targetRelativePosition.sqrMagnitude / (2f * Vector3.Dot(targetRelativeVelocity, targetRelativePosition))), 0.0);
			}
			double num2 = (double)(2f * Vector3.Dot(targetRelativeVelocity, targetRelativePosition));
			double num3 = (double)targetRelativePosition.sqrMagnitude;
			double num4 = num2 * num2 - 4.0 * num * num3;
			if (num4 > 0.0)
			{
				double num5 = (-num2 + Mathd.Sqrt(num4)) / (2.0 * num);
				double num6 = (-num2 - Mathd.Sqrt(num4)) / (2.0 * num);
				if (num5 <= 0.0)
				{
					return Mathd.Max(num6, 0.0);
				}
				if (num6 > 0.0)
				{
					return Mathd.Min(num5, num6);
				}
				return num5;
			}
			else
			{
				if (num4 < 0.0)
				{
					return 0.0;
				}
				return Mathd.Max(-num2 / (2.0 * num), 0.0);
			}
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x001AB310 File Offset: 0x001A9510
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool SolveQuadratic(double a, double b, double c, out double t1, out double t2)
		{
			double num = b * b - 4.0 * a * c;
			t1 = 0.0;
			t2 = t1;
			if (num > 0.0)
			{
				t1 = (-b + Math.Sqrt(num)) / (2.0 * a);
				t2 = (-b - Math.Sqrt(num)) / (2.0 * a);
				return true;
			}
			return num >= 0.0;
		}

		// Token: 0x0600424F RID: 16975 RVA: 0x001AB38C File Offset: 0x001A958C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 SecondOrderInterceptPosition(Vector3 shooterPosition, Vector3 shooterVelocity_u, float shotSpeed_u, Vector3 targetPosition, Vector3 targetVelocity_u, Vector3 targetAcceleration_u, float shootercooldown_s, out bool impossible)
		{
			if (targetAcceleration_u == Vector3.zero)
			{
				return TISpaceCombatProjectileState.FirstOrderInterceptPosition(shooterPosition, shooterVelocity_u, shotSpeed_u, targetPosition, targetVelocity_u, out impossible);
			}
			Vector3 vector = targetPosition - shooterPosition;
			Vector3 vector2 = targetVelocity_u - shooterVelocity_u;
			double num = TISpaceCombatProjectileState.FirstOrderInterceptTime((double)shotSpeed_u, vector, vector2);
			double num2 = num;
			num = TISpaceCombatProjectileState.FirstOrderInterceptTime((double)shotSpeed_u, vector, vector2 + targetAcceleration_u * (float)Mathd.Min(num, 160.0) / 2f);
			if (num != num2)
			{
				double num3 = num;
				num = TISpaceCombatProjectileState.FirstOrderInterceptTime((double)shotSpeed_u, vector, vector2 + targetAcceleration_u * (float)Mathd.Min(num, 160.0) / 2f);
				if (num3 != num)
				{
					double num4 = num;
					num = TISpaceCombatProjectileState.FirstOrderInterceptTime((double)shotSpeed_u, vector, vector2 + targetAcceleration_u * (float)Mathd.Min(num, 160.0) / 2f);
					if (num4 != num)
					{
						num = TISpaceCombatProjectileState.FirstOrderInterceptTime((double)shotSpeed_u, vector, vector2 + targetAcceleration_u * (float)Mathd.Min(num, 160.0) / 2f);
					}
				}
			}
			impossible = num <= 0.0;
			if (impossible)
			{
				return TISpaceCombatProjectileState.FirstOrderInterceptPosition(shooterPosition, shooterVelocity_u, shotSpeed_u, targetPosition, targetVelocity_u, out impossible);
			}
			return targetPosition + (float)num * (vector2 + targetAcceleration_u * (float)Mathd.Min(num, 160.0) / 2f);
		}

		// Token: 0x06004250 RID: 16976 RVA: 0x001AB4FC File Offset: 0x001A96FC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool FirstOrderInterceptPosition(Vector3 chaserPosition, float chaserSpeed, Vector3 runnerPosition, Vector3 runnerVelocity, out Vector3 collisionPoint)
		{
			if (chaserPosition == runnerPosition)
			{
				collisionPoint = chaserPosition;
				return false;
			}
			float magnitude = runnerVelocity.magnitude;
			if (Mathf.Approximately(chaserSpeed, 0f))
			{
				collisionPoint = Vector3.zero;
				return false;
			}
			if (Mathf.Approximately(magnitude, 0f))
			{
				collisionPoint = Vector3.zero;
				return false;
			}
			Vector3 vector = chaserPosition - runnerPosition;
			double num = (double)vector.magnitude;
			double num2 = (double)(chaserSpeed * chaserSpeed - magnitude * magnitude);
			double num3 = (double)(2f * Vector3.Dot(vector, runnerVelocity));
			double num4 = -num * num;
			double num5;
			double num6;
			if (!TISpaceCombatProjectileState.SolveQuadratic(num2, num3, num4, out num5, out num6))
			{
				collisionPoint = Vector3.zero;
				return false;
			}
			if (num5 < 0.0 && num6 < 0.0)
			{
				collisionPoint = Vector3.zero;
				return false;
			}
			double num7;
			if (num5 > 0.0 && num6 > 0.0)
			{
				num7 = Math.Min(num5, num6);
			}
			else
			{
				num7 = Math.Max(num5, num6);
			}
			collisionPoint = runnerPosition + runnerVelocity * (float)num7;
			return true;
		}

		// Token: 0x04002757 RID: 10071
		public bool thrustersEnabled;

		// Token: 0x04002758 RID: 10072
		public float thrustAmount;

		// Token: 0x04002759 RID: 10073
		public Vector3 position;

		// Token: 0x0400275A RID: 10074
		public Vector3 originPosition;

		// Token: 0x0400275B RID: 10075
		public Vector3 expectedTargetPosition;

		// Token: 0x0400275C RID: 10076
		public Vector3 velocityVector_kps;

		// Token: 0x0400275D RID: 10077
		public float deltaV;

		// Token: 0x0400275E RID: 10078
		public TIDateTime launchTime;

		// Token: 0x0400275F RID: 10079
		public CombatWeaponCarrierState origin;

		// Token: 0x04002760 RID: 10080
		public TIProjectileWeaponTemplate originWeapon;

		// Token: 0x04002761 RID: 10081
		public TIFactionState shootingFaction;

		// Token: 0x04002762 RID: 10082
		public TIFactionState shootingTeam;

		// Token: 0x04002763 RID: 10083
		private GameTimeManager gameTime;

		// Token: 0x04002765 RID: 10085
		public float massDamage_kg;
	}
}
