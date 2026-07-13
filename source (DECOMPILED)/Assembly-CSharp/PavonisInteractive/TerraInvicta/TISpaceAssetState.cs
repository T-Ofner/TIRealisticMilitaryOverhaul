using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007A5 RID: 1957
	public abstract class TISpaceAssetState : TISpaceObjectState, ITransferTarget
	{
		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06004175 RID: 16757 RVA: 0x001A6B6B File Offset: 0x001A4D6B
		// (set) Token: 0x06004176 RID: 16758 RVA: 0x001A6B73 File Offset: 0x001A4D73
		public TIFactionState faction { get; protected set; }

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06004177 RID: 16759 RVA: 0x001A6B7C File Offset: 0x001A4D7C
		// (set) Token: 0x06004178 RID: 16760 RVA: 0x001A6B84 File Offset: 0x001A4D84
		public TIOrbitState orbitState { get; protected set; }

		// Token: 0x06004179 RID: 16761
		public abstract bool IsAlien();

		// Token: 0x0600417A RID: 16762
		public abstract float CombatRange_km();

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x0600417B RID: 16763 RVA: 0x001A6B8D File Offset: 0x001A4D8D
		public override bool isSpaceAssetState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x0600417C RID: 16764 RVA: 0x001A6B90 File Offset: 0x001A4D90
		public override TISpaceAssetState ref_spaceAsset
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x0600417D RID: 16765 RVA: 0x001A6B93 File Offset: 0x001A4D93
		public override double semiMajorAxis_m
		{
			get
			{
				return this.orbitState.semiMajorAxis_m;
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x0600417E RID: 16766 RVA: 0x001A6BA0 File Offset: 0x001A4DA0
		public override double ecc
		{
			get
			{
				return this.orbitState.eccentricity;
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x0600417F RID: 16767 RVA: 0x001A6BAD File Offset: 0x001A4DAD
		public override double inclination_Rad
		{
			get
			{
				return this.orbitState.inclination_Rad;
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06004180 RID: 16768 RVA: 0x001A6BBA File Offset: 0x001A4DBA
		public override double longAscendingNode_Rad
		{
			get
			{
				return this.orbitState.longitudeAscendingNode_Rad;
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06004181 RID: 16769 RVA: 0x001A6BC7 File Offset: 0x001A4DC7
		public override double argPeriapsis_Rad
		{
			get
			{
				return this.orbitState.argPeriapsis_Rad;
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06004182 RID: 16770 RVA: 0x001A6BD4 File Offset: 0x001A4DD4
		public override double meanAnomalyAtEpoch_Rad
		{
			get
			{
				return this._meanAnomalyAtEpoch_Rad;
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06004183 RID: 16771 RVA: 0x001A6BDC File Offset: 0x001A4DDC
		public override double epoch_JYears
		{
			get
			{
				return this._epoch_JYears;
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06004184 RID: 16772 RVA: 0x001A6BE4 File Offset: 0x001A4DE4
		public override double meanLongitude_Rad
		{
			get
			{
				return this.meanAnomalyAtEpoch_Rad + this.longAscendingNode_Rad + this.argPeriapsis_Rad;
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06004185 RID: 16773 RVA: 0x001A6BFA File Offset: 0x001A4DFA
		public virtual TISpaceGameState location
		{
			get
			{
				return this.orbitState;
			}
		}

		// Token: 0x06004186 RID: 16774
		public abstract float SpaceCombatValue();

		// Token: 0x06004187 RID: 16775
		public abstract float AssaultCombatValue(bool defense);

		// Token: 0x06004188 RID: 16776 RVA: 0x001A6C02 File Offset: 0x001A4E02
		TIGameState ITransferTarget.selfState()
		{
			return this;
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x001A6C05 File Offset: 0x001A4E05
		TINaturalSpaceObjectState ITransferTarget.barycenter()
		{
			return this.barycenter;
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x001A6C0D File Offset: 0x001A4E0D
		TINaturalSpaceObjectState ITransferTarget.barycenterBarycenter()
		{
			return this.barycenter.barycenter;
		}

		// Token: 0x0600418B RID: 16779 RVA: 0x001A6C1A File Offset: 0x001A4E1A
		TINaturalSpaceObjectState ITransferTarget.barycenterBarycenterBarycenter()
		{
			TINaturalSpaceObjectState barycenter = this.barycenter.barycenter;
			if (barycenter == null)
			{
				return null;
			}
			return barycenter.barycenter;
		}

		// Token: 0x0600418C RID: 16780 RVA: 0x001A6C32 File Offset: 0x001A4E32
		double ITransferTarget.a_m()
		{
			return this.semiMajorAxis_m;
		}

		// Token: 0x0600418D RID: 16781 RVA: 0x001A6C3A File Offset: 0x001A4E3A
		double ITransferTarget.e()
		{
			return this.ecc;
		}

		// Token: 0x0600418E RID: 16782 RVA: 0x001A6C42 File Offset: 0x001A4E42
		double ITransferTarget.i_rad()
		{
			return this.inclination_Rad;
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x001A6C4A File Offset: 0x001A4E4A
		double ITransferTarget.Ω_rad()
		{
			return this.longAscendingNode_Rad;
		}

		// Token: 0x06004190 RID: 16784 RVA: 0x001A6C52 File Offset: 0x001A4E52
		double ITransferTarget.ω_rad()
		{
			return this.argPeriapsis_Rad;
		}

		// Token: 0x06004191 RID: 16785 RVA: 0x001A6C5A File Offset: 0x001A4E5A
		double ITransferTarget.M0_rad()
		{
			return this.meanAnomalyAtEpoch_Rad;
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x001A6C62 File Offset: 0x001A4E62
		double ITransferTarget.t0_jy()
		{
			return this.epoch_JYears;
		}

		// Token: 0x06004193 RID: 16787 RVA: 0x001A6C6A File Offset: 0x001A4E6A
		double ITransferTarget.L0_rad()
		{
			return this.meanLongitude_Rad;
		}

		// Token: 0x06004194 RID: 16788 RVA: 0x001A6C72 File Offset: 0x001A4E72
		double ITransferTarget.μ()
		{
			return base.mu;
		}

		// Token: 0x06004195 RID: 16789 RVA: 0x001A6C7A File Offset: 0x001A4E7A
		double ITransferTarget.period_days()
		{
			return this.orbitalPeriod_s / 86400.0;
		}

		// Token: 0x06004196 RID: 16790 RVA: 0x001A6C8C File Offset: 0x001A4E8C
		Vector3d ITransferTarget.globalPositionValue(TISpaceFleetState fleet, TIDateTime time)
		{
			return this.GetGlobalPositionAtTime(time);
		}

		// Token: 0x06004197 RID: 16791 RVA: 0x001A6C95 File Offset: 0x001A4E95
		Vector3 ITransferTarget.visualizationPositionValue()
		{
			return base.controller.transform.position;
		}

		// Token: 0x06004198 RID: 16792 RVA: 0x001A6CA8 File Offset: 0x001A4EA8
		public virtual double common_a_m(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.semiMajorAxis_m;
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.semiMajorAxis_m;
			}
			if (this.barycenter.barycenter == null)
			{
				string[] array = new string[6];
				array[0] = "No semimajor axis around a non-common barycenter.  This = ";
				array[1] = this.displayName;
				array[2] = ", this.barycenter = ";
				int num = 3;
				TINaturalSpaceObjectState barycenter = this.barycenter;
				array[num] = ((barycenter != null) ? barycenter.displayName : null) ?? "null";
				array[4] = ", commonBarycenter = ";
				array[5] = ((commonBarycenter != null) ? commonBarycenter.displayName : null) ?? "null";
				Log.Error(string.Concat(array), Array.Empty<object>());
				return -1.0;
			}
			TINaturalSpaceObjectState barycenter2 = this.barycenter.barycenter;
			if (commonBarycenter == ((barycenter2 != null) ? barycenter2.barycenter : null))
			{
				return this.barycenter.barycenter.semiMajorAxis_m;
			}
			Log.Error("Can't find semimajor axis for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x06004199 RID: 16793 RVA: 0x001A6DBC File Offset: 0x001A4FBC
		double ITransferTarget.common_e(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.ecc;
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

		// Token: 0x0600419A RID: 16794 RVA: 0x001A6E40 File Offset: 0x001A5040
		public virtual double common_i_rad(TINaturalSpaceObjectState commonBarycenter)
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

		// Token: 0x0600419B RID: 16795 RVA: 0x001A6EC4 File Offset: 0x001A50C4
		double ITransferTarget.common_Ω_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.longAscendingNode_Rad;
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

		// Token: 0x0600419C RID: 16796 RVA: 0x001A6F48 File Offset: 0x001A5148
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

		// Token: 0x0600419D RID: 16797 RVA: 0x001A6FCC File Offset: 0x001A51CC
		double ITransferTarget.common_M0_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.meanAnomalyAtEpoch_Rad;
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

		// Token: 0x0600419E RID: 16798 RVA: 0x001A7050 File Offset: 0x001A5250
		public virtual double common_M_rad(TINaturalSpaceObjectState commonBarycenter, TIDateTime time)
		{
			if (commonBarycenter == this.barycenter)
			{
				return base.meanAnomaly_Rad(time);
			}
			if (commonBarycenter == this.barycenter.barycenter)
			{
				return this.barycenter.meanAnomaly_Rad(time);
			}
			if (commonBarycenter == this.barycenter.barycenter.barycenter)
			{
				return this.barycenter.barycenter.meanAnomaly_Rad(time);
			}
			Log.Error("Can't find M for commonbarycenter", Array.Empty<object>());
			return -1.0;
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x001A70D8 File Offset: 0x001A52D8
		double ITransferTarget.common_L0_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.meanLongitude_Rad;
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

		// Token: 0x060041A0 RID: 16800 RVA: 0x001A715C File Offset: 0x001A535C
		double ITransferTarget.common_t0_jy(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.epoch_JYears;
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

		// Token: 0x060041A1 RID: 16801 RVA: 0x001A71E0 File Offset: 0x001A53E0
		double ITransferTarget.common_μ(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return base.mu;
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

		// Token: 0x060041A2 RID: 16802 RVA: 0x001A7264 File Offset: 0x001A5464
		double ITransferTarget.common_period_days(TINaturalSpaceObjectState commonBarycenter)
		{
			if (commonBarycenter == this.barycenter)
			{
				return this.orbitalPeriod_s / 86400.0;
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

		// Token: 0x060041A3 RID: 16803 RVA: 0x001A7304 File Offset: 0x001A5504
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

		// Token: 0x060041A4 RID: 16804 RVA: 0x001A7358 File Offset: 0x001A5558
		CartesianState ITransferTarget.relevantGlobalCartesianState(TINaturalSpaceObjectState commonBarycenter, TIDateTime dateTime)
		{
			if (this.barycenter == commonBarycenter)
			{
				return this.ToGlobalCartesianStateAtTime(dateTime);
			}
			if (this.barycenter.barycenter == commonBarycenter)
			{
				return this.barycenter.ToGlobalCartesianStateAtTime(dateTime);
			}
			return this.barycenter.barycenter.ToGlobalCartesianStateAtTime(dateTime);
		}

		// Token: 0x060041A5 RID: 16805 RVA: 0x001A73AC File Offset: 0x001A55AC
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

		// Token: 0x060041A6 RID: 16806 RVA: 0x001A740E File Offset: 0x001A560E
		public virtual CartesianState? tryToGetGlobalCartesianState(TIDateTime time)
		{
			return new CartesianState?(this.ToGlobalCartesianStateAtTime(time));
		}

		// Token: 0x060041A7 RID: 16807 RVA: 0x001A741C File Offset: 0x001A561C
		public virtual bool tryToGetLocalCartesianState(TIDateTime time, out CartesianState cartesianState, out TINaturalSpaceObjectState barycenter)
		{
			cartesianState = this.ToLocalCartesianStateAtTime(time);
			barycenter = this.barycenter;
			return true;
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x001A7434 File Offset: 0x001A5634
		public virtual TINaturalSpaceObjectState localBarycenter(TIDateTime time)
		{
			return this.barycenter;
		}

		// Token: 0x060041A9 RID: 16809 RVA: 0x001A743C File Offset: 0x001A563C
		public virtual void getOrbitalElementsState(TIDateTime time, out OrbitalElementsState orbitalElementsState, out TINaturalSpaceObjectState barycenter, out bool meanAnomalyIsGood)
		{
			barycenter = this.barycenter;
			orbitalElementsState = new OrbitalElementsState(this, this.meanAnomalyAtEpoch_Rad, base.epoch_DateTime);
			meanAnomalyIsGood = true;
		}

		// Token: 0x060041AA RID: 16810 RVA: 0x001A7462 File Offset: 0x001A5662
		public override void PostGlobalGameStateCreateInit_2()
		{
			if (this.gameTime == null)
			{
				this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			}
			base.PostGlobalGameStateCreateInit_2();
		}

		// Token: 0x060041AB RID: 16811 RVA: 0x001A7482 File Offset: 0x001A5682
		public override void SetDisplayName(string newName)
		{
			if (this.displayName != newName)
			{
				this.displayName = newName;
			}
		}

		// Token: 0x060041AC RID: 16812 RVA: 0x001A749C File Offset: 0x001A569C
		public static string GetRandomAssetName(TIGameState asset, TIFactionState faction)
		{
			TISpaceShipState tispaceShipState = asset as TISpaceShipState;
			TIHabState tihabState = asset as TIHabState;
			string returnName = string.Empty;
			List<TIMapRegionTemplate> list = new List<TIMapRegionTemplate>();
			if (faction != null && !faction.IsAlienFaction)
			{
				list = (from x in faction.executiveNations.SelectMany<TINationState, TIRegionState>((TINationState x) => x.regions)
					select x.mapRegionTemplate).ToList<TIMapRegionTemplate>();
			}
			string text;
			if (asset.isSpaceShipState)
			{
				if (tispaceShipState.hull.largeHull || tispaceShipState.hull.hugeHull)
				{
					text = ((faction.scenarioCustomizations.usingCustomizations && faction.scenarioCustomizations.customFactionText.ContainsKey(faction.templateName) && !string.IsNullOrEmpty(faction.scenarioCustomizations.customFactionText[faction.templateName].customLargeShipNameListIdx)) ? faction.scenarioCustomizations.customFactionText[faction.templateName].customLargeShipNameListIdx : faction.template.largeShipNameListIdx);
				}
				else if (tispaceShipState.hull.smallHull)
				{
					text = ((faction.scenarioCustomizations.usingCustomizations && faction.scenarioCustomizations.customFactionText.ContainsKey(faction.templateName) && !string.IsNullOrEmpty(faction.scenarioCustomizations.customFactionText[faction.templateName].customSmallShipNameListIdx)) ? faction.scenarioCustomizations.customFactionText[faction.templateName].customSmallShipNameListIdx : faction.template.smallShipNameListIdx);
				}
				else
				{
					text = ((faction.scenarioCustomizations.usingCustomizations && faction.scenarioCustomizations.customFactionText.ContainsKey(faction.templateName) && !string.IsNullOrEmpty(faction.scenarioCustomizations.customFactionText[faction.templateName].customMediumShipNameListIdx)) ? faction.scenarioCustomizations.customFactionText[faction.templateName].customMediumShipNameListIdx : faction.template.mediumShipNameListIdx);
				}
			}
			else
			{
				text = ((faction.scenarioCustomizations.usingCustomizations && faction.scenarioCustomizations.customFactionText.ContainsKey(faction.templateName) && !string.IsNullOrEmpty(faction.scenarioCustomizations.customFactionText[faction.templateName].customHabNameListIdx)) ? faction.scenarioCustomizations.customFactionText[faction.templateName].customHabNameListIdx : faction.template.habNameListIdx);
			}
			bool flag = true;
			int num = 0;
			string text2 = null;
			Func<TISpaceShipState, bool> <>9__3;
			Func<TIHabState, bool> <>9__5;
			while (flag && num < 100)
			{
				flag = false;
				TIMapRegionTemplate timapRegionTemplate;
				if ((float)num < 33.3f && list.Count > 0)
				{
					timapRegionTemplate = list.SelectRandomItem<TIMapRegionTemplate>();
				}
				else if (num % 2 == 0)
				{
					timapRegionTemplate = null;
				}
				else
				{
					timapRegionTemplate = TemplateManager.IterateByClass<TIMapRegionTemplate>(true).SelectRandomItem<TIMapRegionTemplate>();
				}
				string text3 = ((timapRegionTemplate != null) ? timapRegionTemplate.dataName : null) ?? string.Empty;
				SpaceAssetName spaceAssetName = new SpaceAssetName(text, text3);
				if (GameControl.namelists.TryGetName<SpaceAssetName>(spaceAssetName, out returnName))
				{
					if (asset.isSpaceShipState)
					{
						using (IEnumerator<TISpaceShipState> enumerator = GameStateManager.IterateByClass<TISpaceShipState>(false).GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								if (enumerator.Current.displayName == returnName)
								{
									if ((float)num < 66.7f)
									{
										flag = true;
										break;
									}
									IEnumerable<TISpaceShipState> enumerable = GameStateManager.IterateByClass<TISpaceShipState>(false);
									Func<TISpaceShipState, bool> func;
									if ((func = <>9__3) == null)
									{
										func = (<>9__3 = delegate(TISpaceShipState x)
										{
											if (x.faction == faction)
											{
												string displayName = x.displayName;
												return displayName != null && displayName.StartsWith(returnName);
											}
											return false;
										});
									}
									text2 = TISpaceAssetState.<GetRandomAssetName>g__GetNextNumberForMultiAsset|79_2((from x in enumerable.Where<TISpaceShipState>(func)
										select x.displayName).ToList<string>()).ToString();
									break;
								}
							}
							goto IL_0585;
						}
						goto IL_04B7;
					}
					goto IL_04B7;
					IL_0585:
					num++;
					continue;
					IL_04B7:
					foreach (TIHabState tihabState2 in GameStateManager.IterateByClass<TIHabState>(false))
					{
						if (tihabState2.displayName != null && tihabState2.displayName.Contains(returnName))
						{
							if ((float)num < 66.7f)
							{
								flag = true;
								break;
							}
							IEnumerable<TIHabState> enumerable2 = GameStateManager.IterateByClass<TIHabState>(false);
							Func<TIHabState, bool> func2;
							if ((func2 = <>9__5) == null)
							{
								func2 = (<>9__5 = delegate(TIHabState x)
								{
									if (x.faction == faction)
									{
										string displayName2 = x.displayName;
										return displayName2 != null && displayName2.StartsWith(returnName);
									}
									return false;
								});
							}
							text2 = TISpaceAssetState.<GetRandomAssetName>g__GetNextNumberForMultiAsset|79_2((from x in enumerable2.Where<TIHabState>(func2)
								select x.displayName).ToList<string>()).ToString();
							break;
						}
					}
					goto IL_0585;
				}
				if (timapRegionTemplate != null)
				{
					list.Remove(timapRegionTemplate);
				}
				num++;
				flag = true;
			}
			if (tihabState != null)
			{
				if (tihabState.IsStation)
				{
					returnName = Loc.T("UI.Habs.StationName", new object[] { returnName });
				}
				else
				{
					returnName = Loc.T("UI.Habs.BaseName", new object[] { returnName });
				}
				if (text2 != null)
				{
					returnName = new StringBuilder(returnName).Append(" ").Append(text2).ToString();
				}
			}
			return returnName;
		}

		// Token: 0x060041AD RID: 16813 RVA: 0x001A7AE0 File Offset: 0x001A5CE0
		protected void SetNewOrbitalElements(OrbitalElementsState orbitalElements)
		{
			this.SetNewOrbitalElements(orbitalElements.meanAnomalyAtEpoch_Rad, new TIDateTime(orbitalElements.epoch));
		}

		// Token: 0x060041AE RID: 16814 RVA: 0x001A7AFC File Offset: 0x001A5CFC
		protected void SetNewOrbitalElements(double meanAnomalyAtEpoch_Rad, TIDateTime epoch)
		{
			this._meanAnomalyAtEpoch_Rad = meanAnomalyAtEpoch_Rad;
			base.epoch_DateTime = epoch;
			this._epoch_JYears = epoch.ToJulianDate();
			if (base.controller != null)
			{
				base.controller.UpdateOrbitComponentForAsset(false);
			}
			GameControl.eventManager.TriggerEvent(new OrbitChangedEvent(this), null, new object[] { this });
		}

		// Token: 0x060041AF RID: 16815 RVA: 0x001A7B58 File Offset: 0x001A5D58
		private void AssumeOrbit(TIOrbitState orbitState)
		{
			TIOrbitState orbitState2 = this.orbitState;
			if (orbitState2 != null)
			{
				orbitState2.assetsInOrbit.Remove(this);
			}
			this.orbitState = orbitState;
			orbitState.assetsInOrbit.AddUnique(this);
			this.barycenter = orbitState.barycenter;
		}

		// Token: 0x060041B0 RID: 16816 RVA: 0x001A7B94 File Offset: 0x001A5D94
		public void AssumeMatchingOrbitFromState(TISpaceAssetState matchingAsset, bool docking)
		{
			this.AssumeOrbit(matchingAsset.orbitState);
			if (!this.orbitState.isAdHocOrbit)
			{
				this.SetNewOrbitalElements(this.orbitState.template.Generate(false, this.orbitState.TestAndCorrectAnomalyToAvoidOverlap(this, matchingAsset.meanAnomalyAtEpoch_Rad, docking, false), matchingAsset.epoch_DateTime));
				return;
			}
			this.SetNewOrbitalElements(matchingAsset.meanAnomalyAtEpoch_Rad, matchingAsset.epoch_DateTime);
		}

		// Token: 0x060041B1 RID: 16817 RVA: 0x001A7C00 File Offset: 0x001A5E00
		public void AssumeOrbitFromState(TIOrbitState orbitState, double meanAnomalyAtEpoch_Rad = 0.0, TIDateTime epoch = null)
		{
			if (epoch == null)
			{
				epoch = TITimeState.Now();
			}
			this.AssumeOrbit(orbitState);
			meanAnomalyAtEpoch_Rad = orbitState.TestAndCorrectAnomalyToAvoidOverlap(this, meanAnomalyAtEpoch_Rad, false, false);
			if (!orbitState.isAdHocOrbit)
			{
				this.SetNewOrbitalElements(orbitState.template.Generate(false, meanAnomalyAtEpoch_Rad, epoch));
				return;
			}
			this.SetNewOrbitalElements(meanAnomalyAtEpoch_Rad, epoch);
		}

		// Token: 0x060041B2 RID: 16818 RVA: 0x001A7C55 File Offset: 0x001A5E55
		public void AssumeOrbitStateGivenMeanAnomalyAtEpoch(TIOrbitState newOrbit, TIDateTime epoch, double meanAnomalyAtEpoch_Rad)
		{
			this.AssumeOrbit(newOrbit);
			if (!this.orbitState.isAdHocOrbit)
			{
				this.SetNewOrbitalElements(this.orbitState.template.Generate(false, meanAnomalyAtEpoch_Rad, epoch));
				return;
			}
			this.SetNewOrbitalElements(meanAnomalyAtEpoch_Rad, epoch);
		}

		// Token: 0x060041B3 RID: 16819 RVA: 0x001A7C90 File Offset: 0x001A5E90
		public void AssumeOrbitStateFromPosition(TIOrbitState newOrbit, Vector3d globalPosition, Vector3d barycenterPosition, TIDateTime time, TISpaceAssetState.MeanAnomalyPrecision precision)
		{
			OrbitalElementsState orbitalElementsState = newOrbit.ToOrbitalElementsState(time, 0.0);
			Vector3d vector3d = globalPosition - newOrbit.barycenter.GetGlobalPositionAtTime(time);
			vector3d = (Quaterniond.Inverse(newOrbit.barycenter.SpatialRotation) * vector3d.xzy).xzy;
			double num = TISpaceAssetState.CalculateMeanAnomalyFromPosition(orbitalElementsState, newOrbit.barycenter, vector3d, time, precision);
			this.AssumeOrbitStateGivenMeanAnomalyAtEpoch(newOrbit, time, num);
		}

		// Token: 0x060041B4 RID: 16820 RVA: 0x001A7D04 File Offset: 0x001A5F04
		public static double CalculateMeanAnomalyFromPosition(ITransferTarget transferTarget, Vector3d localPosition, TIDateTime time, bool isPlayer)
		{
			TISpaceAssetState.MeanAnomalyPrecision meanAnomalyPrecision = (isPlayer ? TISpaceAssetState.MeanAnomalyPrecision.Player : TISpaceAssetState.MeanAnomalyPrecision.AI);
			return TISpaceAssetState.CalculateMeanAnomalyFromPosition(transferTarget, localPosition, time, meanAnomalyPrecision);
		}

		// Token: 0x060041B5 RID: 16821 RVA: 0x001A7D24 File Offset: 0x001A5F24
		public static double CalculateMeanAnomalyFromPosition(ITransferTarget transferTarget, Vector3d localPosition, TIDateTime time, TISpaceAssetState.MeanAnomalyPrecision precision)
		{
			TISpaceFleetState tispaceFleetState = transferTarget as TISpaceFleetState;
			OrbitalElementsState orbitalElementsState;
			TINaturalSpaceObjectState tinaturalSpaceObjectState;
			if (tispaceFleetState != null && tispaceFleetState.transferAssigned && tispaceFleetState.trajectory.launchTime < time)
			{
				orbitalElementsState = tispaceFleetState.trajectory.GetOrbitalElementsAtTime(time);
				tinaturalSpaceObjectState = tispaceFleetState.trajectory.GetBarycenterAtTime(time);
			}
			else
			{
				orbitalElementsState = new OrbitalElementsState
				{
					epoch = time.ExportTime(),
					semiMajorAxis_m = transferTarget.a_m(),
					eccentricity = transferTarget.e(),
					inclination_Rad = transferTarget.i_rad(),
					longAscendingNode_Rad = transferTarget.Ω_rad(),
					argPeriapsis_Rad = transferTarget.ω_rad(),
					meanAnomalyAtEpoch_Rad = 0.0
				};
				tinaturalSpaceObjectState = transferTarget.barycenter();
			}
			return TISpaceAssetState.CalculateMeanAnomalyFromPosition(orbitalElementsState, tinaturalSpaceObjectState, localPosition, time, precision);
		}

		// Token: 0x060041B6 RID: 16822 RVA: 0x001A7DEC File Offset: 0x001A5FEC
		public static double CalculateMeanAnomalyFromPosition(OrbitalElementsState orbit, TINaturalSpaceObjectState barycenter, Vector3d localPosition, TIDateTime time, bool isPlayer)
		{
			TISpaceAssetState.MeanAnomalyPrecision meanAnomalyPrecision = (isPlayer ? TISpaceAssetState.MeanAnomalyPrecision.Player : TISpaceAssetState.MeanAnomalyPrecision.AI);
			return TISpaceAssetState.CalculateMeanAnomalyFromPosition(orbit, barycenter, localPosition, time, meanAnomalyPrecision);
		}

		// Token: 0x060041B7 RID: 16823 RVA: 0x001A7E0C File Offset: 0x001A600C
		public static double CalculateMeanAnomalyFromPosition(OrbitalElementsState orbit, TINaturalSpaceObjectState barycenter, Vector3d localPosition, TIDateTime time, TISpaceAssetState.MeanAnomalyPrecision precision)
		{
			Vector3d vector3d = Vector3d.Flatten(localPosition, orbit.normalVector);
			if (orbit.eccentricity == 0.0)
			{
				Vector3d normalized = vector3d.normalized;
				Vector3d vector3d2 = orbit.ascendingNodeVector;
				double num = Mathd.Acos(Vector3d.Dot(in vector3d2, in normalized));
				vector3d2 = orbit.normalVector;
				Vector3d vector3d3 = Vector3d.Cross(orbit.ascendingNodeVector, normalized);
				if (Vector3d.Dot(in vector3d2, in vector3d3) < 0.0)
				{
					num = -num;
				}
				return Mathd.ClampRadiansTwoPI(num - orbit.argPeriapsis_Rad);
			}
			if (orbit.eccentricity < 1.0)
			{
				Vector3d normalVector = orbit.normalVector;
				Vector3d vector3d4 = orbit.PeriapsisDirection();
				Vector3d vector3d5 = Vector3d.Cross(normalVector, vector3d4);
				Vector3d vector3d2 = orbit.PeriapsisDirection();
				Vector3d vector3d3 = vector3d.normalized;
				double num2 = Mathd.Acos(Vector3d.Dot(in vector3d2, in vector3d3));
				if (Vector3d.Dot(in vector3d, in vector3d5) < 0.0)
				{
					num2 = -num2;
				}
				double eccentricAnomalyFromTrueAnomaly = orbit.GetEccentricAnomalyFromTrueAnomaly(num2);
				return Mathd.ClampRadiansTwoPI(orbit.GetMeanAnomalyFromEccentricAnomaly(eccentricAnomalyFromTrueAnomaly));
			}
			Log.Error("Attempting to find mean anomaly from position when 'orbit' is hyperbolic.", Array.Empty<object>());
			return 0.0;
		}

		// Token: 0x060041B8 RID: 16824 RVA: 0x001A7F2C File Offset: 0x001A612C
		private static double ScoreMeanAnomaly(OrbitalElementsState orbit, TINaturalSpaceObjectState barycenter, Vector3d targetPosition, double meanAnomalyAtEpoch_Rad, TIDateTime time)
		{
			orbit.meanAnomalyAtEpoch_Rad = meanAnomalyAtEpoch_Rad;
			Vector3d position = orbit.ToCartesianStateAtTime(time.ExportTime(), barycenter.mass_kg).position;
			return Vector3d.Dot(in targetPosition, in position) / position.magnitude;
		}

		// Token: 0x060041B9 RID: 16825 RVA: 0x001A7F6C File Offset: 0x001A616C
		public void SetRandomizedOrbitFromState(TIOrbitState orbitState, bool variableAxisAndInclination = true)
		{
			this.AssumeOrbit(orbitState);
			this.SetNewOrbitalElements(orbitState.template.Generate(variableAxisAndInclination, true));
		}

		// Token: 0x060041BA RID: 16826 RVA: 0x001A7F88 File Offset: 0x001A6188
		public bool VisibleToFaction(TIFactionState faction)
		{
			return !base.deleted && faction.HasIntelOnSpaceAssetLocation(this);
		}

		// Token: 0x060041BB RID: 16827 RVA: 0x001A7F9B File Offset: 0x001A619B
		public bool UndercoverCouncilorsVisibleToFaction(TIFactionState faction)
		{
			return faction.HasIntelOnUndercoverCouncilorsInSpaceAsset(this);
		}

		// Token: 0x060041BC RID: 16828 RVA: 0x001A7FA4 File Offset: 0x001A61A4
		public virtual TINaturalSpaceObjectState GetSphereOfInfluence(bool exact = false)
		{
			return this.orbitState.barycenter;
		}

		// Token: 0x060041BD RID: 16829 RVA: 0x001A7FB1 File Offset: 0x001A61B1
		public bool SamePlanetarySystem(TISpaceObjectState spaceObject)
		{
			return this.GetSunOrbitingRelatedObject == spaceObject.GetSunOrbitingRelatedObject;
		}

		// Token: 0x060041BE RID: 16830 RVA: 0x001A7FC4 File Offset: 0x001A61C4
		public float IntelOnCreation(TIFactionState detectingFaction, TIFactionState owningFaction)
		{
			if (detectingFaction == owningFaction)
			{
				if (owningFaction.IsAlienFaction)
				{
					return TemplateManager.global.alienMySpaceAssetBaselineIntel;
				}
				return TemplateManager.global.humanMySpaceAssetBaselineIntel;
			}
			else
			{
				if (detectingFaction.IsActiveHumanFaction && owningFaction.IsAlienFaction)
				{
					return this.BaselineIntelOnAlienAsset(detectingFaction);
				}
				if (detectingFaction.IsActiveHumanFaction && owningFaction.IsActiveHumanFaction)
				{
					return TemplateManager.global.humanSpaceAssetBaselineIntel;
				}
				return 0f;
			}
		}

		// Token: 0x060041BF RID: 16831 RVA: 0x001A8030 File Offset: 0x001A6230
		public float BaselineIntelOnAlienAsset(TIFactionState detectingFaction)
		{
			if (detectingFaction.IsAlienFaction)
			{
				return 1f;
			}
			if (this.isSpaceFleetState && this.ref_fleet.ships.Count == 0)
			{
				return 0f;
			}
			if (detectingFaction.fullSpaceVisibility)
			{
				return TemplateManager.global.intelToSeeSpaceAssetLocationandComposition;
			}
			double num = TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(this, GameStateManager.Sol());
			double getAlienDetectionRange_m = detectingFaction.GetAlienDetectionRange_m;
			if (num <= getAlienDetectionRange_m)
			{
				return TemplateManager.global.intelToSeeSpaceAssetLocationandComposition;
			}
			return TemplateManager.global.alienSpaceAssetBaselineIntel;
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060041C0 RID: 16832 RVA: 0x001A80A8 File Offset: 0x001A62A8
		public double localEscapeVelocity_kps
		{
			get
			{
				return Mathd.Sqrt(1.334768E-10 * this.barycenter.mass_kg / this.semiMajorAxis_m) / 1000.0;
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060041C1 RID: 16833 RVA: 0x001A80D5 File Offset: 0x001A62D5
		public double localGravity
		{
			get
			{
				return 6.67384E-11 * this.barycenter.mass_kg / (this.semiMajorAxis_m * this.semiMajorAxis_m);
			}
		}

		// Token: 0x060041C2 RID: 16834
		public abstract List<TISpaceFleetState> GetNearbyIdleAlliedFleets(TIDateTime time = null);

		// Token: 0x060041C4 RID: 16836 RVA: 0x001A8104 File Offset: 0x001A6304
		[CompilerGenerated]
		internal static int <GetRandomAssetName>g__GetNextNumberForMultiAsset|79_2(List<string> duplicateNames)
		{
			int num = 1;
			foreach (string text in duplicateNames)
			{
				string text2 = string.Concat<char>(text.Reverse<char>().TakeWhile<char>(new Func<char, bool>(char.IsNumber)).Reverse<char>());
				if (text2.Length > 0)
				{
					int num2 = int.Parse(text2);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num + 1;
		}

		// Token: 0x04002733 RID: 10035
		private const int MEAN_ANOMALY_PRECISION_AI = 5;

		// Token: 0x04002734 RID: 10036
		private const int MEAN_ANOMALY_PRECISION_PLAYER = 8;

		// Token: 0x04002735 RID: 10037
		private const int MEAN_ANOMALY_PRECISION_MAXIMUM = 12;

		// Token: 0x04002738 RID: 10040
		public bool inCombat;

		// Token: 0x04002739 RID: 10041
		[SerializeField]
		protected double _meanAnomalyAtEpoch_Rad;

		// Token: 0x0400273A RID: 10042
		[SerializeField]
		protected double _epoch_JYears;

		// Token: 0x0400273B RID: 10043
		public const float spaceAssetModelScale_Hab = 525f;

		// Token: 0x0400273C RID: 10044
		public const float spaceAssetModelScale_Ship = 525f;

		// Token: 0x02000F06 RID: 3846
		public enum MeanAnomalyPrecision
		{
			// Token: 0x04005B6F RID: 23407
			AI,
			// Token: 0x04005B70 RID: 23408
			Player,
			// Token: 0x04005B71 RID: 23409
			Maximum
		}
	}
}
