using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007B5 RID: 1973
	public class GenericSpaceObject
	{
		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06004499 RID: 17561 RVA: 0x001BF069 File Offset: 0x001BD269
		// (set) Token: 0x0600449A RID: 17562 RVA: 0x001BF071 File Offset: 0x001BD271
		public TIGameState trueState { get; private set; }

		// Token: 0x0600449B RID: 17563 RVA: 0x001BF07C File Offset: 0x001BD27C
		public void AssignData(TIGameState state)
		{
			this.trueState = state;
			if (state.isSpaceBodyState)
			{
				TISpaceBodyState ref_spaceBody = state.ref_spaceBody;
				this.barycenter = ref_spaceBody.barycenter;
				this.semiMajorAxis_m = ref_spaceBody.semiMajorAxis_m;
				return;
			}
			if (state.isLagrangePointState)
			{
				TILagrangePointState ref_lagrangePoint = state.ref_lagrangePoint;
				this.barycenter = ref_lagrangePoint.barycenter;
				this.semiMajorAxis_m = ref_lagrangePoint.semiMajorAxis_m;
				return;
			}
			if (state.isOrbitState)
			{
				TIOrbitState ref_orbit = state.ref_orbit;
				this.barycenter = ref_orbit.barycenter;
				this.semiMajorAxis_m = ref_orbit.semiMajorAxis_m;
				return;
			}
			if (state.isHabSiteState)
			{
				TIHabSiteState ref_habSite = state.ref_habSite;
				this.barycenter = ref_habSite.parentBody;
				this.semiMajorAxis_m = ref_habSite.parentBody.meanRadius_m;
				return;
			}
			if (!state.isSpaceFleetState)
			{
				if (state.isHabModuleState)
				{
					state = state.ref_hab;
				}
				if (state.isHabState)
				{
					TIHabState ref_hab = state.ref_hab;
					if (ref_hab.IsStation)
					{
						this.barycenter = ref_hab.barycenter;
						this.semiMajorAxis_m = ref_hab.orbitState.semiMajorAxis_m;
						return;
					}
					if (ref_hab.IsBase)
					{
						this.barycenter = ref_hab.habSite.parentBody;
						this.semiMajorAxis_m = ref_hab.habSite.parentBody.meanRadius_m;
						return;
					}
				}
				else if (state.isRegionState)
				{
					this.barycenter = state.ref_spaceBody;
					this.semiMajorAxis_m = this.barycenter.semiMajorAxis_m;
				}
				return;
			}
			TISpaceFleetState ref_fleet = state.ref_fleet;
			if (!ref_fleet.inTransfer)
			{
				this.barycenter = ref_fleet.barycenter;
				this.semiMajorAxis_m = ref_fleet.semiMajorAxis_m;
				return;
			}
			this.barycenter = ref_fleet.trajectory.commonBarycenter;
			Trajectory_WithOrbitalElements trajectory_WithOrbitalElements = ref_fleet.trajectory as Trajectory_WithOrbitalElements;
			if (trajectory_WithOrbitalElements != null)
			{
				this.semiMajorAxis_m = trajectory_WithOrbitalElements.transferOrbit.semiMajorAxis_m;
				return;
			}
			this.semiMajorAxis_m = TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(ref_fleet, this.barycenter);
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x001BF258 File Offset: 0x001BD458
		public TINaturalSpaceObjectState FindCommonBarycenter(GenericSpaceObject genericSpaceObject)
		{
			List<TINaturalSpaceObjectState> list = new List<TINaturalSpaceObjectState>();
			TINaturalSpaceObjectState tinaturalSpaceObjectState = this.trueState as TINaturalSpaceObjectState;
			if (tinaturalSpaceObjectState != null)
			{
				list.Add(tinaturalSpaceObjectState);
			}
			if (this.barycenter != null)
			{
				list.Add(this.barycenter);
				if (this.barycenter.barycenter != null)
				{
					list.Add(this.barycenter.barycenter);
					if (this.barycenter.barycenter.barycenter != null)
					{
						list.Add(this.barycenter.barycenter.barycenter);
						if (this.barycenter.barycenter.barycenter.barycenter != null)
						{
							list.Add(this.barycenter.barycenter.barycenter.barycenter);
						}
					}
				}
			}
			List<TISpaceObjectState> list2 = new List<TISpaceObjectState>();
			if (genericSpaceObject.trueState.isSpaceObjectState)
			{
				list2.Add(genericSpaceObject.trueState.ref_spaceObject);
			}
			if (genericSpaceObject.barycenter != null)
			{
				list2.Add(genericSpaceObject.barycenter);
				if (genericSpaceObject.barycenter.barycenter != null)
				{
					list2.Add(genericSpaceObject.barycenter.barycenter);
					if (genericSpaceObject.barycenter.barycenter.barycenter != null)
					{
						list2.Add(genericSpaceObject.barycenter.barycenter.barycenter);
						if (genericSpaceObject.barycenter.barycenter.barycenter.barycenter != null)
						{
							list2.Add(genericSpaceObject.barycenter.barycenter.barycenter.barycenter);
						}
					}
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					if (list[i] == list2[j])
					{
						return list[i];
					}
				}
			}
			if (this.trueState == null)
			{
				Log.Error("Missing trueState in TISpaceObjectState.FindCommonbaryCenter", Array.Empty<object>());
			}
			else if (genericSpaceObject.trueState == null)
			{
				Log.Error("Missing trueState for GenericSpaceObject in TISpaceObjectState.FindCommonBaryCenter", Array.Empty<object>());
			}
			else
			{
				Log.Error("Could not find common barycenter for " + this.trueState.templateName + " and " + genericSpaceObject.trueState.templateName, Array.Empty<object>());
			}
			return null;
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x001BF4AC File Offset: 0x001BD6AC
		public double GetRelevantSemimajorAxis_m(TISpaceObjectState testBarycenter)
		{
			if (testBarycenter == null)
			{
				Error.Log("Body will null barycenter passed to GetRelevantSemimajorAxis", Array.Empty<object>());
				return -1.0;
			}
			if (testBarycenter == this.trueState)
			{
				if (testBarycenter.isSpaceBodyState)
				{
					return testBarycenter.ref_spaceBody.meanRadius_m;
				}
				return 0.0;
			}
			else
			{
				if (testBarycenter == this.barycenter)
				{
					return this.semiMajorAxis_m;
				}
				if (testBarycenter == this.barycenter.barycenter)
				{
					return this.barycenter.semiMajorAxis_m;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.semiMajorAxis_m;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.barycenter.semiMajorAxis_m;
				}
				return -1.0;
			}
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x001BF5A0 File Offset: 0x001BD7A0
		public double GetRelevantEccentricity(TISpaceObjectState testBarycenter)
		{
			if (testBarycenter == null)
			{
				Error.Log("Body will null barycenter passed to GetRelevantSemimajorAxis", Array.Empty<object>());
				return -1.0;
			}
			if (testBarycenter == this.trueState)
			{
				if (testBarycenter.isSpaceBodyState)
				{
					return testBarycenter.ref_spaceBody.ecc;
				}
				return 0.0;
			}
			else
			{
				if (testBarycenter == this.barycenter)
				{
					return this.trueState.ref_spaceObject.ecc;
				}
				if (testBarycenter == this.barycenter.barycenter)
				{
					return this.barycenter.ecc;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.ecc;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.barycenter.ecc;
				}
				return -1.0;
			}
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x001BF6A0 File Offset: 0x001BD8A0
		public double GetRelevantInclination_Rad(TISpaceObjectState testBarycenter)
		{
			if (testBarycenter == null)
			{
				Error.Log("Body will null barycenter passed to GetRelevantSemimajorAxis", Array.Empty<object>());
				return -1.0;
			}
			if (testBarycenter == this.trueState)
			{
				if (testBarycenter.isSpaceBodyState)
				{
					return testBarycenter.ref_spaceBody.inclination_Rad;
				}
				return 0.0;
			}
			else
			{
				if (testBarycenter == this.barycenter)
				{
					return this.trueState.ref_spaceObject.inclination_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter)
				{
					return this.barycenter.inclination_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.inclination_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.barycenter.inclination_Rad;
				}
				return -1.0;
			}
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x001BF7A0 File Offset: 0x001BD9A0
		public double GetRelevantArgPeriapsis_Rad(TISpaceObjectState testBarycenter)
		{
			if (testBarycenter == null)
			{
				Error.Log("Body will null barycenter passed to GetRelevantSemimajorAxis", Array.Empty<object>());
				return -1.0;
			}
			if (testBarycenter == this.trueState)
			{
				if (testBarycenter.isSpaceBodyState)
				{
					return testBarycenter.ref_spaceBody.argPeriapsis_Rad;
				}
				return 0.0;
			}
			else
			{
				if (testBarycenter == this.barycenter)
				{
					return this.trueState.ref_spaceObject.argPeriapsis_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter)
				{
					return this.barycenter.argPeriapsis_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.argPeriapsis_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.barycenter.argPeriapsis_Rad;
				}
				return -1.0;
			}
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x001BF8A0 File Offset: 0x001BDAA0
		public double GetRelevantMeanAnomaly_Rad(TISpaceObjectState testBarycenter)
		{
			if (testBarycenter == null)
			{
				Error.Log("Body will null barycenter passed to GetRelevantSemimajorAxis", Array.Empty<object>());
				return -1.0;
			}
			if (testBarycenter == this.trueState)
			{
				if (testBarycenter.isSpaceBodyState)
				{
					return testBarycenter.ref_spaceBody.meanAnomalyAtEpoch_Rad;
				}
				return 0.0;
			}
			else
			{
				if (testBarycenter == this.barycenter)
				{
					return this.trueState.ref_spaceObject.meanAnomalyAtEpoch_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter)
				{
					return this.barycenter.meanAnomalyAtEpoch_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.meanAnomalyAtEpoch_Rad;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.barycenter.meanAnomalyAtEpoch_Rad;
				}
				return -1.0;
			}
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x001BF9A0 File Offset: 0x001BDBA0
		public double GetRelevantOrbitalVelocity_mps(TISpaceObjectState testBarycenter)
		{
			if (testBarycenter == null)
			{
				Error.Log("Body will null barycenter passed to GetRelevantSemimajorAxis", Array.Empty<object>());
				return -1.0;
			}
			if (testBarycenter == this.trueState)
			{
				if (testBarycenter.isSpaceBodyState)
				{
					return testBarycenter.ref_spaceBody.meanVelocity_mps;
				}
				return 0.0;
			}
			else
			{
				if (testBarycenter == this.barycenter)
				{
					return this.trueState.ref_spaceObject.meanVelocity_mps;
				}
				if (testBarycenter == this.barycenter.barycenter)
				{
					return this.barycenter.meanVelocity_mps;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.meanVelocity_mps;
				}
				if (testBarycenter == this.barycenter.barycenter.barycenter.barycenter)
				{
					return this.barycenter.barycenter.barycenter.meanVelocity_mps;
				}
				return -1.0;
			}
		}

		// Token: 0x04002806 RID: 10246
		private TINaturalSpaceObjectState barycenter;

		// Token: 0x04002807 RID: 10247
		private double semiMajorAxis_m;
	}
}
