using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Systems;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007A2 RID: 1954
	public class TIOrbitState : TISpaceGameState, ITransferTarget
	{
		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x060040E7 RID: 16615 RVA: 0x001A22A3 File Offset: 0x001A04A3
		public override bool isOrbitState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x060040E8 RID: 16616 RVA: 0x001A22A6 File Offset: 0x001A04A6
		public override TIOrbitState ref_orbit
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060040E9 RID: 16617 RVA: 0x001A22A9 File Offset: 0x001A04A9
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				if (!this.barycenter.isSpaceBodyState)
				{
					return null;
				}
				return this.barycenter.ref_spaceBody;
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060040EA RID: 16618 RVA: 0x001A22C5 File Offset: 0x001A04C5
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				return this.barycenter;
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060040EB RID: 16619 RVA: 0x001A22CD File Offset: 0x001A04CD
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				return this.barycenter;
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060040EC RID: 16620 RVA: 0x001A22D5 File Offset: 0x001A04D5
		public override TILagrangePointState ref_lagrangePoint
		{
			get
			{
				if (!this.barycenter.isLagrangePointState)
				{
					return null;
				}
				return this.barycenter.ref_lagrangePoint;
			}
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060040ED RID: 16621 RVA: 0x001A22F1 File Offset: 0x001A04F1
		public override bool hasMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060040EE RID: 16622 RVA: 0x001A22F4 File Offset: 0x001A04F4
		public override bool inSpace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060040EF RID: 16623 RVA: 0x001A22F7 File Offset: 0x001A04F7
		// (set) Token: 0x060040F0 RID: 16624 RVA: 0x001A22FF File Offset: 0x001A04FF
		public virtual float amat_ugpy { get; private set; }

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060040F1 RID: 16625 RVA: 0x001A2308 File Offset: 0x001A0508
		public virtual TIOrbitTemplate template
		{
			get
			{
				return this.GetMyTemplate<TIOrbitTemplate>();
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060040F2 RID: 16626 RVA: 0x001A2310 File Offset: 0x001A0510
		public virtual int stationCapacity
		{
			get
			{
				return this.template.stationCapacity;
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060040F3 RID: 16627 RVA: 0x001A231D File Offset: 0x001A051D
		public virtual bool irradiated
		{
			get
			{
				return this.template.irradiated;
			}
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060040F4 RID: 16628 RVA: 0x001A232A File Offset: 0x001A052A
		public double altitude_m
		{
			get
			{
				return this.semiMajorAxis_m - this.barycenter.meanRadius_m;
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060040F5 RID: 16629 RVA: 0x001A233E File Offset: 0x001A053E
		public double altitude_km
		{
			get
			{
				return this.altitude_m / 1000.0;
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060040F6 RID: 16630 RVA: 0x001A2350 File Offset: 0x001A0550
		public virtual double eccentricity
		{
			get
			{
				return this.template.Eccentricity;
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060040F7 RID: 16631 RVA: 0x001A235D File Offset: 0x001A055D
		public virtual double inclination_Rad
		{
			get
			{
				return this.template.Inclination_Rad;
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060040F8 RID: 16632 RVA: 0x001A236A File Offset: 0x001A056A
		public virtual double longitudeAscendingNode_Rad
		{
			get
			{
				return this.template.LongitudeAscendingNode_Rad;
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060040F9 RID: 16633 RVA: 0x001A2377 File Offset: 0x001A0577
		public virtual double longitudePeriapsis
		{
			get
			{
				return this.template.LongitudePeriapsis;
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x001A2384 File Offset: 0x001A0584
		public virtual double argPeriapsis_Rad
		{
			get
			{
				return this.template.ArgPeriapsis_Rad;
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060040FB RID: 16635 RVA: 0x001A2391 File Offset: 0x001A0591
		public virtual bool isAdHocOrbit
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060040FC RID: 16636 RVA: 0x001A2394 File Offset: 0x001A0594
		public float irradiatedValue
		{
			get
			{
				return this.template.irradiatedMultiplier;
			}
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060040FD RID: 16637 RVA: 0x001A23A1 File Offset: 0x001A05A1
		public float circumference_km
		{
			get
			{
				return 6.2831855f * (float)this.semiMajorAxis_km;
			}
		}

		// Token: 0x060040FE RID: 16638 RVA: 0x001A23B0 File Offset: 0x001A05B0
		public TIEffectTemplate GetEffectToExplore()
		{
			TIOrbitTemplate template = this.template;
			if (!string.IsNullOrEmpty((template != null) ? template.effectToExplore : null))
			{
				return TemplateManager.Find<TIEffectTemplate>(this.template.effectToExplore, false);
			}
			return this.barycenter.GetEffectToExplore();
		}

		// Token: 0x060040FF RID: 16639 RVA: 0x001A23E8 File Offset: 0x001A05E8
		TIGameState ITransferTarget.selfState()
		{
			return this;
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x001A23EB File Offset: 0x001A05EB
		TINaturalSpaceObjectState ITransferTarget.barycenter()
		{
			return this.barycenter;
		}

		// Token: 0x06004101 RID: 16641 RVA: 0x001A23F3 File Offset: 0x001A05F3
		TINaturalSpaceObjectState ITransferTarget.barycenterBarycenter()
		{
			return this.barycenter.barycenter;
		}

		// Token: 0x06004102 RID: 16642 RVA: 0x001A2400 File Offset: 0x001A0600
		TINaturalSpaceObjectState ITransferTarget.barycenterBarycenterBarycenter()
		{
			TINaturalSpaceObjectState barycenter = this.barycenter.barycenter;
			if (barycenter == null)
			{
				return null;
			}
			return barycenter.barycenter;
		}

		// Token: 0x06004103 RID: 16643 RVA: 0x001A2418 File Offset: 0x001A0618
		double ITransferTarget.a_m()
		{
			return this.semiMajorAxis_m;
		}

		// Token: 0x06004104 RID: 16644 RVA: 0x001A2420 File Offset: 0x001A0620
		double ITransferTarget.e()
		{
			return this.eccentricity;
		}

		// Token: 0x06004105 RID: 16645 RVA: 0x001A2428 File Offset: 0x001A0628
		double ITransferTarget.i_rad()
		{
			return this.inclination_Rad;
		}

		// Token: 0x06004106 RID: 16646 RVA: 0x001A2430 File Offset: 0x001A0630
		double ITransferTarget.Ω_rad()
		{
			return this.longitudeAscendingNode_Rad;
		}

		// Token: 0x06004107 RID: 16647 RVA: 0x001A2438 File Offset: 0x001A0638
		double ITransferTarget.ω_rad()
		{
			return this.argPeriapsis_Rad;
		}

		// Token: 0x06004108 RID: 16648 RVA: 0x001A2440 File Offset: 0x001A0640
		double ITransferTarget.M0_rad()
		{
			return 0.0;
		}

		// Token: 0x06004109 RID: 16649 RVA: 0x001A244B File Offset: 0x001A064B
		double ITransferTarget.L0_rad()
		{
			return 0.0 + this.longitudeAscendingNode_Rad + this.argPeriapsis_Rad;
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x001A2464 File Offset: 0x001A0664
		double ITransferTarget.t0_jy()
		{
			return 2000.0;
		}

		// Token: 0x0600410B RID: 16651 RVA: 0x001A246F File Offset: 0x001A066F
		double ITransferTarget.μ()
		{
			return this.barycenter.mu;
		}

		// Token: 0x0600410C RID: 16652 RVA: 0x001A247C File Offset: 0x001A067C
		double ITransferTarget.period_days()
		{
			return this.period_s / 86400.0;
		}

		// Token: 0x0600410D RID: 16653 RVA: 0x001A248E File Offset: 0x001A068E
		Vector3d ITransferTarget.globalPositionValue(TISpaceFleetState fleet, TIDateTime time)
		{
			return this.barycenter.GetGlobalPositionAtTime(time);
		}

		// Token: 0x0600410E RID: 16654 RVA: 0x001A249C File Offset: 0x001A069C
		Vector3 ITransferTarget.visualizationPositionValue()
		{
			return this.barycenter.controller.transform.position;
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x001A24B4 File Offset: 0x001A06B4
		double ITransferTarget.common_a_m(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.semiMajorAxis_m;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.semiMajorAxis_m;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.semiMajorAxis_m;
			}
			Log.Error("Can't find semimajor axis for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004110 RID: 16656 RVA: 0x001A2538 File Offset: 0x001A0738
		double ITransferTarget.common_e(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.eccentricity;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.ecc;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.ecc;
			}
			Log.Error("Can't find ecc for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004111 RID: 16657 RVA: 0x001A25BC File Offset: 0x001A07BC
		double ITransferTarget.common_i_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.inclination_Rad;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.inclination_Rad;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.inclination_Rad;
			}
			Log.Error("Can't find i for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x001A2640 File Offset: 0x001A0840
		double ITransferTarget.common_Ω_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.longitudeAscendingNode_Rad;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.longAscendingNode_Rad;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.longAscendingNode_Rad;
			}
			Log.Error("Can't find i for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004113 RID: 16659 RVA: 0x001A26C4 File Offset: 0x001A08C4
		double ITransferTarget.common_ω_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.argPeriapsis_Rad;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.argPeriapsis_Rad;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.argPeriapsis_Rad;
			}
			Log.Error("Can't find ω for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x001A2748 File Offset: 0x001A0948
		double ITransferTarget.common_M0_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return 0.0;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.meanAnomalyAtEpoch_Rad;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.meanAnomalyAtEpoch_Rad;
			}
			Log.Error("Can't find M0 for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004115 RID: 16661 RVA: 0x001A27D0 File Offset: 0x001A09D0
		double ITransferTarget.common_M_rad(TINaturalSpaceObjectState commonBarycenter, TIDateTime time)
		{
			if (commonBarycenter == this.barycenter)
			{
				return 0.0;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.meanAnomaly_Rad(time);
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.meanAnomaly_Rad(time);
			}
			Log.Error("Can't find M0 for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004116 RID: 16662 RVA: 0x001A2858 File Offset: 0x001A0A58
		double ITransferTarget.common_L0_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return 0.0;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.meanLongitude_Rad;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.meanLongitude_Rad;
			}
			Log.Error("Can't find M0 for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x001A28E0 File Offset: 0x001A0AE0
		double ITransferTarget.common_t0_jy(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return 2000.0;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.epoch_JYears;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.epoch_JYears;
			}
			Log.Error("Can't find epoch for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x001A2968 File Offset: 0x001A0B68
		double ITransferTarget.common_μ(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.barycenter.mu;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.mu;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.mu;
			}
			Log.Error("Can't find epoch for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004119 RID: 16665 RVA: 0x001A29F0 File Offset: 0x001A0BF0
		double ITransferTarget.common_period_days(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.period_s / 86400.0;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.orbitalPeriod_s / 86400.0;
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.orbitalPeriod_s / 86400.0;
			}
			Log.Error("Can't find period value for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x0600411A RID: 16666 RVA: 0x001A2A90 File Offset: 0x001A0C90
		public double relevant_orbit_m(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter == commonBarycenter)
			{
				return this.semiMajorAxis_m;
			}
			if (this.barycenter.barycenter == commonBarycenter)
			{
				return this.barycenter.semiMajorAxis_m;
			}
			return this.barycenter.barycenter.semiMajorAxis_m;
		}

		// Token: 0x0600411B RID: 16667 RVA: 0x001A2AE4 File Offset: 0x001A0CE4
		CartesianState ITransferTarget.relevantGlobalCartesianState(TINaturalSpaceObjectState commonBarycenter, TIDateTime dateTime)
		{
			if (this.barycenter == commonBarycenter)
			{
				return this.barycenter.ToGlobalCartesianStateAtTime(dateTime) + this.ToOrbitalElementsState(dateTime, 0.0).ToCartesianStateAtTime(dateTime.ExportTime(), this.barycenter.mass_kg);
			}
			if (this.barycenter.barycenter == commonBarycenter)
			{
				return this.barycenter.ToGlobalCartesianStateAtTime(dateTime);
			}
			return this.barycenter.barycenter.ToGlobalCartesianStateAtTime(dateTime);
		}

		// Token: 0x0600411C RID: 16668 RVA: 0x001A2B6C File Offset: 0x001A0D6C
		public CartesianState relevantCartesianState(TINaturalSpaceObjectState commonBarycenter, TIDateTime dateTime, double meanAnomaly_Rad)
		{
			if (this.barycenter == commonBarycenter)
			{
				CartesianState cartesianState = this.ToOrbitalElementsState(dateTime, meanAnomaly_Rad).ToCartesianStateAtTime(dateTime.ExportTime(), this.barycenter.mass_kg);
				CartesianState xzy = (this.barycenter.SpatialRotation * cartesianState.xzy).xzy;
				return this.barycenter.ToGlobalCartesianStateAtTime(dateTime) + xzy;
			}
			if (this.barycenter.barycenter == commonBarycenter)
			{
				return this.barycenter.ToGlobalCartesianStateAtTime(dateTime);
			}
			return this.barycenter.barycenter.ToGlobalCartesianStateAtTime(dateTime);
		}

		// Token: 0x0600411D RID: 16669 RVA: 0x001A2C10 File Offset: 0x001A0E10
		double ITransferTarget.relevant_escapeVelocity_mps(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter == commonBarycenter)
			{
				return 0.0;
			}
			if (this.barycenter.barycenter == commonBarycenter)
			{
				return this.barycenter.localEscapeVelocity_mps(this.relevant_orbit_m(commonBarycenter));
			}
			return this.barycenter.barycenter.localEscapeVelocity_mps(this.relevant_orbit_m(commonBarycenter));
		}

		// Token: 0x0600411E RID: 16670 RVA: 0x001A2C74 File Offset: 0x001A0E74
		public List<TISpaceFleetState> knownFleetsInOrbit(TIFactionState faction)
		{
			return this.fleetsInOrbit.Where<TISpaceFleetState>((TISpaceFleetState x) => x.VisibleToFaction(faction)).ToList<TISpaceFleetState>();
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x0600411F RID: 16671 RVA: 0x001A2CAC File Offset: 0x001A0EAC
		public List<TISpaceFleetState> fleetsInOrbit
		{
			get
			{
				return (from x in this.assetsInOrbit
					where x.isSpaceFleetState
					select x.ref_fleet).ToList<TISpaceFleetState>();
			}
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06004120 RID: 16672 RVA: 0x001A2D0C File Offset: 0x001A0F0C
		public List<TIHabState> stationsInOrbit
		{
			get
			{
				return (from x in this.assetsInOrbit
					where x.isHabState
					select x.ref_hab).ToList<TIHabState>();
			}
		}

		// Token: 0x06004121 RID: 16673 RVA: 0x001A2D6C File Offset: 0x001A0F6C
		public override void InitWithTemplate(TIDataTemplate rawTemplate)
		{
			this.templateName = rawTemplate.dataName;
			this.assetsInOrbit = new List<TISpaceAssetState>();
			this.isEarthLEO = this.template.earthLEO;
			this.displayName = this.template.displayName;
			this.barycenter = this.template.barycenter;
		}

		// Token: 0x06004122 RID: 16674 RVA: 0x001A2DC4 File Offset: 0x001A0FC4
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.barycenter = this.template.barycenter;
			this.semiMajorAxis_m = this.template.SemiMajorAxis_m;
			this.semiMajorAxis_km = this.template.SemiMajorAxis_km;
			this.semiMajorAxis_AU = this.template.SemiMajorAxis_AU;
			this.isEarthLEO = this.template.earthLEO;
			if (!this.gameStateSubjectCreated)
			{
				this.amat_ugpy = this.template.amat_ugpy;
			}
			if (this.barycenter == null)
			{
				Log.Error(this.displayName + " has no barycenter", Array.Empty<object>());
			}
			bool flag;
			if (!this.interfaceOrbit && !this.template.interfaceOrbit)
			{
				if (!this.template.synch)
				{
					flag = this.barycenter.orbits.Where<TIOrbitState>((TIOrbitState x) => x.semiMajorAxis_m > this.semiMajorAxis_m).Any<TIOrbitState>((TIOrbitState y) => y.interfaceOrbit);
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			this.interfaceOrbit = flag;
			new List<TISpaceFleetState>(this.fleetsInOrbit);
			foreach (TISpaceFleetState tispaceFleetState in this.fleetsInOrbit)
			{
				if (tispaceFleetState.faction == null)
				{
					Log.Error("Bad fleet " + tispaceFleetState.ID.ToString() + " was in this savegame, in " + this.displayName, Array.Empty<object>());
					this.assetsInOrbit.Remove(tispaceFleetState);
				}
			}
			this.solarMultiplier = TIHabModuleState.SetLocationSolarPowerMultiplier(this);
		}

		// Token: 0x06004123 RID: 16675 RVA: 0x001A2F7C File Offset: 0x001A117C
		public override void PostAllStartUpInit_5()
		{
			bool flag;
			if (!this.barycenter.ref_spaceBody.alienTerritory)
			{
				TINaturalSpaceObjectState barycenter = this.barycenter.barycenter;
				flag = barycenter != null && barycenter.ref_spaceBody.alienTerritory;
			}
			else
			{
				flag = true;
			}
			this.alienTerritory = flag;
			if (!this.gameStateSubjectCreated && this.barycenter.GetSunOrbitingRelatedObject == this.barycenter && this.interfaceOrbit)
			{
				List<TIOrbitTemplate> list = (from x in TemplateManager.IterateByClass<TIOrbitTemplate>(true)
					where x.barycenterName == this.barycenter.templateName
					select x).ToList<TIOrbitTemplate>();
				IEnumerable<string> allMoons = from x in TemplateManager.IterateByClass<TISpaceBodyTemplate>(true)
					where x.barycenterName == this.barycenter.templateName
					select x.dataName;
				IEnumerable<TIOrbitTemplate> enumerable = from x in TemplateManager.IterateByClass<TIOrbitTemplate>(true)
					where allMoons.Contains(x.barycenterName)
					select x;
				list.AddRange(enumerable);
				List<TIOrbitState> list2 = new List<TIOrbitState>(this.barycenter.orbits);
				list2.AddRange(this.barycenter.ref_spaceBody.naturalSatellites.SelectMany<TISpaceBodyState, TIOrbitState>((TISpaceBodyState x) => x.orbits));
				float num = list2.Sum<TIOrbitState>((TIOrbitState x) => x.amat_ugpy);
				float num2 = list.Sum<TIOrbitTemplate>((TIOrbitTemplate x) => x.amat_ugpy);
				if (num2 > 0f && num2 > num)
				{
					list2.MaxBy<TIOrbitState, float>((TIOrbitState x) => x.amat_ugpy).amat_ugpy += num2 - num;
				}
			}
			this.gameStateSubjectCreated = true;
		}

		// Token: 0x06004124 RID: 16676 RVA: 0x001A3154 File Offset: 0x001A1354
		public void AssignToBarycenter()
		{
			this.barycenter.orbits.Add(this);
			this.barycenter.orbits = this.barycenter.orbits.OrderBy<TIOrbitState, double>((TIOrbitState x) => x.semiMajorAxis_km).ToList<TIOrbitState>();
		}

		// Token: 0x06004125 RID: 16677 RVA: 0x001A31B1 File Offset: 0x001A13B1
		public TINaturalSpaceObjectState FindCommonBarycenter(TIOrbitState orbit)
		{
			return this.barycenter.FindCommonBarycenter(orbit.barycenter);
		}

		// Token: 0x06004126 RID: 16678 RVA: 0x001A31C4 File Offset: 0x001A13C4
		public TINaturalSpaceObjectState FindCommonBarycenter(TISpaceObjectState spaceObject)
		{
			return this.barycenter.FindCommonBarycenter(spaceObject);
		}

		// Token: 0x06004127 RID: 16679 RVA: 0x001A31D2 File Offset: 0x001A13D2
		public void MarkPendingHab()
		{
			this.pendingHabs++;
		}

		// Token: 0x06004128 RID: 16680 RVA: 0x001A31E2 File Offset: 0x001A13E2
		public void FoundHab()
		{
			this.pendingHabs--;
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06004129 RID: 16681 RVA: 0x001A31F2 File Offset: 0x001A13F2
		public double period_s
		{
			get
			{
				return 6.283185307179586 * Mathd.Sqrt(this.semiMajorAxis_m * this.semiMajorAxis_m * this.semiMajorAxis_m / this.barycenter.mu);
			}
		}

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x001A3223 File Offset: 0x001A1423
		public float antimatterPerMonth_dekatonnes
		{
			get
			{
				return this.amat_ugpy * 1E-12f * TemplateManager.global.spaceResourceToTons / 12f;
			}
		}

		// Token: 0x0600412B RID: 16683 RVA: 0x001A3244 File Offset: 0x001A1444
		public Vector3d GetGlobalPositionAtTimeAndAnomaly(TIDateTime time, double meanAnomalyAtEpoch_deg)
		{
			return this.barycenter.GetGlobalPositionAtTime(time) + this.ToOrbitalElementsState(time, meanAnomalyAtEpoch_deg * 0.017453292519943295).ToCartesianStateAtTime(time.ExportTime(), this.barycenter.mass_kg).position;
		}

		// Token: 0x0600412C RID: 16684 RVA: 0x001A3292 File Offset: 0x001A1492
		public double OffsetToAnomaly_Rad(double desiredOffset_km)
		{
			return desiredOffset_km / this.semiMajorAxis_km;
		}

		// Token: 0x0600412D RID: 16685 RVA: 0x001A329C File Offset: 0x001A149C
		public double TestAndCorrectAnomalyToAvoidOverlap(TISpaceAssetState assetToCheck, double proposedAnomaly_Rad, bool docking, bool extraDistance = false)
		{
			foreach (TISpaceAssetState tispaceAssetState in this.assetsInOrbit)
			{
				if (tispaceAssetState != assetToCheck && proposedAnomaly_Rad == tispaceAssetState.meanAnomalyAtEpoch_Rad)
				{
					double num = ((docking || (assetToCheck.ref_faction == tispaceAssetState.ref_faction && !extraDistance)) ? 1.5 : 3.0);
					if (extraDistance)
					{
						num *= 10.0;
					}
					if (this.semiMajorAxis_km > 0.0)
					{
						num /= this.semiMajorAxis_km;
					}
					else
					{
						num /= this.template.SemiMajorAxis_km;
					}
					proposedAnomaly_Rad += num;
					return this.TestAndCorrectAnomalyToAvoidOverlap(assetToCheck, proposedAnomaly_Rad, docking, false);
				}
			}
			return proposedAnomaly_Rad;
		}

		// Token: 0x0600412E RID: 16686 RVA: 0x001A3384 File Offset: 0x001A1584
		public Orbit ToOrbit(TIDateTime epoch, double meanAnomalyAtEpoch_Rad)
		{
			return new Orbit
			{
				SemimajorAxis_m = this.semiMajorAxis_km * 1000.0,
				Eccentricity = this.eccentricity,
				Inclination_Rad = this.inclination_Rad,
				LongitudeAscendingNode_Rad = this.longitudeAscendingNode_Rad,
				ArgumentPeriapsis_Rad = this.argPeriapsis_Rad,
				MeanAnomalyAtEpoch_Rad = meanAnomalyAtEpoch_Rad,
				Epoch = epoch.ExportTime()
			};
		}

		// Token: 0x0600412F RID: 16687 RVA: 0x001A33FA File Offset: 0x001A15FA
		public OrbitalElementsState ToOrbitalElementsState(TIDateTime epoch, double meanAnomalyAtEpoch_Rad)
		{
			return new OrbitalElementsState(this.ToOrbit(epoch, meanAnomalyAtEpoch_Rad));
		}

		// Token: 0x06004130 RID: 16688 RVA: 0x001A3409 File Offset: 0x001A1609
		public bool NewStationAllowed(int tier = 0, TIFactionState faction = null)
		{
			return this.stationsInOrbit.Count + this.pendingHabs < this.stationCapacity && tier <= this.ref_naturalSpaceObject.maxHabTier;
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06004131 RID: 16689 RVA: 0x001A3438 File Offset: 0x001A1638
		public double localEscapeVelocity_mps
		{
			get
			{
				return this.barycenter.localEscapeVelocity_mps(this.semiMajorAxis_m);
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06004132 RID: 16690 RVA: 0x001A344B File Offset: 0x001A164B
		public double localGravity_mps2
		{
			get
			{
				return this.barycenter.mu / (this.semiMajorAxis_m * this.semiMajorAxis_m);
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06004133 RID: 16691 RVA: 0x001A3466 File Offset: 0x001A1666
		public double localGravity_kps2
		{
			get
			{
				return this.localGravity_mps2 / 1000.0;
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06004134 RID: 16692 RVA: 0x001A3478 File Offset: 0x001A1678
		public double localGravity_gs
		{
			get
			{
				return this.localGravity_mps2 / 9.806650161743164;
			}
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06004135 RID: 16693 RVA: 0x001A348A File Offset: 0x001A168A
		public double averageOrbitalVelocity_mps
		{
			get
			{
				return Mathd.Sqrt(this.barycenter.mu / this.semiMajorAxis_m);
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06004136 RID: 16694 RVA: 0x001A34A3 File Offset: 0x001A16A3
		public double averageOrbitalVelocity_kps
		{
			get
			{
				return this.averageOrbitalVelocity_mps / 1000.0;
			}
		}

		// Token: 0x06004137 RID: 16695 RVA: 0x001A34B8 File Offset: 0x001A16B8
		public double DeltaVToReachFromSurface_kps(float latitude_deg)
		{
			if (this.barycenter.isSpaceBodyState)
			{
				TISpaceBodyState ref_spaceBody = this.barycenter.ref_spaceBody;
				return Mathd.Abs(this.averageOrbitalVelocity_kps - Mathd.Cos((double)latitude_deg * 0.017453292519943295) * ref_spaceBody.circumfrence_km / ref_spaceBody.rotationperiod_s + ref_spaceBody.DragVelocityPenaltyToReachOrbit_kps());
			}
			return 0.0;
		}

		// Token: 0x06004138 RID: 16696 RVA: 0x001A351C File Offset: 0x001A171C
		public double DeltaVToReachFromSurface_kps(float latitude_deg, double fleetAcceleration_mps2)
		{
			if (!this.barycenter.isSpaceBodyState)
			{
				return 0.0;
			}
			TISpaceBodyState ref_spaceBody = this.barycenter.ref_spaceBody;
			double num;
			double num2;
			if (this.altitude_km < 200.0)
			{
				num = (this.localGravity_mps2 + ref_spaceBody.surfaceGravity_mps2) / 2.0;
				num2 = Mathd.Sqrt(2.0 * this.altitude_m / (fleetAcceleration_mps2 - num * 0.5)) * num;
				return Mathd.Abs(this.averageOrbitalVelocity_kps - Mathd.Cos((double)latitude_deg * 0.017453292519943295) * ref_spaceBody.circumfrence_km / ref_spaceBody.rotationperiod_s + num2 / 1000.0 + ref_spaceBody.DragVelocityPenaltyToReachOrbit_kps());
			}
			int num3 = 200000;
			double num4 = (double)num3 + ref_spaceBody.meanRadius_m;
			num = (this.barycenter.mu / (num4 * num4) + ref_spaceBody.surfaceGravity_mps2) / 2.0;
			num2 = Mathd.Sqrt((double)(2 * num3) / (fleetAcceleration_mps2 - num * 0.5)) * num;
			double num5 = Mathd.Sqrt(this.barycenter.mu / num4);
			double num6 = Mathd.Abs(num5 - this.averageOrbitalVelocity_mps);
			return Mathd.Abs(num5 / 1000.0 - Mathd.Cos((double)latitude_deg * 0.017453292519943295) * ref_spaceBody.circumfrence_km / ref_spaceBody.rotationperiod_s + num2 / 1000.0 + num6 / 1000.0 + ref_spaceBody.DragVelocityPenaltyToReachOrbit_kps());
		}

		// Token: 0x06004139 RID: 16697 RVA: 0x001A36A0 File Offset: 0x001A18A0
		public CartesianState? tryToGetGlobalCartesianState(TIDateTime time)
		{
			return null;
		}

		// Token: 0x0600413A RID: 16698 RVA: 0x001A36B6 File Offset: 0x001A18B6
		public bool tryToGetLocalCartesianState(TIDateTime time, out CartesianState cartesianState, out TINaturalSpaceObjectState barycenter)
		{
			barycenter = this.barycenter;
			cartesianState = default(CartesianState);
			return false;
		}

		// Token: 0x0600413B RID: 16699 RVA: 0x001A36C8 File Offset: 0x001A18C8
		public TINaturalSpaceObjectState localBarycenter(TIDateTime time)
		{
			return this.barycenter;
		}

		// Token: 0x0600413C RID: 16700 RVA: 0x001A36D0 File Offset: 0x001A18D0
		public void getOrbitalElementsState(TIDateTime time, out OrbitalElementsState orbitalElementsState, out TINaturalSpaceObjectState barycenter, out bool meanAnomalyIsGood)
		{
			barycenter = this.barycenter;
			meanAnomalyIsGood = false;
			double num = 2000.0;
			orbitalElementsState = new OrbitalElementsState(this, 0.0, new TIDateTime().SetTime(num));
		}

		// Token: 0x0600413D RID: 16701 RVA: 0x001A3713 File Offset: 0x001A1913
		public void DestroyedAssetsChange(int change)
		{
			this.destroyedAssets += change;
			this.destroyedAssets = Mathf.Max(0, this.destroyedAssets);
		}

		// Token: 0x0600413E RID: 16702 RVA: 0x001A3738 File Offset: 0x001A1938
		public bool OrbitOfInterest(TIFactionState faction, int filter)
		{
			switch (filter)
			{
			case 1:
				return this.assetsInOrbit.Any<TISpaceAssetState>((TISpaceAssetState x) => x.faction == faction) || (this.interfaceOrbit && this.ref_spaceBody != null && (this.ref_spaceBody.surfaceBases.Any<TIHabState>((TIHabState x) => x.faction == faction) || this.ref_spaceBody.landedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => x.faction == faction)));
			case 2:
				return this.ref_naturalSpaceObject.fleetsInOrbit.Any<TISpaceFleetState>((TISpaceFleetState x) => x.faction == faction) || this.ref_naturalSpaceObject.stationsInOrbit.Any<TIHabState>((TIHabState x) => x.faction == faction) || (this.ref_spaceBody != null && (this.ref_spaceBody.surfaceBases.Any<TIHabState>((TIHabState x) => x.faction == faction) || this.ref_spaceBody.landedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => x.faction == faction)));
			case 3:
			{
				TINaturalSpaceObjectState ref_naturalSpaceObject = this.ref_naturalSpaceObject.GetSunOrbitingRelatedObject.ref_naturalSpaceObject;
				if (ref_naturalSpaceObject != null)
				{
					if (ref_naturalSpaceObject.fleetsInSystem.Any<TISpaceFleetState>((TISpaceFleetState x) => x.faction == faction))
					{
						return true;
					}
					if (ref_naturalSpaceObject.habsInSystem.Any<TIHabState>((TIHabState x) => x.faction == faction))
					{
						return true;
					}
				}
				return false;
			}
			default:
				return false;
			}
		}

		// Token: 0x0600413F RID: 16703 RVA: 0x001A38C0 File Offset: 0x001A1AC0
		public int OrbitInterestLevel(TIFactionState faction)
		{
			if (this.assetsInOrbit.Any<TISpaceAssetState>((TISpaceAssetState x) => x.faction == faction))
			{
				return 3;
			}
			if (this.ref_spaceBody != null && (this.ref_spaceBody.surfaceBases.Any<TIHabState>((TIHabState x) => x.faction == faction) || this.ref_spaceBody.landedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => x.faction == faction)))
			{
				if (this.interfaceOrbit)
				{
					return 3;
				}
				return 2;
			}
			else
			{
				if (this.ref_naturalSpaceObject.fleetsInOrbit.Any<TISpaceFleetState>((TISpaceFleetState x) => x.faction == faction))
				{
					return 2;
				}
				if (this.ref_naturalSpaceObject.stationsInOrbit.Any<TIHabState>((TIHabState x) => x.faction == faction))
				{
					return 2;
				}
				TINaturalSpaceObjectState ref_naturalSpaceObject = this.ref_naturalSpaceObject.GetSunOrbitingRelatedObject.ref_naturalSpaceObject;
				if (ref_naturalSpaceObject != null)
				{
					if (ref_naturalSpaceObject.fleetsInSystem.Any<TISpaceFleetState>((TISpaceFleetState x) => x.faction == faction))
					{
						return 1;
					}
					if (ref_naturalSpaceObject.habsInSystem.Any<TIHabState>((TIHabState x) => x.faction == faction))
					{
						return 1;
					}
				}
				return 0;
			}
		}

		// Token: 0x06004140 RID: 16704 RVA: 0x001A39E4 File Offset: 0x001A1BE4
		public static string OrbitTooltip(TIOrbitState orbit)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(orbit.displayName);
			if (orbit.interfaceOrbit)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Space.OrbitInterface"));
			}
			stringBuilder.AppendLine().AppendLine(Loc.T("UI.Space.SolarMultiplier", new object[]
			{
				TemplateManager.global.pathInlineSolarIcon,
				TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(orbit.solarMultiplier, 7, 1, true, false))
			}));
			if (orbit.irradiated)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Space.OrbitHazard", new object[]
				{
					TemplateManager.global.irradiatedInlineSpritePath,
					TIUtilities.RedLine(orbit.irradiatedValue.ToString())
				}));
			}
			if (orbit.amat_ugpy > 0f)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Space.AMAT", new object[] { TemplateManager.global.antimatterInlineSpritePath }));
			}
			if (orbit.destroyedAssets > 0)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Space.Debris", new object[]
				{
					TemplateManager.global.spaceDebrisInlineSpritePath,
					orbit.destroyedAssets.ToString("N0")
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04002720 RID: 10016
		public List<TISpaceAssetState> assetsInOrbit;

		// Token: 0x04002721 RID: 10017
		public int pendingHabs;

		// Token: 0x04002722 RID: 10018
		public int destroyedAssets;

		// Token: 0x04002724 RID: 10020
		[fsIgnore]
		public float solarMultiplier;

		// Token: 0x04002725 RID: 10021
		public bool interfaceOrbit;

		// Token: 0x04002726 RID: 10022
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x04002727 RID: 10023
		[fsIgnore]
		public double semiMajorAxis_km;

		// Token: 0x04002728 RID: 10024
		[fsIgnore]
		public double semiMajorAxis_m;

		// Token: 0x04002729 RID: 10025
		[fsIgnore]
		public double semiMajorAxis_AU;

		// Token: 0x0400272A RID: 10026
		[fsIgnore]
		public bool isEarthLEO;

		// Token: 0x0400272B RID: 10027
		[fsIgnore]
		public bool alienTerritory;
	}
}
