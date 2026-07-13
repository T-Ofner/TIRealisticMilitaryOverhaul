using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FullSerializer;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007A0 RID: 1952
	public abstract class TINaturalSpaceObjectState : TISpaceObjectState
	{
		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600406F RID: 16495 RVA: 0x0019F633 File Offset: 0x0019D833
		// (set) Token: 0x06004070 RID: 16496 RVA: 0x0019F63B File Offset: 0x0019D83B
		public int maxHabTier { get; protected set; }

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06004071 RID: 16497 RVA: 0x0019F644 File Offset: 0x0019D844
		// (set) Token: 0x06004072 RID: 16498 RVA: 0x0019F64C File Offset: 0x0019D84C
		[fsIgnore]
		public double sphereOfInfluence_m { get; protected set; }

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06004073 RID: 16499 RVA: 0x0019F655 File Offset: 0x0019D855
		// (set) Token: 0x06004074 RID: 16500 RVA: 0x0019F65D File Offset: 0x0019D85D
		[fsIgnore]
		public float localBarycenterGravity_kps2 { get; protected set; }

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06004075 RID: 16501 RVA: 0x0019F666 File Offset: 0x0019D866
		// (set) Token: 0x06004076 RID: 16502 RVA: 0x0019F66E File Offset: 0x0019D86E
		[fsIgnore]
		public double hillRadius_m { get; protected set; }

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06004077 RID: 16503 RVA: 0x0019F677 File Offset: 0x0019D877
		public TINaturalSpaceObjectTemplate naturalObjectTemplate
		{
			get
			{
				return this.GetMyTemplate<TINaturalSpaceObjectTemplate>();
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06004078 RID: 16504 RVA: 0x0019F67F File Offset: 0x0019D87F
		public virtual bool supportsAerocapture
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06004079 RID: 16505 RVA: 0x0019F682 File Offset: 0x0019D882
		public override bool isNaturalSpaceObjectState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x0600407A RID: 16506 RVA: 0x0019F685 File Offset: 0x0019D885
		public override Searchable searchable
		{
			get
			{
				return Searchable.always;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x0600407B RID: 16507 RVA: 0x0019F688 File Offset: 0x0019D888
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x0019F68B File Offset: 0x0019D88B
		public TIEffectTemplate GetEffectToExplore()
		{
			return TemplateManager.Find<TIEffectTemplate>(this.naturalObjectTemplate.effectToExplore, false);
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x0600407D RID: 16509 RVA: 0x0019F6A0 File Offset: 0x0019D8A0
		public virtual ulong population
		{
			get
			{
				List<TIOrbitState> list = this.orbits;
				int? num;
				if (list == null)
				{
					num = null;
				}
				else
				{
					num = new int?((from x in list.SelectMany<TIOrbitState, TIHabState>((TIOrbitState x) => x.stationsInOrbit)
						where !x.IsAlien()
						select x).Sum<TIHabState>((TIHabState y) => y.crew));
				}
				int? num2 = num;
				return ((num2 != null) ? new ulong?((ulong)((long)num2.GetValueOrDefault())) : null).GetValueOrDefault();
			}
		}

		// Token: 0x0600407E RID: 16510 RVA: 0x0019F75D File Offset: 0x0019D95D
		public virtual bool Colonized()
		{
			return this.population >= TemplateManager.global.colonizedSpaceObjectValue;
		}

		// Token: 0x0600407F RID: 16511 RVA: 0x0019F774 File Offset: 0x0019D974
		public virtual bool Populous()
		{
			return this.population >= TemplateManager.global.populousSpaceObjectValue;
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06004080 RID: 16512 RVA: 0x0019F78B File Offset: 0x0019D98B
		public override double orbitalPeriod_s
		{
			get
			{
				return this._orbitalPeriod_s;
			}
		}

		// Token: 0x06004081 RID: 16513 RVA: 0x0019F793 File Offset: 0x0019D993
		public override void InitWithTemplate(TIDataTemplate template)
		{
			base.InitWithTemplate(template);
			this.orbits = new List<TIOrbitState>();
		}

		// Token: 0x06004082 RID: 16514 RVA: 0x0019F7A8 File Offset: 0x0019D9A8
		protected void CreateOrbitStates()
		{
			foreach (string text in this.naturalObjectTemplate.orbits)
			{
				TIOrbitTemplate tiorbitTemplate = TemplateManager.Find<TIOrbitTemplate>(text, false);
				if (tiorbitTemplate != null)
				{
					TIOrbitState tiorbitState = GameStateManager.CreateNewGameState<TIOrbitState>();
					tiorbitState.InitWithTemplate(tiorbitTemplate);
					tiorbitState.AssignToBarycenter();
				}
				else
				{
					Log.Error("Orbit Template " + text + " not found while processing " + this.templateName, Array.Empty<object>());
				}
			}
		}

		// Token: 0x06004083 RID: 16515 RVA: 0x0019F838 File Offset: 0x0019DA38
		public override void PostCanvasManagerCreateInit_3()
		{
			this.maxHabTier = Mathf.Clamp((base.template as TINaturalSpaceObjectTemplate).maxHabSize, 1, 3);
		}

		// Token: 0x06004084 RID: 16516 RVA: 0x0019F858 File Offset: 0x0019DA58
		public override void PostAllStartUpInit_5()
		{
			foreach (TIOrbitState tiorbitState in this.orbits.ToList<TIOrbitState>())
			{
				if (tiorbitState.deleted)
				{
					this.orbits.Remove(tiorbitState);
				}
			}
		}

		// Token: 0x06004085 RID: 16517 RVA: 0x0019F8C0 File Offset: 0x0019DAC0
		public override void PostEverythingSaveRepair_8()
		{
			foreach (TISpaceFleetState tispaceFleetState in (from fleet in this.fleetsInOrbit
				where fleet.ships.Count == 0
				select fleet into x
				where !x.dummyFleet
				select x).ToList<TISpaceFleetState>())
			{
				if (tispaceFleetState.exists)
				{
					tispaceFleetState.Disband();
				}
				else
				{
					this.fleetsInOrbit.Remove(tispaceFleetState);
					tispaceFleetState.ArchiveState(true);
					GameStateManager.RemoveGameState<TISpaceFleetState>(tispaceFleetState.ID, false);
				}
			}
			using (List<TIOrbitState>.Enumerator enumerator2 = this.orbits.Where<TIOrbitState>((TIOrbitState orbit) => orbit2.semiMajorAxis_m <= 0.0 || orbit2.eccentricity >= 1.0).ToList<TIOrbitState>().GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					TIOrbitState orbit2 = enumerator2.Current;
					if (orbit2.fleetsInOrbit.Count > 0)
					{
						Log.Error(string.Concat(new string[]
						{
							"Hyperbolic orbit ",
							orbit2.displayName,
							" around ",
							orbit2.barycenter.displayName,
							" has ",
							orbit2.fleetsInOrbit.Count.ToString(),
							" fleets in orbit.  This should have been a trajectory and will produce unexpected behavior."
						}), Array.Empty<object>());
					}
					else
					{
						List<TISpaceFleetState> list = (from fleet in GameStateManager.IterateByClass<TISpaceFleetState>(false)
							where fleet.ref_orbit == orbit2 || (fleet.transferAssigned && (fleet.trajectory.destination == orbit2 || fleet.trajectory.originOrbit == orbit2))
							select fleet).ToList<TISpaceFleetState>();
						bool flag = true;
						foreach (TISpaceFleetState tispaceFleetState2 in list)
						{
							if (tispaceFleetState2.ref_orbit == orbit2)
							{
								flag = false;
								Log.Error(tispaceFleetState2.displayName + " has ref_orbit of " + orbit2.displayName + ", which is hyperbolic.  Hyperbolic orbits are illegal (should be elliptical or a trajectory).  Furthermore, the orbit does not list this fleet as being at it.", Array.Empty<object>());
							}
							if (tispaceFleetState2.transferAssigned)
							{
								if (tispaceFleetState2.trajectory.originOrbit == orbit2)
								{
									flag = false;
								}
								if (tispaceFleetState2.trajectory.destination == orbit2)
								{
									string text = string.Concat(new string[]
									{
										tispaceFleetState2.displayName,
										" is transfering to a hyperbolic destination: ",
										orbit2.displayName,
										" ecc = ",
										orbit2.eccentricity.ToString(),
										"semi major axis (m) = ",
										orbit2.semiMajorAxis_m.ToString(),
										"."
									});
									tispaceFleetState2.trajectory.ReconstructMissingDestinationOrbit();
									Log.Error(text + "\nNew destination is " + tispaceFleetState2.trajectory.destinationOrbit.displayName, Array.Empty<object>());
								}
							}
						}
						if (flag)
						{
							if (orbit2 is TIAdHocOrbitState)
							{
								this.orbits.Remove(orbit2);
								orbit2.ArchiveState(true);
								Debug.LogWarning("Save repair: Removed unused adhoc orbit: " + orbit2.displayName);
								GameStateManager.RemoveGameState<TIAdHocOrbitState>(orbit2.ID, false);
							}
							else
							{
								Log.Error(string.Concat(new string[]
								{
									orbit2.displayName,
									" is hyperbolic with ecc ",
									orbit2.eccentricity.ToString(),
									" and semi major axis ",
									orbit2.semiMajorAxis_m.ToString(),
									"m, but is not an ad-hoc orbit.  Natural orbits should not be hyperbolic."
								}), Array.Empty<object>());
							}
						}
					}
				}
			}
			foreach (TIAdHocOrbitState tiadHocOrbitState in (from orbit in GameStateManager.IterateByClass<TIAdHocOrbitState>(false)
				where orbit.barycenter == this && orbit.fleetsInOrbit.Count == 0 && GameStateManager.IterateByClass<TISpaceFleetState>(false).None<TISpaceFleetState>((TISpaceFleetState fleet) => fleet.ref_orbit == orbit || (fleet.transferAssigned && (fleet.trajectory.destination == orbit || fleet.trajectory.originOrbit == orbit)))
				select orbit).ToList<TIAdHocOrbitState>())
			{
				Debug.LogWarning("Save repair: Removed unused adhoc orbit: " + tiadHocOrbitState.displayName);
				this.orbits.Remove(tiadHocOrbitState);
				tiadHocOrbitState.ArchiveState(true);
				GameStateManager.RemoveGameState<TIAdHocOrbitState>(tiadHocOrbitState.ID, false);
			}
		}

		// Token: 0x06004086 RID: 16518 RVA: 0x0019FD8C File Offset: 0x0019DF8C
		public TIOrbitState GetClosestMatchingLegalOrbitState(OrbitalElementsState orbitalElementsToMatch)
		{
			TIOrbitState tiorbitState = null;
			IEnumerable<TIOrbitState> enumerable = this.orbits.Where<TIOrbitState>((TIOrbitState x) => x.eccentricity < 1.0 && x.semiMajorAxis_m > 0.0 && !x.deleted && !x.archived);
			if (orbitalElementsToMatch.eccentricity >= 1.0 || orbitalElementsToMatch.semiMajorAxis_m <= 0.0)
			{
				CartesianState cartesianState = orbitalElementsToMatch.ToCartesianStateAtTime(TITimeState.Now().ExportTime(), this.mass_kg);
				double num = double.PositiveInfinity;
				using (IEnumerator<TIOrbitState> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TIOrbitState tiorbitState2 = enumerator.Current;
						double num2 = TISpaceAssetState.CalculateMeanAnomalyFromPosition(tiorbitState2, cartesianState.position, TITimeState.Now(), TISpaceAssetState.MeanAnomalyPrecision.Maximum);
						double magnitude = (tiorbitState2.ToOrbitalElementsState(TITimeState.Now(), 0.0).ToCartesianStateAtMeanAnomaly(num2, this.mass_kg).position - cartesianState.position).magnitude;
						if (magnitude < num)
						{
							num = magnitude;
							tiorbitState = tiorbitState2;
						}
					}
					goto IL_01B3;
				}
			}
			Vector3d eccentricVector = orbitalElementsToMatch.eccentricVector;
			double num3 = double.PositiveInfinity;
			foreach (TIOrbitState tiorbitState3 in enumerable)
			{
				OrbitalElementsState orbitalElementsState = tiorbitState3.ToOrbitalElementsState(TITimeState.Now(), 0.0);
				double num4 = (orbitalElementsState.eccentricVector - eccentricVector).magnitude + 1.0;
				double num5 = Mathd.Abs(orbitalElementsState.semiMajorAxis_m - orbitalElementsToMatch.semiMajorAxis_m) + orbitalElementsToMatch.semiMajorAxis_m * 0.1;
				double num6 = num4 * num5;
				if (num6 < num3)
				{
					num3 = num6;
					tiorbitState = tiorbitState3;
				}
			}
			IL_01B3:
			if (!(tiorbitState == null))
			{
				return tiorbitState;
			}
			if (base.isSun)
			{
				IEnumerable<TINaturalSpaceObjectState> enumerable2 = from x in GameStateManager.IterateByClass<TINaturalSpaceObjectState>(false)
					where x.barycenter == this
					select x;
				CartesianState cartesianState2 = orbitalElementsToMatch.ToCartesianStateAtTime(TITimeState.Now().ExportTime(), this.mass_kg);
				Vector3d position = cartesianState2.position;
				TINaturalSpaceObjectState tinaturalSpaceObjectState = null;
				double num7 = double.PositiveInfinity;
				foreach (TINaturalSpaceObjectState tinaturalSpaceObjectState2 in enumerable2)
				{
					double magnitude2 = (tinaturalSpaceObjectState2.ToGlobalCartesianStateAtTime(TITimeState.Now()).position - position).magnitude;
					if (magnitude2 < num7)
					{
						num7 = magnitude2;
						tinaturalSpaceObjectState = tinaturalSpaceObjectState2;
					}
				}
				OrbitalElementsState orbitalElementsState2 = (cartesianState2 - tinaturalSpaceObjectState.ToGlobalCartesianStateAtTime(TITimeState.Now())).ToOrbitalElementsState(tinaturalSpaceObjectState.mu, new DateTime?(TITimeState.Now().ExportTime()));
				return tinaturalSpaceObjectState.GetClosestMatchingLegalOrbitState(orbitalElementsState2);
			}
			Log.Error("Attempting to repair a broken save with an illegal orbit.  Said orbit is around a barycenter that has no orbits around it but is not the Sun.  No such barycenter should exist.", Array.Empty<object>());
			return GameStateManager.IterateByClass<TINaturalSpaceObjectState>(false).First<TINaturalSpaceObjectState>((TINaturalSpaceObjectState x) => x.isEarth).orbits[0];
		}

		// Token: 0x06004087 RID: 16519 RVA: 0x001A00B0 File Offset: 0x0019E2B0
		public List<TIOrbitState> NearbyOrbits()
		{
			List<TIOrbitState> list = new List<TIOrbitState>();
			TISpaceObjectState getSunOrbitingRelatedObject = this.GetSunOrbitingRelatedObject;
			if (getSunOrbitingRelatedObject.isNaturalSpaceObjectState)
			{
				list.AddRange(getSunOrbitingRelatedObject.ref_naturalSpaceObject.orbits);
				if (getSunOrbitingRelatedObject.isSpaceBodyState)
				{
					foreach (TISpaceBodyState tispaceBodyState in getSunOrbitingRelatedObject.ref_spaceBody.naturalSatellites)
					{
						list.AddRange(tispaceBodyState.orbits);
					}
					foreach (TILagrangePointState tilagrangePointState in getSunOrbitingRelatedObject.ref_spaceBody.lagrangePoints)
					{
						list.AddRange(tilagrangePointState.orbits);
					}
				}
			}
			return list;
		}

		// Token: 0x06004088 RID: 16520 RVA: 0x001A0194 File Offset: 0x0019E394
		public void SetHillRadius_m()
		{
			this.hillRadius_m = this.semiMajorAxis_m * (1.0 - this.ecc) * Mathd.Pow(this.mass_kg / (3.0 * this.barycenter.mass_kg), 0.3333333333333333);
		}

		// Token: 0x06004089 RID: 16521 RVA: 0x001A01E9 File Offset: 0x0019E3E9
		public double localAccelerationDueToGravity_ms2(double radius_m)
		{
			if (radius_m > this.sphereOfInfluence_m)
			{
				return 0.0;
			}
			return 6.67384E-11 * this.mass_kg / (radius_m * radius_m);
		}

		// Token: 0x0600408A RID: 16522 RVA: 0x001A0212 File Offset: 0x0019E412
		public double localEscapeVelocity_mps(double radius_m)
		{
			return Mathd.Sqrt(1.334768E-10 * this.mass_kg / radius_m);
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x0600408B RID: 16523 RVA: 0x001A022B File Offset: 0x0019E42B
		public override TISpaceObjectState GetSunOrbitingRelatedObject
		{
			get
			{
				if (!base.isSun)
				{
					return this._sunOrbitingRelatedObject;
				}
				return this;
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x0600408C RID: 16524 RVA: 0x001A023D File Offset: 0x0019E43D
		public virtual List<TIHabState> habsInSystem
		{
			get
			{
				return this.habs;
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x0600408D RID: 16525 RVA: 0x001A0245 File Offset: 0x0019E445
		public virtual List<TIHabState> habs
		{
			get
			{
				return this.stationsInOrbit;
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x0600408E RID: 16526 RVA: 0x001A024D File Offset: 0x0019E44D
		public List<TIHabState> stationsInOrbit
		{
			get
			{
				return this.orbits.SelectMany<TIOrbitState, TIHabState>((TIOrbitState x) => x.stationsInOrbit).ToList<TIHabState>();
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x0600408F RID: 16527 RVA: 0x001A0280 File Offset: 0x0019E480
		public List<TISpaceFleetState> fleetsInOrbit
		{
			get
			{
				return (from x in this.orbits.SelectMany<TIOrbitState, TISpaceFleetState>((TIOrbitState x) => x.fleetsInOrbit)
					where !x.archived && !x.inTransfer && x.barycenter == this
					select x).ToList<TISpaceFleetState>();
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06004090 RID: 16528 RVA: 0x001A02CD File Offset: 0x0019E4CD
		public virtual List<TISpaceFleetState> fleetsInSystem
		{
			get
			{
				return this.fleetsInOrbit;
			}
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x001A02D8 File Offset: 0x0019E4D8
		public string GetMaxTierIconPath()
		{
			switch (this.maxHabTier)
			{
			case 1:
				return TIGlobalConfig.globalConfig.pathMaxTier1Hab;
			case 2:
				return TIGlobalConfig.globalConfig.pathMaxTier2Hab;
			case 4:
				return TIGlobalConfig.globalConfig.pathMaxTier4Hab;
			}
			return TIGlobalConfig.globalConfig.pathMaxTier3Hab;
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x001A0334 File Offset: 0x0019E534
		public static TIDateTime GetNextHohmannLaunchWindowDate(TIFactionState faction, TINaturalSpaceObjectState origin, TINaturalSpaceObjectState destination, TIDateTime time, out double synodicPeriod_s)
		{
			TINaturalSpaceObjectState tinaturalSpaceObjectState = origin.FindCommonBarycenter(destination);
			if (origin.ref_naturalSpaceObject == destination.ref_naturalSpaceObject || origin.ref_naturalSpaceObject == tinaturalSpaceObjectState || destination.ref_naturalSpaceObject == tinaturalSpaceObjectState)
			{
				synodicPeriod_s = double.PositiveInfinity;
				return time;
			}
			if (origin.isLagrangePointState && origin.ref_lagrangePoint.secondaryObject == destination && (origin.ref_lagrangePoint.lagrangeValue == LagrangeValue.L3 || origin.ref_lagrangePoint.lagrangeValue == LagrangeValue.L4 || origin.ref_lagrangePoint.lagrangeValue == LagrangeValue.L5))
			{
				synodicPeriod_s = double.PositiveInfinity;
				return time;
			}
			if (destination.isLagrangePointState && destination.ref_lagrangePoint.secondaryObject == origin && (destination.ref_lagrangePoint.lagrangeValue == LagrangeValue.L3 || destination.ref_lagrangePoint.lagrangeValue == LagrangeValue.L4 || destination.ref_lagrangePoint.lagrangeValue == LagrangeValue.L5))
			{
				synodicPeriod_s = double.PositiveInfinity;
				return time;
			}
			bool flag;
			synodicPeriod_s = TISpaceObjectState.genericSynodicPeriod_s(origin, destination, out flag);
			double num = synodicPeriod_s / 86400.0;
			if (num > 219145.3125)
			{
				synodicPeriod_s = double.PositiveInfinity;
				return time;
			}
			if (origin.HohmannDates.ContainsKey(destination))
			{
				while (origin.HohmannDates[destination] < time)
				{
					origin.HohmannDates[destination].AddDays((float)num);
				}
				return origin.HohmannDates[destination];
			}
			GenericSpaceObject genericSpaceObject = new GenericSpaceObject();
			genericSpaceObject.AssignData(origin);
			GenericSpaceObject genericSpaceObject2 = new GenericSpaceObject();
			genericSpaceObject2.AssignData(destination);
			if (origin.ref_naturalSpaceObject.barycenter != tinaturalSpaceObjectState)
			{
				origin = origin.ref_naturalSpaceObject.barycenter;
				genericSpaceObject.AssignData(origin);
			}
			if (destination.ref_naturalSpaceObject.barycenter != tinaturalSpaceObjectState)
			{
				destination = destination.ref_naturalSpaceObject.barycenter;
				genericSpaceObject2.AssignData(destination);
			}
			double num2 = TISpaceObjectState.HohmannTransferTime_s(faction, genericSpaceObject, genericSpaceObject2);
			double num3 = 360.0 / (origin.orbitalPeriod_s / 86400.0);
			double num4 = 360.0 / destination.orbitalPeriod_s;
			double num5 = num4 * 86400.0 * (double)(flag ? (-1) : 1);
			double num6 = num4 * num2;
			double num7;
			for (num7 = 180.0 - num6; num7 < 0.0; num7 += 360.0)
			{
			}
			double num8 = TISpaceObjectState.MeanLongitudeBetweenTwoSpaceObjects_deg(origin, destination, time);
			double num9 = num5 - num3;
			double num10 = num7 - num8;
			if (num10 < 0.0 && num9 > 0.0)
			{
				num10 += 360.0;
			}
			else if (num10 > 0.0 && num9 < 0.0)
			{
				num10 -= 360.0;
			}
			double num11 = num10 / num9;
			return new TIDateTime(time, num11 * 86400.0);
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x001A0610 File Offset: 0x0019E810
		public static List<TINaturalSpaceObjectState> GetFilteredSolarSystemGroupObjects(TISpaceBodyState Filter, bool includeSatellites)
		{
			List<TINaturalSpaceObjectState> list = new List<TINaturalSpaceObjectState>();
			TISpaceBodyState spaceBody = Filter.ref_spaceBody;
			list.Add(spaceBody);
			if (!spaceBody.isSun)
			{
				list.AddRange(spaceBody.naturalSatellites);
			}
			list.AddRange(spaceBody.lagrangePoints);
			switch (spaceBody.objectType)
			{
			case SpaceObjectType.Planet:
				list.AddRange(from x in GameStateManager.SunOrbitingLangragePoints()
					where x.secondaryObject == spaceBody
					select x);
				break;
			case SpaceObjectType.DwarfPlanet:
			case SpaceObjectType.Asteroid:
			case SpaceObjectType.Comet:
				if (spaceBody.innerSystemAsteroid(true))
				{
					list.AddRange(GameStateManager.InnerSystemAsteroids(includeSatellites));
					list.Remove(spaceBody);
				}
				else if (spaceBody.innerMainBeltAsteroid(true))
				{
					list.AddRange(GameStateManager.InnerAsteroidBelt(includeSatellites));
					list.Remove(spaceBody);
				}
				else if (spaceBody.midMainBeltAsteroid(true))
				{
					list.AddRange(GameStateManager.MidAsteroidBelt(includeSatellites));
					list.Remove(spaceBody);
				}
				else if (spaceBody.outerMainBeltAsteroid(true))
				{
					list.AddRange(GameStateManager.OuterAsteroidBelt(includeSatellites));
					list.Remove(spaceBody);
				}
				else if (spaceBody.centaur(true))
				{
					list.AddRange(GameStateManager.Centaurs(includeSatellites));
					list.Remove(spaceBody);
				}
				else if (spaceBody.kuiperBeltObject(true))
				{
					list.AddRange(GameStateManager.KuiperBeltObjects(includeSatellites));
					list.Remove(spaceBody);
				}
				break;
			case SpaceObjectType.PlanetaryMoon:
			case SpaceObjectType.AsteroidalMoon:
				list.Add(spaceBody.barycenter);
				list.AddRange(spaceBody.barycenter.ref_spaceBody.naturalSatellites);
				list.Remove(spaceBody);
				break;
			}
			return list;
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x001A0800 File Offset: 0x0019EA00
		public string SummaryTooltip(TIFactionState faction)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(this.displayName);
			if (this.isSpaceBodyState)
			{
				stringBuilder.AppendLine(this.ref_spaceBody.template.descriptor1);
				string miningPotentialString = this.ref_spaceBody.GetMiningPotentialString();
				if (!string.IsNullOrEmpty(miningPotentialString))
				{
					stringBuilder.AppendLine(miningPotentialString);
					if (this.ref_spaceBody.habSites.Length != 0)
					{
						stringBuilder.AppendLine(this.ref_spaceBody.GetProfileRatingAllIconsString(faction.Prospected(this.ref_spaceBody)));
					}
				}
				if (faction.CanExplore(this.ref_spaceBody) && faction.AlienTerritoryToAvoid(this.ref_spaceBody))
				{
					stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.Space.AlienTerritory")));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x001A08C4 File Offset: 0x0019EAC4
		public string SolarInsolationIconPath(bool inline = false)
		{
			float num;
			if (this.orbits.Any<TIOrbitState>())
			{
				num = TIHabModuleState.NaturalSolarPowerMultiplier(this.orbits.MaxBy<TIOrbitState, float>((TIOrbitState x) => x.solarMultiplier));
			}
			else
			{
				num = TIHabModuleState.NaturalSolarPowerMultiplier(this.orbits.MaxBy<TIOrbitState, float>((TIOrbitState x) => x.solarMultiplier));
			}
			if (num > 0.75f * TIGlobalValuesState.GlobalValues.maxSolar)
			{
				if (!inline)
				{
					return TemplateManager.global.pathResMaxIcon;
				}
				return TemplateManager.global.level4ResourcesInlineSpritePath;
			}
			else if (num > 0.25f * TIGlobalValuesState.GlobalValues.maxSolar)
			{
				if (!inline)
				{
					return TemplateManager.global.pathResHighIcon;
				}
				return TemplateManager.global.level3ResourcesInlineSpritePath;
			}
			else if ((double)num > 0.14 * (double)TIGlobalValuesState.GlobalValues.maxSolar)
			{
				if (!inline)
				{
					return TemplateManager.global.pathResMedIcon;
				}
				return TemplateManager.global.level2ResourcesInlineSpritePath;
			}
			else if ((double)num > 0.05 * (double)TIGlobalValuesState.GlobalValues.maxSolar)
			{
				if (!inline)
				{
					return TemplateManager.global.pathResLowIcon;
				}
				return TemplateManager.global.level1ResourcesInlineSpritePath;
			}
			else
			{
				if (!inline)
				{
					return TemplateManager.global.pathResNoneIcon;
				}
				return TemplateManager.global.zeroResourcesInlineSpritePath;
			}
		}

		// Token: 0x06004096 RID: 16534 RVA: 0x001A0A14 File Offset: 0x0019EC14
		public string SolarTip()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.orbits.Count > 0)
			{
				float num = this.orbits.Min<TIOrbitState>((TIOrbitState x) => x.solarMultiplier);
				float num2 = this.orbits.Max<TIOrbitState>((TIOrbitState x) => x.solarMultiplier);
				int power = TemplateManager.HabModuleTemplates.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.FactionCanBuild(GameControl.control.activePlayer) && x.SpecialRules.Contains(HabModuleSpecialRule.Solar_Power_Variable_Output)).MaxBy<TIHabModuleTemplate, int>((TIHabModuleTemplate x) => x.power).power;
				if (num2 * (float)power < 1f)
				{
					stringBuilder.Append(Loc.T("UI.Space.NoSolar"));
				}
				else
				{
					if (num == num2)
					{
						stringBuilder.Append(Loc.T("UI.Space.SolarSummary_OrbitOne", new object[] { TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(num, 7, 1, true, false)) }));
					}
					else
					{
						stringBuilder.Append(Loc.T("UI.Space.SolarSummary_OrbitMany", new object[]
						{
							TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(num, 7, 1, true, false)),
							TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(num2, 7, 1, true, false))
						}));
					}
					stringBuilder.Append(Loc.T("UI.Space.SolarSummary_Orbit"));
					if (this.isSpaceBodyState && this.ref_spaceBody.habSites.Length != 0)
					{
						TISpaceBodyState ref_spaceBody = this.ref_spaceBody;
						float num3 = ref_spaceBody.habSites.Min<TIHabSiteState>((TIHabSiteState x) => x.solarMultiplier);
						float num4 = ref_spaceBody.habSites.Max<TIHabSiteState>((TIHabSiteState x) => x.solarMultiplier);
						stringBuilder.Append(Loc.T("UI.Space.SolarSummary_OrbitBody"));
						stringBuilder.AppendLine().AppendLine();
						if (num4 * (float)power < 1f)
						{
							stringBuilder.AppendLine(Loc.T("UI.Space.NoSolarSurface"));
						}
						else
						{
							if (num3 == num4)
							{
								stringBuilder.Append(Loc.T("UI.Space.SolarSummary_SitesOne", new object[] { TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(num3, 7, 1, true, false)) }));
							}
							else
							{
								stringBuilder.Append(Loc.T("UI.Space.SolarSummary_SitesMany", new object[]
								{
									TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(num3, 7, 1, true, false)),
									TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(num4, 7, 1, true, false))
								}));
							}
							stringBuilder.Append(Loc.T("UI.Space.SolarSummary_Sites"));
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400270D RID: 9997
		public List<TIOrbitState> orbits;

		// Token: 0x0400270E RID: 9998
		public Dictionary<TINaturalSpaceObjectState, TIDateTime> HohmannDates = new Dictionary<TINaturalSpaceObjectState, TIDateTime>();

		// Token: 0x04002713 RID: 10003
		protected double _orbitalPeriod_s;

		// Token: 0x04002714 RID: 10004
		protected TINaturalSpaceObjectState _sunOrbitingRelatedObject;

		// Token: 0x04002715 RID: 10005
		public const int maxMaxHabTier = 3;
	}
}
