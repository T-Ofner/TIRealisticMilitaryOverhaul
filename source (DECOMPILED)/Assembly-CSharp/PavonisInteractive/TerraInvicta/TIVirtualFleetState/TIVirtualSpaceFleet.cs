using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.TIVirtualFleetState
{
	// Token: 0x02000957 RID: 2391
	public class TIVirtualSpaceFleet : IMobileAsset, ITransferTarget
	{
		// Token: 0x06005ADB RID: 23259 RVA: 0x002B3410 File Offset: 0x002B1610
		public TIVirtualSpaceFleet(TISpaceFleetState fleetToCopy)
			: this(fleetToCopy, null)
		{
		}

		// Token: 0x06005ADC RID: 23260 RVA: 0x002B341C File Offset: 0x002B161C
		public TIVirtualSpaceFleet(IMobileAsset fleetToCopy, TIFactionState faction = null)
		{
			this.ref_orbit = fleetToCopy.ref_orbit;
			this.cruiseAcceleration_mps2 = fleetToCopy.cruiseAcceleration_mps2;
			this.currentDeltaV_mps = fleetToCopy.currentDeltaV_mps;
			this.faction = faction ?? fleetToCopy.faction;
			this.fleetTrajectoryData = new FleetTrajectoryData
			{
				initialDeltaV_mps = (double)fleetToCopy.currentDeltaV_mps
			};
			this.transferAssigned = fleetToCopy.transferAssigned;
			this._orbit = new OrbitalElementsState(fleetToCopy);
			this._barycenter = fleetToCopy.barycenter();
		}

		// Token: 0x06005ADD RID: 23261 RVA: 0x002B34A0 File Offset: 0x002B16A0
		public TIVirtualSpaceFleet(TISpaceAssetState assetToStartAt, float acceleration_mps2, float deltaV, TIFactionState faction = null)
		{
			this.ref_orbit = assetToStartAt.orbitState;
			this.cruiseAcceleration_mps2 = acceleration_mps2;
			this.currentDeltaV_mps = deltaV;
			this.faction = faction ?? assetToStartAt.faction;
			this.fleetTrajectoryData = new FleetTrajectoryData
			{
				initialDeltaV_mps = (double)this.currentDeltaV_mps
			};
			this.transferAssigned = false;
			this._orbit = new OrbitalElementsState(assetToStartAt);
			this._barycenter = assetToStartAt.barycenter;
		}

		// Token: 0x06005ADE RID: 23262 RVA: 0x002B3518 File Offset: 0x002B1718
		public TIVirtualSpaceFleet(TIOrbitState orbitToStartAt, float acceleration_mps2, float deltaV, TIFactionState faction, TIDateTime epoch = null, double meanAnomalyAtEpoch = 0.0)
		{
			if (epoch == null)
			{
				epoch = TITimeState.Now();
			}
			this.ref_orbit = orbitToStartAt;
			this.cruiseAcceleration_mps2 = acceleration_mps2;
			this.currentDeltaV_mps = deltaV;
			this.faction = faction;
			this.fleetTrajectoryData = new FleetTrajectoryData
			{
				initialDeltaV_mps = (double)this.currentDeltaV_mps
			};
			this.transferAssigned = false;
			this._orbit = new OrbitalElementsState(orbitToStartAt, meanAnomalyAtEpoch, epoch);
			this._barycenter = orbitToStartAt.barycenter;
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06005ADF RID: 23263 RVA: 0x002B3594 File Offset: 0x002B1794
		// (set) Token: 0x06005AE0 RID: 23264 RVA: 0x002B359C File Offset: 0x002B179C
		public TIOrbitState ref_orbit { get; private set; }

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06005AE1 RID: 23265 RVA: 0x002B35A5 File Offset: 0x002B17A5
		// (set) Token: 0x06005AE2 RID: 23266 RVA: 0x002B35AD File Offset: 0x002B17AD
		public float cruiseAcceleration_mps2 { get; private set; }

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06005AE3 RID: 23267 RVA: 0x002B35B6 File Offset: 0x002B17B6
		// (set) Token: 0x06005AE4 RID: 23268 RVA: 0x002B35BE File Offset: 0x002B17BE
		public float currentDeltaV_mps { get; private set; }

		// Token: 0x06005AE5 RID: 23269 RVA: 0x002B35C7 File Offset: 0x002B17C7
		public double meanAnomaly_Rad(TIDateTime time)
		{
			return this._orbit.MeanAnomalyAtTime_Rad(time.ExportTime(), this.barycenter().mass_kg);
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06005AE6 RID: 23270 RVA: 0x002B35E5 File Offset: 0x002B17E5
		// (set) Token: 0x06005AE7 RID: 23271 RVA: 0x002B35ED File Offset: 0x002B17ED
		public TIFactionState faction { get; private set; }

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06005AE8 RID: 23272 RVA: 0x002B35F6 File Offset: 0x002B17F6
		// (set) Token: 0x06005AE9 RID: 23273 RVA: 0x002B35FE File Offset: 0x002B17FE
		public FleetTrajectoryData fleetTrajectoryData { get; set; }

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06005AEA RID: 23274 RVA: 0x002B3607 File Offset: 0x002B1807
		public List<TISpaceShipState> ships
		{
			get
			{
				return new List<TISpaceShipState>();
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06005AEB RID: 23275 RVA: 0x002B360E File Offset: 0x002B180E
		// (set) Token: 0x06005AEC RID: 23276 RVA: 0x002B3616 File Offset: 0x002B1816
		public bool transferAssigned { get; set; }

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06005AED RID: 23277 RVA: 0x002B361F File Offset: 0x002B181F
		public TIDateTime epoch_DateTime
		{
			get
			{
				return new TIDateTime(this._orbit.epoch);
			}
		}

		// Token: 0x06005AEE RID: 23278 RVA: 0x002B3631 File Offset: 0x002B1831
		public double M0_rad()
		{
			return this._orbit.meanAnomalyAtEpoch_Rad;
		}

		// Token: 0x06005AEF RID: 23279 RVA: 0x002B363E File Offset: 0x002B183E
		public double a_m()
		{
			return this._orbit.semiMajorAxis_m;
		}

		// Token: 0x06005AF0 RID: 23280 RVA: 0x002B364B File Offset: 0x002B184B
		public double e()
		{
			return this._orbit.eccentricity;
		}

		// Token: 0x06005AF1 RID: 23281 RVA: 0x002B3658 File Offset: 0x002B1858
		public double i_rad()
		{
			return this._orbit.inclination_Rad;
		}

		// Token: 0x06005AF2 RID: 23282 RVA: 0x002B3665 File Offset: 0x002B1865
		public double L0_rad()
		{
			return this._orbit.longAscendingNode_Rad + this._orbit.argPeriapsis_Rad + this._orbit.meanAnomalyAtEpoch_Rad;
		}

		// Token: 0x06005AF3 RID: 23283 RVA: 0x002B368A File Offset: 0x002B188A
		public double t0_jy()
		{
			return new TIDateTime(this._orbit.epoch).ToJulianEpoch();
		}

		// Token: 0x06005AF4 RID: 23284 RVA: 0x002B36A1 File Offset: 0x002B18A1
		public double μ()
		{
			return this._barycenter.mu;
		}

		// Token: 0x06005AF5 RID: 23285 RVA: 0x002B36AE File Offset: 0x002B18AE
		public double Ω_rad()
		{
			return this._orbit.longAscendingNode_Rad;
		}

		// Token: 0x06005AF6 RID: 23286 RVA: 0x002B36BB File Offset: 0x002B18BB
		public double ω_rad()
		{
			return this._orbit.argPeriapsis_Rad;
		}

		// Token: 0x06005AF7 RID: 23287 RVA: 0x002B36C8 File Offset: 0x002B18C8
		public TINaturalSpaceObjectState barycenter()
		{
			return this._barycenter;
		}

		// Token: 0x06005AF8 RID: 23288 RVA: 0x002B36D0 File Offset: 0x002B18D0
		public TINaturalSpaceObjectState barycenterBarycenter()
		{
			return this._barycenter.barycenter;
		}

		// Token: 0x06005AF9 RID: 23289 RVA: 0x002B36DD File Offset: 0x002B18DD
		public TINaturalSpaceObjectState barycenterBarycenterBarycenter()
		{
			TINaturalSpaceObjectState barycenter = this._barycenter.barycenter;
			if (barycenter == null)
			{
				return null;
			}
			return barycenter.barycenter;
		}

		// Token: 0x06005AFA RID: 23290 RVA: 0x002B36F5 File Offset: 0x002B18F5
		public double common_a_m(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.a_m();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().semiMajorAxis_m;
			}
			return this.barycenterBarycenter().semiMajorAxis_m;
		}

		// Token: 0x06005AFB RID: 23291 RVA: 0x002B3731 File Offset: 0x002B1931
		public double common_e(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.e();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().ecc;
			}
			return this.barycenterBarycenter().ecc;
		}

		// Token: 0x06005AFC RID: 23292 RVA: 0x002B376D File Offset: 0x002B196D
		public double common_i_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.i_rad();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().inclination_Rad;
			}
			return this.barycenterBarycenter().inclination_Rad;
		}

		// Token: 0x06005AFD RID: 23293 RVA: 0x002B37A9 File Offset: 0x002B19A9
		public double common_L0_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.L0_rad();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().meanLongitude_Rad;
			}
			return this.barycenterBarycenter().meanLongitude_Rad;
		}

		// Token: 0x06005AFE RID: 23294 RVA: 0x002B37E5 File Offset: 0x002B19E5
		public double common_M0_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.M0_rad();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().meanAnomalyAtEpoch_Rad;
			}
			return this.barycenterBarycenter().meanAnomalyAtEpoch_Rad;
		}

		// Token: 0x06005AFF RID: 23295 RVA: 0x002B3824 File Offset: 0x002B1A24
		public double common_M_rad(TINaturalSpaceObjectState commonBarycenter, TIDateTime time)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this._orbit.MeanAnomalyAtTime_Rad(time.ExportTime(), this.barycenter().mass_kg);
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().meanAnomaly_Rad(time);
			}
			return this.barycenterBarycenter().meanAnomaly_Rad(time);
		}

		// Token: 0x06005B00 RID: 23296 RVA: 0x002B3884 File Offset: 0x002B1A84
		public double common_period_days(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.period_days();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().orbitalPeriod_s / 86400.0;
			}
			return this.barycenterBarycenter().orbitalPeriod_s / 86400.0;
		}

		// Token: 0x06005B01 RID: 23297 RVA: 0x002B38DF File Offset: 0x002B1ADF
		public Vector3d GetGlobalPositionAtTime(TIDateTime time)
		{
			return this.ToGlobalCartesianStateAtTime(time).position;
		}

		// Token: 0x06005B02 RID: 23298 RVA: 0x002B38ED File Offset: 0x002B1AED
		public void getOrbitalElementsState(TIDateTime time, out OrbitalElementsState orbitalElementsState, out TINaturalSpaceObjectState barycenter, out bool meanAnomalyIsGood)
		{
			orbitalElementsState = this._orbit;
			barycenter = this.barycenter();
			meanAnomalyIsGood = true;
		}

		// Token: 0x06005B03 RID: 23299 RVA: 0x002B3907 File Offset: 0x002B1B07
		public Vector3d globalPositionValue(TISpaceFleetState forFleet, TIDateTime time)
		{
			return this.barycenter().GetGlobalPositionAtTime(time);
		}

		// Token: 0x06005B04 RID: 23300 RVA: 0x002B3915 File Offset: 0x002B1B15
		public TINaturalSpaceObjectState localBarycenter(TIDateTime time)
		{
			return this.barycenter();
		}

		// Token: 0x06005B05 RID: 23301 RVA: 0x002B391D File Offset: 0x002B1B1D
		public double period_days()
		{
			return this._orbit.OrbitalPeriod(this.barycenter().mass_kg) / 86400.0;
		}

		// Token: 0x06005B06 RID: 23302 RVA: 0x002B393F File Offset: 0x002B1B3F
		public CartesianState relevantGlobalCartesianState(TINaturalSpaceObjectState commonBarycenter, TIDateTime time)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.ToGlobalCartesianStateAtTime(time);
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().ToGlobalCartesianStateAtTime(time);
			}
			return this.barycenterBarycenter().ToGlobalCartesianStateAtTime(time);
		}

		// Token: 0x06005B07 RID: 23303 RVA: 0x002B397E File Offset: 0x002B1B7E
		public double relevant_escapeVelocity_mps(TINaturalSpaceObjectState commonBarycenter)
		{
			return commonBarycenter.localEscapeVelocity_mps(this.common_a_m(commonBarycenter));
		}

		// Token: 0x06005B08 RID: 23304 RVA: 0x002B398D File Offset: 0x002B1B8D
		public double relevant_orbit_m(TINaturalSpaceObjectState commonBarycenter)
		{
			return this.common_a_m(commonBarycenter);
		}

		// Token: 0x06005B09 RID: 23305 RVA: 0x002B3996 File Offset: 0x002B1B96
		public TIGameState selfState()
		{
			Debug.LogError("TIVirtualSpaceFleet.selfState() was called.  Virtual fleets are not TIGameStates");
			return null;
		}

		// Token: 0x06005B0A RID: 23306 RVA: 0x002B39A3 File Offset: 0x002B1BA3
		public void SetAccelerationPhaseStatus(bool inPhase, bool forceRotation = false, bool forceStop = false)
		{
		}

		// Token: 0x06005B0B RID: 23307 RVA: 0x002B39A5 File Offset: 0x002B1BA5
		public void SetDecelerationPhaseStatus(bool inPhase, bool forceRotation = false, bool forceStop = false)
		{
		}

		// Token: 0x06005B0C RID: 23308 RVA: 0x002B39A8 File Offset: 0x002B1BA8
		public CartesianState ToGlobalCartesianStateAtTime(TIDateTime time)
		{
			CartesianState cartesianState = this._orbit.ToCartesianStateAtTime(time.ExportTime(), this.barycenter().mass_kg);
			if (this.barycenter() != null)
			{
				if (this.barycenter().isSpaceBodyState)
				{
					cartesianState = (this.barycenter().SpatialRotation * cartesianState.xzy).xzy;
					cartesianState += this.barycenter().ToGlobalCartesianStateAtTime(time);
				}
				else
				{
					Vector3d vector3d = this.barycenter().ref_lagrangePoint.GetGlobalPositionAtTime(time) + cartesianState.position;
					Vector3d velocity = cartesianState.velocity;
					cartesianState = new CartesianState(vector3d, velocity);
				}
			}
			return cartesianState;
		}

		// Token: 0x06005B0D RID: 23309 RVA: 0x002B3A50 File Offset: 0x002B1C50
		public CartesianState? tryToGetGlobalCartesianState(TIDateTime time)
		{
			return new CartesianState?(this.ToGlobalCartesianStateAtTime(time));
		}

		// Token: 0x06005B0E RID: 23310 RVA: 0x002B3A5E File Offset: 0x002B1C5E
		public bool tryToGetLocalCartesianState(TIDateTime time, out CartesianState cartesianState, out TINaturalSpaceObjectState barycenter)
		{
			barycenter = this.barycenter();
			cartesianState = this._orbit.ToCartesianStateAtTime(time.ExportTime(), barycenter.mass_kg);
			return true;
		}

		// Token: 0x06005B0F RID: 23311 RVA: 0x002B3A88 File Offset: 0x002B1C88
		public Vector3 visualizationPositionValue()
		{
			Debug.LogWarning("TIVirtualSpaceFleet.visualizationPositionValue() was called.  Virtual fleets are never visualized.");
			return default(Vector3);
		}

		// Token: 0x06005B10 RID: 23312 RVA: 0x002B3AA8 File Offset: 0x002B1CA8
		public double common_Ω_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.Ω_rad();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().longAscendingNode_Rad;
			}
			return this.barycenterBarycenter().longAscendingNode_Rad;
		}

		// Token: 0x06005B11 RID: 23313 RVA: 0x002B3AE4 File Offset: 0x002B1CE4
		public double common_ω_rad(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.ω_rad();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().argPeriapsis_Rad;
			}
			return this.barycenterBarycenter().argPeriapsis_Rad;
		}

		// Token: 0x06005B12 RID: 23314 RVA: 0x002B3B20 File Offset: 0x002B1D20
		public double common_t0_jy(TINaturalSpaceObjectState commonBarycenter)
		{
			if (this.barycenter() == commonBarycenter)
			{
				return this.t0_jy();
			}
			if (this.barycenterBarycenter() == commonBarycenter)
			{
				return this.barycenter().epoch_JYears;
			}
			return this.barycenterBarycenter().epoch_JYears;
		}

		// Token: 0x06005B13 RID: 23315 RVA: 0x002B3B5C File Offset: 0x002B1D5C
		public double common_μ(TINaturalSpaceObjectState commonBarycenter)
		{
			return commonBarycenter.mu;
		}

		// Token: 0x06005B14 RID: 23316 RVA: 0x002B3B64 File Offset: 0x002B1D64
		public TINaturalSpaceObjectState FindCommonBarycenter(TIGameState secondSpaceObject)
		{
			new GenericSpaceObject().AssignData(secondSpaceObject);
			TISpaceObjectState tispaceObjectState = secondSpaceObject as TISpaceObjectState;
			if (tispaceObjectState == null)
			{
				return null;
			}
			if (this.barycenter() == tispaceObjectState || this.barycenter() == tispaceObjectState.barycenter || this.barycenter() == tispaceObjectState.barycenter.barycenter)
			{
				return this.barycenter();
			}
			if (this.barycenterBarycenter() == tispaceObjectState || this.barycenterBarycenter() == tispaceObjectState.barycenter || this.barycenterBarycenter() == tispaceObjectState.barycenter.barycenter)
			{
				return this.barycenterBarycenter();
			}
			return this.barycenterBarycenterBarycenter();
		}

		// Token: 0x040040FA RID: 16634
		private OrbitalElementsState _orbit;

		// Token: 0x040040FB RID: 16635
		private TINaturalSpaceObjectState _barycenter;
	}
}
