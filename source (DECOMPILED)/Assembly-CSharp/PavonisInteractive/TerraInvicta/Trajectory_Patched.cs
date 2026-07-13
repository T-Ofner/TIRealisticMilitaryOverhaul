using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007C6 RID: 1990
	public class Trajectory_Patched : Trajectory
	{
		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06004750 RID: 18256 RVA: 0x001D1FFF File Offset: 0x001D01FF
		public override TrajectoryModel GetTrajectoryModel
		{
			get
			{
				return TrajectoryModel.Patched;
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06004751 RID: 18257 RVA: 0x001D2003 File Offset: 0x001D0203
		public override double DV_mps
		{
			get
			{
				return this.Segments.Sum<Trajectory_Patched.IPatchSegment>(delegate(Trajectory_Patched.IPatchSegment x)
				{
					if (!(x.startTime >= base.assignedTime))
					{
						return x.DV_mps - x.DVConsumedByTime(base.assignedTime);
					}
					return x.DV_mps;
				}) + this.DV_targetFleet_mps;
			}
		}

		// Token: 0x06004752 RID: 18258 RVA: 0x001D2024 File Offset: 0x001D0224
		public bool BuildInterimTrajectory(TISpaceFleetState fleet, Trajectory_Patched oldTrajectory, Trajectory_Patched newTrajectory, TIDateTime startOfInterimTrajectory, TIDateTime middleOfBurn, double burnDuration_s, OrbitalElementsState orbitAtStart, TINaturalSpaceObjectState barycenter, double fleetAcceleration_mps2)
		{
			if (startOfInterimTrajectory > middleOfBurn)
			{
				Log.Error(string.Concat(new string[]
				{
					"Trajectory_Patched.BuildInterimTrajectory: we're trying to perform a burn at ",
					(middleOfBurn != null) ? middleOfBurn.ToString() : null,
					"which is in our past (now is ",
					(startOfInterimTrajectory != null) ? startOfInterimTrajectory.ToString() : null,
					")"
				}), Array.Empty<object>());
			}
			this.Segments = new List<Trajectory_Patched.IPatchSegment>();
			TIDateTime tidateTime = new TIDateTime(middleOfBurn, -burnDuration_s / 2.0);
			TIDateTime tidateTime2 = new TIDateTime(middleOfBurn, burnDuration_s / 2.0);
			CartesianState cartesianState = oldTrajectory.ToGlobalCartesianStateAtTime(tidateTime).ToLocal(barycenter, tidateTime);
			CartesianState cartesianState2 = newTrajectory.ToGlobalCartesianStateAtTime(tidateTime2).ToLocal(barycenter, tidateTime2);
			bool flag = this.BuildInterimTrajectory_Common(fleet, oldTrajectory, tidateTime, tidateTime2, cartesianState, cartesianState2, startOfInterimTrajectory, orbitAtStart, barycenter, fleetAcceleration_mps2, newTrajectory.destination);
			this.nextTrajectory = newTrajectory;
			if (this.nextTrajectory.fleet != base.fleet)
			{
				this.nextTrajectory = this.nextTrajectory.ShallowCopy(base.fleet);
			}
			return flag;
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x001D2134 File Offset: 0x001D0334
		public bool BuildInterimTrajectory(TISpaceFleetState fleet, Trajectory_Patched oldTrajectory, OrbitalElementsState newOrbit, TIDateTime startOfInterimTrajectory, TIDateTime middleOfBurn, double burnDuration_s, OrbitalElementsState orbitAtStart, TINaturalSpaceObjectState barycenter, double fleetAcceleration_mps2)
		{
			if (startOfInterimTrajectory > middleOfBurn)
			{
				Log.Error(string.Concat(new string[]
				{
					"Trajectory_Patched.BuildInterimTrajectory: we're trying to perform a burn at ",
					(middleOfBurn != null) ? middleOfBurn.ToString() : null,
					"which is in our past (now is ",
					(startOfInterimTrajectory != null) ? startOfInterimTrajectory.ToString() : null,
					")"
				}), Array.Empty<object>());
			}
			this.Segments = new List<Trajectory_Patched.IPatchSegment>();
			TIDateTime tidateTime = new TIDateTime(middleOfBurn, -burnDuration_s / 2.0);
			TIDateTime tidateTime2 = new TIDateTime(middleOfBurn, burnDuration_s / 2.0);
			CartesianState cartesianState = oldTrajectory.ToGlobalCartesianStateAtTime(tidateTime).ToLocal(barycenter, tidateTime);
			CartesianState cartesianState2 = newOrbit.ToCartesianStateAtTime(tidateTime2.ExportTime(), barycenter.mass_kg);
			base.destinationOrbit = TIAdHocOrbitState.CreateAdHocOrbitState(barycenter, newOrbit, fleet);
			bool flag = this.BuildInterimTrajectory_Common(fleet, oldTrajectory, tidateTime, tidateTime2, cartesianState, cartesianState2, startOfInterimTrajectory, orbitAtStart, barycenter, fleetAcceleration_mps2, base.destinationOrbit);
			ValueTuple<double, double>? meanAnomalyWhenAtRadius = newOrbit.GetMeanAnomalyWhenAtRadius(cartesianState2.position.magnitude, barycenter);
			this.destinationOrbitEpoch = tidateTime2;
			this.destinationOrbitMeanAnomalyAtEpoch = new double?(((Vector3d.Dot(in cartesianState2.velocity, in cartesianState2.position) < 0.0) ? ((meanAnomalyWhenAtRadius != null) ? new double?(meanAnomalyWhenAtRadius.GetValueOrDefault().Item2) : null) : ((meanAnomalyWhenAtRadius != null) ? new double?(meanAnomalyWhenAtRadius.GetValueOrDefault().Item1) : null)) ?? ((cartesianState2.position.magnitude < newOrbit.semiMajorAxis_m) ? 0.0 : 3.141592653589793));
			return flag;
		}

		// Token: 0x06004754 RID: 18260 RVA: 0x001D22F8 File Offset: 0x001D04F8
		public static Trajectory BuildTruncatedTrajectory(TISpaceFleetState fleet, Trajectory_Patched oldTrajectory, TIDateTime removeEverythingBeforeThisTime)
		{
			Trajectory trajectory = oldTrajectory.ShallowCopy(fleet);
			Trajectory_Patched trajectory_Patched = trajectory as Trajectory_Patched;
			if (trajectory_Patched != null)
			{
				List<Trajectory_Patched.IPatchSegment> segments = trajectory_Patched.Segments;
				trajectory_Patched.Segments = new List<Trajectory_Patched.IPatchSegment>();
				trajectory_Patched.Segments.AddRange(segments);
				Trajectory_Patched.IPatchSegment patchSegment = trajectory_Patched.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.startTime < removeEverythingBeforeThisTime);
				trajectory_Patched.Segments.RemoveAll((Trajectory_Patched.IPatchSegment x) => x.startTime < removeEverythingBeforeThisTime);
				Trajectory_Patched.IPatchSegment patchSegment2 = trajectory_Patched.Segments.FirstOrDefault<Trajectory_Patched.IPatchSegment>();
				if (((patchSegment2 != null) ? patchSegment2.startTime : null) != removeEverythingBeforeThisTime)
				{
					Trajectory_Patched.ISupportsReducedCopy supportsReducedCopy = patchSegment as Trajectory_Patched.ISupportsReducedCopy;
					if (supportsReducedCopy != null)
					{
						trajectory_Patched.Segments.Insert(0, supportsReducedCopy.ReducedCopy(removeEverythingBeforeThisTime, supportsReducedCopy.endTime));
					}
					else
					{
						trajectory_Patched.Segments.Insert(0, patchSegment);
					}
				}
				trajectory_Patched.launchTime = TITimeState.Now();
				trajectory_Patched.assignedTime = TITimeState.Now();
				trajectory_Patched.duration = trajectory_Patched.arrivalTime.ExportTime() - trajectory_Patched.assignedTime.ExportTime();
			}
			return trajectory;
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x001D240C File Offset: 0x001D060C
		private bool BuildInterimTrajectory_Common(TISpaceFleetState fleet, Trajectory_Patched oldTrajectory, TIDateTime startOfBurn, TIDateTime endOfBurn, CartesianState cartesianBeforeBurn, CartesianState cartesianAfterBurn, TIDateTime startOfInterimTrajectory, OrbitalElementsState orbitAtStart, TINaturalSpaceObjectState barycenter, double fleetAcceleration_mps2, TISpaceGameState destination)
		{
			double num = endOfBurn.DifferenceInSeconds(startOfBurn);
			BurnBezierDescription burnBezierDescription = new BurnBezierDescription(cartesianBeforeBurn, cartesianAfterBurn, num);
			if (startOfBurn > startOfInterimTrajectory)
			{
				int num2 = 0;
				while (num2 < oldTrajectory.Segments.Count && !(oldTrajectory.Segments[num2].startTime > startOfBurn))
				{
					if (oldTrajectory.Segments.Count <= num2 + 1 || !(oldTrajectory.Segments[num2 + 1].startTime < startOfInterimTrajectory))
					{
						this.Segments.Add(oldTrajectory.Segments[num2]);
					}
					num2++;
				}
			}
			if (oldTrajectory.nextTrajectory != null && startOfBurn > oldTrajectory.nextTrajectory.launchTime)
			{
				Trajectory_Patched trajectory_Patched = oldTrajectory.nextTrajectory as Trajectory_Patched;
				if (trajectory_Patched != null)
				{
					int num3 = 0;
					while (num3 < trajectory_Patched.Segments.Count && !(trajectory_Patched.Segments[num3].startTime > startOfBurn))
					{
						if (trajectory_Patched.Segments.Count <= num3 + 1 || !(trajectory_Patched.Segments[num3 + 1].startTime < startOfInterimTrajectory))
						{
							this.Segments.Add(trajectory_Patched.Segments[num3]);
						}
						num3++;
					}
				}
			}
			if (barycenter == null)
			{
				barycenter = this.Segments.Last<Trajectory_Patched.IPatchSegment>().barycenter;
				Debug.LogError("Interim trajectory lacked a barycenter.  Defaulting to " + ((barycenter != null) ? barycenter.displayName : null));
			}
			this.Segments.Add(new Trajectory_Patched.BurnSegment
			{
				startTime = startOfBurn,
				burnDuration_s = num,
				fleetAccel_mps2 = fleetAcceleration_mps2,
				isBoost = true,
				barycenter = barycenter,
				burnDescription = burnBezierDescription
			});
			TIDateTime tidateTime = TITimeState.Now();
			double num4 = endOfBurn.DifferenceInSeconds(startOfInterimTrajectory);
			this.exitsSolarSystem = false;
			base.fleetCruiseAcceleration_mps2 = fleetAcceleration_mps2;
			base.launchTime = tidateTime;
			base.arrivalTime = new TIDateTime(endOfBurn);
			base.BuildSingleTrajectory_Common(fleet, destination, barycenter, tidateTime, num4, true);
			base.assignedTime = tidateTime;
			this.loiterDuration_s = startOfBurn.DifferenceInSeconds(tidateTime);
			this.prepositionDuration_s = 0.0;
			this.boostDuration_s = num;
			this.decelDuration_s = 0.0;
			this.captureDuration_s = 0.0;
			this.coastDuration_s = base.launchTime.DifferenceInSeconds(base.assignedTime);
			base.duration = TimeSpan.FromSeconds(num4);
			base.originOrbit = oldTrajectory.originOrbit;
			if (oldTrajectory.destination != null)
			{
				this.originalDestinationSunOrbiter = (oldTrajectory.involuntary ? oldTrajectory.originalDestinationSunOrbiter : oldTrajectory.destination.ref_spaceObject.GetSunOrbitingRelatedObject);
			}
			else
			{
				this.originalDestinationSunOrbiter = (oldTrajectory.endsInCrash ? oldTrajectory.collisionTarget : oldTrajectory.commonBarycenter);
			}
			return true;
		}

		// Token: 0x06004756 RID: 18262 RVA: 0x001D26E4 File Offset: 0x001D08E4
		public bool BuildCoastTrajectory(TISpaceFleetState fleet, Trajectory oldTrajectory, TIDateTime timeCoastStarts, OrbitalElementsState orbitAtStart, TINaturalSpaceObjectState barycenterAtStart)
		{
			this.involuntary = true;
			this.Segments = new List<Trajectory_Patched.IPatchSegment>();
			ValueTuple<TINaturalSpaceObjectState, OrbitalElementsState, TIDateTime, bool, bool> valueTuple = this.BuildCoastTrajectoryAroundBarycenter(oldTrajectory, timeCoastStarts, orbitAtStart, barycenterAtStart);
			TINaturalSpaceObjectState item = valueTuple.Item1;
			OrbitalElementsState item2 = valueTuple.Item2;
			TIDateTime item3 = valueTuple.Item3;
			bool item4 = valueTuple.Item4;
			bool item5 = valueTuple.Item5;
			if (this.Segments.Count == 0)
			{
				return false;
			}
			TISpaceObjectState tispaceObjectState;
			if (!oldTrajectory.involuntary)
			{
				TISpaceGameState destination = oldTrajectory.destination;
				tispaceObjectState = ((destination != null) ? destination.ref_spaceObject.GetSunOrbitingRelatedObject : null) ?? oldTrajectory.commonBarycenter;
			}
			else
			{
				tispaceObjectState = oldTrajectory.originalDestinationSunOrbiter;
			}
			this.originalDestinationSunOrbiter = tispaceObjectState;
			TINaturalSpaceObjectState tinaturalSpaceObjectState = barycenterAtStart;
			foreach (Trajectory_Patched.IPatchSegment patchSegment in this.Segments)
			{
				tinaturalSpaceObjectState = tinaturalSpaceObjectState.FindCommonBarycenter(patchSegment.barycenter);
			}
			TISpaceGameState tispaceGameState = null;
			if (!item4 && !item5)
			{
				tispaceGameState = TIAdHocOrbitState.CreateAdHocOrbitState(item, item2, fleet);
			}
			double num = item3.DifferenceInSeconds(timeCoastStarts);
			this.exitsSolarSystem = item5;
			base.BuildSingleTrajectory_Common(fleet, tispaceGameState, tinaturalSpaceObjectState, timeCoastStarts, num, false);
			base.fleetCruiseAcceleration_mps2 = (double)fleet.cruiseAcceleration_mps2;
			base.launchTime = timeCoastStarts;
			base.arrivalTime = new TIDateTime(item3);
			base.assignedTime = TITimeState.Now();
			this.loiterDuration_s = base.launchTime.DifferenceInSeconds(base.assignedTime);
			this.prepositionDuration_s = 0.0;
			this.boostDuration_s = 0.0;
			this.decelDuration_s = 0.0;
			this.captureDuration_s = 0.0;
			this.coastDuration_s = base.arrivalTime.DifferenceInSeconds(base.launchTime);
			base.duration = TimeSpan.FromSeconds(base.arrivalTime.DifferenceInSeconds(TITimeState.Now()));
			base.originOrbit = oldTrajectory.originOrbit;
			return true;
		}

		// Token: 0x06004757 RID: 18263 RVA: 0x001D28C0 File Offset: 0x001D0AC0
		[return: TupleElementNames(new string[] { "finalBarycenter", "finalOrbit", "endTime", "endsInCrash", "leavesSolarSystem" })]
		private ValueTuple<TINaturalSpaceObjectState, OrbitalElementsState, TIDateTime, bool, bool> BuildCoastTrajectoryAroundBarycenter(Trajectory oldTrajectory, TIDateTime startTime, OrbitalElementsState orbit, TINaturalSpaceObjectState barycenter)
		{
			ValueTuple<double, double>? meanAnomalyWhenAtRadius = orbit.GetMeanAnomalyWhenAtRadius(barycenter.meanRadius_m, barycenter);
			ValueTuple<double, double>? valueTuple = null;
			TIDateTime tidateTime = null;
			if (!barycenter.isSun)
			{
				CartesianState cartesianState = orbit.ToCartesianStateAtTime(startTime.ExportTime(), barycenter.mass_kg);
				if (cartesianState.position.magnitude > barycenter.sphereOfInfluence_m)
				{
					tidateTime = startTime;
				}
				else
				{
					valueTuple = orbit.GetMeanAnomalyWhenAtRadius(barycenter.sphereOfInfluence_m, barycenter);
					if (orbit.eccentricity > 1.0 && valueTuple == null)
					{
						Log.Error("Trajectory_Patched.BuildCoastTrajectoryAroundBarycenter: we couldn't find a mean anomaly when leaving the sphere of influence, despite being hyperbolic.  sphere of influence = " + barycenter.sphereOfInfluence_m.ToString() + "m, eccentricity = " + orbit.eccentricity.ToString(), Array.Empty<object>());
					}
				}
			}
			TIDateTime tidateTime2 = null;
			if (meanAnomalyWhenAtRadius != null)
			{
				tidateTime2 = new TIDateTime(orbit.NextTimeAtMeanAnomaly(((meanAnomalyWhenAtRadius != null) ? new double?(meanAnomalyWhenAtRadius.GetValueOrDefault().Item2) : null).Value, startTime.ExportTime(), barycenter.mass_kg));
				if (tidateTime2 < startTime)
				{
					tidateTime2 = null;
				}
			}
			if (valueTuple != null)
			{
				tidateTime = new TIDateTime(orbit.NextTimeAtMeanAnomaly(((valueTuple != null) ? new double?(valueTuple.GetValueOrDefault().Item1) : null).Value, startTime.ExportTime(), barycenter.mass_kg));
			}
			TIDateTime tidateTime3 = null;
			if (barycenter.isSun)
			{
				ValueTuple<double, double>? meanAnomalyWhenAtRadius2 = orbit.GetMeanAnomalyWhenAtRadius(12000000000000.0, barycenter);
				if (meanAnomalyWhenAtRadius2 != null)
				{
					tidateTime3 = new TIDateTime(orbit.NextTimeAtMeanAnomaly(((meanAnomalyWhenAtRadius2 != null) ? new double?(meanAnomalyWhenAtRadius2.GetValueOrDefault().Item1) : null).Value, startTime.ExportTime(), barycenter.mass_kg));
				}
			}
			if (!(barycenter is TISpaceBodyState))
			{
				tidateTime2 = null;
			}
			if (tidateTime < tidateTime2 || tidateTime3 < tidateTime2)
			{
				tidateTime2 = null;
			}
			if (tidateTime2 < tidateTime || tidateTime3 < tidateTime)
			{
				tidateTime = null;
			}
			if (tidateTime2 < tidateTime3 || tidateTime < tidateTime3)
			{
				tidateTime3 = null;
			}
			Trajectory_Patched.IPatchSegment patchSegment;
			if (orbit.eccentricity < 1.0)
			{
				patchSegment = new Trajectory_Patched.OrbitSegment
				{
					barycenter = barycenter,
					orbit = orbit,
					startTime = startTime
				};
			}
			else
			{
				patchSegment = new Trajectory_Patched.HyperbolicOrbitSegment
				{
					barycenter = barycenter,
					orbit = orbit,
					startTime = startTime
				};
			}
			if (tidateTime != null)
			{
				this.Segments.Add(patchSegment);
				CartesianState cartesianState = orbit.ToCartesianStateAtTime(tidateTime.ExportTime(), barycenter.mass_kg);
				OrbitalElementsState orbitalElementsState = cartesianState.ChangeReferenceFrame(barycenter, barycenter.barycenter, tidateTime).ToOrbitalElementsState(barycenter.barycenter.mu, new DateTime?(tidateTime.ExportTime()));
				return this.BuildCoastTrajectoryAroundBarycenter(oldTrajectory, tidateTime, orbitalElementsState, barycenter.barycenter);
			}
			if (tidateTime2 != null)
			{
				this.Segments.Add(patchSegment);
				this.collisionTarget = (TISpaceBodyState)barycenter;
				return new ValueTuple<TINaturalSpaceObjectState, OrbitalElementsState, TIDateTime, bool, bool>(barycenter, orbit, tidateTime2, true, false);
			}
			if (tidateTime3 != null)
			{
				this.Segments.Add(patchSegment);
				return new ValueTuple<TINaturalSpaceObjectState, OrbitalElementsState, TIDateTime, bool, bool>(barycenter, orbit, tidateTime3, false, true);
			}
			return new ValueTuple<TINaturalSpaceObjectState, OrbitalElementsState, TIDateTime, bool, bool>(barycenter, orbit, startTime, false, false);
		}

		// Token: 0x06004758 RID: 18264 RVA: 0x001D2C14 File Offset: 0x001D0E14
		public void BuildSingleOrbitPhasingTrajectory(IMobileAsset fleet, TISpaceGameState destination, ITransferTarget originValue, ITransferTarget destinationValue, TINaturalSpaceObjectState commonBarycenter, OrbitPhasingTransfer solver, double fleetAcceleration_mps2, OrbitalElementsState originOrbit, OrbitalElementsState destOrbit, TINaturalSpaceObjectState originBarycenter, TINaturalSpaceObjectState destBarycenter)
		{
			if (commonBarycenter == null)
			{
				commonBarycenter = originValue.barycenter().FindCommonBarycenter(destinationValue.barycenter());
				Debug.LogError("No common barycenter when making an orbit phasing trajectory.  Defaulting to " + ((commonBarycenter != null) ? commonBarycenter.displayName : null));
			}
			base.BuildSingleTrajectory_Common(fleet, destination, commonBarycenter, solver.launchTime, solver.transitDuration_s, false);
			base.fleetCruiseAcceleration_mps2 = fleetAcceleration_mps2;
			base.launchTime = TIDateTime.Max(solver.launchTime, base.assignedTime);
			base.arrivalTime = new TIDateTime(solver.arrivalTime);
			this.loiterDuration_s = 0.0;
			this.prepositionDuration_s = 0.0;
			this.boostDuration_s = Mathd.Max(solver.burn_duration_s / 2.0 + solver.originMicrothrustDuration_s, solver.burn_duration_s) + solver.originGravityTax_s;
			this.decelDuration_s = Mathd.Max(solver.burn_duration_s / 2.0 + solver.destinationMicrothrustDuration_s, solver.burn_duration_s) + solver.destinationGravityTax_s;
			this.coastDuration_s = solver.transitDuration_s - this.boostDuration_s - this.decelDuration_s;
			this.captureDuration_s = 0.0;
			base.duration = TimeSpan.FromSeconds(solver.transitDuration_s);
			List<Trajectory_Patched.MicrothrustSegment> list = new List<Trajectory_Patched.MicrothrustSegment>();
			CartesianState cartesianState;
			TIDateTime tidateTime;
			OrbitalElementsState orbitalElementsState;
			if (solver.originMicrothrustDuration_s > 0.0)
			{
				list.AddRange(this.CreateMicrothrustSegmentsForOrbitPhasing(originOrbit, originBarycenter, solver.launchTime, commonBarycenter, fleetAcceleration_mps2, true, out cartesianState, out tidateTime));
				orbitalElementsState = cartesianState.ToOrbitalElementsState(commonBarycenter.mu, new DateTime?(tidateTime.ExportTime()));
			}
			else
			{
				tidateTime = new TIDateTime(solver.launchTime);
				orbitalElementsState = originOrbit;
				cartesianState = originOrbit.ToCartesianStateAtTime(tidateTime.ExportTime(), originBarycenter.mass_kg);
				if (originBarycenter != commonBarycenter)
				{
					cartesianState.velocity = Vector3d.zero;
					cartesianState = cartesianState.ChangeReferenceFrame(originBarycenter, commonBarycenter, tidateTime);
					orbitalElementsState = cartesianState.ToOrbitalElementsState(commonBarycenter.mu, new DateTime?(tidateTime.ExportTime()));
				}
			}
			List<Trajectory_Patched.MicrothrustSegment> list2 = new List<Trajectory_Patched.MicrothrustSegment>();
			CartesianState cartesianState2;
			TIDateTime tidateTime2;
			OrbitalElementsState orbitalElementsState2;
			if (solver.destinationMicrothrustDuration_s > 0.0)
			{
				list2.AddRange(this.CreateMicrothrustSegmentsForOrbitPhasing(destOrbit, destBarycenter, solver.arrivalTime, commonBarycenter, fleetAcceleration_mps2, false, out cartesianState2, out tidateTime2));
				orbitalElementsState2 = cartesianState2.ToOrbitalElementsState(commonBarycenter.mu, new DateTime?(tidateTime2.ExportTime()));
			}
			else
			{
				tidateTime2 = new TIDateTime(solver.arrivalTime);
				orbitalElementsState2 = destOrbit;
				cartesianState2 = destOrbit.ToCartesianStateAtTime(tidateTime2.ExportTime(), destBarycenter.mass_kg);
				if (destBarycenter != commonBarycenter)
				{
					cartesianState2.velocity = Vector3d.zero;
					cartesianState2 = cartesianState2.ChangeReferenceFrame(destBarycenter, commonBarycenter, tidateTime2);
					orbitalElementsState2 = cartesianState2.ToOrbitalElementsState(commonBarycenter.mu, new DateTime?(tidateTime2.ExportTime()));
				}
			}
			double num = solver.transferOrbit.semiMajorAxis_m * 2.0;
			double magnitude = cartesianState.position.magnitude;
			double num2 = num - magnitude;
			OrbitalElementsState orbitalElementsState3 = new OrbitalElementsState
			{
				epoch = tidateTime.ExportTime(),
				longAscendingNode_Rad = orbitalElementsState.longAscendingNode_Rad,
				inclination_Rad = orbitalElementsState.inclination_Rad,
				argPeriapsis_Rad = Mathd.ClampRadiansTwoPI(orbitalElementsState.argPeriapsis_Rad + orbitalElementsState.TrueAnomalyAtTime_Rad(tidateTime.ExportTime(), commonBarycenter.mass_kg) + (solver.isGoingForward ? 3.141592653589793 : 0.0)),
				meanAnomalyAtEpoch_Rad = (solver.isGoingForward ? 3.141592653589793 : 0.0),
				semiMajorAxis_m = solver.transferOrbit.semiMajorAxis_m,
				eccentricity = Mathd.Abs(magnitude - num2) / num
			};
			OrbitalElementsState orbitalElementsState4 = orbitalElementsState3;
			double magnitude2 = cartesianState2.position.magnitude;
			double num3 = num - magnitude2;
			orbitalElementsState3 = new OrbitalElementsState
			{
				epoch = tidateTime2.ExportTime(),
				longAscendingNode_Rad = orbitalElementsState2.longAscendingNode_Rad,
				inclination_Rad = orbitalElementsState2.inclination_Rad,
				argPeriapsis_Rad = Mathd.ClampRadiansTwoPI(orbitalElementsState2.argPeriapsis_Rad + orbitalElementsState2.TrueAnomalyAtTime_Rad(tidateTime2.ExportTime(), commonBarycenter.mass_kg) + (solver.isGoingForward ? 3.141592653589793 : 0.0)),
				meanAnomalyAtEpoch_Rad = (solver.isGoingForward ? 3.141592653589793 : 0.0),
				semiMajorAxis_m = solver.transferOrbit.semiMajorAxis_m,
				eccentricity = Mathd.Abs(magnitude2 - num3) / num
			};
			OrbitalElementsState orbitalElementsState5 = orbitalElementsState3;
			DateTime epoch = orbitalElementsState4.epoch;
			orbitalElementsState5.meanAnomalyAtEpoch_Rad = orbitalElementsState5.MeanAnomalyAtTime_Rad(epoch, commonBarycenter.mass_kg);
			orbitalElementsState5.epoch = epoch;
			Trajectory_Patched.OrbitLERPSegment orbitLERPSegment = new Trajectory_Patched.OrbitLERPSegment
			{
				startTime = tidateTime,
				endTime = tidateTime2,
				initialOrbit = orbitalElementsState4,
				finalOrbit = orbitalElementsState5,
				barycenter = commonBarycenter,
				isImpulse = true,
				isOrbitPhasing = true
			};
			TIDateTime initialBurnStartTime = new TIDateTime(tidateTime, -solver.burn_duration_s / 2.0);
			Trajectory_Patched.MicrothrustSegment microthrustSegment = list.LastOrDefault<Trajectory_Patched.MicrothrustSegment>((Trajectory_Patched.MicrothrustSegment x) => x.startTime <= initialBurnStartTime);
			CartesianState cartesianState3;
			if (microthrustSegment == null)
			{
				list = new List<Trajectory_Patched.MicrothrustSegment>();
				TINaturalSpaceObjectState tinaturalSpaceObjectState;
				originValue.tryToGetLocalCartesianState(initialBurnStartTime, out cartesianState3, out tinaturalSpaceObjectState);
				cartesianState3.ChangeReferenceFrame(tinaturalSpaceObjectState, commonBarycenter, initialBurnStartTime);
			}
			else
			{
				if (list.Count == 2 && microthrustSegment == list.First<Trajectory_Patched.MicrothrustSegment>())
				{
					list.RemoveAt(1);
				}
				cartesianState3 = microthrustSegment.CartesianStateAtTime(initialBurnStartTime, commonBarycenter);
				microthrustSegment.endTime = initialBurnStartTime;
			}
			double num4 = solver.burn_duration_s + solver.originGravityTax_s;
			TIDateTime tidateTime3 = new TIDateTime(initialBurnStartTime, num4);
			CartesianState cartesianState4 = orbitLERPSegment.TrueCartesianStateAtTime(tidateTime3, commonBarycenter);
			BurnBezierDescription burnBezierDescription = new BurnBezierDescription(cartesianState3, cartesianState4, num4);
			Trajectory_Patched.BurnSegment burnSegment = new Trajectory_Patched.BurnSegment
			{
				startTime = initialBurnStartTime,
				burnDuration_s = num4,
				fleetAccel_mps2 = fleetAcceleration_mps2,
				isBoost = true,
				isImpulse = true,
				isOrbitPhasing = true,
				barycenter = commonBarycenter,
				burnDescription = burnBezierDescription
			};
			TIDateTime tidateTime4 = new TIDateTime(tidateTime2, solver.destinationGravityTax_s - solver.burn_duration_s / 2.0);
			double num5 = solver.burn_duration_s + solver.destinationGravityTax_s;
			TIDateTime finalBurnEndTime = new TIDateTime(tidateTime4, num5);
			Trajectory_Patched.MicrothrustSegment microthrustSegment2 = list2.LastOrDefault<Trajectory_Patched.MicrothrustSegment>((Trajectory_Patched.MicrothrustSegment x) => x.endTime > finalBurnEndTime);
			CartesianState cartesianState5;
			if (microthrustSegment2 == null)
			{
				list2 = new List<Trajectory_Patched.MicrothrustSegment>();
				cartesianState5 = Trajectory.GetDestinationCartesianAroundCommonBarycenterAtTime(destinationValue, finalBurnEndTime, commonBarycenter, fleet.faction, null, 0.0);
			}
			else
			{
				if (list2.Count == 2 && microthrustSegment2 == list2.First<Trajectory_Patched.MicrothrustSegment>())
				{
					list2.RemoveAt(1);
				}
				cartesianState5 = microthrustSegment2.CartesianStateAtTime(finalBurnEndTime, commonBarycenter);
				OrbitalElementsState orbitalElementsState6 = microthrustSegment2.OrbitalElementsAtTime(finalBurnEndTime);
				microthrustSegment2.initialMeanAnomaly_rad = orbitalElementsState6.MeanAnomalyAtTime_Rad(finalBurnEndTime.ExportTime(), microthrustSegment2.barycenter.mass_kg);
				microthrustSegment2.initialVelocity_mps = Mathd.Sqrt(microthrustSegment2.barycenter.mu / orbitalElementsState6.semiMajorAxis_m);
				microthrustSegment2.startTime = finalBurnEndTime;
				microthrustSegment2.startTime = finalBurnEndTime;
			}
			BurnBezierDescription burnBezierDescription2 = new BurnBezierDescription(orbitLERPSegment.TrueCartesianStateAtTime(tidateTime4, commonBarycenter), cartesianState5, solver.burn_duration_s + solver.destinationGravityTax_s);
			Trajectory_Patched.BurnSegment burnSegment2 = new Trajectory_Patched.BurnSegment
			{
				startTime = tidateTime4,
				burnDuration_s = solver.burn_duration_s + solver.destinationGravityTax_s,
				fleetAccel_mps2 = fleetAcceleration_mps2,
				isBoost = false,
				isImpulse = true,
				isOrbitPhasing = true,
				barycenter = commonBarycenter,
				burnDescription = burnBezierDescription2
			};
			this.Segments = new List<Trajectory_Patched.IPatchSegment>();
			this.Segments.AddRange(list);
			this.Segments.Add(burnSegment);
			this.Segments.Add(orbitLERPSegment);
			this.Segments.Add(burnSegment2);
			list2.Reverse();
			this.Segments.AddRange(list2);
			this.UpdateDestinationOrbitWhenTargetingFleetInMotion();
			this.boostDV_mps = this.Segments.Sum<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.boostDV_mps);
			this.decelDV_mps = this.Segments.Sum<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.decelDV_mps);
		}

		// Token: 0x06004759 RID: 18265 RVA: 0x001D3488 File Offset: 0x001D1688
		public void BuildEmptyTrajectory(IMobileAsset fleet, TIDateTime transferTime, TISpaceGameState destination = null)
		{
			TIOrbitState ref_orbit = fleet.ref_orbit;
			base.BuildSingleTrajectory_Common(fleet, (destination == null) ? ref_orbit : destination, ref_orbit.barycenter, transferTime, 0.0, false);
			base.fleetCruiseAcceleration_mps2 = (double)fleet.cruiseAcceleration_mps2;
			base.launchTime = TIDateTime.Max(transferTime, base.assignedTime);
			base.arrivalTime = transferTime;
			this.loiterDuration_s = base.launchTime.DifferenceInSeconds(base.assignedTime);
			this.prepositionDuration_s = 0.0;
			this.boostDuration_s = 0.0;
			this.decelDuration_s = 0.0;
			this.captureDuration_s = 0.0;
			this.coastDuration_s = 0.0;
			base.duration = TimeSpan.FromSeconds(base.arrivalTime.DifferenceInSeconds(TITimeState.Now()));
			this.boostDV_mps = 0.0;
			this.decelDV_mps = 0.0;
			this.Segments = new List<Trajectory_Patched.IPatchSegment>
			{
				new Trajectory_Patched.OrbitSegment
				{
					startTime = transferTime,
					barycenter = ref_orbit.barycenter,
					orbit = ref_orbit.ToOrbitalElementsState(transferTime, fleet.meanAnomaly_Rad(transferTime))
				}
			};
		}

		// Token: 0x0600475A RID: 18266 RVA: 0x001D35C0 File Offset: 0x001D17C0
		public void BuildSingleTrajectory(IMobileAsset fleet, TISpaceGameState destination, ITransferTarget originValue, ITransferTarget destinationValue, TINaturalSpaceObjectState commonBarycenter, InclinationChangeTransfer solver, double fleetAcceleration_mps2)
		{
			if (commonBarycenter == null)
			{
				commonBarycenter = originValue.barycenter().FindCommonBarycenter(destination.barycenter);
				Debug.LogError("No common barycenter when making a patched trajectory.  Defaulting to " + ((commonBarycenter != null) ? commonBarycenter.displayName : null));
			}
			base.BuildSingleTrajectory_Common(fleet, destination, commonBarycenter, solver.launchTime, solver.transitDuration_s, false);
			base.fleetCruiseAcceleration_mps2 = fleetAcceleration_mps2;
			base.launchTime = TIDateTime.Max(solver.launchTime, base.assignedTime);
			base.arrivalTime = new TIDateTime(solver.arrivalTime);
			this.loiterDuration_s = base.launchTime.DifferenceInSeconds(base.assignedTime);
			this.prepositionDuration_s = 0.0;
			this.boostDuration_s = solver.boost_DV_mps / fleetAcceleration_mps2;
			this.decelDuration_s = solver.decel_DV_mps / fleetAcceleration_mps2;
			this.captureDuration_s = 0.0;
			this.coastDuration_s = base.arrivalTime.DifferenceInSeconds(base.launchTime) - this.boostDuration_s - this.decelDuration_s;
			base.duration = TimeSpan.FromSeconds(base.arrivalTime.DifferenceInSeconds(TITimeState.Now()));
			double num = solver.intermediate_burn_DV / base.fleetCruiseAcceleration_mps2;
			TIDateTime tidateTime = new TIDateTime(solver.intermediateBurnTime, -num / 2.0);
			TIDateTime tidateTime2 = new TIDateTime(solver.intermediateBurnTime, num / 2.0);
			TIDateTime launchTime = solver.launchTime;
			TIDateTime tidateTime3 = new TIDateTime(launchTime, this.boostDuration_s);
			TIDateTime arrivalTime = solver.arrivalTime;
			TIDateTime tidateTime4 = new TIDateTime(arrivalTime, -this.decelDuration_s);
			Trajectory_Patched.OrbitSegment orbitSegment = new Trajectory_Patched.OrbitSegment
			{
				startTime = tidateTime3,
				barycenter = commonBarycenter,
				orbit = solver.outgoingOrbit,
				isImpulse = true
			};
			Trajectory_Patched.OrbitSegment orbitSegment2 = new Trajectory_Patched.OrbitSegment
			{
				startTime = tidateTime2,
				barycenter = commonBarycenter,
				orbit = solver.incomingOrbit,
				isImpulse = true
			};
			CartesianState cartesianState;
			TINaturalSpaceObjectState tinaturalSpaceObjectState;
			fleet.tryToGetLocalCartesianState(launchTime, out cartesianState, out tinaturalSpaceObjectState);
			cartesianState = cartesianState.ChangeReferenceFrame(tinaturalSpaceObjectState, commonBarycenter, launchTime);
			CartesianState cartesianState2 = orbitSegment.CartesianStateAtTime(tidateTime3, commonBarycenter);
			Trajectory_Patched.BurnSegment burnSegment = new Trajectory_Patched.BurnSegment
			{
				startTime = launchTime,
				burnDuration_s = this.boostDuration_s,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = true,
				isImpulse = true,
				barycenter = commonBarycenter,
				burnDescription = new BurnBezierDescription
				{
					startPosition = cartesianState.positionDisplay,
					endPosition = cartesianState2.positionDisplay,
					startVelocityControlPoint = cartesianState.positionDisplay + cartesianState.velocityDisplay * this.boostDuration_s / 3.0,
					endVelocityControlPoint = cartesianState2.positionDisplay - cartesianState2.velocityDisplay * this.boostDuration_s / 3.0
				}
			};
			CartesianState cartesianState3 = orbitSegment2.CartesianStateAtTime(tidateTime4, commonBarycenter);
			TIOrbitState tiorbitState = destinationValue as TIOrbitState;
			CartesianState cartesianState4;
			if (tiorbitState != null)
			{
				TIDateTime tidateTime5 = new TIDateTime(base.arrivalTime, -this.decelDuration_s / 2.0);
				Vector3d position = orbitSegment2.CartesianStateAtTime(tidateTime5, commonBarycenter).position;
				double num2 = TISpaceAssetState.CalculateMeanAnomalyFromPosition(new OrbitalElementsState(tiorbitState, 0.0, tidateTime5.ExportTime()), tiorbitState.barycenter, position, tidateTime5, fleet.faction.isActivePlayer);
				cartesianState4 = tiorbitState.ToOrbitalElementsState(tidateTime5, num2).ToCartesianStateAtTime(arrivalTime.ExportTime(), tiorbitState.barycenter.mass_kg).ChangeReferenceFrame(tiorbitState.barycenter, commonBarycenter, arrivalTime);
			}
			else
			{
				cartesianState4 = Trajectory.GetDestinationCartesianAroundCommonBarycenterAtTime(destinationValue, arrivalTime, commonBarycenter, fleet.faction, null, 0.0);
			}
			Trajectory_Patched.BurnSegment burnSegment2 = new Trajectory_Patched.BurnSegment
			{
				startTime = tidateTime4,
				burnDuration_s = this.decelDuration_s,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = false,
				isImpulse = true,
				barycenter = commonBarycenter,
				burnDescription = new BurnBezierDescription
				{
					startPosition = cartesianState3.positionDisplay,
					endPosition = cartesianState4.positionDisplay,
					startVelocityControlPoint = cartesianState3.positionDisplay + cartesianState3.velocityDisplay * this.decelDuration_s / 3.0,
					endVelocityControlPoint = cartesianState4.positionDisplay - cartesianState4.velocityDisplay * this.decelDuration_s / 3.0
				}
			};
			CartesianState cartesianState5 = orbitSegment.GlobalCartesianStateAtTime(tidateTime) - commonBarycenter.ToGlobalCartesianStateAtTime(tidateTime);
			cartesianState5.position = commonBarycenter.SpatialRotation * cartesianState5.position;
			cartesianState5.velocity = commonBarycenter.SpatialRotation * cartesianState5.velocity;
			CartesianState cartesianState6 = orbitSegment2.GlobalCartesianStateAtTime(tidateTime2) - commonBarycenter.ToGlobalCartesianStateAtTime(tidateTime2);
			cartesianState6.position = commonBarycenter.SpatialRotation * cartesianState6.position;
			cartesianState6.velocity = commonBarycenter.SpatialRotation * cartesianState6.velocity;
			Trajectory_Patched.BurnSegment burnSegment3 = new Trajectory_Patched.BurnSegment
			{
				startTime = tidateTime,
				burnDuration_s = num,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = (destinationValue.a_m() > originValue.a_m()),
				isImpulse = true,
				barycenter = commonBarycenter,
				burnDescription = new BurnBezierDescription
				{
					startPosition = cartesianState5.positionDisplay,
					endPosition = cartesianState6.positionDisplay,
					startVelocityControlPoint = cartesianState5.positionDisplay + cartesianState5.velocityDisplay * num / 3.0,
					endVelocityControlPoint = cartesianState6.positionDisplay - cartesianState6.velocityDisplay * num / 3.0
				}
			};
			List<Trajectory_Patched.BurnSegment> list = this.AdjustBurnSegmentToAvoidCollision(burnSegment3, commonBarycenter);
			this.Segments = new List<Trajectory_Patched.IPatchSegment> { burnSegment, orbitSegment };
			this.Segments.AddRange(list);
			this.Segments.Add(orbitSegment2);
			this.Segments.Add(burnSegment2);
			TIDateTime startTime = this.Segments[0].startTime;
			TIDateTime tidateTime6 = solver.arrivalTime;
			Trajectory_Patched.IPatchSegmentWithEndTime patchSegmentWithEndTime = this.Segments[this.Segments.Count - 1] as Trajectory_Patched.IPatchSegmentWithEndTime;
			if (patchSegmentWithEndTime != null)
			{
				tidateTime6 = patchSegmentWithEndTime.endTime;
			}
			this.CorrectLaunchAndArrivalTime(startTime, tidateTime6, fleet.faction);
			this.UpdateDestinationOrbitWhenTargetingFleetInMotion();
			this.boostDV_mps = this.Segments.Sum<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.boostDV_mps);
			this.decelDV_mps = this.Segments.Sum<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.decelDV_mps);
		}

		// Token: 0x0600475B RID: 18267 RVA: 0x001D3CA0 File Offset: 0x001D1EA0
		public override void BuildSingleTrajectory(IMobileAsset fleet, TISpaceGameState destination, ITransferTarget originValue, ITransferTarget destinationValue, TINaturalSpaceObjectState commonBarycenter, TrajectorySolver solver, double fleetCruiseAcceleration_mps2)
		{
			PatchedTransfer patchedTransfer = solver as PatchedTransfer;
			if (commonBarycenter == null)
			{
				commonBarycenter = originValue.barycenter().FindCommonBarycenter(destination.barycenter);
				Debug.LogError("Patched transfer lacked a common barycenter.  Defaulting to " + ((commonBarycenter != null) ? commonBarycenter.displayName : null));
			}
			base.BuildSingleTrajectory_Common(fleet, destination, commonBarycenter, patchedTransfer.launchTime, patchedTransfer.transitDuration_s, false);
			this.boostDV_mps = patchedTransfer.boost_DV_mps;
			this.decelDV_mps = patchedTransfer.decel_DV_mps;
			this.boostDuration_s = patchedTransfer.boost_DV_mps / fleetCruiseAcceleration_mps2;
			this.decelDuration_s = patchedTransfer.decel_DV_mps / fleetCruiseAcceleration_mps2;
			base.fleetCruiseAcceleration_mps2 = fleetCruiseAcceleration_mps2;
			this.Segments = new List<Trajectory_Patched.IPatchSegment>();
			TISpaceFleetState tispaceFleetState = fleet as TISpaceFleetState;
			if (tispaceFleetState != null && tispaceFleetState.transferAssigned && tispaceFleetState.trajectory.launchTime <= TITimeState.Now())
			{
				Trajectory_Patched trajectory_Patched = tispaceFleetState.trajectory as Trajectory_Patched;
				if (trajectory_Patched != null)
				{
					TIDateTime launchTime = solver.launchTime;
					TIDateTime tidateTime = TITimeState.Now();
					List<Trajectory_Patched.IPatchSegment> list = new List<Trajectory_Patched.IPatchSegment>();
					foreach (Trajectory_Patched.IPatchSegment patchSegment in trajectory_Patched.Segments)
					{
						if (patchSegment.startTime < tidateTime)
						{
							list.Clear();
						}
						if (patchSegment.startTime > launchTime)
						{
							break;
						}
						list.Add(patchSegment);
					}
					list.ForEach(delegate(Trajectory_Patched.IPatchSegment x)
					{
						x.interruptible = true;
					});
					if (list.Count<Trajectory_Patched.IPatchSegment>() > 0)
					{
						Trajectory_Patched.ISupportsReducedCopy supportsReducedCopy = list[0] as Trajectory_Patched.ISupportsReducedCopy;
						if (supportsReducedCopy != null)
						{
							list[0] = supportsReducedCopy.ReducedCopy(tidateTime, supportsReducedCopy.endTime);
						}
						int num = list.Count<Trajectory_Patched.IPatchSegment>() - 1;
						Trajectory_Patched.ISupportsReducedCopy supportsReducedCopy2 = list[num] as Trajectory_Patched.ISupportsReducedCopy;
						if (supportsReducedCopy2 != null && supportsReducedCopy2.endTime >= launchTime)
						{
							list[num] = supportsReducedCopy2.ReducedCopy(supportsReducedCopy2.startTime, launchTime);
						}
					}
					this.Segments.AddRange(list);
					if (trajectory_Patched.arrivalTime < launchTime)
					{
						OrbitalElementsState orbitalElementsAtTime = trajectory_Patched.GetOrbitalElementsAtTime(trajectory_Patched.arrivalTime);
						TINaturalSpaceObjectState barycenterAtTime = trajectory_Patched.GetBarycenterAtTime(trajectory_Patched.arrivalTime);
						if (orbitalElementsAtTime.eccentricity < 1.0)
						{
							this.Segments.Add(new Trajectory_Patched.OrbitSegment
							{
								startTime = trajectory_Patched.arrivalTime,
								barycenter = barycenterAtTime,
								orbit = orbitalElementsAtTime,
								interruptible = true
							});
						}
						else
						{
							this.Segments.Add(new Trajectory_Patched.HyperbolicOrbitSegment
							{
								startTime = trajectory_Patched.arrivalTime,
								barycenter = barycenterAtTime,
								orbit = orbitalElementsAtTime,
								interruptible = true
							});
						}
					}
					base.launchTime = tidateTime;
				}
			}
			TIDateTime tidateTime2 = TITimeState.Now();
			for (int i = 0; i < patchedTransfer.transferSegments.Count; i++)
			{
				IPatchedTransferSegment patchedTransferSegment = patchedTransfer.transferSegments[i];
				MicrothrustTransferSegment microthrustTransferSegment = patchedTransferSegment as MicrothrustTransferSegment;
				if (microthrustTransferSegment != null)
				{
					Trajectory_Patched.MicrothrustSegment microthrustSegment = this.CreateMicrothrustSegment(microthrustTransferSegment, tidateTime2);
					if (microthrustSegment != null)
					{
						this.Segments.Add(microthrustSegment);
					}
				}
				else
				{
					MicrothrustTransferSegmentLERP microthrustTransferSegmentLERP = patchedTransferSegment as MicrothrustTransferSegmentLERP;
					if (microthrustTransferSegmentLERP != null)
					{
						Trajectory_Patched.MicrothrustLERPSegment microthrustLERPSegment = this.CreateMicrothrustLERPSegment(microthrustTransferSegmentLERP, tidateTime2);
						if (microthrustLERPSegment != null)
						{
							this.Segments.Add(microthrustLERPSegment);
						}
					}
					else
					{
						ImpulseTransferSegment impulseTransferSegment = patchedTransferSegment as ImpulseTransferSegment;
						if (impulseTransferSegment != null)
						{
							ValueTuple<TIDateTime, TIDateTime> burnTimeBounds = this.GetBurnTimeBounds(patchedTransfer, i, destinationValue);
							List<Trajectory_Patched.IPatchSegment> list2 = this.CreateImpulseSegments(impulseTransferSegment, patchedTransfer.transferSegments, ref i, originValue, destinationValue, ref tidateTime2, burnTimeBounds);
							if (list2 != null)
							{
								this.Segments.AddRange(list2);
							}
						}
						else
						{
							BurnTransferSegment burnTransferSegment = patchedTransferSegment as BurnTransferSegment;
							if (burnTransferSegment != null)
							{
								List<Trajectory_Patched.IPatchSegment> list3 = this.CreateBurnSegments(burnTransferSegment, patchedTransfer.transferSegments, ref i, originValue, destinationValue, ref tidateTime2);
								if (list3 != null)
								{
									this.Segments.AddRange(list3);
								}
							}
							else
							{
								ThreeImpulseTransferSegment threeImpulseTransferSegment = patchedTransferSegment as ThreeImpulseTransferSegment;
								if (threeImpulseTransferSegment != null)
								{
									ValueTuple<TIDateTime, TIDateTime> burnTimeBounds2 = this.GetBurnTimeBounds(patchedTransfer, i, destinationValue);
									List<Trajectory_Patched.IPatchSegment> list4 = this.CreateThreeImpulseTransferSegments(threeImpulseTransferSegment, patchedTransfer.transferSegments, ref i, originValue, destinationValue, ref tidateTime2, burnTimeBounds2);
									if (list4 != null)
									{
										this.Segments.AddRange(list4);
									}
								}
								else
								{
									TorchTransferSegment torchTransferSegment = patchedTransferSegment as TorchTransferSegment;
									if (torchTransferSegment != null)
									{
										Trajectory_Patched.IPatchSegment patchSegment2 = this.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>();
										Vector3d vector3d;
										if (patchSegment2 == null)
										{
											vector3d = fleet.GetGlobalPositionAtTime(patchedTransferSegment.startTime);
										}
										else
										{
											vector3d = patchSegment2.GlobalPositionAtTime(patchedTransferSegment.startTime);
										}
										Trajectory_Patched.MicrothrustSegment microthrustSegment2 = null;
										if (i + 1 < patchedTransfer.transferSegments.Count)
										{
											MicrothrustTransferSegment microthrustTransferSegment2 = patchedTransfer.transferSegments[i + 1] as MicrothrustTransferSegment;
											microthrustSegment2 = this.CreateMicrothrustSegment(microthrustTransferSegment2, torchTransferSegment.endTime);
										}
										List<Trajectory_Patched.IPatchSegment> list5 = this.CreateTorchSegments(torchTransferSegment, vector3d, microthrustSegment2, destinationValue, originValue.barycenter());
										if (list5 != null)
										{
											this.Segments.AddRange(list5);
											if (microthrustSegment2 != null)
											{
												this.Segments.Add(microthrustSegment2);
												i++;
											}
										}
									}
								}
							}
						}
					}
				}
				base.duration = TimeSpan.FromSeconds(base.arrivalTime.DifferenceInSeconds(TITimeState.Now()));
			}
			TIDateTime tidateTime3 = this.Segments[this.Segments.Count - 1].startTime;
			for (int j = this.Segments.Count - 2; j >= 0; j--)
			{
				if (this.Segments[j].startTime >= tidateTime3)
				{
					this.Segments.RemoveAt(j);
				}
				else
				{
					tidateTime3 = this.Segments[j].startTime;
				}
			}
			List<int> list6 = new List<int>();
			TIDateTime tidateTime4 = this.Segments[0].startTime;
			for (int k = 0; k < this.Segments.Count; k++)
			{
				TIDateTime tidateTime5 = base.arrivalTime;
				if (k < this.Segments.Count - 1)
				{
					tidateTime5 = this.Segments[k + 1].startTime;
				}
				Trajectory_Patched.BurnSegment burnSegment = this.Segments[k] as Trajectory_Patched.BurnSegment;
				if (burnSegment != null)
				{
					if (tidateTime4 >= burnSegment.endTime)
					{
						list6.Add(k);
					}
					else if (!burnSegment.interruptible)
					{
						tidateTime4 = burnSegment.endTime;
					}
				}
				else if (tidateTime4 >= tidateTime5)
				{
					list6.Add(k);
				}
			}
			if (list6.Count == this.Segments.Count)
			{
				Log.Error("Trajectory_Patched: attempting to remove all segments due to previous segments ending after they end, or the segment having zero duration.  Trajectories without segments would fail, so we won't delete any.", Array.Empty<object>());
			}
			else
			{
				for (int l = list6.Count - 1; l >= 0; l--)
				{
					this.Segments.RemoveAt(list6[l]);
				}
			}
			TIDateTime tidateTime6 = patchedTransfer.arrivalTime;
			Trajectory_Patched.MicrothrustSegment microthrustSegment3 = this.Segments[this.Segments.Count - 1] as Trajectory_Patched.MicrothrustSegment;
			if (microthrustSegment3 != null && base.destinationFleet != null && MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(base.destinationFleet, fleet.faction) && base.destinationFleet.trajectory.arrivalTime > microthrustSegment3.endTime && base.destinationFleet.trajectory.destination.ref_orbit != null)
			{
				Trajectory_Patched.OrbitSegment orbitSegment = new Trajectory_Patched.OrbitSegment
				{
					startTime = microthrustSegment3.endTime,
					barycenter = microthrustSegment3.barycenter,
					orbit = base.destinationFleet.trajectory.destination.ref_orbit.ToOrbitalElementsState(base.destinationFleet.trajectory.arrivalTime, base.destinationFleet.trajectory.getDestinationMeanAnomalyAtArrival())
				};
				this.Segments.Add(orbitSegment);
				tidateTime6 = base.destinationFleet.trajectory.arrivalTime;
			}
			TIDateTime startTime = this.Segments[0].startTime;
			Trajectory_Patched.IPatchSegmentWithEndTime patchSegmentWithEndTime = this.Segments[this.Segments.Count - 1] as Trajectory_Patched.IPatchSegmentWithEndTime;
			if (patchSegmentWithEndTime != null)
			{
				tidateTime6 = patchSegmentWithEndTime.endTime;
			}
			this.CorrectLaunchAndArrivalTime(startTime, tidateTime6, fleet.faction);
			this.UpdateDestinationOrbitWhenTargetingFleetInMotion();
			this.boostDV_mps = this.Segments.Sum<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.boostDV_mps);
			this.decelDV_mps = this.Segments.Sum<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.decelDV_mps);
		}

		// Token: 0x0600475C RID: 18268 RVA: 0x001D4518 File Offset: 0x001D2718
		public void RecalculateCommonBarycenter()
		{
			base.commonBarycenter = this.Segments.Aggregate(this.Segments[0].barycenter, (TINaturalSpaceObjectState a, Trajectory_Patched.IPatchSegment b) => a.FindCommonBarycenter(b.barycenter));
		}

		// Token: 0x0600475D RID: 18269 RVA: 0x001D4568 File Offset: 0x001D2768
		private void CorrectLaunchAndArrivalTime(TIDateTime newLaunchTime, TIDateTime newArrivalTime, TIFactionState ourFaction)
		{
			base.launchTime = new TIDateTime(newLaunchTime);
			this.loiterDuration_s = base.launchTime.DifferenceInSeconds(base.assignedTime);
			base.arrivalTime = new TIDateTime(newArrivalTime);
			base.launchPosition = base.fleet.GetGlobalPositionAtTime(base.launchTime);
			base.destinationPosition = base.DestinationPositionAtTime(base.arrivalTime, ourFaction);
		}

		// Token: 0x0600475E RID: 18270 RVA: 0x001D45CE File Offset: 0x001D27CE
		private double OrbitPeriod_s(double a, double mu)
		{
			return 6.283185307179586 * Mathd.Sqrt(a * a * a / mu);
		}

		// Token: 0x0600475F RID: 18271 RVA: 0x001D45E8 File Offset: 0x001D27E8
		[return: TupleElementNames(new string[] { "earliestBurnStartTime", "latestBurnEndTime" })]
		private ValueTuple<TIDateTime, TIDateTime> GetBurnTimeBounds(PatchedTransfer patchedSolver, int segmentIndex, ITransferTarget destinationValue)
		{
			TIDateTime tidateTime = null;
			TIDateTime tidateTime2 = null;
			IPatchedTransferSegment patchedTransferSegment = patchedSolver.transferSegments[segmentIndex];
			if (segmentIndex == 0)
			{
				OrbitalElementsState orbitalElementsState;
				TINaturalSpaceObjectState tinaturalSpaceObjectState;
				bool flag;
				base.fleet.getOrbitalElementsState(patchedTransferSegment.startTime, out orbitalElementsState, out tinaturalSpaceObjectState, out flag);
				if (orbitalElementsState.eccentricity < 1.0 && orbitalElementsState.OrbitalPeriod(tinaturalSpaceObjectState.mass_kg) < 315569240.0)
				{
					tidateTime = new TIDateTime(patchedTransferSegment.startTime, -orbitalElementsState.OrbitalPeriod(tinaturalSpaceObjectState.mass_kg) / 4.0);
				}
			}
			else
			{
				IPatchedTransferSegment patchedTransferSegment2 = patchedSolver.transferSegments[segmentIndex - 1];
				bool flag2 = false;
				MicrothrustTransferSegment microthrustTransferSegment = patchedTransferSegment2 as MicrothrustTransferSegment;
				if (microthrustTransferSegment != null)
				{
					flag2 = true;
					double mu = microthrustTransferSegment.barycenter.mu;
					double endRadius_m = microthrustTransferSegment.endRadius_m;
					tidateTime = new TIDateTime(patchedTransferSegment2.endTime, -this.OrbitPeriod_s(endRadius_m, mu) / 4.0);
				}
				else
				{
					MicrothrustTransferSegmentLERP microthrustTransferSegmentLERP = patchedTransferSegment2 as MicrothrustTransferSegmentLERP;
					if (microthrustTransferSegmentLERP != null)
					{
						flag2 = true;
						double mu2 = microthrustTransferSegmentLERP.barycenter.mu;
						double radius_m = microthrustTransferSegmentLERP.end.radius_m;
						tidateTime = new TIDateTime(patchedTransferSegment2.endTime, -this.OrbitPeriod_s(radius_m, mu2) / 4.0);
					}
					else
					{
						tidateTime = new TIDateTime(patchedTransferSegment2.endTime);
					}
				}
				if (flag2 && segmentIndex >= 2)
				{
					IPatchedTransferSegment patchedTransferSegment3 = patchedSolver.transferSegments[segmentIndex - 2];
					MicrothrustTransferSegment microthrustTransferSegment2 = patchedTransferSegment3 as MicrothrustTransferSegment;
					if (microthrustTransferSegment2 != null)
					{
						double mu3 = microthrustTransferSegment2.barycenter.mu;
						double endRadius_m2 = microthrustTransferSegment2.endRadius_m;
						tidateTime = TIDateTime.Max(tidateTime, new TIDateTime(patchedTransferSegment3.endTime, -this.OrbitPeriod_s(endRadius_m2, mu3) / 4.0));
					}
					else
					{
						MicrothrustTransferSegmentLERP microthrustTransferSegmentLERP2 = patchedTransferSegment3 as MicrothrustTransferSegmentLERP;
						if (microthrustTransferSegmentLERP2 != null)
						{
							double mu4 = microthrustTransferSegmentLERP2.barycenter.mu;
							double radius_m2 = microthrustTransferSegmentLERP2.end.radius_m;
							tidateTime = TIDateTime.Max(tidateTime, new TIDateTime(patchedTransferSegment3.endTime, -this.OrbitPeriod_s(radius_m2, mu4) / 4.0));
						}
						else
						{
							tidateTime = TIDateTime.Max(tidateTime, new TIDateTime(patchedTransferSegment3.endTime));
						}
					}
				}
			}
			if (tidateTime == null)
			{
				tidateTime = TITimeState.Now();
			}
			else
			{
				tidateTime = TIDateTime.Max(tidateTime, TITimeState.Now());
			}
			if (segmentIndex >= patchedSolver.transferSegments.Count - 1)
			{
				OrbitalElementsState orbitalElementsState2;
				TINaturalSpaceObjectState tinaturalSpaceObjectState2;
				if (base.destinationFleet != null && base.destinationFleet.transferAssigned && base.destinationFleet.trajectory.launchTime < patchedTransferSegment.endTime && base.destinationFleet.trajectory.launchTime >= TITimeState.Now())
				{
					bool flag;
					base.destinationFleet.getOrbitalElementsState(TITimeState.Now(), out orbitalElementsState2, out tinaturalSpaceObjectState2, out flag);
				}
				else
				{
					bool flag;
					destinationValue.getOrbitalElementsState(patchedTransferSegment.endTime, out orbitalElementsState2, out tinaturalSpaceObjectState2, out flag);
				}
				if (!tinaturalSpaceObjectState2.isLagrangePointState && orbitalElementsState2.eccentricity < 1.0)
				{
					double num = orbitalElementsState2.OrbitalPeriod(tinaturalSpaceObjectState2.mass_kg);
					if (!double.IsNaN(num) && !double.IsInfinity(num) && num < 631138480.0)
					{
						tidateTime2 = new TIDateTime(patchedTransferSegment.endTime, num / 4.0);
					}
				}
			}
			else
			{
				IPatchedTransferSegment patchedTransferSegment4 = patchedSolver.transferSegments[segmentIndex + 1];
				bool flag3 = false;
				MicrothrustTransferSegment microthrustTransferSegment3 = patchedTransferSegment4 as MicrothrustTransferSegment;
				if (microthrustTransferSegment3 != null)
				{
					flag3 = true;
					double mu5 = microthrustTransferSegment3.barycenter.mu;
					double startRadius_m = microthrustTransferSegment3.startRadius_m;
					tidateTime2 = new TIDateTime(patchedTransferSegment4.startTime, this.OrbitPeriod_s(startRadius_m, mu5) / 4.0);
				}
				else
				{
					MicrothrustTransferSegmentLERP microthrustTransferSegmentLERP3 = patchedTransferSegment4 as MicrothrustTransferSegmentLERP;
					if (microthrustTransferSegmentLERP3 != null)
					{
						flag3 = true;
						double mu6 = microthrustTransferSegmentLERP3.barycenter.mu;
						double radius_m3 = microthrustTransferSegmentLERP3.start.radius_m;
						tidateTime2 = new TIDateTime(patchedTransferSegment4.startTime, this.OrbitPeriod_s(radius_m3, mu6) / 4.0);
					}
					else
					{
						tidateTime2 = new TIDateTime(patchedTransferSegment4.startTime);
					}
				}
				if (flag3 && segmentIndex < patchedSolver.transferSegments.Count - 2)
				{
					IPatchedTransferSegment patchedTransferSegment5 = patchedSolver.transferSegments[segmentIndex + 2];
					MicrothrustTransferSegment microthrustTransferSegment4 = patchedTransferSegment5 as MicrothrustTransferSegment;
					if (microthrustTransferSegment4 != null)
					{
						double mu7 = microthrustTransferSegment4.barycenter.mu;
						double startRadius_m2 = microthrustTransferSegment4.startRadius_m;
						tidateTime2 = TIDateTime.Min(tidateTime2, new TIDateTime(patchedTransferSegment5.startTime, this.OrbitPeriod_s(startRadius_m2, mu7) / 4.0));
					}
					else
					{
						MicrothrustTransferSegmentLERP microthrustTransferSegmentLERP4 = patchedTransferSegment5 as MicrothrustTransferSegmentLERP;
						if (microthrustTransferSegmentLERP4 != null)
						{
							double mu8 = microthrustTransferSegmentLERP4.barycenter.mu;
							double radius_m4 = microthrustTransferSegmentLERP4.start.radius_m;
							tidateTime2 = TIDateTime.Min(tidateTime2, new TIDateTime(patchedTransferSegment5.startTime, this.OrbitPeriod_s(radius_m4, mu8) / 4.0));
						}
						else
						{
							tidateTime2 = TIDateTime.Min(tidateTime2, new TIDateTime(patchedTransferSegment5.startTime));
						}
					}
				}
			}
			return new ValueTuple<TIDateTime, TIDateTime>(tidateTime, tidateTime2);
		}

		// Token: 0x06004760 RID: 18272 RVA: 0x001D4AC8 File Offset: 0x001D2CC8
		[return: TupleElementNames(new string[] { "beforeOrbitPeriod_s", "afterOrbitPeriod_s" })]
		private ValueTuple<double, double> GetOrbitPeriodsBeforeAndAfterSegment(PatchedTransfer patchedSolver, int segmentIndex, ITransferTarget destinationValue)
		{
			IPatchedTransferSegment patchedTransferSegment = patchedSolver.transferSegments[segmentIndex];
			double num = double.PositiveInfinity;
			if (segmentIndex == 0)
			{
				OrbitalElementsState orbitalElementsState;
				TINaturalSpaceObjectState tinaturalSpaceObjectState;
				bool flag;
				base.fleet.getOrbitalElementsState(patchedTransferSegment.startTime, out orbitalElementsState, out tinaturalSpaceObjectState, out flag);
				if (orbitalElementsState.eccentricity < 1.0)
				{
					num = orbitalElementsState.OrbitalPeriod(tinaturalSpaceObjectState.mass_kg);
				}
			}
			else
			{
				MicrothrustTransferSegment microthrustTransferSegment = patchedSolver.transferSegments[segmentIndex - 1] as MicrothrustTransferSegment;
				if (microthrustTransferSegment != null)
				{
					double mu = microthrustTransferSegment.barycenter.mu;
					double endRadius_m = microthrustTransferSegment.endRadius_m;
					num = 6.283185307179586 * Mathd.Sqrt(endRadius_m * endRadius_m * endRadius_m / mu);
				}
				else
				{
					MicrothrustTransferSegmentLERP microthrustTransferSegmentLERP = patchedSolver.transferSegments[segmentIndex - 1] as MicrothrustTransferSegmentLERP;
					if (microthrustTransferSegmentLERP != null)
					{
						double mu2 = microthrustTransferSegmentLERP.barycenter.mu;
						double radius_m = microthrustTransferSegmentLERP.end.radius_m;
						num = 6.283185307179586 * Mathd.Sqrt(radius_m * radius_m * radius_m / mu2);
					}
				}
			}
			double num2 = double.PositiveInfinity;
			if (segmentIndex == patchedSolver.transferSegments.Count - 1)
			{
				if (base.destinationFleet != null && base.destinationFleet.transferAssigned && base.destinationFleet.trajectory.launchTime < patchedTransferSegment.endTime && base.destinationFleet.trajectory.launchTime >= TITimeState.Now())
				{
					bool flag;
					OrbitalElementsState orbitalElementsState2;
					TINaturalSpaceObjectState tinaturalSpaceObjectState2;
					base.destinationFleet.getOrbitalElementsState(TITimeState.Now(), out orbitalElementsState2, out tinaturalSpaceObjectState2, out flag);
					if (orbitalElementsState2.eccentricity < 1.0)
					{
						num2 = orbitalElementsState2.OrbitalPeriod(tinaturalSpaceObjectState2.mass_kg);
					}
				}
				else
				{
					bool flag;
					OrbitalElementsState orbitalElementsState3;
					TINaturalSpaceObjectState tinaturalSpaceObjectState3;
					destinationValue.getOrbitalElementsState(patchedTransferSegment.endTime, out orbitalElementsState3, out tinaturalSpaceObjectState3, out flag);
					if (orbitalElementsState3.eccentricity < 1.0)
					{
						num2 = orbitalElementsState3.OrbitalPeriod(tinaturalSpaceObjectState3.mass_kg);
					}
				}
			}
			else
			{
				MicrothrustTransferSegment microthrustTransferSegment2 = patchedSolver.transferSegments[segmentIndex + 1] as MicrothrustTransferSegment;
				if (microthrustTransferSegment2 != null)
				{
					double mu3 = microthrustTransferSegment2.barycenter.mu;
					double startRadius_m = microthrustTransferSegment2.startRadius_m;
					num2 = 6.283185307179586 * Mathd.Sqrt(startRadius_m * startRadius_m * startRadius_m / mu3);
				}
				else
				{
					MicrothrustTransferSegmentLERP microthrustTransferSegmentLERP2 = patchedSolver.transferSegments[segmentIndex + 1] as MicrothrustTransferSegmentLERP;
					if (microthrustTransferSegmentLERP2 != null)
					{
						double mu4 = microthrustTransferSegmentLERP2.barycenter.mu;
						double radius_m2 = microthrustTransferSegmentLERP2.start.radius_m;
						num2 = 6.283185307179586 * Mathd.Sqrt(radius_m2 * radius_m2 * radius_m2 / mu4);
					}
				}
			}
			return new ValueTuple<double, double>(num, num2);
		}

		// Token: 0x06004761 RID: 18273 RVA: 0x001D4D60 File Offset: 0x001D2F60
		private void UpdateDestinationOrbitWhenTargetingFleetInMotion()
		{
			TISpaceGameState destination = base.destination;
			TISpaceFleetState tispaceFleetState = ((destination != null) ? destination.ref_fleet : null);
			if (tispaceFleetState != null && tispaceFleetState.trajectory != null && tispaceFleetState.trajectory.arrivalTime < base.arrivalTime)
			{
				base.destinationOrbit = tispaceFleetState.trajectory.destinationOrbit;
			}
		}

		// Token: 0x06004762 RID: 18274 RVA: 0x001D4DBC File Offset: 0x001D2FBC
		private List<Trajectory_Patched.MicrothrustSegment> CreateMicrothrustSegmentsForOrbitPhasing(OrbitalElementsState orbitAtTerminalTime, TINaturalSpaceObjectState barycenterAtTerminalTime, TIDateTime terminalTime, TINaturalSpaceObjectState commonBarycenter, double fleetAcceleration_mps2, bool isGoingOut, out CartesianState cartesianStateWithRespectToCommonBarycenter, out TIDateTime centralEndOfMicrothrustTime)
		{
			List<Trajectory_Patched.MicrothrustSegment> list = new List<Trajectory_Patched.MicrothrustSegment>();
			bool flag = false;
			if (barycenterAtTerminalTime == commonBarycenter)
			{
				flag = true;
			}
			if (barycenterAtTerminalTime.barycenter != commonBarycenter)
			{
				TINaturalSpaceObjectState barycenter = barycenterAtTerminalTime.barycenter;
				if (((barycenter != null) ? barycenter.barycenter : null) != commonBarycenter)
				{
					Log.Error("Common barycenter is not common.", Array.Empty<object>());
					flag = true;
				}
			}
			if (orbitAtTerminalTime.semiMajorAxis_m <= 0.0)
			{
				Log.Error("Hyperbolic microthrust attempted.", Array.Empty<object>());
				flag = true;
			}
			if (flag)
			{
				centralEndOfMicrothrustTime = terminalTime;
				cartesianStateWithRespectToCommonBarycenter = orbitAtTerminalTime.ToCartesianStateAtTime(terminalTime.ExportTime(), barycenterAtTerminalTime.mass_kg).ChangeReferenceFrame(barycenterAtTerminalTime, commonBarycenter, terminalTime);
				return list;
			}
			MicrothrustSphere microthrustSphere = new MicrothrustSphere(fleetAcceleration_mps2, barycenterAtTerminalTime.mu, barycenterAtTerminalTime.sphereOfInfluence_m);
			CartesianState cartesianState;
			if (orbitAtTerminalTime.semiMajorAxis_m < microthrustSphere.Radius_m)
			{
				double num = Mathd.Sqrt(barycenterAtTerminalTime.mu / orbitAtTerminalTime.semiMajorAxis_m);
				TIDateTime tidateTime = new TIDateTime(terminalTime);
				TIDateTime tidateTime2 = new TIDateTime(terminalTime, microthrustSphere.GetDuration_s(num) * (double)(isGoingOut ? 1 : (-1)));
				Trajectory_Patched.MicrothrustSegment microthrustSegment = new Trajectory_Patched.MicrothrustSegment
				{
					startTime = (isGoingOut ? tidateTime : tidateTime2),
					endTime = (isGoingOut ? tidateTime2 : tidateTime),
					epochTime = new TIDateTime(terminalTime),
					barycenter = barycenterAtTerminalTime,
					eccentricity = orbitAtTerminalTime.eccentricity,
					ascendingNode_rad = orbitAtTerminalTime.longAscendingNode_Rad,
					inclination_rad = orbitAtTerminalTime.inclination_Rad,
					argP_rad = orbitAtTerminalTime.argPeriapsis_Rad,
					initialVelocity_mps = num,
					initialMeanAnomaly_rad = orbitAtTerminalTime.MeanAnomalyAtTime_Rad(terminalTime.ExportTime(), barycenterAtTerminalTime.mu),
					fleetCruiseAcceleration_mps2 = (isGoingOut ? base.fleetCruiseAcceleration_mps2 : (-base.fleetCruiseAcceleration_mps2))
				};
				list.Add(microthrustSegment);
				terminalTime = tidateTime2;
				cartesianState = microthrustSegment.CartesianStateAtTime(terminalTime, barycenterAtTerminalTime);
				cartesianState.velocity = new Vector3d(0f, 0f, 0f);
				PatchedTransfer.MoveCartesianStateOutOneBarycenter(ref cartesianState, barycenterAtTerminalTime, terminalTime);
				barycenterAtTerminalTime = barycenterAtTerminalTime.barycenter;
			}
			else
			{
				cartesianState = orbitAtTerminalTime.ToCartesianStateAtTime(terminalTime.ExportTime(), barycenterAtTerminalTime.mass_kg);
				PatchedTransfer.MoveCartesianStateOutOneBarycenter(ref cartesianState, barycenterAtTerminalTime, terminalTime);
				barycenterAtTerminalTime = barycenterAtTerminalTime.barycenter;
			}
			if (barycenterAtTerminalTime != commonBarycenter)
			{
				microthrustSphere = new MicrothrustSphere(fleetAcceleration_mps2, barycenterAtTerminalTime.mu, barycenterAtTerminalTime.sphereOfInfluence_m);
				double magnitude = cartesianState.position.magnitude;
				if (magnitude < microthrustSphere.Radius_m)
				{
					double num2 = Mathd.Sqrt(barycenterAtTerminalTime.mu / magnitude);
					TIDateTime tidateTime3 = new TIDateTime(terminalTime);
					TIDateTime tidateTime4 = new TIDateTime(terminalTime, microthrustSphere.GetDuration_s(num2) * (double)(isGoingOut ? 1 : (-1)));
					Trajectory_Patched.MicrothrustSegment microthrustSegment2 = new Trajectory_Patched.MicrothrustSegment
					{
						startTime = (isGoingOut ? tidateTime3 : tidateTime4),
						endTime = (isGoingOut ? tidateTime4 : tidateTime3),
						epochTime = new TIDateTime(terminalTime),
						barycenter = barycenterAtTerminalTime,
						eccentricity = orbitAtTerminalTime.eccentricity,
						ascendingNode_rad = orbitAtTerminalTime.longAscendingNode_Rad,
						inclination_rad = orbitAtTerminalTime.inclination_Rad,
						argP_rad = orbitAtTerminalTime.argPeriapsis_Rad,
						initialVelocity_mps = num2,
						initialMeanAnomaly_rad = orbitAtTerminalTime.MeanAnomalyAtTime_Rad(terminalTime.ExportTime(), barycenterAtTerminalTime.mu),
						fleetCruiseAcceleration_mps2 = (isGoingOut ? base.fleetCruiseAcceleration_mps2 : (-base.fleetCruiseAcceleration_mps2))
					};
					list.Add(microthrustSegment2);
					terminalTime = tidateTime4;
					cartesianState = microthrustSegment2.CartesianStateAtTime(terminalTime, barycenterAtTerminalTime);
					cartesianState.velocity = new Vector3d(0f, 0f, 0f);
					PatchedTransfer.MoveCartesianStateOutOneBarycenter(ref cartesianState, barycenterAtTerminalTime, terminalTime);
					barycenterAtTerminalTime = barycenterAtTerminalTime.barycenter;
				}
			}
			if (barycenterAtTerminalTime != commonBarycenter)
			{
				Log.Error("Trajectory_Patched: orbit phasing: CreateMicrothrustSegments(): after raising the barycenter twice, we haven't reached the common barycenter.  Should not be possible in our solar system.", Array.Empty<object>());
			}
			cartesianStateWithRespectToCommonBarycenter = cartesianState;
			centralEndOfMicrothrustTime = terminalTime;
			return list;
		}

		// Token: 0x06004763 RID: 18275 RVA: 0x001D514C File Offset: 0x001D334C
		private Trajectory_Patched.MicrothrustSegment CreateMicrothrustSegment(MicrothrustTransferSegment segment, TIDateTime prevBurnEndTime)
		{
			if (prevBurnEndTime > segment.endTime)
			{
				return null;
			}
			bool flag = segment.startRadius_m < segment.endRadius_m;
			Trajectory_Patched.MicrothrustSegment microthrustSegment = new Trajectory_Patched.MicrothrustSegment
			{
				startTime = segment.startTime,
				endTime = segment.endTime,
				epochTime = segment.startTime,
				barycenter = segment.barycenter,
				eccentricity = segment.eccentricity,
				ascendingNode_rad = segment.ascendingNode_rad,
				inclination_rad = segment.inclination_rad,
				argP_rad = segment.argP_rad,
				initialVelocity_mps = Mathd.Sqrt(segment.barycenter.mu / segment.startRadius_m),
				initialMeanAnomaly_rad = segment.startAnomaly_Rad,
				fleetCruiseAcceleration_mps2 = (flag ? base.fleetCruiseAcceleration_mps2 : (-base.fleetCruiseAcceleration_mps2)),
				interruptible = true
			};
			if (prevBurnEndTime > microthrustSegment.startTime)
			{
				microthrustSegment.startTime = prevBurnEndTime;
			}
			return microthrustSegment;
		}

		// Token: 0x06004764 RID: 18276 RVA: 0x001D523C File Offset: 0x001D343C
		private Trajectory_Patched.MicrothrustLERPSegment CreateMicrothrustLERPSegment(MicrothrustTransferSegmentLERP segment, TIDateTime prevBurnEndTime)
		{
			if (prevBurnEndTime > segment.endTime)
			{
				return null;
			}
			bool flag = segment.start.radius_m < segment.end.radius_m;
			double num = segment.endTime.DifferenceInSeconds(segment.startTime);
			double num2 = ((segment.effectiveFleetAcceleration_mps2 == 0.0) ? base.fleetCruiseAcceleration_mps2 : segment.effectiveFleetAcceleration_mps2);
			double num3 = ((segment.trueFleetAcceleration_mps2 == 0.0) ? base.fleetCruiseAcceleration_mps2 : segment.trueFleetAcceleration_mps2);
			Trajectory_Patched.MicrothrustLERPSegment microthrustLERPSegment = new Trajectory_Patched.MicrothrustLERPSegment
			{
				startTime = segment.startTime,
				endTime = segment.endTime,
				epochTime = segment.startTime,
				barycenter = segment.barycenter,
				eccentricity = segment.start.eccentricity,
				endEccentricity = segment.end.eccentricity,
				ascendingNode_rad = segment.start.ascendingNode_Rad,
				endAscendingNode_rad = segment.end.ascendingNode_Rad,
				inclination_rad = segment.start.inclination_Rad,
				endInclination_rad = segment.end.inclination_Rad,
				argP_rad = segment.start.argPeriapsis_Rad,
				endArgP_rad = segment.end.argPeriapsis_Rad,
				initialVelocity_mps = Mathd.Sqrt(segment.barycenter.mu / segment.start.radius_m),
				initialMeanAnomaly_rad = segment.start.meanAnomaly_Rad,
				fleetCruiseAcceleration_mps2 = (flag ? num2 : (-num2)),
				trueFleetAccleration_mps2 = num3,
				startRadiusCorrection_m = segment.start.radiusCorrection_m,
				endRadiusCorrection_m = segment.end.radiusCorrection_m,
				startAnomalyCorrection_rad = segment.start.meanAnomalyCorrection_Rad,
				endAnomalyCorrection_rad = segment.end.meanAnomalyCorrection_Rad,
				startAnomalySpeedCorrectionControlPoint_rad = segment.start.meanAnomalySpeedCorrection_RadPerSec * num / 3.0,
				endAnomalySpeedCorrectionControlPoint_rad = segment.end.meanAnomalySpeedCorrection_RadPerSec * num / 3.0,
				interruptible = true
			};
			if (prevBurnEndTime > microthrustLERPSegment.startTime)
			{
				microthrustLERPSegment.startTime = prevBurnEndTime;
			}
			return microthrustLERPSegment;
		}

		// Token: 0x06004765 RID: 18277 RVA: 0x001D546C File Offset: 0x001D366C
		[return: TupleElementNames(new string[] { "newEarliestStartTime", "additionalBurnDuration_s" })]
		private ValueTuple<TIDateTime, double> EarliestBurnStartTimeGivenExistingSegments(TIDateTime earliestStartTime)
		{
			double num = 0.0;
			int i = this.Segments.Count<Trajectory_Patched.IPatchSegment>() - 1;
			while (i >= 0)
			{
				if (this.Segments[i].interruptible)
				{
					Trajectory_Patched.IPatchSegmentWithEndTime patchSegmentWithEndTime = this.Segments[i] as Trajectory_Patched.IPatchSegmentWithEndTime;
					if (patchSegmentWithEndTime != null && patchSegmentWithEndTime.DV_mps > 0.0)
					{
						num += patchSegmentWithEndTime.endTime.DifferenceInSeconds(TIDateTime.Max(patchSegmentWithEndTime.startTime, earliestStartTime));
					}
					if (this.Segments[i].startTime <= earliestStartTime)
					{
						return new ValueTuple<TIDateTime, double>(earliestStartTime, num);
					}
					i--;
				}
				else
				{
					Trajectory_Patched.IPatchSegmentWithEndTime patchSegmentWithEndTime2 = this.Segments[i] as Trajectory_Patched.IPatchSegmentWithEndTime;
					if (patchSegmentWithEndTime2 != null)
					{
						return new ValueTuple<TIDateTime, double>(TIDateTime.Max(patchSegmentWithEndTime2.endTime, earliestStartTime), num);
					}
					return new ValueTuple<TIDateTime, double>(TIDateTime.Max(this.Segments[i].startTime, earliestStartTime), num);
				}
			}
			return new ValueTuple<TIDateTime, double>(earliestStartTime, num);
		}

		// Token: 0x06004766 RID: 18278 RVA: 0x001D5564 File Offset: 0x001D3764
		private List<Trajectory_Patched.IPatchSegment> CreateImpulseSegments(ImpulseTransferSegment segment, List<IPatchedTransferSegment> rawSegments, ref int segmentIndex, ITransferTarget originValue, ITransferTarget destinationValue, ref TIDateTime prevBurnEndTime, [TupleElementNames(new string[] { "earliestBurnTime", "latestBurnTime" })] ValueTuple<TIDateTime, TIDateTime> burnTimeBounds)
		{
			TINaturalSpaceObjectState barycenter = segment.barycenter;
			double boost_DV_mps = segment.lambert.boost_DV_mps;
			double decel_DV_mps = segment.lambert.decel_DV_mps;
			double num = boost_DV_mps / base.fleetCruiseAcceleration_mps2;
			double num2 = decel_DV_mps / base.fleetCruiseAcceleration_mps2;
			TIDateTime boostStartTime = ((burnTimeBounds.Item1 == null) ? new TIDateTime(segment.startTime) : TIDateTime.Max(new TIDateTime(segment.startTime), burnTimeBounds.Item1));
			this.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.interruptible && x.startTime < boostStartTime);
			double item = this.EarliestBurnStartTimeGivenExistingSegments(boostStartTime).Item2;
			num += item;
			TIDateTime tidateTime = ((burnTimeBounds.Item2 == null) ? new TIDateTime(segment.endTime) : TIDateTime.Min(new TIDateTime(segment.endTime), burnTimeBounds.Item2));
			bool flag = false;
			IPatchedTransferSegment patchedTransferSegment = null;
			foreach (IPatchedTransferSegment patchedTransferSegment2 in rawSegments)
			{
				if (patchedTransferSegment2 == segment)
				{
					flag = true;
				}
				else if (flag)
				{
					patchedTransferSegment = patchedTransferSegment2;
					break;
				}
			}
			if ((patchedTransferSegment is MicrothrustTransferSegment || patchedTransferSegment is MicrothrustTransferSegmentLERP) && patchedTransferSegment.startTime < tidateTime)
			{
				num2 += TIDateTime.Min(tidateTime, patchedTransferSegment.endTime).DifferenceInSeconds(patchedTransferSegment.startTime);
			}
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.FindLast((Trajectory_Patched.IPatchSegment x) => x.startTime < boostStartTime);
			CartesianState cartesianState;
			TINaturalSpaceObjectState tinaturalSpaceObjectState;
			if (patchSegment != null)
			{
				cartesianState = patchSegment.GlobalCartesianStateAtTime(boostStartTime).ToLocal(barycenter, boostStartTime);
				tinaturalSpaceObjectState = patchSegment.barycenter;
				Trajectory_Patched.BurnSegment burnSegment = patchSegment as Trajectory_Patched.BurnSegment;
				if (burnSegment != null)
				{
					TINaturalSpaceObjectState barycenter2 = burnSegment.barycenter;
					CartesianState cartesianState2 = burnSegment.GlobalCartesianStateAtTime(burnSegment.startTime).ToLocal(barycenter2, burnSegment.startTime);
					CartesianState cartesianState3 = burnSegment.GlobalCartesianStateAtTime(boostStartTime).ToLocal(barycenter2, boostStartTime);
					double num3 = boostStartTime.DifferenceInSeconds(burnSegment.startTime);
					Trajectory_Patched.BurnSegment burnSegment2 = new Trajectory_Patched.BurnSegment
					{
						startTime = burnSegment.startTime,
						burnDuration_s = num3,
						barycenter = barycenter2,
						burnDescription = new BurnBezierDescription(cartesianState2, cartesianState3, num3)
					};
					for (int i = 0; i < this.Segments.Count; i++)
					{
						if (this.Segments[i] == patchSegment)
						{
							this.Segments[i] = burnSegment2;
						}
					}
				}
				else
				{
					Trajectory_Patched.IPatchSegmentWithEndTime patchSegmentWithEndTime = patchSegment as Trajectory_Patched.IPatchSegmentWithEndTime;
					if (patchSegmentWithEndTime != null)
					{
						patchSegmentWithEndTime.endTime = boostStartTime;
					}
				}
			}
			else
			{
				CartesianState? cartesianState4;
				cartesianState = ((base.fleet.tryToGetGlobalCartesianState(boostStartTime) != null) ? cartesianState4.GetValueOrDefault().ToLocal(barycenter, boostStartTime) : default(CartesianState));
				tinaturalSpaceObjectState = base.fleet.localBarycenter(boostStartTime);
			}
			TIDateTime tidateTime2 = new TIDateTime(boostStartTime, num);
			bool flag2 = segment.lambert.transferOrbit.eccentricity < 1.0;
			Trajectory_Patched.IPatchSegment patchSegment2;
			if (segment.lambert.transferOrbit.eccentricity < 1.0)
			{
				patchSegment2 = new Trajectory_Patched.OrbitSegment
				{
					startTime = tidateTime2,
					barycenter = barycenter,
					orbit = segment.lambert.transferOrbit,
					isImpulse = flag2
				};
			}
			else
			{
				patchSegment2 = new Trajectory_Patched.HyperbolicOrbitSegment
				{
					startTime = tidateTime2,
					barycenter = barycenter,
					orbit = segment.lambert.transferOrbit,
					isTorch = !flag2
				};
			}
			CartesianState cartesianState5 = patchSegment2.GlobalCartesianStateAtTime(tidateTime2).ToLocal(barycenter, tidateTime2);
			Trajectory_Patched.MicrothrustSegment microthrustSegment = null;
			for (int j = segmentIndex + 1; j < rawSegments.Count; j++)
			{
				if (rawSegments[j].startTime <= tidateTime)
				{
					microthrustSegment = this.CreateMicrothrustSegment(rawSegments[j] as MicrothrustTransferSegment, tidateTime);
					segmentIndex = j;
				}
			}
			CartesianState cartesianState6;
			TINaturalSpaceObjectState tinaturalSpaceObjectState2;
			if (microthrustSegment == null)
			{
				TIOrbitState tiorbitState = destinationValue as TIOrbitState;
				if (tiorbitState != null)
				{
					TIDateTime tidateTime3 = new TIDateTime(tidateTime, -num2 * 0.5);
					Vector3d position = patchSegment2.GlobalCartesianStateAtTime(tidateTime3).ToLocal(tiorbitState.barycenter, tidateTime3).position;
					OrbitalElementsState orbitalElementsState = tiorbitState.ToOrbitalElementsState(tidateTime3, 0.0);
					orbitalElementsState.meanAnomalyAtEpoch_Rad = TISpaceAssetState.CalculateMeanAnomalyFromPosition(orbitalElementsState, tiorbitState.barycenter, position, tidateTime3, base.fleet.faction.isActivePlayer);
					orbitalElementsState.epoch = tidateTime3.ExportTime();
					cartesianState6 = orbitalElementsState.ToCartesianStateAtTime(tidateTime.ExportTime(), tiorbitState.barycenter.mass_kg).ChangeReferenceFrame(tiorbitState.barycenter, barycenter, tidateTime);
				}
				else
				{
					cartesianState6 = Trajectory.GetDestinationCartesianAroundCommonBarycenterAtTime(destinationValue, tidateTime, base.commonBarycenter, base.fleet.faction, null, 0.0);
				}
				segmentIndex = rawSegments.Count;
				if (base.destinationFleet != null && base.destinationFleet.transferAssigned && base.destinationFleet.trajectory.launchTime <= TITimeState.Now())
				{
					tinaturalSpaceObjectState2 = base.destinationFleet.trajectory.GetBarycenterAtTime(tidateTime);
				}
				else
				{
					tinaturalSpaceObjectState2 = destinationValue.barycenter();
				}
			}
			else
			{
				cartesianState6 = microthrustSegment.GlobalCartesianStateAtTime(tidateTime).ToLocal(barycenter, tidateTime);
				tinaturalSpaceObjectState2 = microthrustSegment.barycenter;
				num2 += tidateTime.DifferenceInSeconds(microthrustSegment.startTime);
			}
			TIDateTime tidateTime4 = new TIDateTime(tidateTime, -num2);
			CartesianState cartesianState7 = patchSegment2.GlobalCartesianStateAtTime(tidateTime4).ToLocal(barycenter, tidateTime4);
			Trajectory_Patched.BurnSegment burnSegment3 = new Trajectory_Patched.BurnSegment
			{
				startTime = boostStartTime,
				burnDuration_s = num,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = true,
				isImpulse = flag2,
				isTorch = !flag2,
				barycenter = segment.barycenter,
				burnDescription = new BurnBezierDescription(cartesianState, cartesianState5, num)
			};
			List<Trajectory_Patched.BurnSegment> list = this.AdjustBurnSegmentToAvoidCollision(burnSegment3, tinaturalSpaceObjectState);
			Trajectory_Patched.BurnSegment burnSegment4 = new Trajectory_Patched.BurnSegment
			{
				startTime = tidateTime4,
				burnDuration_s = num2,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = false,
				isImpulse = flag2,
				isTorch = !flag2,
				barycenter = segment.barycenter,
				burnDescription = new BurnBezierDescription(cartesianState7, cartesianState6, num2)
			};
			List<Trajectory_Patched.BurnSegment> list2 = this.AdjustBurnSegmentToAvoidCollision(burnSegment4, tinaturalSpaceObjectState2);
			prevBurnEndTime = tidateTime;
			List<Trajectory_Patched.IPatchSegment> list3 = this.AdjustImpulseTrajectoryToReachPeriapsis(list, patchSegment2, list2);
			if (microthrustSegment != null)
			{
				list3.Add(microthrustSegment);
			}
			return list3;
		}

		// Token: 0x06004767 RID: 18279 RVA: 0x001D5C18 File Offset: 0x001D3E18
		private List<Trajectory_Patched.IPatchSegment> AdjustImpulseTrajectoryToReachPeriapsis(List<Trajectory_Patched.BurnSegment> boostSegments, Trajectory_Patched.IPatchSegment orbitSegment, List<Trajectory_Patched.BurnSegment> decelSegments)
		{
			Trajectory_Patched.OrbitSegment orbitSegment2 = orbitSegment as Trajectory_Patched.OrbitSegment;
			if (orbitSegment2 == null || boostSegments.Count < 1 || decelSegments.Count < 1)
			{
				Log.Error(string.Concat(new string[]
				{
					"Failed to adjust impulse trajectory to reach periapsis.  orbitSegment = ",
					(orbitSegment != null) ? orbitSegment.ToString() : null,
					", boost and decel count = ",
					boostSegments.Count.ToString(),
					" and ",
					decelSegments.Count.ToString()
				}), Array.Empty<object>());
				List<Trajectory_Patched.IPatchSegment> list = new List<Trajectory_Patched.IPatchSegment>();
				list.AddRange(boostSegments);
				list.Add(orbitSegment);
				list.AddRange(decelSegments);
				return list;
			}
			Trajectory_Patched.BurnSegment burnSegment = boostSegments.Last<Trajectory_Patched.BurnSegment>();
			Trajectory_Patched.BurnSegment burnSegment2 = decelSegments.First<Trajectory_Patched.BurnSegment>();
			OrbitalElementsState orbit = orbitSegment2.orbit;
			TINaturalSpaceObjectState barycenter = orbitSegment.barycenter;
			TIDateTime tidateTime = new TIDateTime(orbit.NextTimeAtMeanAnomaly(0.0, burnSegment.startTime.ExportTime(), barycenter.mass_kg));
			CartesianState cartesianState = orbit.ToCartesianStateAtMeanAnomaly(0.0, barycenter.mass_kg);
			Vector3d vector3d = burnSegment.burnDescription.LocationInBurn(tidateTime.DifferenceInSeconds(burnSegment.startTime), burnSegment.burnDuration_s);
			if (tidateTime > burnSegment.startTime && tidateTime < burnSegment.endTime && (vector3d.sqrMagnitude < cartesianState.position.sqrMagnitude || Vector3d.Dot(in vector3d, in cartesianState.position) < 0.0))
			{
				CartesianState cartesianState2 = burnSegment.GlobalCartesianStateAtTime(burnSegment.startTime).ToLocal(burnSegment.barycenter, burnSegment.startTime);
				CartesianState cartesianState3 = cartesianState.ChangeReferenceFrame(barycenter, burnSegment.barycenter, tidateTime);
				CartesianState cartesianState4 = burnSegment.GlobalCartesianStateAtTime(burnSegment.endTime).ToLocal(barycenter, burnSegment.endTime);
				double num = tidateTime.DifferenceInSeconds(burnSegment.startTime);
				double num2 = burnSegment.endTime.DifferenceInSeconds(tidateTime);
				Trajectory_Patched.BurnSegment burnSegment3 = new Trajectory_Patched.BurnSegment
				{
					startTime = burnSegment.startTime,
					burnDuration_s = num,
					fleetAccel_mps2 = burnSegment.fleetAccel_mps2,
					isBoost = burnSegment.isBoost,
					barycenter = burnSegment.barycenter,
					burnDescription = new BurnBezierDescription(cartesianState2, cartesianState3, num)
				};
				Trajectory_Patched.BurnSegment burnSegment4 = new Trajectory_Patched.BurnSegment
				{
					startTime = tidateTime,
					burnDuration_s = num2,
					fleetAccel_mps2 = burnSegment.fleetAccel_mps2,
					isBoost = burnSegment.isBoost,
					barycenter = barycenter,
					burnDescription = new BurnBezierDescription(cartesianState, cartesianState4, num2)
				};
				List<Trajectory_Patched.BurnSegment> range = boostSegments.GetRange(0, boostSegments.Count - 1);
				List<Trajectory_Patched.IPatchSegment> list2 = new List<Trajectory_Patched.IPatchSegment>();
				list2.AddRange(range);
				list2.Add(burnSegment3);
				list2.Add(burnSegment4);
				list2.Add(orbitSegment);
				list2.AddRange(decelSegments);
				return list2;
			}
			Vector3d vector3d2 = burnSegment2.burnDescription.LocationInBurn(tidateTime.DifferenceInSeconds(burnSegment2.startTime), burnSegment2.burnDuration_s);
			if (tidateTime > burnSegment2.startTime && tidateTime < burnSegment2.endTime && (vector3d2.sqrMagnitude < cartesianState.position.sqrMagnitude || Vector3d.Dot(in vector3d2, in cartesianState.position) < 0.0))
			{
				CartesianState cartesianState5 = burnSegment2.GlobalCartesianStateAtTime(burnSegment2.startTime).ToLocal(barycenter, burnSegment2.startTime);
				CartesianState cartesianState6 = burnSegment2.GlobalCartesianStateAtTime(burnSegment2.endTime).ToLocal(burnSegment2.barycenter, burnSegment2.endTime);
				CartesianState cartesianState7 = cartesianState.ChangeReferenceFrame(barycenter, burnSegment2.barycenter, tidateTime);
				double num3 = tidateTime.DifferenceInSeconds(burnSegment2.startTime);
				double num4 = burnSegment2.endTime.DifferenceInSeconds(tidateTime);
				Trajectory_Patched.BurnSegment burnSegment5 = new Trajectory_Patched.BurnSegment
				{
					startTime = burnSegment2.startTime,
					burnDuration_s = num3,
					fleetAccel_mps2 = burnSegment2.fleetAccel_mps2,
					isBoost = burnSegment2.isBoost,
					barycenter = barycenter,
					burnDescription = new BurnBezierDescription(cartesianState5, cartesianState, num3)
				};
				Trajectory_Patched.BurnSegment burnSegment6 = new Trajectory_Patched.BurnSegment
				{
					startTime = tidateTime,
					burnDuration_s = num4,
					fleetAccel_mps2 = burnSegment2.fleetAccel_mps2,
					isBoost = burnSegment2.isBoost,
					barycenter = burnSegment2.barycenter,
					burnDescription = new BurnBezierDescription(cartesianState7, cartesianState6, num4)
				};
				List<Trajectory_Patched.BurnSegment> range2 = decelSegments.GetRange(1, decelSegments.Count - 1);
				List<Trajectory_Patched.IPatchSegment> list3 = new List<Trajectory_Patched.IPatchSegment>();
				list3.AddRange(boostSegments);
				list3.Add(orbitSegment);
				list3.Add(burnSegment5);
				list3.Add(burnSegment6);
				list3.AddRange(range2);
				return list3;
			}
			List<Trajectory_Patched.IPatchSegment> list4 = new List<Trajectory_Patched.IPatchSegment>();
			list4.AddRange(boostSegments);
			list4.Add(orbitSegment);
			list4.AddRange(decelSegments);
			return list4;
		}

		// Token: 0x06004768 RID: 18280 RVA: 0x001D60B0 File Offset: 0x001D42B0
		private List<Trajectory_Patched.BurnSegment> AdjustBurnSegmentToAvoidCollision(Trajectory_Patched.BurnSegment originalBurnSegment, TINaturalSpaceObjectState collisionObject)
		{
			Vector3d vector3d = originalBurnSegment.GlobalCartesianStateAtTime(originalBurnSegment.startTime).position - collisionObject.GetGlobalPositionAtTime(originalBurnSegment.startTime);
			ValueTuple<TIDateTime, double> valueTuple = new ValueTuple<TIDateTime, double>(originalBurnSegment.startTime, vector3d.magnitude);
			Vector3d vector3d2 = originalBurnSegment.GlobalCartesianStateAtTime(originalBurnSegment.endTime).position - collisionObject.GetGlobalPositionAtTime(originalBurnSegment.endTime);
			ValueTuple<TIDateTime, double> valueTuple2 = new ValueTuple<TIDateTime, double>(originalBurnSegment.endTime, vector3d2.magnitude);
			for (int i = 0; i < 6; i++)
			{
				TIDateTime tidateTime = new TIDateTime(valueTuple.Item1, valueTuple2.Item1.DifferenceInSeconds(valueTuple.Item1) / 2.0);
				ValueTuple<TIDateTime, double> valueTuple3 = new ValueTuple<TIDateTime, double>(tidateTime, (originalBurnSegment.GlobalCartesianStateAtTime(tidateTime).position - collisionObject.GetGlobalPositionAtTime(tidateTime)).magnitude);
				if (valueTuple.Item2 < valueTuple2.Item2)
				{
					valueTuple2 = valueTuple3;
				}
				else
				{
					valueTuple = valueTuple3;
				}
			}
			ValueTuple<TIDateTime, double> valueTuple4 = ((valueTuple.Item2 < valueTuple2.Item2) ? valueTuple : valueTuple2);
			double num = 100000.0 + collisionObject.meanRadius_m;
			if (valueTuple4.Item2 >= num)
			{
				return new List<Trajectory_Patched.BurnSegment> { originalBurnSegment };
			}
			CartesianState cartesianState = originalBurnSegment.GlobalCartesianStateAtTime(valueTuple4.Item1).ToLocal(collisionObject, valueTuple4.Item1);
			cartesianState.position = cartesianState.position.normalized * num;
			CartesianState cartesianState2 = cartesianState.ChangeReferenceFrame(collisionObject, originalBurnSegment.barycenter, valueTuple4.Item1);
			CartesianState cartesianState3 = originalBurnSegment.GlobalCartesianStateAtTime(originalBurnSegment.startTime).ToLocal(originalBurnSegment.barycenter, originalBurnSegment.startTime);
			CartesianState cartesianState4 = originalBurnSegment.GlobalCartesianStateAtTime(originalBurnSegment.endTime).ToLocal(originalBurnSegment.barycenter, originalBurnSegment.endTime);
			double num2 = valueTuple4.Item1.DifferenceInSeconds(originalBurnSegment.startTime);
			Trajectory_Patched.BurnSegment burnSegment2;
			if (num2 > 0.0)
			{
				Trajectory_Patched.BurnSegment burnSegment = new Trajectory_Patched.BurnSegment();
				burnSegment.startTime = originalBurnSegment.startTime;
				burnSegment.burnDuration_s = num2;
				burnSegment.fleetAccel_mps2 = originalBurnSegment.fleetAccel_mps2;
				burnSegment.isBoost = originalBurnSegment.isBoost;
				burnSegment.barycenter = originalBurnSegment.barycenter;
				burnSegment2 = burnSegment;
				burnSegment.burnDescription = new BurnBezierDescription(cartesianState3, cartesianState2, num2);
			}
			else
			{
				burnSegment2 = null;
			}
			Trajectory_Patched.BurnSegment burnSegment3 = burnSegment2;
			double num3 = originalBurnSegment.endTime.DifferenceInSeconds(valueTuple4.Item1);
			Trajectory_Patched.BurnSegment burnSegment5;
			if (num3 > 0.0)
			{
				Trajectory_Patched.BurnSegment burnSegment4 = new Trajectory_Patched.BurnSegment();
				burnSegment4.startTime = valueTuple4.Item1;
				burnSegment4.burnDuration_s = num3;
				burnSegment4.fleetAccel_mps2 = originalBurnSegment.fleetAccel_mps2;
				burnSegment4.isBoost = originalBurnSegment.isBoost;
				burnSegment4.barycenter = originalBurnSegment.barycenter;
				burnSegment5 = burnSegment4;
				burnSegment4.burnDescription = new BurnBezierDescription(cartesianState2, cartesianState4, num3);
			}
			else
			{
				burnSegment5 = null;
			}
			Trajectory_Patched.BurnSegment burnSegment6 = burnSegment5;
			if (burnSegment3 == null && burnSegment6 == null)
			{
				return new List<Trajectory_Patched.BurnSegment>();
			}
			if (burnSegment3 == null)
			{
				return new List<Trajectory_Patched.BurnSegment> { burnSegment6 };
			}
			if (burnSegment6 == null)
			{
				return new List<Trajectory_Patched.BurnSegment> { burnSegment3 };
			}
			return new List<Trajectory_Patched.BurnSegment> { burnSegment3, burnSegment6 };
		}

		// Token: 0x06004769 RID: 18281 RVA: 0x001D63A8 File Offset: 0x001D45A8
		private List<Trajectory_Patched.IPatchSegment> CreateBurnSegments(BurnTransferSegment segment, List<IPatchedTransferSegment> rawSegments, ref int segmentIndex, ITransferTarget originValue, ITransferTarget destinationValue, ref TIDateTime prevBurnEndTime)
		{
			TINaturalSpaceObjectState barycenter = segment.barycenter;
			double dv_mps = segment.DV_mps;
			double duration_s = segment.duration_s;
			TIDateTime midpointTime = segment.midpointTime;
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.FindLast((Trajectory_Patched.IPatchSegment x) => x.startTime < segment.startTime);
			CartesianState cartesianState;
			Vector3d vector3d;
			TINaturalSpaceObjectState tinaturalSpaceObjectState;
			if (patchSegment == null)
			{
				cartesianState = base.fleet.ToGlobalCartesianStateAtTime(segment.startTime) - barycenter.ToGlobalCartesianStateAtTime(segment.startTime);
				cartesianState.position = (Quaterniond.Inverse(barycenter.SpatialRotation) * cartesianState.position.xzy).xzy;
				cartesianState.velocity = (Quaterniond.Inverse(barycenter.SpatialRotation) * cartesianState.velocity.xzy).xzy;
				vector3d = (base.fleet.ToGlobalCartesianStateAtTime(midpointTime) - barycenter.ToGlobalCartesianStateAtTime(midpointTime)).position;
				vector3d = (Quaterniond.Inverse(barycenter.SpatialRotation) * vector3d.xzy).xzy;
				tinaturalSpaceObjectState = base.fleet.localBarycenter(segment.startTime);
			}
			else
			{
				Trajectory_Patched.MicrothrustSegment microthrustSegment = patchSegment as Trajectory_Patched.MicrothrustSegment;
				cartesianState = microthrustSegment.GlobalCartesianStateAtTime(segment.startTime) - barycenter.ToGlobalCartesianStateAtTime(segment.startTime);
				cartesianState.position = barycenter.SpatialRotation * cartesianState.position;
				cartesianState.velocity = barycenter.SpatialRotation * cartesianState.velocity;
				vector3d = (microthrustSegment.GlobalCartesianStateAtTime(midpointTime) - barycenter.ToGlobalCartesianStateAtTime(midpointTime)).position;
				microthrustSegment.endTime = segment.startTime;
				tinaturalSpaceObjectState = microthrustSegment.barycenter;
			}
			Trajectory_Patched.MicrothrustSegment microthrustSegment2 = null;
			for (int i = segmentIndex + 1; i < rawSegments.Count; i++)
			{
				if (rawSegments[i].startTime <= segment.endTime)
				{
					microthrustSegment2 = this.CreateMicrothrustSegment(rawSegments[i] as MicrothrustTransferSegment, segment.endTime);
					segmentIndex = i;
				}
			}
			CartesianState cartesianState2;
			if (microthrustSegment2 == null)
			{
				TIOrbitState tiorbitState = destinationValue as TIOrbitState;
				if (tiorbitState != null)
				{
					OrbitalElementsState orbitalElementsState = tiorbitState.ToOrbitalElementsState(midpointTime, 0.0);
					orbitalElementsState.meanAnomalyAtEpoch_Rad = TISpaceAssetState.CalculateMeanAnomalyFromPosition(orbitalElementsState, barycenter, vector3d - barycenter.GetGlobalPositionAtTime(midpointTime), midpointTime, base.fleet.faction.isActivePlayer);
					cartesianState2 = orbitalElementsState.ToCartesianStateAtTime(segment.endTime.ExportTime(), tiorbitState.barycenter.mass_kg);
					cartesianState2.position = (tiorbitState.barycenter.SpatialRotation * cartesianState2.position.xzy).xzy;
					cartesianState2.velocity = (tiorbitState.barycenter.SpatialRotation * cartesianState2.velocity.xzy).xzy;
					cartesianState2 += tiorbitState.barycenter.ToGlobalCartesianStateAtTime(segment.endTime);
					cartesianState2 -= barycenter.ToGlobalCartesianStateAtTime(segment.endTime);
					cartesianState2.position = (Quaterniond.Inverse(barycenter.SpatialRotation) * cartesianState2.position.xzy).xzy;
					cartesianState2.velocity = (Quaterniond.Inverse(barycenter.SpatialRotation) * cartesianState2.velocity.xzy).xzy;
				}
				else
				{
					if (base.destinationFleet != null && base.destinationFleet.transferAssigned && base.destinationFleet.trajectory.launchTime <= TITimeState.Now())
					{
						base.destinationFleet.trajectory.GetBarycenterAtTime(segment.endTime);
					}
					else
					{
						destinationValue.barycenter();
					}
					TISpaceFleetState tispaceFleetState = destinationValue as TISpaceFleetState;
					if (tispaceFleetState != null && tispaceFleetState.transferAssigned && tispaceFleetState.trajectory.launchTime < segment.endTime)
					{
						tispaceFleetState.trajectory.GetBarycenterAtTime(segment.endTime);
					}
					cartesianState2 = Trajectory.GetDestinationCartesianAroundCommonBarycenterAtTime(destinationValue, segment.endTime, barycenter, base.fleet.faction, null, 0.0);
				}
				segmentIndex = rawSegments.Count;
			}
			else
			{
				cartesianState2 = microthrustSegment2.GlobalCartesianStateAtTime(segment.endTime) - barycenter.ToGlobalCartesianStateAtTime(segment.endTime);
				cartesianState2 = barycenter.SpatialRotation * cartesianState2;
				microthrustSegment2.startTime = segment.endTime;
			}
			Trajectory_Patched.BurnSegment burnSegment = new Trajectory_Patched.BurnSegment
			{
				startTime = segment.startTime,
				burnDuration_s = duration_s,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = true,
				barycenter = segment.barycenter,
				burnDescription = new BurnBezierDescription(cartesianState, cartesianState2, duration_s)
			};
			List<Trajectory_Patched.BurnSegment> list = this.AdjustBurnSegmentToAvoidCollision(burnSegment, tinaturalSpaceObjectState);
			List<Trajectory_Patched.IPatchSegment> list2 = new List<Trajectory_Patched.IPatchSegment>();
			list2.AddRange(list);
			if (microthrustSegment2 != null)
			{
				list2.Add(microthrustSegment2);
			}
			return list2;
		}

		// Token: 0x0600476A RID: 18282 RVA: 0x001D68FC File Offset: 0x001D4AFC
		private List<Trajectory_Patched.IPatchSegment> CreateThreeImpulseTransferSegments(ThreeImpulseTransferSegment segment, List<IPatchedTransferSegment> rawSegments, ref int segmentIndex, ITransferTarget originValue, ITransferTarget destinationValue, ref TIDateTime prevBurnEndTime, [TupleElementNames(new string[] { "earliestBurnTime", "latestBurnTime" })] ValueTuple<TIDateTime, TIDateTime> burnTimeBounds)
		{
			TINaturalSpaceObjectState barycenter = segment.barycenter;
			TIDateTime burn0startTime = ((burnTimeBounds.Item1 == null) ? new TIDateTime(segment.startTime) : TIDateTime.Max(new TIDateTime(segment.startTime), burnTimeBounds.Item1));
			TIDateTime tidateTime = ((burnTimeBounds.Item2 == null) ? new TIDateTime(segment.endTime) : TIDateTime.Min(new TIDateTime(segment.endTime), burnTimeBounds.Item2));
			IPatchedTransferSegment patchedTransferSegment = null;
			IPatchedTransferSegment patchedTransferSegment2 = null;
			bool flag = false;
			foreach (IPatchedTransferSegment patchedTransferSegment3 in rawSegments)
			{
				if (flag)
				{
					patchedTransferSegment2 = patchedTransferSegment3;
					break;
				}
				if (segment == patchedTransferSegment3)
				{
					flag = true;
				}
				else
				{
					patchedTransferSegment = patchedTransferSegment3;
				}
			}
			double num = 0.0;
			if ((patchedTransferSegment is MicrothrustTransferSegment || patchedTransferSegment is MicrothrustTransferSegmentLERP) && burn0startTime < patchedTransferSegment.endTime)
			{
				num = patchedTransferSegment.endTime.DifferenceInSeconds(burn0startTime);
			}
			double num2 = 0.0;
			if ((patchedTransferSegment2 is MicrothrustTransferSegment || patchedTransferSegment2 is MicrothrustTransferSegmentLERP) && tidateTime > patchedTransferSegment2.startTime)
			{
				num2 = tidateTime.DifferenceInSeconds(patchedTransferSegment2.endTime);
			}
			TIDateTime tidateTime2 = new TIDateTime(burn0startTime, segment.burn0_duration_s + num);
			TIDateTime tidateTime3 = new TIDateTime(tidateTime, -segment.burn2_duration_s - num2);
			Trajectory_Patched.OrbitSegment orbitSegment = new Trajectory_Patched.OrbitSegment
			{
				startTime = tidateTime2,
				barycenter = barycenter,
				orbit = segment.orbit01,
				isImpulse = true
			};
			Trajectory_Patched.OrbitSegment orbitSegment2 = new Trajectory_Patched.OrbitSegment
			{
				startTime = segment.burn1_endTime,
				barycenter = barycenter,
				orbit = segment.orbit12,
				isImpulse = true
			};
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.FindLast((Trajectory_Patched.IPatchSegment x) => x.startTime < burn0startTime);
			CartesianState cartesianState;
			TINaturalSpaceObjectState tinaturalSpaceObjectState;
			if (patchSegment == null)
			{
				cartesianState = base.fleet.ToGlobalCartesianStateAtTime(burn0startTime) - barycenter.ToGlobalCartesianStateAtTime(burn0startTime);
				cartesianState.position = (Quaterniond.Inverse(barycenter.SpatialRotation) * cartesianState.position.xzy).xzy;
				cartesianState.velocity = (Quaterniond.Inverse(barycenter.SpatialRotation) * cartesianState.velocity.xzy).xzy;
				tinaturalSpaceObjectState = base.fleet.localBarycenter(burn0startTime);
			}
			else
			{
				Trajectory_Patched.MicrothrustSegment microthrustSegment = patchSegment as Trajectory_Patched.MicrothrustSegment;
				cartesianState = microthrustSegment.GlobalCartesianStateAtTime(burn0startTime) - microthrustSegment.barycenter.ToGlobalCartesianStateAtTime(burn0startTime);
				microthrustSegment.endTime = burn0startTime;
				cartesianState.position = barycenter.SpatialRotation * cartesianState.position;
				cartesianState.velocity = barycenter.SpatialRotation * cartesianState.velocity;
				cartesianState += microthrustSegment.barycenter.ToGlobalCartesianStateAtTime(burn0startTime) - barycenter.ToGlobalCartesianStateAtTime(burn0startTime);
				tinaturalSpaceObjectState = microthrustSegment.barycenter;
			}
			CartesianState cartesianState2 = orbitSegment.GlobalCartesianStateAtTime(tidateTime2) - barycenter.ToGlobalCartesianStateAtTime(tidateTime2);
			cartesianState2 = barycenter.SpatialRotation * cartesianState2;
			CartesianState cartesianState3 = orbitSegment.GlobalCartesianStateAtTime(segment.burn1_startTime) - barycenter.ToGlobalCartesianStateAtTime(segment.burn1_startTime);
			cartesianState3 = barycenter.SpatialRotation * cartesianState3;
			CartesianState cartesianState4 = orbitSegment2.GlobalCartesianStateAtTime(segment.burn1_endTime) - barycenter.ToGlobalCartesianStateAtTime(segment.burn1_endTime);
			cartesianState4 = barycenter.SpatialRotation * cartesianState4;
			CartesianState cartesianState5 = orbitSegment2.GlobalCartesianStateAtTime(tidateTime3) - barycenter.ToGlobalCartesianStateAtTime(tidateTime3);
			cartesianState5 = barycenter.SpatialRotation * cartesianState5;
			Trajectory_Patched.MicrothrustSegment microthrustSegment2 = null;
			for (int i = segmentIndex + 1; i < rawSegments.Count; i++)
			{
				if (rawSegments[i].startTime <= tidateTime)
				{
					microthrustSegment2 = this.CreateMicrothrustSegment(rawSegments[i] as MicrothrustTransferSegment, tidateTime);
					segmentIndex = i;
				}
			}
			TINaturalSpaceObjectState tinaturalSpaceObjectState2;
			CartesianState cartesianState6;
			if (microthrustSegment2 == null)
			{
				tinaturalSpaceObjectState2 = destinationValue.barycenter();
				TISpaceFleetState tispaceFleetState = destinationValue as TISpaceFleetState;
				if (tispaceFleetState != null && tispaceFleetState.transferAssigned && tispaceFleetState.trajectory.launchTime < tidateTime)
				{
					tinaturalSpaceObjectState2 = tispaceFleetState.trajectory.GetBarycenterAtTime(tidateTime);
				}
				TIOrbitState tiorbitState = destinationValue as TIOrbitState;
				if (tiorbitState != null)
				{
					TIDateTime tidateTime4 = new TIDateTime(tidateTime, -this.decelDuration_s * 0.5);
					Vector3d position = orbitSegment2.GlobalCartesianStateAtTime(tidateTime4).position;
					OrbitalElementsState orbitalElementsState = tiorbitState.ToOrbitalElementsState(tidateTime4, 0.0);
					orbitalElementsState.meanAnomalyAtEpoch_Rad = TISpaceAssetState.CalculateMeanAnomalyFromPosition(orbitalElementsState, barycenter, position - barycenter.GetGlobalPositionAtTime(tidateTime4), tidateTime4, base.fleet.faction.isActivePlayer);
					cartesianState6 = orbitalElementsState.ToCartesianStateAtTime(tidateTime.ExportTime(), tiorbitState.barycenter.mass_kg);
					cartesianState6.position = (tiorbitState.barycenter.SpatialRotation * cartesianState6.position.xzy).xzy;
					cartesianState6.velocity = (tiorbitState.barycenter.SpatialRotation * cartesianState6.velocity.xzy).xzy;
					cartesianState6 += tiorbitState.barycenter.ToGlobalCartesianStateAtTime(tidateTime);
					cartesianState6 -= barycenter.ToGlobalCartesianStateAtTime(tidateTime);
					cartesianState6.position = (Quaterniond.Inverse(barycenter.SpatialRotation) * cartesianState6.position.xzy).xzy;
					cartesianState6.velocity = (Quaterniond.Inverse(barycenter.SpatialRotation) * cartesianState6.velocity.xzy).xzy;
				}
				else
				{
					cartesianState6 = Trajectory.GetDestinationCartesianAroundCommonBarycenterAtTime(destinationValue, tidateTime, tinaturalSpaceObjectState2, base.fleet.faction, null, 0.0);
					cartesianState6 = barycenter.SpatialRotation * cartesianState6;
				}
				segmentIndex = rawSegments.Count;
			}
			else
			{
				cartesianState6 = microthrustSegment2.GlobalCartesianStateAtTime(tidateTime) - barycenter.ToGlobalCartesianStateAtTime(tidateTime);
				cartesianState6 = barycenter.SpatialRotation * cartesianState6;
				tinaturalSpaceObjectState2 = microthrustSegment2.barycenter;
			}
			Trajectory_Patched.BurnSegment burnSegment = new Trajectory_Patched.BurnSegment
			{
				startTime = burn0startTime,
				burnDuration_s = segment.burn0_duration_s,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = true,
				isImpulse = true,
				barycenter = segment.barycenter,
				burnDescription = new BurnBezierDescription(cartesianState, cartesianState2, segment.burn0_duration_s)
			};
			Trajectory_Patched.BurnSegment burnSegment2 = new Trajectory_Patched.BurnSegment
			{
				startTime = segment.burn1_startTime,
				burnDuration_s = segment.burn1_duration_s,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = true,
				isImpulse = true,
				barycenter = segment.barycenter,
				burnDescription = new BurnBezierDescription(cartesianState3, cartesianState4, segment.burn1_duration_s)
			};
			Trajectory_Patched.BurnSegment burnSegment3 = new Trajectory_Patched.BurnSegment
			{
				startTime = tidateTime3,
				burnDuration_s = segment.burn2_duration_s,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = false,
				isImpulse = true,
				barycenter = segment.barycenter,
				burnDescription = new BurnBezierDescription(cartesianState5, cartesianState6, segment.burn2_duration_s)
			};
			List<Trajectory_Patched.BurnSegment> list = this.AdjustBurnSegmentToAvoidCollision(burnSegment, tinaturalSpaceObjectState);
			List<Trajectory_Patched.BurnSegment> list2 = this.AdjustBurnSegmentToAvoidCollision(burnSegment2, barycenter);
			List<Trajectory_Patched.BurnSegment> list3 = this.AdjustBurnSegmentToAvoidCollision(burnSegment3, tinaturalSpaceObjectState2);
			prevBurnEndTime = tidateTime;
			List<Trajectory_Patched.IPatchSegment> list4 = new List<Trajectory_Patched.IPatchSegment>();
			list4.AddRange(list);
			list4.Add(orbitSegment);
			list4.AddRange(list2);
			list4.Add(orbitSegment2);
			list4.AddRange(list3);
			if (microthrustSegment2 != null)
			{
				list4.Add(microthrustSegment2);
			}
			return list4;
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x001D70CC File Offset: 0x001D52CC
		private List<Trajectory_Patched.IPatchSegment> CreateTorchSegments(TorchTransferSegment segment, Vector3d globalStartPosition, Trajectory_Patched.MicrothrustSegment nextSegment, ITransferTarget destinationValue, TINaturalSpaceObjectState sourceBarycenter)
		{
			if (nextSegment != null)
			{
				return this.CreateTorchSegments(segment, globalStartPosition, nextSegment.GlobalCartesianStateAtTime(segment.endTime), sourceBarycenter, destinationValue.barycenter());
			}
			TIOrbitState tiorbitState = destinationValue as TIOrbitState;
			if (tiorbitState != null)
			{
				double accelDuration_s = segment.torch.accelDuration_s;
				double decelDuration_s = segment.torch.decelDuration_s;
				double transitDuration_s = segment.torch.transitDuration_s;
				double num = transitDuration_s - accelDuration_s - decelDuration_s;
				Vector3d vector3d = segment.torch.accelerationVector_mps2 * accelDuration_s;
				Vector3d vector3d2 = segment.torch.initialVelocityVector_mps * transitDuration_s + 0.5 * segment.torch.accelerationVector_mps2 * accelDuration_s * accelDuration_s + vector3d * (num + decelDuration_s) + 0.5 * segment.torch.decelerationVector_mps2 * decelDuration_s * decelDuration_s;
				Vector3d vector3d3 = globalStartPosition - segment.barycenter.GetGlobalPositionAtTime(segment.startTime);
				vector3d3 = (Quaterniond.Inverse(segment.barycenter.SpatialRotation) * vector3d3.xzy).xzy;
				Vector3d vector3d4 = vector3d3 + vector3d2;
				OrbitalElementsState orbitalElementsState = tiorbitState.ToOrbitalElementsState(segment.endTime, 0.0);
				orbitalElementsState.meanAnomalyAtEpoch_Rad = TISpaceAssetState.CalculateMeanAnomalyFromPosition(orbitalElementsState, segment.barycenter, vector3d4, segment.endTime, base.fleet.faction.isActivePlayer);
				CartesianState cartesianState = orbitalElementsState.ToCartesianStateAtTime(segment.endTime.ExportTime(), tiorbitState.barycenter.mass_kg);
				cartesianState.position = (tiorbitState.barycenter.SpatialRotation * cartesianState.position.xzy).xzy;
				cartesianState.velocity = (tiorbitState.barycenter.SpatialRotation * cartesianState.velocity.xzy).xzy;
				cartesianState += tiorbitState.barycenter.ToGlobalCartesianStateAtTime(segment.endTime);
				return this.CreateTorchSegments(segment, globalStartPosition, cartesianState, sourceBarycenter, destinationValue.barycenter());
			}
			destinationValue.barycenter();
			CartesianState cartesianState2;
			if (MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(destinationValue as TISpaceFleetState, base.fleet.faction))
			{
				cartesianState2 = (destinationValue as TISpaceFleetState).tryToGetGlobalCartesianState(segment.endTime).Value;
			}
			else
			{
				OrbitalElementsState orbitalElementsState2;
				TINaturalSpaceObjectState tinaturalSpaceObjectState;
				bool flag;
				destinationValue.getOrbitalElementsState(segment.endTime, out orbitalElementsState2, out tinaturalSpaceObjectState, out flag);
				cartesianState2 = orbitalElementsState2.ToCartesianStateAtTime(segment.endTime.ExportTime(), tinaturalSpaceObjectState.mass_kg).ToGlobal(tinaturalSpaceObjectState, segment.endTime);
			}
			return this.CreateTorchSegments(segment, globalStartPosition, cartesianState2, sourceBarycenter, destinationValue.barycenter());
		}

		// Token: 0x0600476C RID: 18284 RVA: 0x001D7384 File Offset: 0x001D5584
		private List<Trajectory_Patched.IPatchSegment> CreateTorchSegments(TorchTransferSegment segment, Vector3d globalStartPosition, CartesianState globalEndState, TINaturalSpaceObjectState sourceBarycenter, TINaturalSpaceObjectState destinationBarycenter)
		{
			CartesianState cartesianState = new CartesianState(globalStartPosition, segment.initialGlobalVelocity_mps);
			CartesianState cartesianState2 = cartesianState.ToLocal(segment.barycenter, segment.startTime);
			CartesianState cartesianState3 = globalEndState.ToLocal(segment.barycenter, segment.endTime);
			double num = segment.torch.accelDuration_s;
			double num2 = segment.torch.decelDuration_s;
			double num3 = segment.torch.coastDuration_s;
			Vector3d vector3d = cartesianState2.velocity * num + 0.5 * segment.torch.accelerationVector_mps2 * num * num;
			Vector3d vector3d2 = (cartesianState3.velocity - segment.torch.decelerationVector_mps2 * num2) * num2 + 0.5 * segment.torch.decelerationVector_mps2 * num2 * num2;
			Vector3d vector3d3 = cartesianState2.position + vector3d;
			Vector3d vector3d4 = cartesianState3.position - vector3d2;
			Vector3d vector3d5 = (vector3d4 - vector3d3) / num3;
			CartesianState xzy = new CartesianState(vector3d3, vector3d5);
			CartesianState xzy2 = new CartesianState(vector3d4, vector3d5);
			TIDateTime startTime = segment.startTime;
			TIDateTime endTime = segment.endTime;
			cartesianState2 = cartesianState2.xzy;
			xzy = xzy.xzy;
			xzy2 = xzy2.xzy;
			cartesianState3 = cartesianState3.xzy;
			num += segment.initialGravwellDuration_s;
			xzy.position += vector3d5 * segment.initialGravwellDuration_s;
			num2 += segment.finalGravwellDuration_s;
			xzy2.position -= vector3d5 * segment.finalGravwellDuration_s;
			num3 -= segment.initialGravwellDuration_s + segment.finalGravwellDuration_s;
			if (num2 + num > segment.torch.transitDuration_s)
			{
				double num4 = num2 + num - segment.torch.transitDuration_s;
				num2 -= num4 * 0.5;
				num -= num4 * 0.5;
				num3 = 0.0;
			}
			Trajectory_Patched.BurnSegment burnSegment = new Trajectory_Patched.BurnSegment
			{
				startTime = startTime,
				burnDuration_s = num,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = true,
				isTorch = true,
				barycenter = segment.barycenter,
				burnDescription = new BurnBezierDescription
				{
					startPosition = cartesianState2.position,
					endPosition = xzy.position,
					startVelocityControlPoint = cartesianState2.position + cartesianState2.velocity * num / 3.0,
					endVelocityControlPoint = xzy.position - xzy.velocity * num / 3.0
				}
			};
			Trajectory_Patched.BurnSegment burnSegment2 = new Trajectory_Patched.BurnSegment
			{
				startTime = new TIDateTime(endTime, -num2),
				burnDuration_s = num2,
				fleetAccel_mps2 = base.fleetCruiseAcceleration_mps2,
				isBoost = false,
				isTorch = true,
				barycenter = segment.barycenter,
				burnDescription = new BurnBezierDescription
				{
					startPosition = xzy2.position,
					endPosition = cartesianState3.position,
					startVelocityControlPoint = xzy2.position + xzy2.velocity * num2 / 3.0,
					endVelocityControlPoint = cartesianState3.position - cartesianState3.velocity * num2 / 3.0
				}
			};
			List<Trajectory_Patched.BurnSegment> list = this.AdjustBurnSegmentToAvoidCollision(burnSegment, sourceBarycenter);
			List<Trajectory_Patched.BurnSegment> list2 = this.AdjustBurnSegmentToAvoidCollision(burnSegment2, destinationBarycenter);
			Trajectory_Patched.TorchCoastSegment torchCoastSegment = new Trajectory_Patched.TorchCoastSegment
			{
				startTime = new TIDateTime(startTime, num),
				barycenter = segment.barycenter,
				duration_s = num3,
				startPosition = xzy.position.xzy,
				endPosition = xzy2.position.xzy,
				isTorch = true
			};
			List<Trajectory_Patched.IPatchSegment> list3 = new List<Trajectory_Patched.IPatchSegment>();
			list3.AddRange(list);
			list3.Add(torchCoastSegment);
			list3.AddRange(list2);
			return list3;
		}

		// Token: 0x0600476D RID: 18285 RVA: 0x001D77B0 File Offset: 0x001D59B0
		public void AddRemnantsOfExistingTransfer(Trajectory_Patched oldTrajectory)
		{
			if (oldTrajectory == null)
			{
				return;
			}
			TIDateTime tidateTime = TITimeState.Now();
			if (tidateTime > oldTrajectory.arrivalTime)
			{
				return;
			}
			List<Trajectory_Patched.IPatchSegment> list = new List<Trajectory_Patched.IPatchSegment>();
			for (int i = 0; i < oldTrajectory.Segments.Count<Trajectory_Patched.IPatchSegment>(); i++)
			{
				if (oldTrajectory.Segments[i].startTime <= tidateTime)
				{
					list.Clear();
				}
				if (oldTrajectory.Segments[i].startTime > base.launchTime)
				{
					break;
				}
				list.Add(oldTrajectory.Segments[i]);
			}
			if (list.Count<Trajectory_Patched.IPatchSegment>() == 0)
			{
				return;
			}
			Trajectory_Patched.ISupportsReducedCopy supportsReducedCopy = list[0] as Trajectory_Patched.ISupportsReducedCopy;
			if (supportsReducedCopy != null)
			{
				if (supportsReducedCopy.endTime <= tidateTime)
				{
					list.RemoveAt(0);
				}
				else
				{
					list[0] = supportsReducedCopy.ReducedCopy(tidateTime, supportsReducedCopy.endTime);
				}
			}
			if (oldTrajectory.arrivalTime < base.launchTime && oldTrajectory.destinationOrbit != null)
			{
				TIOrbitState destinationOrbit = oldTrajectory.destinationOrbit;
				double destinationMeanAnomalyAtArrival = oldTrajectory.getDestinationMeanAnomalyAtArrival();
				Trajectory_Patched.OrbitSegment orbitSegment = new Trajectory_Patched.OrbitSegment
				{
					startTime = oldTrajectory.arrivalTime,
					barycenter = destinationOrbit.barycenter,
					orbit = destinationOrbit.ToOrbitalElementsState(oldTrajectory.arrivalTime, destinationMeanAnomalyAtArrival)
				};
				list.Add(orbitSegment);
			}
			int num = list.Count<Trajectory_Patched.IPatchSegment>() - 1;
			if (num >= 0)
			{
				if (list[num].startTime >= base.launchTime)
				{
					list.RemoveAt(num);
				}
				else
				{
					Trajectory_Patched.ISupportsReducedCopy supportsReducedCopy2 = list[num] as Trajectory_Patched.ISupportsReducedCopy;
					if (supportsReducedCopy2 != null)
					{
						list[num] = supportsReducedCopy2.ReducedCopy(supportsReducedCopy2.startTime, base.launchTime);
					}
				}
			}
			this.Segments.InsertRange(0, list);
			base.launchTime = tidateTime;
			this.RecalculateCommonBarycenter();
		}

		// Token: 0x0600476E RID: 18286 RVA: 0x001D7970 File Offset: 0x001D5B70
		public override bool isPlausible()
		{
			if (base.launchTime > base.arrivalTime)
			{
				string[] array = new string[5];
				array[0] = "Patched trajectory implausible: trajectory arrives (";
				int num = 1;
				TIDateTime arrivalTime = base.arrivalTime;
				array[num] = ((arrivalTime != null) ? arrivalTime.ToString() : null);
				array[2] = ") before it launches (";
				int num2 = 3;
				TIDateTime launchTime = base.launchTime;
				array[num2] = ((launchTime != null) ? launchTime.ToString() : null);
				array[4] = ").";
				Log.Error(string.Concat(array), Array.Empty<object>());
				return false;
			}
			if (this.Segments.Count > 0)
			{
				TIDateTime startTime = this.Segments.First<Trajectory_Patched.IPatchSegment>().startTime;
				if (base.launchTime != startTime)
				{
					string[] array2 = new string[5];
					array2[0] = "Patched trajectory implausible: launch time (";
					int num3 = 1;
					TIDateTime launchTime2 = base.launchTime;
					array2[num3] = ((launchTime2 != null) ? launchTime2.ToString() : null);
					array2[2] = ") does not match initial segment start time (";
					int num4 = 3;
					TIDateTime tidateTime = startTime;
					array2[num4] = ((tidateTime != null) ? tidateTime.ToString() : null);
					array2[4] = ").";
					Log.Error(string.Concat(array2), Array.Empty<object>());
					return false;
				}
				TIDateTime startTime2 = this.Segments.Last<Trajectory_Patched.IPatchSegment>().startTime;
				if (base.arrivalTime < startTime2)
				{
					string[] array3 = new string[5];
					array3[0] = "Patched trajectory implausible: arrival time (";
					int num5 = 1;
					TIDateTime arrivalTime2 = base.arrivalTime;
					array3[num5] = ((arrivalTime2 != null) ? arrivalTime2.ToString() : null);
					array3[2] = ") is before final segment starts (";
					int num6 = 3;
					TIDateTime tidateTime2 = startTime2;
					array3[num6] = ((tidateTime2 != null) ? tidateTime2.ToString() : null);
					array3[4] = ").";
					Log.Error(string.Concat(array3), Array.Empty<object>());
					return false;
				}
			}
			TIDateTime tidateTime3 = base.launchTime;
			foreach (Trajectory_Patched.IPatchSegment patchSegment in this.Segments)
			{
				if (patchSegment.startTime < tidateTime3)
				{
					Log.Error("Patched trajectory implausible: a later segment started before an earlier one.", Array.Empty<object>());
					return false;
				}
				tidateTime3 = patchSegment.startTime;
				if (!patchSegment.isPlausible(base.fleet))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600476F RID: 18287 RVA: 0x001D7B6C File Offset: 0x001D5D6C
		public override string GetDisplayName()
		{
			if (this.Segments.Any<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x is Trajectory_Patched.MicrothrustSegment))
			{
				return Loc.T("UI.Operations.Microthrust");
			}
			if (this.Segments.Any<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x is Trajectory_Patched.TorchCoastSegment))
			{
				return Loc.T("UI.Operations.Torch");
			}
			return Loc.T("UI.Operations.Impulse");
		}

		// Token: 0x06004770 RID: 18288 RVA: 0x001D7BF4 File Offset: 0x001D5DF4
		public override TINaturalSpaceObjectState GetBarycenterAtTime(TIDateTime time)
		{
			if (time < base.launchTime || time > base.arrivalTime)
			{
				return base.GetBarycenterAtTime(time);
			}
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.startTime <= time);
			if (patchSegment == null)
			{
				return base.GetBarycenterAtTime(time);
			}
			return patchSegment.barycenter;
		}

		// Token: 0x06004771 RID: 18289 RVA: 0x001D7C70 File Offset: 0x001D5E70
		public override OrbitalElementsState GetOrbitalElementsAtTime(TIDateTime time, TISpaceAssetState.MeanAnomalyPrecision precision)
		{
			if ((time < base.launchTime && base.fleet.ref_orbit != null) || time > base.arrivalTime)
			{
				return base.GetOrbitalElementsAtTime(time, precision);
			}
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.startTime <= time);
			if (patchSegment == null)
			{
				return base.originOrbit.ToOrbitalElementsState(base.launchTime, 0.0);
			}
			return patchSegment.OrbitalElementsAtTime(time);
		}

		// Token: 0x06004772 RID: 18290 RVA: 0x001D7D14 File Offset: 0x001D5F14
		public override bool isInMicrothrust(TIDateTime time = null)
		{
			if (time == null)
			{
				time = TITimeState.Now();
			}
			if (time < base.launchTime)
			{
				return false;
			}
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.startTime <= time);
			return patchSegment != null && patchSegment is Trajectory_Patched.MicrothrustSegment;
		}

		// Token: 0x06004773 RID: 18291 RVA: 0x001D7D84 File Offset: 0x001D5F84
		[return: TupleElementNames(new string[] { "start", "domain" })]
		public override List<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>> GetTrajectoryDomainsOverTime()
		{
			List<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>> list = new List<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>>();
			foreach (Trajectory_Patched.IPatchSegment patchSegment in this.Segments)
			{
				if (patchSegment is Trajectory_Patched.MicrothrustSegment)
				{
					list.Add(new ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>(patchSegment.startTime, Trajectory.TrajectoryDomain.Microthrust));
				}
				else if (patchSegment.isOrbitPhasing)
				{
					list.Add(new ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>(patchSegment.startTime, Trajectory.TrajectoryDomain.OrbitPhasing));
				}
				else if (patchSegment.isImpulse)
				{
					list.Add(new ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>(patchSegment.startTime, Trajectory.TrajectoryDomain.Impulse));
				}
				else if (patchSegment.isTorch)
				{
					list.Add(new ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>(patchSegment.startTime, Trajectory.TrajectoryDomain.Torch));
				}
				else if (patchSegment is Trajectory_Patched.BurnSegment)
				{
					Debug.LogWarning("Trajectory_Patched.GetTrajectoryDomainsOverTime: we found a burn segment that wasn't impulse, torch, or orbit phasing.");
				}
				else
				{
					list.Add(new ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>(patchSegment.startTime, Trajectory.TrajectoryDomain.Orbit));
				}
			}
			List<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>> list2 = new List<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>>();
			foreach (ValueTuple<TIDateTime, Trajectory.TrajectoryDomain> valueTuple in list)
			{
				if (list2.Count == 0 || list2.Last<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>>().Item2 != valueTuple.Item2)
				{
					list2.Add(valueTuple);
				}
			}
			return list2;
		}

		// Token: 0x06004774 RID: 18292 RVA: 0x001D7ED8 File Offset: 0x001D60D8
		public override bool CantManeuver(TIDateTime time = null)
		{
			if (time == null)
			{
				time = TITimeState.Now();
			}
			if (time < base.launchTime)
			{
				return false;
			}
			int num = this.Segments.Count;
			int num2 = 0;
			while (num2 < this.Segments.Count && this.Segments[num2].startTime <= time)
			{
				num = num2;
				num2++;
			}
			if (num == this.Segments.Count || time > base.arrivalTime)
			{
				return this.nextTrajectory != null && this.nextTrajectory.CantManeuver(time);
			}
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments[num];
			if (patchSegment is Trajectory_Patched.MicrothrustSegment)
			{
				return true;
			}
			if (patchSegment is Trajectory_Patched.BurnSegment && !(patchSegment is Trajectory_Patched.FalseBurnSegment))
			{
				int num3 = num;
				while (num3 < this.Segments.Count && ((this.Segments[num3] is Trajectory_Patched.BurnSegment && !(this.Segments[num3] is Trajectory_Patched.FalseBurnSegment)) || this.Segments[num3] is Trajectory_Patched.MicrothrustSegment))
				{
					if (num3 == this.Segments.Count - 1)
					{
						return true;
					}
					num3++;
				}
			}
			return patchSegment.isOrbitPhasing;
		}

		// Token: 0x06004775 RID: 18293 RVA: 0x001D8008 File Offset: 0x001D6208
		public override bool isInImpulse(TIDateTime time = null)
		{
			if (time == null)
			{
				time = TITimeState.Now();
			}
			if (time < base.launchTime)
			{
				return false;
			}
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.startTime <= time);
			return patchSegment != null && patchSegment.isImpulse;
		}

		// Token: 0x06004776 RID: 18294 RVA: 0x001D8074 File Offset: 0x001D6274
		public override double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
		{
			if (timeToCheck < base.launchTime || timeToCheck > base.arrivalTime)
			{
				return base.getDistFromBarycenterAtTime_m(timeToCheck, out barycenter);
			}
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.startTime <= timeToCheck);
			if (patchSegment == null)
			{
				return base.getDistFromBarycenterAtTime_m(timeToCheck, out barycenter);
			}
			return patchSegment.getDistFromBarycenterAtTime_m(timeToCheck, out barycenter);
		}

		// Token: 0x06004777 RID: 18295 RVA: 0x001D80F8 File Offset: 0x001D62F8
		public override double RemainingDVatTime_mps(TIDateTime time)
		{
			if (time < base.launchTime)
			{
				return this.DV_mps;
			}
			if (!(time > base.arrivalTime))
			{
				double num = 0.0;
				Trajectory_Patched.IPatchSegment patchSegment = null;
				bool flag = false;
				foreach (Trajectory_Patched.IPatchSegment patchSegment2 in this.Segments)
				{
					if (patchSegment2.startTime > time)
					{
						if (!flag)
						{
							flag = true;
							if (patchSegment != null)
							{
								num = patchSegment.DVConsumedByTime(base.arrivalTime) - patchSegment.DVConsumedByTime(time);
							}
						}
						num += patchSegment2.DVConsumedByTime(base.arrivalTime);
					}
					patchSegment = patchSegment2;
				}
				if (!flag && patchSegment != null)
				{
					num += patchSegment.DVConsumedByTime(base.arrivalTime) - patchSegment.DVConsumedByTime(time);
				}
				num += base.PostTransferDVfromTargetFleet_mps();
				return num;
			}
			if (MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(base.destinationFleet, base.fleet.faction))
			{
				return base.destinationFleet.trajectory.RemainingDVatTime_mps(time);
			}
			return 0.0;
		}

		// Token: 0x06004778 RID: 18296 RVA: 0x001D8210 File Offset: 0x001D6410
		public override CartesianState ToGlobalCartesianStateAtTime(TIDateTime timeToCheck)
		{
			if (timeToCheck > base.arrivalTime)
			{
				CartesianState cartesianState;
				try
				{
					cartesianState = base.DestinationCartesianStateAtTime(timeToCheck);
				}
				catch
				{
					cartesianState = this.ToGlobalCartesianStateAtTime(new TIDateTime(base.arrivalTime, -1.0));
				}
				return cartesianState;
			}
			Trajectory_Patched.IPatchSegment patchSegment = this.Segments.LastOrDefault<Trajectory_Patched.IPatchSegment>((Trajectory_Patched.IPatchSegment x) => x.startTime <= timeToCheck);
			if (patchSegment == null)
			{
				return default(CartesianState);
			}
			return patchSegment.GlobalCartesianStateAtTime(timeToCheck);
		}

		// Token: 0x06004779 RID: 18297 RVA: 0x001D82B0 File Offset: 0x001D64B0
		public override Vector3d PositionAtTime(TIDateTime timeToCheck, bool setPosition, out bool arrived)
		{
			Trajectory_Patched.IPatchSegment patchSegment = null;
			double num = 0.0;
			Trajectory_Patched.ThrustPhase thrustPhase = Trajectory_Patched.ThrustPhase.Loitering;
			Vector3d vector3d = default(Vector3d);
			foreach (Trajectory_Patched.IPatchSegment patchSegment2 in this.Segments)
			{
				if (patchSegment2.startTime > timeToCheck)
				{
					break;
				}
				if (setPosition)
				{
					num += patchSegment2.DVConsumedByTime(timeToCheck);
				}
				patchSegment = patchSegment2;
			}
			if (patchSegment == null)
			{
				thrustPhase = Trajectory_Patched.ThrustPhase.Loitering;
			}
			else
			{
				vector3d = patchSegment.GlobalPositionAtTime(timeToCheck);
				this.UpdateThrustPhase(ref thrustPhase, patchSegment.GetThrustPhaseAtTime(timeToCheck));
				if (setPosition && this.launched)
				{
					double num2 = base.fleet.fleetTrajectoryData.initialDeltaV_mps - (double)base.fleet.currentDeltaV_mps;
					float DVToConsume_kps = (float)(num - num2) / 1000f;
					if (DVToConsume_kps > 0f)
					{
						base.fleet.ships.ForEach(delegate(TISpaceShipState x)
						{
							x.ConsumeDeltaV(DVToConsume_kps, false);
						});
					}
				}
			}
			arrived = timeToCheck > base.arrivalTime;
			if (setPosition)
			{
				this.UpdateFleetAccelerationPhaseStatus(thrustPhase, arrived);
			}
			if (thrustPhase == Trajectory_Patched.ThrustPhase.Loitering)
			{
				return base.fleet.ToGlobalCartesianStateAtTime(timeToCheck).position;
			}
			return vector3d;
		}

		// Token: 0x0600477A RID: 18298 RVA: 0x001D83F8 File Offset: 0x001D65F8
		private TIDateTime Min(TIDateTime a, TIDateTime b)
		{
			if (!(a > b))
			{
				return a;
			}
			return b;
		}

		// Token: 0x0600477B RID: 18299 RVA: 0x001D8406 File Offset: 0x001D6606
		private void UpdateThrustPhase(ref Trajectory_Patched.ThrustPhase thrustPhase, Trajectory_Patched.ThrustPhase newThrustPhase)
		{
			if (newThrustPhase != Trajectory_Patched.ThrustPhase.ContinuePreviousBurn)
			{
				thrustPhase = newThrustPhase;
				return;
			}
			if (thrustPhase == Trajectory_Patched.ThrustPhase.Loitering)
			{
				thrustPhase = Trajectory_Patched.ThrustPhase.Accelerating;
				return;
			}
			if (thrustPhase == Trajectory_Patched.ThrustPhase.Coasting)
			{
				thrustPhase = Trajectory_Patched.ThrustPhase.Decelerating;
			}
		}

		// Token: 0x0600477C RID: 18300 RVA: 0x001D8424 File Offset: 0x001D6624
		private void UpdateFleetAccelerationPhaseStatus(Trajectory_Patched.ThrustPhase thrustPhase, bool finishedTransfer)
		{
			if (finishedTransfer)
			{
				base.fleet.SetAccelerationPhaseStatus(false, false, false);
				base.fleet.SetDecelerationPhaseStatus(false, false, false);
				return;
			}
			if (thrustPhase == Trajectory_Patched.ThrustPhase.Accelerating)
			{
				base.fleet.SetAccelerationPhaseStatus(true, false, false);
				base.fleet.SetDecelerationPhaseStatus(false, false, false);
				return;
			}
			if (thrustPhase == Trajectory_Patched.ThrustPhase.Decelerating)
			{
				base.fleet.SetAccelerationPhaseStatus(false, false, false);
				base.fleet.SetDecelerationPhaseStatus(true, false, false);
				return;
			}
			base.fleet.SetAccelerationPhaseStatus(false, false, false);
			base.fleet.SetDecelerationPhaseStatus(false, false, false);
		}

		// Token: 0x0600477D RID: 18301 RVA: 0x001D84B0 File Offset: 0x001D66B0
		public override string deepDump()
		{
			string text = "   Trajectory_Patched:\n";
			base.appendCommonDeepDump(ref text);
			for (int i = 0; i < this.Segments.Count; i++)
			{
				text = string.Concat(new string[]
				{
					text,
					"    segment ",
					i.ToString(),
					" ",
					this.Segments[i].deepDump()
				});
			}
			base.appendCommonDeepDumpPostscript(ref text);
			return text;
		}

		// Token: 0x0600477E RID: 18302 RVA: 0x001D8528 File Offset: 0x001D6728
		public string DumpSegments()
		{
			return string.Join(",", this.Segments.Select<Trajectory_Patched.IPatchSegment, string>((Trajectory_Patched.IPatchSegment x) => x.DumpSegment()));
		}

		// Token: 0x0600477F RID: 18303 RVA: 0x001D8560 File Offset: 0x001D6760
		public override TIDateTime getOrbitEndTime()
		{
			Trajectory_Patched.IPatchSegment patchSegment = null;
			Trajectory_Patched.IPatchSegment patchSegment2 = null;
			foreach (Trajectory_Patched.IPatchSegment patchSegment3 in this.Segments)
			{
				if (patchSegment3.startTime > TITimeState.Now())
				{
					patchSegment2 = patchSegment3;
					break;
				}
				patchSegment = patchSegment3;
			}
			if (patchSegment == null)
			{
				return base.getOrbitEndTime();
			}
			if (!(patchSegment is Trajectory_Patched.OrbitSegment) && !(patchSegment is Trajectory_Patched.OrbitLERPSegment))
			{
				return base.getOrbitEndTime();
			}
			if (patchSegment2 == null)
			{
				Debug.LogWarning("Trajectory_Patched.getOrbitEndTime(): the last segment is a coasting orbit segment.  There should be a segment between this and the destination (such as a burn).");
				return base.arrivalTime;
			}
			return patchSegment2.startTime;
		}

		// Token: 0x0400290A RID: 10506
		public List<Trajectory_Patched.IPatchSegment> Segments;

		// Token: 0x02000F63 RID: 3939
		public enum ThrustPhase
		{
			// Token: 0x04005D7B RID: 23931
			Accelerating,
			// Token: 0x04005D7C RID: 23932
			Decelerating,
			// Token: 0x04005D7D RID: 23933
			Coasting,
			// Token: 0x04005D7E RID: 23934
			Loitering,
			// Token: 0x04005D7F RID: 23935
			ContinuePreviousBurn
		}

		// Token: 0x02000F64 RID: 3940
		public interface IPatchSegment
		{
			// Token: 0x170011F7 RID: 4599
			// (get) Token: 0x06007D84 RID: 32132
			// (set) Token: 0x06007D85 RID: 32133
			TIDateTime startTime { get; set; }

			// Token: 0x170011F8 RID: 4600
			// (get) Token: 0x06007D86 RID: 32134
			TINaturalSpaceObjectState barycenter { get; }

			// Token: 0x06007D87 RID: 32135
			Vector3d GlobalPositionAtTime(TIDateTime timeToCheck);

			// Token: 0x06007D88 RID: 32136
			CartesianState GlobalCartesianStateAtTime(TIDateTime timeToCheck);

			// Token: 0x06007D89 RID: 32137
			double DVConsumedByTime(TIDateTime timeToCheck);

			// Token: 0x06007D8A RID: 32138
			Trajectory_Patched.ThrustPhase GetThrustPhaseAtTime(TIDateTime timeToCheck);

			// Token: 0x06007D8B RID: 32139
			OrbitalElementsState OrbitalElementsAtTime(TIDateTime time);

			// Token: 0x06007D8C RID: 32140
			double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter);

			// Token: 0x06007D8D RID: 32141
			bool isPlausible(IMobileAsset fleet);

			// Token: 0x170011F9 RID: 4601
			// (get) Token: 0x06007D8E RID: 32142
			double boostDV_mps { get; }

			// Token: 0x170011FA RID: 4602
			// (get) Token: 0x06007D8F RID: 32143
			double decelDV_mps { get; }

			// Token: 0x170011FB RID: 4603
			// (get) Token: 0x06007D90 RID: 32144
			double DV_mps { get; }

			// Token: 0x170011FC RID: 4604
			// (get) Token: 0x06007D91 RID: 32145
			// (set) Token: 0x06007D92 RID: 32146
			bool isImpulse { get; set; }

			// Token: 0x170011FD RID: 4605
			// (get) Token: 0x06007D93 RID: 32147
			// (set) Token: 0x06007D94 RID: 32148
			bool isTorch { get; set; }

			// Token: 0x170011FE RID: 4606
			// (get) Token: 0x06007D95 RID: 32149
			// (set) Token: 0x06007D96 RID: 32150
			bool isOrbitPhasing { get; set; }

			// Token: 0x06007D97 RID: 32151
			string DumpSegment();

			// Token: 0x06007D98 RID: 32152
			string deepDump();

			// Token: 0x170011FF RID: 4607
			// (get) Token: 0x06007D99 RID: 32153
			// (set) Token: 0x06007D9A RID: 32154
			bool interruptible { get; set; }
		}

		// Token: 0x02000F65 RID: 3941
		public interface IPatchSegmentWithEndTime : Trajectory_Patched.IPatchSegment
		{
			// Token: 0x17001200 RID: 4608
			// (get) Token: 0x06007D9B RID: 32155
			// (set) Token: 0x06007D9C RID: 32156
			TIDateTime endTime { get; set; }
		}

		// Token: 0x02000F66 RID: 3942
		public interface ISupportsReducedCopy : Trajectory_Patched.IPatchSegmentWithEndTime, Trajectory_Patched.IPatchSegment
		{
			// Token: 0x06007D9D RID: 32157
			Trajectory_Patched.ISupportsReducedCopy ReducedCopy(TIDateTime newStartTime, TIDateTime newEndTime);
		}

		// Token: 0x02000F67 RID: 3943
		public class MicrothrustLERPSegment : Trajectory_Patched.MicrothrustSegment
		{
			// Token: 0x17001201 RID: 4609
			// (get) Token: 0x06007D9E RID: 32158 RVA: 0x00318CE2 File Offset: 0x00316EE2
			public override double DV_mps
			{
				get
				{
					return Mathd.Abs(base.endTime.DifferenceInSeconds(base.startTime) * ((this.trueFleetAccleration_mps2 != 0.0) ? this.trueFleetAccleration_mps2 : this.fleetCruiseAcceleration_mps2));
				}
			}

			// Token: 0x06007D9F RID: 32159 RVA: 0x00318D1C File Offset: 0x00316F1C
			public override OrbitalElementsState OrbitalElementsAtTime(TIDateTime timeToCheck)
			{
				OrbitalElementsState orbitalElementsState = base.OrbitalElementsAtTime(timeToCheck);
				double num = timeToCheck.DifferenceInSeconds(base.startTime) / base.endTime.DifferenceInSeconds(this.epochTime);
				orbitalElementsState.eccentricity = Mathd.Lerp(this.eccentricity, this.endEccentricity, num);
				double num2 = Mathd.BerpRadians(this.ascendingNode_rad, this.endAscendingNode_rad, num);
				orbitalElementsState.longAscendingNode_Rad = num2;
				orbitalElementsState.inclination_Rad = Mathd.LerpRadians(this.inclination_rad, this.endInclination_rad, num);
				double num3 = Mathd.BerpRadians(this.argP_rad, this.endArgP_rad, num);
				orbitalElementsState.argPeriapsis_Rad = num3;
				double num4 = Mathd.BerpRadians(this.startAnomalyCorrection_rad, this.endAnomalyCorrection_rad, num);
				double num5 = num2 - this.ascendingNode_rad + num3 - this.argP_rad;
				orbitalElementsState.meanAnomalyAtEpoch_Rad += num4 - num5;
				double mu = base.barycenter.mu;
				double num6 = mu / (this.initialVelocity_mps * this.initialVelocity_mps);
				double num7 = this.initialVelocity_mps - this.fleetCruiseAcceleration_mps2 * base.endTime.DifferenceInSeconds(this.epochTime);
				double num8 = mu / (num7 * num7);
				double num9 = num6 + this.startRadiusCorrection_m;
				double num10 = num8 + this.endRadiusCorrection_m;
				double num11 = num9 / num6;
				double num12 = num10 / num8;
				orbitalElementsState.semiMajorAxis_m *= Mathd.Lerp(num11, num12, num);
				return orbitalElementsState;
			}

			// Token: 0x06007DA0 RID: 32160 RVA: 0x00318E6C File Offset: 0x0031706C
			public override double DVConsumedByTime(TIDateTime timeToCheck)
			{
				double num = base.endTime.DifferenceInSeconds(base.startTime);
				double num2 = Mathd.Clamp(timeToCheck.DifferenceInSeconds(base.startTime), 0.0, num);
				return Mathd.Abs(this.trueFleetAccleration_mps2 * num2);
			}

			// Token: 0x06007DA1 RID: 32161 RVA: 0x00318EB4 File Offset: 0x003170B4
			public override Trajectory_Patched.ISupportsReducedCopy ReducedCopy(TIDateTime newStartTime, TIDateTime newEndTime)
			{
				if (newStartTime < base.startTime || newStartTime >= base.endTime)
				{
					string[] array = new string[7];
					array[0] = "MicrothrustSegment.ReducedCopy: newStartTime (";
					int num = 1;
					TIDateTime tidateTime = newStartTime;
					array[num] = ((tidateTime != null) ? tidateTime.ToString() : null);
					array[2] = ") out of bounds (";
					int num2 = 3;
					TIDateTime startTime = base.startTime;
					array[num2] = ((startTime != null) ? startTime.ToString() : null);
					array[4] = " - ";
					int num3 = 5;
					TIDateTime endTime = base.endTime;
					array[num3] = ((endTime != null) ? endTime.ToString() : null);
					array[6] = ").";
					Log.Error(string.Concat(array), Array.Empty<object>());
					newStartTime = base.startTime;
				}
				if (newEndTime <= newStartTime || newEndTime > base.endTime)
				{
					string[] array2 = new string[7];
					array2[0] = "MicrothrustSegment.ReducedCopy: newEndTime (";
					int num4 = 1;
					TIDateTime tidateTime2 = newEndTime;
					array2[num4] = ((tidateTime2 != null) ? tidateTime2.ToString() : null);
					array2[2] = ") out of bounds (";
					int num5 = 3;
					TIDateTime tidateTime3 = newStartTime;
					array2[num5] = ((tidateTime3 != null) ? tidateTime3.ToString() : null);
					array2[4] = " - ";
					int num6 = 5;
					TIDateTime endTime2 = base.endTime;
					array2[num6] = ((endTime2 != null) ? endTime2.ToString() : null);
					array2[6] = ").";
					Log.Error(string.Concat(array2), Array.Empty<object>());
					newEndTime = base.startTime;
				}
				Trajectory_Patched.MicrothrustLERPSegment microthrustLERPSegment = (Trajectory_Patched.MicrothrustLERPSegment)base.MemberwiseClone();
				microthrustLERPSegment.startTime = newStartTime;
				microthrustLERPSegment.endTime = newEndTime;
				return microthrustLERPSegment;
			}

			// Token: 0x06007DA2 RID: 32162 RVA: 0x00318FF8 File Offset: 0x003171F8
			public override bool isPlausible(IMobileAsset fleet)
			{
				if (!base.isPlausible(fleet))
				{
					return false;
				}
				if (this.endEccentricity <= 1.0)
				{
					Log.Error("Microthrust LERP segment implausible: final eccentricity is " + this.endEccentricity.ToString() + " which implies a hyperbolic 'orbit'.", Array.Empty<object>());
					return false;
				}
				double semiMajorAxis_m = this.OrbitalElementsAtTime(base.startTime).semiMajorAxis_m;
				if (semiMajorAxis_m <= 0.0)
				{
					Log.Error(string.Concat(new string[]
					{
						"Microthrust LERP segment implausible: initial semi major axis is negative: ",
						semiMajorAxis_m.ToString(),
						"m which implies a hyperbolic 'orbit'.  Raw start radius is ",
						(base.barycenter.mu / (this.initialVelocity_mps * this.initialVelocity_mps)).ToString(),
						"m and start radius correction is ",
						this.startRadiusCorrection_m.ToString(),
						"m."
					}), Array.Empty<object>());
					return false;
				}
				double semiMajorAxis_m2 = this.OrbitalElementsAtTime(base.endTime).semiMajorAxis_m;
				if (semiMajorAxis_m2 <= 0.0)
				{
					double num = this.initialVelocity_mps - this.fleetCruiseAcceleration_mps2 * base.endTime.DifferenceInSeconds(base.startTime);
					Log.Error(string.Concat(new string[]
					{
						"Microthrust LERP segment implausible: final semi major axis is negative: ",
						semiMajorAxis_m2.ToString(),
						"m which implies a hyperbolic 'orbit'.  Raw final radius is ",
						(base.barycenter.mu / (num * num)).ToString(),
						"m and end radius correction is ",
						this.endRadiusCorrection_m.ToString(),
						"m."
					}), Array.Empty<object>());
					return false;
				}
				return true;
			}

			// Token: 0x06007DA3 RID: 32163 RVA: 0x00319184 File Offset: 0x00317384
			public override string DumpSegment()
			{
				string[] array = new string[8];
				array[0] = "microthrustLERP,";
				array[1] = base.barycenter.displayName;
				array[2] = ",";
				int num = 3;
				TIDateTime startTime = base.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = ",";
				int num2 = 5;
				TIDateTime endTime = base.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				array[6] = ",";
				array[7] = this.DV_mps.ToString();
				return string.Concat(array);
			}

			// Token: 0x06007DA4 RID: 32164 RVA: 0x00319208 File Offset: 0x00317408
			public override string deepDump()
			{
				string[] array = new string[47];
				array[0] = "microthrust LERP segment:\n     start time           = ";
				int num = 1;
				TIDateTime startTime = base.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[2] = "\n     end time             = ";
				int num2 = 3;
				TIDateTime endTime = base.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				array[4] = "\n     epoch time           = ";
				int num3 = 5;
				TIDateTime epochTime = this.epochTime;
				array[num3] = ((epochTime != null) ? epochTime.ToString() : null);
				array[6] = "\n     barycenter           = ";
				int num4 = 7;
				TINaturalSpaceObjectState barycenter = base.barycenter;
				array[num4] = ((barycenter != null) ? barycenter.displayName : null) ?? "null";
				array[8] = "\n     fleet cruise accel   = ";
				array[9] = this.fleetCruiseAcceleration_mps2.ToString();
				array[10] = "m/s2\n     true fleet accel     = ";
				array[11] = this.trueFleetAccleration_mps2.ToString();
				array[12] = "m/s2\n     is ascending?        = ";
				array[13] = base.isAscending.ToString();
				array[14] = "\n     initial velocity     = ";
				array[15] = this.initialVelocity_mps.ToString();
				array[16] = "m/s\n     initial mean anomaly = ";
				array[17] = this.initialMeanAnomaly_rad.ToString();
				array[18] = "rad\n     start radius correction     = ";
				array[19] = this.startRadiusCorrection_m.ToString();
				array[20] = "m\n     start eccentricity          = ";
				array[21] = this.eccentricity.ToString();
				array[22] = "\n     start inclination           = ";
				array[23] = this.inclination_rad.ToString();
				array[24] = "\n     start long ascending node   = ";
				array[25] = this.ascendingNode_rad.ToString();
				array[26] = "rad\n     start argument of periapsis = ";
				array[27] = this.argP_rad.ToString();
				array[28] = "rad\n     end radius correction     = ";
				array[29] = this.endRadiusCorrection_m.ToString();
				array[30] = "m\n     end eccentricity          = ";
				array[31] = this.endEccentricity.ToString();
				array[32] = "\n     end inclination           = ";
				array[33] = this.endInclination_rad.ToString();
				array[34] = "rad\n     end long ascending node   = ";
				array[35] = this.endAscendingNode_rad.ToString();
				array[36] = "rad\n     end argument of periapsis = ";
				array[37] = this.endArgP_rad.ToString();
				array[38] = "rad\n     anomaly correction Bezier:\n      start anomaly correction                     = ";
				array[39] = this.startAnomalyCorrection_rad.ToString();
				array[40] = "rad\n      start anomaly speed correction control point = ";
				array[41] = this.startAnomalySpeedCorrectionControlPoint_rad.ToString();
				array[42] = "rad\n      end anomaly speed correction control point   = ";
				array[43] = this.endAnomalySpeedCorrectionControlPoint_rad.ToString();
				array[44] = "rad\n      end anomaly correction                       = ";
				array[45] = this.endAnomalyCorrection_rad.ToString();
				array[46] = "rad\n";
				return string.Concat(array);
			}

			// Token: 0x04005D80 RID: 23936
			public double endEccentricity;

			// Token: 0x04005D81 RID: 23937
			public double endAscendingNode_rad;

			// Token: 0x04005D82 RID: 23938
			public double endInclination_rad;

			// Token: 0x04005D83 RID: 23939
			public double endArgP_rad;

			// Token: 0x04005D84 RID: 23940
			public double startRadiusCorrection_m;

			// Token: 0x04005D85 RID: 23941
			public double endRadiusCorrection_m;

			// Token: 0x04005D86 RID: 23942
			public double startAnomalyCorrection_rad;

			// Token: 0x04005D87 RID: 23943
			public double endAnomalyCorrection_rad;

			// Token: 0x04005D88 RID: 23944
			public double startAnomalySpeedCorrectionControlPoint_rad;

			// Token: 0x04005D89 RID: 23945
			public double endAnomalySpeedCorrectionControlPoint_rad;

			// Token: 0x04005D8A RID: 23946
			public double trueFleetAccleration_mps2;
		}

		// Token: 0x02000F68 RID: 3944
		public class MicrothrustSegment : Trajectory_Patched.IPatchSegmentWithEndTime, Trajectory_Patched.IPatchSegment, Trajectory_Patched.ISupportsReducedCopy
		{
			// Token: 0x17001202 RID: 4610
			// (get) Token: 0x06007DA6 RID: 32166 RVA: 0x00319479 File Offset: 0x00317679
			// (set) Token: 0x06007DA7 RID: 32167 RVA: 0x00319481 File Offset: 0x00317681
			public TIDateTime startTime { get; set; }

			// Token: 0x17001203 RID: 4611
			// (get) Token: 0x06007DA8 RID: 32168 RVA: 0x0031948A File Offset: 0x0031768A
			// (set) Token: 0x06007DA9 RID: 32169 RVA: 0x00319492 File Offset: 0x00317692
			public TIDateTime endTime { get; set; }

			// Token: 0x17001204 RID: 4612
			// (get) Token: 0x06007DAA RID: 32170 RVA: 0x0031949B File Offset: 0x0031769B
			// (set) Token: 0x06007DAB RID: 32171 RVA: 0x003194A3 File Offset: 0x003176A3
			public TINaturalSpaceObjectState barycenter { get; set; }

			// Token: 0x17001205 RID: 4613
			// (get) Token: 0x06007DAC RID: 32172 RVA: 0x003194AC File Offset: 0x003176AC
			public bool isAscending
			{
				get
				{
					return this.fleetCruiseAcceleration_mps2 > 0.0;
				}
			}

			// Token: 0x17001206 RID: 4614
			// (get) Token: 0x06007DAD RID: 32173 RVA: 0x003194BF File Offset: 0x003176BF
			public double boostDV_mps
			{
				get
				{
					if (!this.isAscending)
					{
						return 0.0;
					}
					return this.DV_mps;
				}
			}

			// Token: 0x17001207 RID: 4615
			// (get) Token: 0x06007DAE RID: 32174 RVA: 0x003194D9 File Offset: 0x003176D9
			public double decelDV_mps
			{
				get
				{
					if (!this.isAscending)
					{
						return this.DV_mps;
					}
					return 0.0;
				}
			}

			// Token: 0x17001208 RID: 4616
			// (get) Token: 0x06007DAF RID: 32175 RVA: 0x003194F3 File Offset: 0x003176F3
			public virtual double DV_mps
			{
				get
				{
					return Mathd.Abs(this.endTime.DifferenceInSeconds(this.startTime) * this.fleetCruiseAcceleration_mps2);
				}
			}

			// Token: 0x17001209 RID: 4617
			// (get) Token: 0x06007DB0 RID: 32176 RVA: 0x00319512 File Offset: 0x00317712
			// (set) Token: 0x06007DB1 RID: 32177 RVA: 0x0031951A File Offset: 0x0031771A
			public bool isImpulse { get; set; }

			// Token: 0x1700120A RID: 4618
			// (get) Token: 0x06007DB2 RID: 32178 RVA: 0x00319523 File Offset: 0x00317723
			// (set) Token: 0x06007DB3 RID: 32179 RVA: 0x0031952B File Offset: 0x0031772B
			public bool isTorch { get; set; }

			// Token: 0x1700120B RID: 4619
			// (get) Token: 0x06007DB4 RID: 32180 RVA: 0x00319534 File Offset: 0x00317734
			// (set) Token: 0x06007DB5 RID: 32181 RVA: 0x0031953C File Offset: 0x0031773C
			public bool isOrbitPhasing { get; set; }

			// Token: 0x1700120C RID: 4620
			// (get) Token: 0x06007DB6 RID: 32182 RVA: 0x00319545 File Offset: 0x00317745
			// (set) Token: 0x06007DB7 RID: 32183 RVA: 0x0031954D File Offset: 0x0031774D
			public bool interruptible { get; set; }

			// Token: 0x06007DB8 RID: 32184 RVA: 0x00319558 File Offset: 0x00317758
			public virtual Trajectory_Patched.ISupportsReducedCopy ReducedCopy(TIDateTime newStartTime, TIDateTime newEndTime)
			{
				if (newStartTime < this.startTime || newStartTime >= this.endTime)
				{
					string[] array = new string[7];
					array[0] = "MicrothrustSegment.ReducedCopy: newStartTime (";
					int num = 1;
					TIDateTime tidateTime = newStartTime;
					array[num] = ((tidateTime != null) ? tidateTime.ToString() : null);
					array[2] = ") out of bounds (";
					int num2 = 3;
					TIDateTime startTime = this.startTime;
					array[num2] = ((startTime != null) ? startTime.ToString() : null);
					array[4] = " - ";
					int num3 = 5;
					TIDateTime endTime = this.endTime;
					array[num3] = ((endTime != null) ? endTime.ToString() : null);
					array[6] = ").";
					Log.Error(string.Concat(array), Array.Empty<object>());
					newStartTime = this.startTime;
				}
				if (newEndTime <= newStartTime || newEndTime > this.endTime)
				{
					string[] array2 = new string[7];
					array2[0] = "MicrothrustSegment.ReducedCopy: newEndTime (";
					int num4 = 1;
					TIDateTime tidateTime2 = newEndTime;
					array2[num4] = ((tidateTime2 != null) ? tidateTime2.ToString() : null);
					array2[2] = ") out of bounds (";
					int num5 = 3;
					TIDateTime tidateTime3 = newStartTime;
					array2[num5] = ((tidateTime3 != null) ? tidateTime3.ToString() : null);
					array2[4] = " - ";
					int num6 = 5;
					TIDateTime endTime2 = this.endTime;
					array2[num6] = ((endTime2 != null) ? endTime2.ToString() : null);
					array2[6] = ").";
					Log.Error(string.Concat(array2), Array.Empty<object>());
					newEndTime = this.startTime;
				}
				Trajectory_Patched.MicrothrustSegment microthrustSegment = (Trajectory_Patched.MicrothrustSegment)base.MemberwiseClone();
				microthrustSegment.startTime = newStartTime;
				microthrustSegment.endTime = newEndTime;
				return microthrustSegment;
			}

			// Token: 0x06007DB9 RID: 32185 RVA: 0x0031969A File Offset: 0x0031789A
			public Vector3d GlobalPositionAtTime(TIDateTime timeToCheck)
			{
				return this.GlobalCartesianStateAtTime(timeToCheck).position;
			}

			// Token: 0x06007DBA RID: 32186 RVA: 0x003196A8 File Offset: 0x003178A8
			public virtual CartesianState GlobalCartesianStateAtTime(TIDateTime timeToCheck)
			{
				CartesianState cartesianState = this.LocalCartesianStateAtTime(timeToCheck);
				Vector3d xzy = (this.barycenter.SpatialRotation * cartesianState.positionDisplay).xzy;
				Vector3d xzy2 = (this.barycenter.SpatialRotation * cartesianState.velocityDisplay).xzy;
				return this.barycenter.ToGlobalCartesianStateAtTime(timeToCheck) + new CartesianState(xzy, xzy2);
			}

			// Token: 0x06007DBB RID: 32187 RVA: 0x00319718 File Offset: 0x00317918
			public CartesianState CartesianStateAtTime(TIDateTime timeToCheck, TISpaceObjectState barycenter)
			{
				CartesianState cartesianState = this.LocalCartesianStateAtTime(timeToCheck);
				if (this.barycenter == barycenter)
				{
					return cartesianState;
				}
				Vector3d xzy = (this.barycenter.SpatialRotation * cartesianState.positionDisplay).xzy;
				Vector3d xzy2 = (this.barycenter.SpatialRotation * cartesianState.velocityDisplay).xzy;
				if (barycenter == this.barycenter.barycenter)
				{
					return this.barycenter.ToLocalCartesianStateAtTime(timeToCheck) + new CartesianState(xzy, xzy2);
				}
				return this.barycenter.ToGlobalCartesianStateAtTime(timeToCheck) + new CartesianState(xzy, xzy2);
			}

			// Token: 0x06007DBC RID: 32188 RVA: 0x003197C4 File Offset: 0x003179C4
			public CartesianState LocalCartesianStateAtTime(TIDateTime timeToCheck)
			{
				return this.OrbitalElementsAtTime(timeToCheck).ToCartesianStateAtTime(timeToCheck.ExportTime(), this.barycenter.mass_kg);
			}

			// Token: 0x06007DBD RID: 32189 RVA: 0x003197F4 File Offset: 0x003179F4
			public virtual OrbitalElementsState OrbitalElementsAtTime(TIDateTime timeToCheck)
			{
				double num = timeToCheck.DifferenceInSeconds(this.epochTime);
				double mu = this.barycenter.mu;
				double num2 = this.initialVelocity_mps - this.fleetCruiseAcceleration_mps2 * num;
				double num3 = mu / (num2 * num2);
				return new OrbitalElementsState
				{
					meanAnomalyAtEpoch_Rad = this.initialMeanAnomaly_rad + (this.FourthPower(this.initialVelocity_mps) - this.FourthPower(num2)) / (4.0 * this.fleetCruiseAcceleration_mps2 * mu),
					semiMajorAxis_m = num3,
					eccentricity = this.eccentricity,
					inclination_Rad = this.inclination_rad,
					longAscendingNode_Rad = this.ascendingNode_rad,
					argPeriapsis_Rad = this.argP_rad,
					epoch = timeToCheck.ExportTime()
				};
			}

			// Token: 0x06007DBE RID: 32190 RVA: 0x003198B8 File Offset: 0x00317AB8
			public double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
			{
				double num = timeToCheck.DifferenceInSeconds(this.epochTime);
				barycenter = this.barycenter;
				double num2 = this.initialVelocity_mps - this.fleetCruiseAcceleration_mps2 * num;
				return barycenter.mu / (num2 * num2);
			}

			// Token: 0x06007DBF RID: 32191 RVA: 0x003198F8 File Offset: 0x00317AF8
			public virtual double DVConsumedByTime(TIDateTime timeToCheck)
			{
				double num = this.endTime.DifferenceInSeconds(this.startTime);
				double num2 = Mathd.Clamp(timeToCheck.DifferenceInSeconds(this.startTime), 0.0, num);
				return Mathd.Abs(this.fleetCruiseAcceleration_mps2 * num2);
			}

			// Token: 0x06007DC0 RID: 32192 RVA: 0x00319940 File Offset: 0x00317B40
			public Trajectory_Patched.ThrustPhase GetThrustPhaseAtTime(TIDateTime timeToCheck)
			{
				if (this.isAscending)
				{
					return Trajectory_Patched.ThrustPhase.Accelerating;
				}
				return Trajectory_Patched.ThrustPhase.Decelerating;
			}

			// Token: 0x06007DC1 RID: 32193 RVA: 0x00319950 File Offset: 0x00317B50
			public virtual bool isPlausible(IMobileAsset fleet)
			{
				if (this.eccentricity <= 0.0)
				{
					Log.Error("Microthrust segment implausible: eccentricity is " + this.eccentricity.ToString() + " which implies a hyperbolic 'orbit'.", Array.Empty<object>());
				}
				TINaturalSpaceObjectState tinaturalSpaceObjectState;
				double distFromBarycenterAtTime_m = this.getDistFromBarycenterAtTime_m(this.startTime, out tinaturalSpaceObjectState);
				double num = Mathd.Abs(this.getDistFromBarycenterAtTime_m(new TIDateTime(this.startTime, 1.0), out tinaturalSpaceObjectState) - distFromBarycenterAtTime_m);
				double num2 = Mathd.Sqrt(this.barycenter.mu / distFromBarycenterAtTime_m);
				if (num / num2 > 1.0)
				{
					Log.Error(string.Concat(new string[]
					{
						"Microthrust segment implausible: initial vertical motion is ",
						num.ToString(),
						"mps and horizontal motion is ",
						num2.ToString(),
						"mps with a ratio of ",
						(num / num2).ToString(),
						" which exceeds the maximum plausible of ",
						1.0.ToString(),
						"."
					}), Array.Empty<object>());
					return false;
				}
				double distFromBarycenterAtTime_m2 = this.getDistFromBarycenterAtTime_m(this.endTime, out tinaturalSpaceObjectState);
				double distFromBarycenterAtTime_m3 = this.getDistFromBarycenterAtTime_m(new TIDateTime(this.endTime, -1.0), out tinaturalSpaceObjectState);
				double num3 = Mathd.Abs(distFromBarycenterAtTime_m2 - distFromBarycenterAtTime_m3);
				double num4 = Mathd.Sqrt(this.barycenter.mu / distFromBarycenterAtTime_m2);
				if (num3 / num4 > 1.0)
				{
					Log.Error(string.Concat(new string[]
					{
						"Microthrust segment implausible: final vertical motion is ",
						num3.ToString(),
						"mps and horizontal motion is ",
						num4.ToString(),
						"mps with a ratio of ",
						(num3 / num4).ToString(),
						"which exceeds the maximum plausible of ",
						1.0.ToString(),
						"."
					}), Array.Empty<object>());
					return false;
				}
				return true;
			}

			// Token: 0x06007DC2 RID: 32194 RVA: 0x00319B38 File Offset: 0x00317D38
			public virtual string DumpSegment()
			{
				string[] array = new string[8];
				array[0] = "microthrust,";
				array[1] = this.barycenter.displayName;
				array[2] = ",";
				int num = 3;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = ",";
				int num2 = 5;
				TIDateTime endTime = this.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				array[6] = ",";
				array[7] = this.DV_mps.ToString();
				return string.Concat(array);
			}

			// Token: 0x06007DC3 RID: 32195 RVA: 0x00319BBC File Offset: 0x00317DBC
			public virtual string deepDump()
			{
				string[] array = new string[25];
				array[0] = "microthrust segment:\n     start time            = ";
				int num = 1;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[2] = "\n     end time              = ";
				int num2 = 3;
				TIDateTime endTime = this.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				array[4] = "\n     epoch time            = ";
				int num3 = 5;
				TIDateTime tidateTime = this.epochTime;
				array[num3] = ((tidateTime != null) ? tidateTime.ToString() : null);
				array[6] = "\n     barycenter            = ";
				int num4 = 7;
				TINaturalSpaceObjectState barycenter = this.barycenter;
				array[num4] = ((barycenter != null) ? barycenter.displayName : null) ?? "null";
				array[8] = "\n     fleet cruise accel    = ";
				array[9] = this.fleetCruiseAcceleration_mps2.ToString();
				array[10] = "m/s2\n     is ascending?         = ";
				array[11] = this.isAscending.ToString();
				array[12] = "\n     initial velocity      = ";
				array[13] = this.initialVelocity_mps.ToString();
				array[14] = "m/s\n     initial mean anomaly  = ";
				array[15] = this.initialMeanAnomaly_rad.ToString();
				array[16] = "rad\n     eccentricity          = ";
				array[17] = this.eccentricity.ToString();
				array[18] = "\n     inclination           = ";
				array[19] = this.inclination_rad.ToString();
				array[20] = "rad\n     long ascending node   = ";
				array[21] = this.ascendingNode_rad.ToString();
				array[22] = "rad\n     argument of periapsis = ";
				array[23] = this.argP_rad.ToString();
				array[24] = "rad\n";
				return string.Concat(array);
			}

			// Token: 0x06007DC4 RID: 32196 RVA: 0x00319D1D File Offset: 0x00317F1D
			private double FourthPower(double x)
			{
				return x * x * x * x;
			}

			// Token: 0x04005D8D RID: 23949
			public TIDateTime epochTime;

			// Token: 0x04005D8F RID: 23951
			public double eccentricity;

			// Token: 0x04005D90 RID: 23952
			public double ascendingNode_rad;

			// Token: 0x04005D91 RID: 23953
			public double inclination_rad;

			// Token: 0x04005D92 RID: 23954
			public double argP_rad;

			// Token: 0x04005D93 RID: 23955
			public double initialVelocity_mps;

			// Token: 0x04005D94 RID: 23956
			public double initialMeanAnomaly_rad;

			// Token: 0x04005D95 RID: 23957
			public double fleetCruiseAcceleration_mps2;
		}

		// Token: 0x02000F69 RID: 3945
		public class OrbitLERPSegment : Trajectory_Patched.IPatchSegmentWithEndTime, Trajectory_Patched.IPatchSegment
		{
			// Token: 0x1700120D RID: 4621
			// (get) Token: 0x06007DC6 RID: 32198 RVA: 0x00319D2E File Offset: 0x00317F2E
			// (set) Token: 0x06007DC7 RID: 32199 RVA: 0x00319D36 File Offset: 0x00317F36
			public TIDateTime startTime { get; set; }

			// Token: 0x1700120E RID: 4622
			// (get) Token: 0x06007DC8 RID: 32200 RVA: 0x00319D3F File Offset: 0x00317F3F
			// (set) Token: 0x06007DC9 RID: 32201 RVA: 0x00319D47 File Offset: 0x00317F47
			public TIDateTime endTime { get; set; }

			// Token: 0x1700120F RID: 4623
			// (get) Token: 0x06007DCA RID: 32202 RVA: 0x00319D50 File Offset: 0x00317F50
			// (set) Token: 0x06007DCB RID: 32203 RVA: 0x00319D58 File Offset: 0x00317F58
			public TINaturalSpaceObjectState barycenter { get; set; }

			// Token: 0x17001210 RID: 4624
			// (get) Token: 0x06007DCC RID: 32204 RVA: 0x00319D61 File Offset: 0x00317F61
			public double boostDV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x17001211 RID: 4625
			// (get) Token: 0x06007DCD RID: 32205 RVA: 0x00319D6C File Offset: 0x00317F6C
			public double decelDV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x17001212 RID: 4626
			// (get) Token: 0x06007DCE RID: 32206 RVA: 0x00319D77 File Offset: 0x00317F77
			public double DV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x17001213 RID: 4627
			// (get) Token: 0x06007DCF RID: 32207 RVA: 0x00319D82 File Offset: 0x00317F82
			// (set) Token: 0x06007DD0 RID: 32208 RVA: 0x00319D8A File Offset: 0x00317F8A
			public bool isImpulse { get; set; }

			// Token: 0x17001214 RID: 4628
			// (get) Token: 0x06007DD1 RID: 32209 RVA: 0x00319D93 File Offset: 0x00317F93
			// (set) Token: 0x06007DD2 RID: 32210 RVA: 0x00319D9B File Offset: 0x00317F9B
			public bool isTorch { get; set; }

			// Token: 0x17001215 RID: 4629
			// (get) Token: 0x06007DD3 RID: 32211 RVA: 0x00319DA4 File Offset: 0x00317FA4
			// (set) Token: 0x06007DD4 RID: 32212 RVA: 0x00319DAC File Offset: 0x00317FAC
			public bool isOrbitPhasing { get; set; }

			// Token: 0x17001216 RID: 4630
			// (get) Token: 0x06007DD5 RID: 32213 RVA: 0x00319DB5 File Offset: 0x00317FB5
			// (set) Token: 0x06007DD6 RID: 32214 RVA: 0x00319DB8 File Offset: 0x00317FB8
			public bool interruptible
			{
				get
				{
					return true;
				}
				set
				{
				}
			}

			// Token: 0x06007DD7 RID: 32215 RVA: 0x00319DBA File Offset: 0x00317FBA
			public Vector3d GlobalPositionAtTime(TIDateTime timeToCheck)
			{
				return this.GlobalCartesianStateAtTime(timeToCheck).position;
			}

			// Token: 0x06007DD8 RID: 32216 RVA: 0x00319DC8 File Offset: 0x00317FC8
			public CartesianState GlobalCartesianStateAtTime(TIDateTime timeToCheck)
			{
				return this.OrbitalElementsAtTime(timeToCheck).ToCartesianStateAtTime(timeToCheck.ExportTime(), this.barycenter.mass_kg).ToGlobal(this.barycenter, timeToCheck);
			}

			// Token: 0x06007DD9 RID: 32217 RVA: 0x00319E04 File Offset: 0x00318004
			public CartesianState CartesianStateAtTime(TIDateTime timeToCheck, TISpaceObjectState barycenter)
			{
				CartesianState cartesianState = this.OrbitalElementsAtTime(timeToCheck).ToCartesianStateAtTime(timeToCheck.ExportTime(), barycenter.mass_kg);
				if (barycenter == this.barycenter)
				{
					return cartesianState;
				}
				return cartesianState.ChangeReferenceFrame(this.barycenter, barycenter, timeToCheck);
			}

			// Token: 0x06007DDA RID: 32218 RVA: 0x00319E4C File Offset: 0x0031804C
			public CartesianState TrueCartesianStateAtTime(TIDateTime timeToCheck, TISpaceObjectState barycenter)
			{
				TIDateTime tidateTime = new TIDateTime(timeToCheck, -0.5);
				TIDateTime tidateTime2 = new TIDateTime(timeToCheck, 0.5);
				Vector3d position = this.CartesianStateAtTime(timeToCheck, barycenter).position;
				Vector3d vector3d = this.CartesianStateAtTime(tidateTime2, barycenter).position - this.CartesianStateAtTime(tidateTime, barycenter).position;
				CartesianState cartesianState = new CartesianState(position, vector3d);
				if (barycenter == this.barycenter)
				{
					return cartesianState;
				}
				return cartesianState.ChangeReferenceFrame(this.barycenter, barycenter, timeToCheck);
			}

			// Token: 0x06007DDB RID: 32219 RVA: 0x00319ED0 File Offset: 0x003180D0
			public CartesianState TrueGlobalCartesianStateAtTime(TIDateTime timeToCheck)
			{
				TIDateTime tidateTime = new TIDateTime(timeToCheck, -0.5);
				TIDateTime tidateTime2 = new TIDateTime(timeToCheck, 0.5);
				Vector3d position = this.CartesianStateAtTime(timeToCheck, this.barycenter).position;
				Vector3d vector3d = this.CartesianStateAtTime(tidateTime2, this.barycenter).position - this.CartesianStateAtTime(tidateTime, this.barycenter).position;
				CartesianState cartesianState = new CartesianState(position, vector3d);
				return cartesianState.ToGlobal(this.barycenter, timeToCheck);
			}

			// Token: 0x06007DDC RID: 32220 RVA: 0x00319F54 File Offset: 0x00318154
			public OrbitalElementsState OrbitalElementsAtTime(TIDateTime time)
			{
				double num = Mathd.Clamp01(time.DifferenceInSeconds(this.startTime) / this.endTime.DifferenceInSeconds(this.startTime));
				return new OrbitalElementsState
				{
					epoch = this.initialOrbit.epoch,
					longAscendingNode_Rad = Mathd.BerpRadians(this.initialOrbit.longAscendingNode_Rad, this.finalOrbit.longAscendingNode_Rad, num),
					argPeriapsis_Rad = Mathd.BerpRadians(this.initialOrbit.argPeriapsis_Rad, this.finalOrbit.argPeriapsis_Rad, num),
					inclination_Rad = Mathd.BerpRadians(this.initialOrbit.inclination_Rad, this.finalOrbit.inclination_Rad, num),
					semiMajorAxis_m = Mathd.Berp(this.initialOrbit.semiMajorAxis_m, this.finalOrbit.semiMajorAxis_m, num),
					eccentricity = Mathd.Berp(this.initialOrbit.eccentricity, this.finalOrbit.eccentricity, num),
					meanAnomalyAtEpoch_Rad = Mathd.Berp(this.initialOrbit.meanAnomalyAtEpoch_Rad, this.finalOrbit.meanAnomalyAtEpoch_Rad, num)
				};
			}

			// Token: 0x06007DDD RID: 32221 RVA: 0x0031A072 File Offset: 0x00318272
			public double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
			{
				barycenter = this.barycenter;
				return this.OrbitalElementsAtTime(timeToCheck).semiMajorAxis_m;
			}

			// Token: 0x06007DDE RID: 32222 RVA: 0x0031A088 File Offset: 0x00318288
			public double DVConsumedByTime(TIDateTime timeToCheck)
			{
				return 0.0;
			}

			// Token: 0x06007DDF RID: 32223 RVA: 0x0031A093 File Offset: 0x00318293
			public Trajectory_Patched.ThrustPhase GetThrustPhaseAtTime(TIDateTime timeToCheck)
			{
				return Trajectory_Patched.ThrustPhase.Coasting;
			}

			// Token: 0x06007DE0 RID: 32224 RVA: 0x0031A098 File Offset: 0x00318298
			public bool isPlausible(IMobileAsset fleet)
			{
				if (this.initialOrbit.eccentricity >= 1.0)
				{
					Log.Error("Orbit LERP segment implausible: initial orbit's eccentricity is " + this.initialOrbit.eccentricity.ToString() + " which implies a hyperbolic 'orbit'.", Array.Empty<object>());
					return false;
				}
				if (this.finalOrbit.eccentricity >= 1.0)
				{
					Log.Error("Orbit LERP segment implausible: final orbit's eccentricity is " + this.finalOrbit.eccentricity.ToString() + " which implies a hyperbolic 'orbit'.", Array.Empty<object>());
					return false;
				}
				if (this.initialOrbit.semiMajorAxis_m <= 0.0)
				{
					Log.Error("Orbit LERP segment implausible: intial orbit's semi major axis is " + this.initialOrbit.semiMajorAxis_m.ToString() + "m which implies a hyperbolic 'orbit'.", Array.Empty<object>());
					return false;
				}
				if (this.finalOrbit.semiMajorAxis_m <= 0.0)
				{
					Log.Error("Orbit LERP segment implausible: final orbit's semi major axis is " + this.finalOrbit.semiMajorAxis_m.ToString() + "m which implies a hyperbolic 'orbit'.", Array.Empty<object>());
					return false;
				}
				return true;
			}

			// Token: 0x06007DE1 RID: 32225 RVA: 0x0031A1AC File Offset: 0x003183AC
			public string DumpSegment()
			{
				string[] array = new string[8];
				array[0] = "orbitLERP,";
				array[1] = this.barycenter.displayName;
				array[2] = ",";
				int num = 3;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = ",";
				int num2 = 5;
				TIDateTime endTime = this.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				array[6] = ",";
				array[7] = this.DV_mps.ToString();
				return string.Concat(array);
			}

			// Token: 0x06007DE2 RID: 32226 RVA: 0x0031A230 File Offset: 0x00318430
			public virtual string deepDump()
			{
				string[] array = new string[37];
				array[0] = "orbit LERP segment:\n     barycenter = ";
				int num = 1;
				TINaturalSpaceObjectState barycenter = this.barycenter;
				array[num] = ((barycenter != null) ? barycenter.displayName : null) ?? "null";
				array[2] = "\n     start time = ";
				int num2 = 3;
				TIDateTime startTime = this.startTime;
				array[num2] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = "\n     end time   = ";
				int num3 = 5;
				TIDateTime endTime = this.endTime;
				array[num3] = ((endTime != null) ? endTime.ToString() : null);
				array[6] = "\n     barycenter = ";
				array[7] = this.barycenter.displayName;
				array[8] = "\n     start semi major axis       = ";
				array[9] = this.initialOrbit.semiMajorAxis_m.ToString();
				array[10] = "m\n     start eccentricity          = ";
				array[11] = this.initialOrbit.eccentricity.ToString();
				array[12] = "\n     start long ascending node   = ";
				array[13] = this.initialOrbit.longAscendingNode_Rad.ToString();
				array[14] = "rad\n     start inclination           = ";
				array[15] = this.initialOrbit.inclination_Rad.ToString();
				array[16] = "rad\n     start arg periapsis         = ";
				array[17] = this.initialOrbit.argPeriapsis_Rad.ToString();
				array[18] = "rad\n     start mean anomaly at epoch = ";
				array[19] = this.initialOrbit.meanAnomalyAtEpoch_Rad.ToString();
				array[20] = "rad\n     start epoch                 = ";
				array[21] = this.initialOrbit.epoch.ToString();
				array[22] = "\n     end semi major axis       = ";
				array[23] = this.finalOrbit.semiMajorAxis_m.ToString();
				array[24] = "m\n     end eccentricity          = ";
				array[25] = this.finalOrbit.eccentricity.ToString();
				array[26] = "\n     end long ascending node   = ";
				array[27] = this.finalOrbit.longAscendingNode_Rad.ToString();
				array[28] = "rad\n     end inclination           = ";
				array[29] = this.finalOrbit.inclination_Rad.ToString();
				array[30] = "rad\n     end arg periapsis         = ";
				array[31] = this.finalOrbit.argPeriapsis_Rad.ToString();
				array[32] = "rad\n     end mean anomaly at epoch = ";
				array[33] = this.finalOrbit.meanAnomalyAtEpoch_Rad.ToString();
				array[34] = "rad\n     end epoch                 = ";
				array[35] = this.finalOrbit.epoch.ToString();
				array[36] = "\n";
				return string.Concat(array);
			}

			// Token: 0x04005D9C RID: 23964
			public OrbitalElementsState initialOrbit;

			// Token: 0x04005D9D RID: 23965
			public OrbitalElementsState finalOrbit;
		}

		// Token: 0x02000F6A RID: 3946
		public class HyperbolicOrbitSegment : Trajectory_Patched.OrbitSegment
		{
			// Token: 0x06007DE4 RID: 32228 RVA: 0x0031A468 File Offset: 0x00318668
			public override double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
			{
				barycenter = base.barycenter;
				return base.CartesianStateAtTime(timeToCheck, base.barycenter).position.magnitude;
			}

			// Token: 0x06007DE5 RID: 32229 RVA: 0x0031A498 File Offset: 0x00318698
			public override bool isPlausible(IMobileAsset fleet)
			{
				if (this.orbit.eccentricity <= 1.0)
				{
					Log.Error("Hyperbolic 'orbit' segment implausible: eccentricity was " + this.orbit.eccentricity.ToString() + " which implies that the trajectory is elliptical.", Array.Empty<object>());
					return false;
				}
				if (this.orbit.semiMajorAxis_m >= 0.0)
				{
					Log.Error("Hyperbolic 'orbit' segment implausible: semi major axis was " + this.orbit.semiMajorAxis_m.ToString() + "m which implies that the trajectory is elliptical.", Array.Empty<object>());
					return false;
				}
				return true;
			}

			// Token: 0x06007DE6 RID: 32230 RVA: 0x0031A528 File Offset: 0x00318728
			public override string DumpSegment()
			{
				string[] array = new string[6];
				array[0] = "hyperbolic orbit,";
				array[1] = base.barycenter.displayName;
				array[2] = ",";
				int num = 3;
				TIDateTime startTime = base.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = ",unknownEndTime,";
				array[5] = base.DV_mps.ToString();
				return string.Concat(array);
			}

			// Token: 0x06007DE7 RID: 32231 RVA: 0x0031A58C File Offset: 0x0031878C
			public override string deepDump()
			{
				string[] array = new string[19];
				array[0] = "hyperbolic orbit segment:\n     start time = ";
				int num = 1;
				TIDateTime startTime = base.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[2] = "\n     barycenter = ";
				int num2 = 3;
				TINaturalSpaceObjectState barycenter = base.barycenter;
				array[num2] = ((barycenter != null) ? barycenter.displayName : null) ?? "null";
				array[4] = "\n     semi major axis       = ";
				array[5] = this.orbit.semiMajorAxis_m.ToString();
				array[6] = "m\n     eccentricity          = ";
				array[7] = this.orbit.eccentricity.ToString();
				array[8] = "\n     long ascending node   = ";
				array[9] = this.orbit.longAscendingNode_Rad.ToString();
				array[10] = "rad\n     inclination           = ";
				array[11] = this.orbit.inclination_Rad.ToString();
				array[12] = "rad\n     arg periapsis         = ";
				array[13] = this.orbit.argPeriapsis_Rad.ToString();
				array[14] = "rad\n     mean anomaly at epoch = ";
				array[15] = this.orbit.meanAnomalyAtEpoch_Rad.ToString();
				array[16] = "rad\n     epoch                 = ";
				array[17] = this.orbit.epoch.ToString();
				array[18] = "\n";
				return string.Concat(array);
			}
		}

		// Token: 0x02000F6B RID: 3947
		public class OrbitSegment : Trajectory_Patched.IPatchSegment
		{
			// Token: 0x17001217 RID: 4631
			// (get) Token: 0x06007DE9 RID: 32233 RVA: 0x0031A6BF File Offset: 0x003188BF
			// (set) Token: 0x06007DEA RID: 32234 RVA: 0x0031A6C7 File Offset: 0x003188C7
			public TIDateTime startTime { get; set; }

			// Token: 0x17001218 RID: 4632
			// (get) Token: 0x06007DEB RID: 32235 RVA: 0x0031A6D0 File Offset: 0x003188D0
			// (set) Token: 0x06007DEC RID: 32236 RVA: 0x0031A6D8 File Offset: 0x003188D8
			public TINaturalSpaceObjectState barycenter { get; set; }

			// Token: 0x17001219 RID: 4633
			// (get) Token: 0x06007DED RID: 32237 RVA: 0x0031A6E1 File Offset: 0x003188E1
			public double boostDV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x1700121A RID: 4634
			// (get) Token: 0x06007DEE RID: 32238 RVA: 0x0031A6EC File Offset: 0x003188EC
			public double decelDV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x1700121B RID: 4635
			// (get) Token: 0x06007DEF RID: 32239 RVA: 0x0031A6F7 File Offset: 0x003188F7
			public double DV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x1700121C RID: 4636
			// (get) Token: 0x06007DF0 RID: 32240 RVA: 0x0031A702 File Offset: 0x00318902
			// (set) Token: 0x06007DF1 RID: 32241 RVA: 0x0031A70A File Offset: 0x0031890A
			public bool isImpulse { get; set; }

			// Token: 0x1700121D RID: 4637
			// (get) Token: 0x06007DF2 RID: 32242 RVA: 0x0031A713 File Offset: 0x00318913
			// (set) Token: 0x06007DF3 RID: 32243 RVA: 0x0031A71B File Offset: 0x0031891B
			public bool isTorch { get; set; }

			// Token: 0x1700121E RID: 4638
			// (get) Token: 0x06007DF4 RID: 32244 RVA: 0x0031A724 File Offset: 0x00318924
			// (set) Token: 0x06007DF5 RID: 32245 RVA: 0x0031A72C File Offset: 0x0031892C
			public bool isOrbitPhasing { get; set; }

			// Token: 0x1700121F RID: 4639
			// (get) Token: 0x06007DF6 RID: 32246 RVA: 0x0031A735 File Offset: 0x00318935
			// (set) Token: 0x06007DF7 RID: 32247 RVA: 0x0031A738 File Offset: 0x00318938
			public bool interruptible
			{
				get
				{
					return true;
				}
				set
				{
				}
			}

			// Token: 0x06007DF8 RID: 32248 RVA: 0x0031A73A File Offset: 0x0031893A
			public Vector3d GlobalPositionAtTime(TIDateTime timeToCheck)
			{
				return this.GlobalCartesianStateAtTime(timeToCheck).position;
			}

			// Token: 0x06007DF9 RID: 32249 RVA: 0x0031A748 File Offset: 0x00318948
			public CartesianState GlobalCartesianStateAtTime(TIDateTime timeToCheck)
			{
				return this.orbit.ToCartesianStateAtTime(timeToCheck.ExportTime(), this.barycenter.mass_kg).ToGlobal(this.barycenter, timeToCheck);
			}

			// Token: 0x06007DFA RID: 32250 RVA: 0x0031A780 File Offset: 0x00318980
			public CartesianState CartesianStateAtTime(TIDateTime timeToCheck, TISpaceObjectState barycenter)
			{
				CartesianState cartesianState = this.orbit.ToCartesianStateAtTime(timeToCheck.ExportTime(), barycenter.mass_kg);
				if (barycenter == this.barycenter)
				{
					return cartesianState;
				}
				return cartesianState.ChangeReferenceFrame(this.barycenter, barycenter, timeToCheck);
			}

			// Token: 0x06007DFB RID: 32251 RVA: 0x0031A7C4 File Offset: 0x003189C4
			public OrbitalElementsState OrbitalElementsAtTime(TIDateTime _)
			{
				return new OrbitalElementsState(this.orbit);
			}

			// Token: 0x06007DFC RID: 32252 RVA: 0x0031A7D1 File Offset: 0x003189D1
			public virtual double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
			{
				barycenter = this.barycenter;
				return this.orbit.semiMajorAxis_m;
			}

			// Token: 0x06007DFD RID: 32253 RVA: 0x0031A7E6 File Offset: 0x003189E6
			public double DVConsumedByTime(TIDateTime timeToCheck)
			{
				return 0.0;
			}

			// Token: 0x06007DFE RID: 32254 RVA: 0x0031A7F1 File Offset: 0x003189F1
			public Trajectory_Patched.ThrustPhase GetThrustPhaseAtTime(TIDateTime timeToCheck)
			{
				return Trajectory_Patched.ThrustPhase.Coasting;
			}

			// Token: 0x06007DFF RID: 32255 RVA: 0x0031A7F4 File Offset: 0x003189F4
			public virtual bool isPlausible(IMobileAsset fleet)
			{
				if (this.orbit.eccentricity >= 1.0)
				{
					Log.Error("Orbit segment implausible: eccentricity was " + this.orbit.eccentricity.ToString() + " which implies a hyperbolic 'orbit'.", Array.Empty<object>());
					return false;
				}
				if (this.orbit.semiMajorAxis_m <= 0.0)
				{
					Log.Error("Orbit segment implausible: semi major axis was " + this.orbit.semiMajorAxis_m.ToString() + "m which implies a hyperbolic 'orbit'.", Array.Empty<object>());
					return false;
				}
				return true;
			}

			// Token: 0x06007E00 RID: 32256 RVA: 0x0031A884 File Offset: 0x00318A84
			public virtual string DumpSegment()
			{
				string[] array = new string[6];
				array[0] = "orbit,";
				array[1] = this.barycenter.displayName;
				array[2] = ",";
				int num = 3;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = ",unknownEndTime,";
				array[5] = this.DV_mps.ToString();
				return string.Concat(array);
			}

			// Token: 0x06007E01 RID: 32257 RVA: 0x0031A8E8 File Offset: 0x00318AE8
			public virtual string deepDump()
			{
				string[] array = new string[19];
				array[0] = "orbit segment:\n     start time = ";
				int num = 1;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[2] = "\n     barycenter = ";
				int num2 = 3;
				TINaturalSpaceObjectState barycenter = this.barycenter;
				array[num2] = ((barycenter != null) ? barycenter.displayName : null) ?? "null";
				array[4] = "\n     semi major axis       = ";
				array[5] = this.orbit.semiMajorAxis_m.ToString();
				array[6] = "m\n     eccentricity          = ";
				array[7] = this.orbit.eccentricity.ToString();
				array[8] = "\n     long ascending node   = ";
				array[9] = this.orbit.longAscendingNode_Rad.ToString();
				array[10] = "rad\n     inclination           = ";
				array[11] = this.orbit.inclination_Rad.ToString();
				array[12] = "rad\n     arg periapsis         = ";
				array[13] = this.orbit.argPeriapsis_Rad.ToString();
				array[14] = "rad\n     mean anomaly at epoch = ";
				array[15] = this.orbit.meanAnomalyAtEpoch_Rad.ToString();
				array[16] = "rad\n     epoch                 = ";
				array[17] = this.orbit.epoch.ToString();
				array[18] = "\n";
				return string.Concat(array);
			}

			// Token: 0x04005DA4 RID: 23972
			public OrbitalElementsState orbit;
		}

		// Token: 0x02000F6C RID: 3948
		public class BurnSegment : Trajectory_Patched.IPatchSegmentWithEndTime, Trajectory_Patched.IPatchSegment, Trajectory_Patched.ISupportsReducedCopy
		{
			// Token: 0x17001220 RID: 4640
			// (get) Token: 0x06007E03 RID: 32259 RVA: 0x0031AA1B File Offset: 0x00318C1B
			// (set) Token: 0x06007E04 RID: 32260 RVA: 0x0031AA23 File Offset: 0x00318C23
			public TIDateTime startTime { get; set; }

			// Token: 0x17001221 RID: 4641
			// (get) Token: 0x06007E05 RID: 32261 RVA: 0x0031AA2C File Offset: 0x00318C2C
			// (set) Token: 0x06007E06 RID: 32262 RVA: 0x0031AA34 File Offset: 0x00318C34
			public bool isImpulse { get; set; }

			// Token: 0x17001222 RID: 4642
			// (get) Token: 0x06007E07 RID: 32263 RVA: 0x0031AA3D File Offset: 0x00318C3D
			// (set) Token: 0x06007E08 RID: 32264 RVA: 0x0031AA45 File Offset: 0x00318C45
			public bool isTorch { get; set; }

			// Token: 0x17001223 RID: 4643
			// (get) Token: 0x06007E09 RID: 32265 RVA: 0x0031AA4E File Offset: 0x00318C4E
			// (set) Token: 0x06007E0A RID: 32266 RVA: 0x0031AA56 File Offset: 0x00318C56
			public bool isOrbitPhasing { get; set; }

			// Token: 0x17001224 RID: 4644
			// (get) Token: 0x06007E0B RID: 32267 RVA: 0x0031AA5F File Offset: 0x00318C5F
			public virtual double boostDV_mps
			{
				get
				{
					if (!this.isBoost)
					{
						return 0.0;
					}
					return this.DV_mps;
				}
			}

			// Token: 0x17001225 RID: 4645
			// (get) Token: 0x06007E0C RID: 32268 RVA: 0x0031AA79 File Offset: 0x00318C79
			public virtual double decelDV_mps
			{
				get
				{
					if (!this.isBoost)
					{
						return this.DV_mps;
					}
					return 0.0;
				}
			}

			// Token: 0x17001226 RID: 4646
			// (get) Token: 0x06007E0D RID: 32269 RVA: 0x0031AA93 File Offset: 0x00318C93
			public virtual double DV_mps
			{
				get
				{
					return this.burnDuration_s * this.fleetAccel_mps2;
				}
			}

			// Token: 0x17001227 RID: 4647
			// (get) Token: 0x06007E0E RID: 32270 RVA: 0x0031AAA2 File Offset: 0x00318CA2
			// (set) Token: 0x06007E0F RID: 32271 RVA: 0x0031AAAA File Offset: 0x00318CAA
			public bool interruptible { get; set; }

			// Token: 0x17001228 RID: 4648
			// (get) Token: 0x06007E10 RID: 32272 RVA: 0x0031AAB3 File Offset: 0x00318CB3
			// (set) Token: 0x06007E11 RID: 32273 RVA: 0x0031AACC File Offset: 0x00318CCC
			public TIDateTime endTime
			{
				get
				{
					TIDateTime tidateTime = new TIDateTime(this.startTime);
					tidateTime.AddSeconds(this.burnDuration_s);
					return tidateTime;
				}
				set
				{
					this.burnDuration_s = value.DifferenceInSeconds(this.startTime);
				}
			}

			// Token: 0x17001229 RID: 4649
			// (get) Token: 0x06007E12 RID: 32274 RVA: 0x0031AAE0 File Offset: 0x00318CE0
			// (set) Token: 0x06007E13 RID: 32275 RVA: 0x0031AAE8 File Offset: 0x00318CE8
			public TINaturalSpaceObjectState barycenter { get; set; }

			// Token: 0x06007E14 RID: 32276 RVA: 0x0031AAF4 File Offset: 0x00318CF4
			public Trajectory_Patched.ISupportsReducedCopy ReducedCopy(TIDateTime newStartTime, TIDateTime newEndTime)
			{
				TIDateTime startTime = this.startTime;
				TIDateTime endTime = this.endTime;
				if (newStartTime < startTime || newStartTime >= endTime)
				{
					string[] array = new string[7];
					array[0] = "BurnSegment: new start time (";
					int num = 1;
					TIDateTime tidateTime = newStartTime;
					array[num] = ((tidateTime != null) ? tidateTime.ToString() : null);
					array[2] = ") is out of bounds (";
					int num2 = 3;
					TIDateTime tidateTime2 = startTime;
					array[num2] = ((tidateTime2 != null) ? tidateTime2.ToString() : null);
					array[4] = " - ";
					int num3 = 5;
					TIDateTime tidateTime3 = endTime;
					array[num3] = ((tidateTime3 != null) ? tidateTime3.ToString() : null);
					array[6] = ").";
					Log.Error(string.Concat(array), Array.Empty<object>());
					newStartTime = startTime;
				}
				if (newEndTime <= newStartTime || newEndTime > endTime)
				{
					string[] array2 = new string[7];
					array2[0] = "BurnSegment: new start time (";
					int num4 = 1;
					TIDateTime tidateTime4 = newEndTime;
					array2[num4] = ((tidateTime4 != null) ? tidateTime4.ToString() : null);
					array2[2] = ") is out of bounds (";
					int num5 = 3;
					TIDateTime tidateTime5 = newStartTime;
					array2[num5] = ((tidateTime5 != null) ? tidateTime5.ToString() : null);
					array2[4] = " - ";
					int num6 = 5;
					TIDateTime tidateTime6 = endTime;
					array2[num6] = ((tidateTime6 != null) ? tidateTime6.ToString() : null);
					array2[6] = ").";
					Log.Error(string.Concat(array2), Array.Empty<object>());
					newEndTime = endTime;
				}
				double num7 = newStartTime.DifferenceInSeconds(startTime);
				double num8 = newEndTime.DifferenceInSeconds(startTime);
				BurnBezierDescription burnBezierDescription = this.burnDescription;
				CartesianState cartesianState = new CartesianState(burnBezierDescription.LocationInBurn(num7, this.burnDuration_s).xzy, burnBezierDescription.VelocityInBurn(num7, this.burnDuration_s).xzy);
				CartesianState cartesianState2 = new CartesianState(burnBezierDescription.LocationInBurn(num8, this.burnDuration_s).xzy, burnBezierDescription.VelocityInBurn(num8, this.burnDuration_s).xzy);
				double num9 = num8 - num7;
				BurnBezierDescription burnBezierDescription2 = new BurnBezierDescription(cartesianState, cartesianState2, num9);
				return new Trajectory_Patched.BurnSegment
				{
					startTime = newStartTime,
					fleetAccel_mps2 = this.fleetAccel_mps2,
					isBoost = this.isBoost,
					isImpulse = this.isImpulse,
					isTorch = this.isTorch,
					isOrbitPhasing = this.isOrbitPhasing,
					interruptible = this.interruptible,
					barycenter = this.barycenter,
					burnDuration_s = num9,
					burnDescription = burnBezierDescription2
				};
			}

			// Token: 0x06007E15 RID: 32277 RVA: 0x0031AD04 File Offset: 0x00318F04
			public CartesianState GlobalCartesianStateAtTime(TIDateTime timeToCheck)
			{
				double num = timeToCheck.DifferenceInSeconds(this.startTime);
				CartesianState cartesianState = new CartesianState(this.burnDescription.LocationInBurn(num, this.burnDuration_s), this.burnDescription.VelocityInBurn(num, this.burnDuration_s));
				return (this.barycenter.SpatialRotation * cartesianState).xzy + this.barycenter.ToGlobalCartesianStateAtTime(timeToCheck);
			}

			// Token: 0x06007E16 RID: 32278 RVA: 0x0031AD74 File Offset: 0x00318F74
			public Vector3d GlobalPositionAtTime(TIDateTime timeToCheck)
			{
				double num = timeToCheck.DifferenceInSeconds(this.startTime);
				Vector3d vector3d = this.burnDescription.LocationInBurn(num, this.burnDuration_s);
				return (this.barycenter.SpatialRotation * vector3d).xzy + this.barycenter.ToGlobalCartesianStateAtTime(timeToCheck).position;
			}

			// Token: 0x06007E17 RID: 32279 RVA: 0x0031ADD0 File Offset: 0x00318FD0
			public virtual double DVConsumedByTime(TIDateTime timeToCheck)
			{
				double num = Mathd.Clamp(timeToCheck.DifferenceInSeconds(this.startTime), 0.0, this.burnDuration_s);
				return this.fleetAccel_mps2 * num;
			}

			// Token: 0x06007E18 RID: 32280 RVA: 0x0031AE06 File Offset: 0x00319006
			public Trajectory_Patched.ThrustPhase GetThrustPhaseAtTime(TIDateTime timeToCheck)
			{
				if (this.isBoost)
				{
					return Trajectory_Patched.ThrustPhase.Accelerating;
				}
				return Trajectory_Patched.ThrustPhase.Decelerating;
			}

			// Token: 0x06007E19 RID: 32281 RVA: 0x0031AE14 File Offset: 0x00319014
			public OrbitalElementsState OrbitalElementsAtTime(TIDateTime timeToCheck)
			{
				Mathd.Clamp(timeToCheck.DifferenceInSeconds(this.startTime), 0.0, this.burnDuration_s);
				return this.GlobalCartesianStateAtTime(timeToCheck).ToLocal(this.barycenter, timeToCheck).ToOrbitalElementsState(this.barycenter.mu, new DateTime?(timeToCheck.ExportTime()));
			}

			// Token: 0x06007E1A RID: 32282 RVA: 0x0031AE78 File Offset: 0x00319078
			public double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
			{
				barycenter = this.barycenter;
				double num = timeToCheck.DifferenceInSeconds(this.startTime);
				return this.burnDescription.LocationInBurn(num, this.burnDuration_s).magnitude;
			}

			// Token: 0x06007E1B RID: 32283 RVA: 0x0031AEB4 File Offset: 0x003190B4
			public virtual bool isPlausible(IMobileAsset fleet)
			{
				double num = this.burnDescription.MaxAccelerationDuringBurn_mps2(this.burnDuration_s);
				if (num > (double)fleet.cruiseAcceleration_mps2 * 2.0)
				{
					Log.Error("Burn segment implausible: maximum acceleration is " + num.ToString() + "m/s2, which exceeds the fleet'scruise acceleration of " + fleet.cruiseAcceleration_mps2.ToString(), Array.Empty<object>());
					return false;
				}
				return true;
			}

			// Token: 0x06007E1C RID: 32284 RVA: 0x0031AF18 File Offset: 0x00319118
			public virtual string DumpSegment()
			{
				string[] array = new string[8];
				array[0] = "burn,";
				array[1] = this.barycenter.displayName;
				array[2] = ",";
				int num = 3;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = ",";
				int num2 = 5;
				TIDateTime endTime = this.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				array[6] = ",";
				array[7] = this.DV_mps.ToString();
				return string.Concat(array);
			}

			// Token: 0x06007E1D RID: 32285 RVA: 0x0031AF9C File Offset: 0x0031919C
			public virtual string deepDump()
			{
				string[] array = new string[10];
				array[0] = "burn segment:\n     start time = ";
				int num = 1;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[2] = "\n     end time   = ";
				int num2 = 3;
				TIDateTime endTime = this.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				array[4] = "\n     barycenter = ";
				array[5] = this.barycenter.displayName;
				array[6] = "\n     duration   = ";
				array[7] = this.burnDuration_s.ToString();
				array[8] = "\n";
				array[9] = this.burnDescription.deepDump();
				return string.Concat(array);
			}

			// Token: 0x04005DA9 RID: 23977
			public double burnDuration_s;

			// Token: 0x04005DAA RID: 23978
			public double fleetAccel_mps2;

			// Token: 0x04005DAB RID: 23979
			public bool isBoost;

			// Token: 0x04005DB1 RID: 23985
			public BurnBezierDescription burnDescription;
		}

		// Token: 0x02000F6D RID: 3949
		public class FalseBurnSegment : Trajectory_Patched.BurnSegment
		{
			// Token: 0x1700122A RID: 4650
			// (get) Token: 0x06007E1F RID: 32287 RVA: 0x0031B03A File Offset: 0x0031923A
			public override double DV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x1700122B RID: 4651
			// (get) Token: 0x06007E20 RID: 32288 RVA: 0x0031B045 File Offset: 0x00319245
			public override double boostDV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x1700122C RID: 4652
			// (get) Token: 0x06007E21 RID: 32289 RVA: 0x0031B050 File Offset: 0x00319250
			public override double decelDV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x06007E22 RID: 32290 RVA: 0x0031B05B File Offset: 0x0031925B
			public override double DVConsumedByTime(TIDateTime timeToCheck)
			{
				return 0.0;
			}

			// Token: 0x06007E23 RID: 32291 RVA: 0x0031B068 File Offset: 0x00319268
			public override string DumpSegment()
			{
				string[] array = new string[6];
				array[0] = "false burn,";
				array[1] = base.barycenter.displayName;
				array[2] = ",";
				int num = 3;
				TIDateTime startTime = base.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = ",";
				int num2 = 5;
				TIDateTime endTime = base.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				return string.Concat(array);
			}

			// Token: 0x06007E24 RID: 32292 RVA: 0x0031B0D0 File Offset: 0x003192D0
			public override bool isPlausible(IMobileAsset fleet)
			{
				double magnitude = this.burnDescription.LocationInBurn(0.0, 1.0).magnitude;
				double num = base.barycenter.localAccelerationDueToGravity_ms2(magnitude);
				double num2 = this.burnDescription.InitialAcceleration(this.burnDuration_s);
				if (num2 > num * 2.0)
				{
					Log.Error(string.Concat(new string[]
					{
						"False burn segment implausible: the initial acceleration is ",
						num2.ToString(),
						"m/s2 but the acceleration from the local barycenter (",
						base.barycenter.displayName,
						") at that distance (",
						magnitude.ToString(),
						"m) is only ",
						num.ToString(),
						"m/s2."
					}), Array.Empty<object>());
					return false;
				}
				double magnitude2 = this.burnDescription.LocationInBurn(1.0, 1.0).magnitude;
				double num3 = base.barycenter.localAccelerationDueToGravity_ms2(magnitude2);
				double num4 = this.burnDescription.FinalAcceleration(this.burnDuration_s);
				if (num4 > num3 * 2.0)
				{
					Log.Error(string.Concat(new string[]
					{
						"False burn segment implausible: the final acceleration is ",
						num4.ToString(),
						"m/s2 but the acceleration from the local barycenter (",
						base.barycenter.displayName,
						") at that distance (",
						magnitude2.ToString(),
						"m) is only ",
						num3.ToString(),
						"m/s2."
					}), Array.Empty<object>());
					return false;
				}
				return true;
			}

			// Token: 0x06007E25 RID: 32293 RVA: 0x0031B264 File Offset: 0x00319464
			public override string deepDump()
			{
				string[] array = new string[10];
				array[0] = "false burn segment:\n     start time = ";
				int num = 1;
				TIDateTime startTime = base.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[2] = "\n     end time   = ";
				int num2 = 3;
				TIDateTime endTime = base.endTime;
				array[num2] = ((endTime != null) ? endTime.ToString() : null);
				array[4] = "\n     barycenter = ";
				array[5] = base.barycenter.displayName;
				array[6] = "\n     duration   = ";
				array[7] = this.burnDuration_s.ToString();
				array[8] = "\n";
				array[9] = this.burnDescription.deepDump();
				return string.Concat(array);
			}
		}

		// Token: 0x02000F6E RID: 3950
		public class TorchCoastSegment : Trajectory_Patched.IPatchSegment
		{
			// Token: 0x1700122D RID: 4653
			// (get) Token: 0x06007E27 RID: 32295 RVA: 0x0031B302 File Offset: 0x00319502
			// (set) Token: 0x06007E28 RID: 32296 RVA: 0x0031B30A File Offset: 0x0031950A
			public TIDateTime startTime { get; set; }

			// Token: 0x1700122E RID: 4654
			// (get) Token: 0x06007E29 RID: 32297 RVA: 0x0031B313 File Offset: 0x00319513
			// (set) Token: 0x06007E2A RID: 32298 RVA: 0x0031B31B File Offset: 0x0031951B
			public TINaturalSpaceObjectState barycenter { get; set; }

			// Token: 0x1700122F RID: 4655
			// (get) Token: 0x06007E2B RID: 32299 RVA: 0x0031B324 File Offset: 0x00319524
			public double boostDV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x17001230 RID: 4656
			// (get) Token: 0x06007E2C RID: 32300 RVA: 0x0031B32F File Offset: 0x0031952F
			public double decelDV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x17001231 RID: 4657
			// (get) Token: 0x06007E2D RID: 32301 RVA: 0x0031B33A File Offset: 0x0031953A
			public double DV_mps
			{
				get
				{
					return 0.0;
				}
			}

			// Token: 0x17001232 RID: 4658
			// (get) Token: 0x06007E2E RID: 32302 RVA: 0x0031B345 File Offset: 0x00319545
			// (set) Token: 0x06007E2F RID: 32303 RVA: 0x0031B34D File Offset: 0x0031954D
			public bool isImpulse { get; set; }

			// Token: 0x17001233 RID: 4659
			// (get) Token: 0x06007E30 RID: 32304 RVA: 0x0031B356 File Offset: 0x00319556
			// (set) Token: 0x06007E31 RID: 32305 RVA: 0x0031B35E File Offset: 0x0031955E
			public bool isTorch { get; set; }

			// Token: 0x17001234 RID: 4660
			// (get) Token: 0x06007E32 RID: 32306 RVA: 0x0031B367 File Offset: 0x00319567
			// (set) Token: 0x06007E33 RID: 32307 RVA: 0x0031B36F File Offset: 0x0031956F
			public bool isOrbitPhasing { get; set; }

			// Token: 0x17001235 RID: 4661
			// (get) Token: 0x06007E34 RID: 32308 RVA: 0x0031B378 File Offset: 0x00319578
			// (set) Token: 0x06007E35 RID: 32309 RVA: 0x0031B37B File Offset: 0x0031957B
			public bool interruptible
			{
				get
				{
					return true;
				}
				set
				{
				}
			}

			// Token: 0x06007E36 RID: 32310 RVA: 0x0031B37D File Offset: 0x0031957D
			public double DVConsumedByTime(TIDateTime timeToCheck)
			{
				return 0.0;
			}

			// Token: 0x06007E37 RID: 32311 RVA: 0x0031B388 File Offset: 0x00319588
			public Trajectory_Patched.ThrustPhase GetThrustPhaseAtTime(TIDateTime timeToCheck)
			{
				return Trajectory_Patched.ThrustPhase.Coasting;
			}

			// Token: 0x06007E38 RID: 32312 RVA: 0x0031B38C File Offset: 0x0031958C
			public CartesianState GlobalCartesianStateAtTime(TIDateTime timeToCheck)
			{
				Vector3d vector3d = this.LocalVelocity();
				Vector3d vector3d2 = (this.barycenter.SpatialRotation * vector3d.xzy).xzy + this.barycenter.ToGlobalCartesianStateAtTime(timeToCheck).velocity;
				return new CartesianState(this.GlobalPositionAtTime(timeToCheck), vector3d2);
			}

			// Token: 0x06007E39 RID: 32313 RVA: 0x0031B3E4 File Offset: 0x003195E4
			public Vector3d GlobalPositionAtTime(TIDateTime timeToCheck)
			{
				Vector3d vector3d = this.LocalPositionAtTime(timeToCheck);
				return (this.barycenter.SpatialRotation * vector3d.xzy).xzy + this.barycenter.ToGlobalCartesianStateAtTime(timeToCheck).position;
			}

			// Token: 0x06007E3A RID: 32314 RVA: 0x0031B430 File Offset: 0x00319630
			public OrbitalElementsState OrbitalElementsAtTime(TIDateTime timeToCheck)
			{
				CartesianState cartesianState = new CartesianState(this.LocalPositionAtTime(timeToCheck), this.LocalVelocity());
				return cartesianState.ToOrbitalElementsState(this.barycenter.mu, new DateTime?(timeToCheck.ExportTime()));
			}

			// Token: 0x06007E3B RID: 32315 RVA: 0x0031B46E File Offset: 0x0031966E
			private Vector3d LocalVelocity()
			{
				return (this.endPosition - this.startPosition) / this.duration_s;
			}

			// Token: 0x06007E3C RID: 32316 RVA: 0x0031B48C File Offset: 0x0031968C
			private Vector3d LocalPositionAtTime(TIDateTime timeToCheck)
			{
				double num = timeToCheck.DifferenceInSeconds(this.startTime);
				return this.startPosition + (this.endPosition - this.startPosition) * num / this.duration_s;
			}

			// Token: 0x06007E3D RID: 32317 RVA: 0x0031B4D4 File Offset: 0x003196D4
			public double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
			{
				barycenter = this.barycenter;
				timeToCheck.DifferenceInSeconds(this.startTime);
				return this.LocalPositionAtTime(timeToCheck).magnitude;
			}

			// Token: 0x06007E3E RID: 32318 RVA: 0x0031B505 File Offset: 0x00319705
			public bool isPlausible(IMobileAsset fleet)
			{
				return true;
			}

			// Token: 0x06007E3F RID: 32319 RVA: 0x0031B508 File Offset: 0x00319708
			public string DumpSegment()
			{
				string[] array = new string[6];
				array[0] = "torchCoast,";
				array[1] = this.barycenter.displayName;
				array[2] = ",";
				int num = 3;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[4] = ",unknownEndTime,";
				array[5] = this.DV_mps.ToString();
				return string.Concat(array);
			}

			// Token: 0x06007E40 RID: 32320 RVA: 0x0031B56C File Offset: 0x0031976C
			public string deepDump()
			{
				string[] array = new string[11];
				array[0] = "torch coast segment:\n     start time = ";
				int num = 1;
				TIDateTime startTime = this.startTime;
				array[num] = ((startTime != null) ? startTime.ToString() : null);
				array[2] = "\n     barycenter = ";
				int num2 = 3;
				TINaturalSpaceObjectState barycenter = this.barycenter;
				array[num2] = ((barycenter != null) ? barycenter.displayName : null) ?? "null";
				array[4] = "\n     duration      = ";
				array[5] = this.duration_s.ToString();
				array[6] = "s\n     startPosition = ";
				array[7] = this.startPosition.ToString();
				array[8] = "\n     endPosition   = ";
				array[9] = this.endPosition.ToString();
				array[10] = "\n";
				return string.Concat(array);
			}

			// Token: 0x04005DB4 RID: 23988
			public double duration_s;

			// Token: 0x04005DB5 RID: 23989
			public Vector3d startPosition;

			// Token: 0x04005DB6 RID: 23990
			public Vector3d endPosition;
		}
	}
}
