using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using FullSerializer;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007BF RID: 1983
	public abstract class Trajectory
	{
		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x0600469A RID: 18074 RVA: 0x001CCAE3 File Offset: 0x001CACE3
		// (set) Token: 0x0600469B RID: 18075 RVA: 0x001CCAFF File Offset: 0x001CACFF
		[fsIgnore]
		public IMobileAsset fleet
		{
			get
			{
				if (this._fleet == null)
				{
					this._fleet = this.fleetAsSpaceFleetState;
				}
				return this._fleet;
			}
			set
			{
				this._fleet = value;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x0600469C RID: 18076 RVA: 0x001CCB08 File Offset: 0x001CAD08
		// (set) Token: 0x0600469D RID: 18077 RVA: 0x001CCB10 File Offset: 0x001CAD10
		public TINaturalSpaceObjectState commonBarycenter { get; protected set; }

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600469E RID: 18078 RVA: 0x001CCB19 File Offset: 0x001CAD19
		// (set) Token: 0x0600469F RID: 18079 RVA: 0x001CCB21 File Offset: 0x001CAD21
		public TIOrbitState originOrbit { get; protected set; }

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x060046A0 RID: 18080 RVA: 0x001CCB2A File Offset: 0x001CAD2A
		// (set) Token: 0x060046A1 RID: 18081 RVA: 0x001CCB32 File Offset: 0x001CAD32
		public TIOrbitState destinationOrbit { get; protected set; }

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x060046A2 RID: 18082 RVA: 0x001CCB3B File Offset: 0x001CAD3B
		// (set) Token: 0x060046A3 RID: 18083 RVA: 0x001CCB43 File Offset: 0x001CAD43
		public TISpaceFleetState destinationFleet { get; protected set; }

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x060046A4 RID: 18084 RVA: 0x001CCB4C File Offset: 0x001CAD4C
		// (set) Token: 0x060046A5 RID: 18085 RVA: 0x001CCB54 File Offset: 0x001CAD54
		public TISpaceFleetState prevDestinationFleet { get; protected set; }

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x060046A6 RID: 18086 RVA: 0x001CCB5D File Offset: 0x001CAD5D
		// (set) Token: 0x060046A7 RID: 18087 RVA: 0x001CCB65 File Offset: 0x001CAD65
		public TIHabState destinationStation { get; protected set; }

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x060046A8 RID: 18088 RVA: 0x001CCB6E File Offset: 0x001CAD6E
		// (set) Token: 0x060046A9 RID: 18089 RVA: 0x001CCB76 File Offset: 0x001CAD76
		public TISpaceGameState destination { get; protected set; }

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x060046AA RID: 18090 RVA: 0x001CCB7F File Offset: 0x001CAD7F
		// (set) Token: 0x060046AB RID: 18091 RVA: 0x001CCB87 File Offset: 0x001CAD87
		public Trajectory destinationFleetTrajectory { get; set; }

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x060046AC RID: 18092 RVA: 0x001CCB90 File Offset: 0x001CAD90
		// (set) Token: 0x060046AD RID: 18093 RVA: 0x001CCB98 File Offset: 0x001CAD98
		public double fleetCruiseAcceleration_mps2 { get; protected set; }

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060046AE RID: 18094 RVA: 0x001CCBA1 File Offset: 0x001CADA1
		// (set) Token: 0x060046AF RID: 18095 RVA: 0x001CCBA9 File Offset: 0x001CADA9
		public virtual double boostDV_mps { get; protected set; }

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060046B0 RID: 18096 RVA: 0x001CCBB2 File Offset: 0x001CADB2
		// (set) Token: 0x060046B1 RID: 18097 RVA: 0x001CCBBA File Offset: 0x001CADBA
		public virtual double decelDV_mps { get; protected set; }

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060046B2 RID: 18098 RVA: 0x001CCBC3 File Offset: 0x001CADC3
		// (set) Token: 0x060046B3 RID: 18099 RVA: 0x001CCBCB File Offset: 0x001CADCB
		public TIDateTime assignedTime { get; protected set; }

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060046B4 RID: 18100 RVA: 0x001CCBD4 File Offset: 0x001CADD4
		// (set) Token: 0x060046B5 RID: 18101 RVA: 0x001CCBDC File Offset: 0x001CADDC
		public TIDateTime launchTime { get; protected set; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060046B6 RID: 18102 RVA: 0x001CCBE5 File Offset: 0x001CADE5
		// (set) Token: 0x060046B7 RID: 18103 RVA: 0x001CCBED File Offset: 0x001CADED
		public TIDateTime arrivalTime { get; protected set; }

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060046B8 RID: 18104 RVA: 0x001CCBF6 File Offset: 0x001CADF6
		public TIDateTime finalArrivalTime
		{
			get
			{
				if (this.nextTrajectory != null)
				{
					return this.nextTrajectory.finalArrivalTime;
				}
				return this.arrivalTime;
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060046B9 RID: 18105 RVA: 0x001CCC12 File Offset: 0x001CAE12
		// (set) Token: 0x060046BA RID: 18106 RVA: 0x001CCC1A File Offset: 0x001CAE1A
		public Vector3d launchPosition { get; protected set; }

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x060046BB RID: 18107 RVA: 0x001CCC23 File Offset: 0x001CAE23
		// (set) Token: 0x060046BC RID: 18108 RVA: 0x001CCC2B File Offset: 0x001CAE2B
		public Vector3d destinationPosition { get; protected set; }

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x060046BD RID: 18109 RVA: 0x001CCC34 File Offset: 0x001CAE34
		public bool endsInCrash
		{
			get
			{
				return this.collisionTarget != null;
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x060046BE RID: 18110 RVA: 0x001CCC42 File Offset: 0x001CAE42
		public bool destroyOnArrival
		{
			get
			{
				return this.endsInCrash || this.exitsSolarSystem;
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x060046BF RID: 18111 RVA: 0x001CCC54 File Offset: 0x001CAE54
		public double straightLineDistance_m
		{
			get
			{
				if (this._straightLineDistance_m <= 0.0)
				{
					Vector3d launchPosition = this.launchPosition;
					Vector3d destinationPosition = this.destinationPosition;
					this._straightLineDistance_m = Vector3d.Distance(in launchPosition, in destinationPosition);
				}
				return this._straightLineDistance_m;
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x060046C0 RID: 18112 RVA: 0x001CCC95 File Offset: 0x001CAE95
		// (set) Token: 0x060046C1 RID: 18113 RVA: 0x001CCC9D File Offset: 0x001CAE9D
		public bool aerocapture { get; protected set; }

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x060046C2 RID: 18114 RVA: 0x001CCCA6 File Offset: 0x001CAEA6
		// (set) Token: 0x060046C3 RID: 18115 RVA: 0x001CCCAE File Offset: 0x001CAEAE
		public bool flyby { get; protected set; }

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x060046C4 RID: 18116 RVA: 0x001CCCB7 File Offset: 0x001CAEB7
		// (set) Token: 0x060046C5 RID: 18117 RVA: 0x001CCCBF File Offset: 0x001CAEBF
		public bool resupplyOnArrival { get; protected set; }

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x060046C6 RID: 18118 RVA: 0x001CCCC8 File Offset: 0x001CAEC8
		// (set) Token: 0x060046C7 RID: 18119 RVA: 0x001CCCD0 File Offset: 0x001CAED0
		public bool interceptTrajectory { get; protected set; }

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x060046C8 RID: 18120 RVA: 0x001CCCD9 File Offset: 0x001CAED9
		// (set) Token: 0x060046C9 RID: 18121 RVA: 0x001CCCE1 File Offset: 0x001CAEE1
		public TimeSpan duration { get; protected set; }

		// Token: 0x060046CA RID: 18122 RVA: 0x001CCCEA File Offset: 0x001CAEEA
		public virtual bool HasOrbitalElements()
		{
			return false;
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060046CB RID: 18123 RVA: 0x001CCCED File Offset: 0x001CAEED
		public double duration_h
		{
			get
			{
				return this.duration_s / 3600.0;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060046CC RID: 18124 RVA: 0x001CCCFF File Offset: 0x001CAEFF
		public double duration_d
		{
			get
			{
				return this.duration_s / 86400.0;
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x060046CD RID: 18125 RVA: 0x001CCD11 File Offset: 0x001CAF11
		public double duration_w
		{
			get
			{
				return this.duration_d / 7.0;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x060046CE RID: 18126 RVA: 0x001CCD24 File Offset: 0x001CAF24
		public double duration_s
		{
			get
			{
				TIDateTime arrivalTime = this.arrivalTime;
				if (arrivalTime == null)
				{
					return this.loiterDuration_s + this.prepositionDuration_s + this.boostDuration_s + this.coastDuration_s + this.decelDuration_s + this.captureDuration_s;
				}
				return arrivalTime.DifferenceInSeconds(this.assignedTime);
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x060046CF RID: 18127 RVA: 0x001CCD70 File Offset: 0x001CAF70
		public double durationFromLaunchToFinalArrival_s
		{
			get
			{
				return this.finalArrivalTime.DifferenceInSeconds(this.launchTime);
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x060046D0 RID: 18128 RVA: 0x001CCD83 File Offset: 0x001CAF83
		public double flightDuration_s
		{
			get
			{
				TIDateTime arrivalTime = this.arrivalTime;
				if (arrivalTime == null)
				{
					return this.prepositionDuration_s + this.boostDuration_s + this.coastDuration_s + this.decelDuration_s + this.captureDuration_s;
				}
				return arrivalTime.DifferenceInSeconds(this.launchTime);
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x060046D1 RID: 18129 RVA: 0x001CCDBD File Offset: 0x001CAFBD
		public virtual double DV_mps
		{
			get
			{
				return this.boostDV_mps + this.decelDV_mps + this.DV_targetFleet_mps;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x060046D2 RID: 18130 RVA: 0x001CCDD3 File Offset: 0x001CAFD3
		public double DV_kps
		{
			get
			{
				return this.DV_mps / 1000.0;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060046D3 RID: 18131 RVA: 0x001CCDE5 File Offset: 0x001CAFE5
		public bool targetingFleet
		{
			get
			{
				return this.destinationFleet != null;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x060046D4 RID: 18132 RVA: 0x001CCDF3 File Offset: 0x001CAFF3
		public bool targetingStation
		{
			get
			{
				return this.destinationStation != null;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x060046D5 RID: 18133 RVA: 0x001CCE01 File Offset: 0x001CB001
		public bool targetingOrbit
		{
			get
			{
				return !this.targetingFleet && !this.targetingStation;
			}
		}

		// Token: 0x060046D6 RID: 18134
		public abstract string GetDisplayName();

		// Token: 0x060046D7 RID: 18135 RVA: 0x001CCE18 File Offset: 0x001CB018
		public Trajectory ShallowCopy(IMobileAsset newFleet = null)
		{
			Trajectory trajectory = (Trajectory)base.MemberwiseClone();
			if (newFleet != null)
			{
				trajectory.fleet = newFleet;
			}
			if (trajectory.nextTrajectory != null)
			{
				trajectory.nextTrajectory = trajectory.nextTrajectory.ShallowCopy(newFleet);
			}
			return trajectory;
		}

		// Token: 0x060046D8 RID: 18136 RVA: 0x001CCE58 File Offset: 0x001CB058
		public virtual double RemainingDVatTime_mps(TIDateTime time)
		{
			if (time < this.launchTime)
			{
				return (double)((float)this.DV_mps);
			}
			if (!(time > this.arrivalTime))
			{
				double num;
				double num2;
				double num3;
				switch (this.GetTrajectoryPhase(this.assignedTime, this.launchTime, time, false, out num, out num2))
				{
				case TrajectoryPhase.Loiter:
					num3 = this.DV_mps;
					goto IL_0102;
				case TrajectoryPhase.Boost:
					num3 = this.DV_mps - num2 * this.fleetCruiseAcceleration_mps2;
					goto IL_0102;
				case TrajectoryPhase.Coast:
					num3 = this.decelDV_mps;
					goto IL_0102;
				case TrajectoryPhase.Deceleration:
				case TrajectoryPhase.Capture:
				{
					double num4 = num2 - this.coastDuration_s - this.boostDuration_s;
					num3 = this.decelDV_mps - num4 * this.fleetCruiseAcceleration_mps2;
					goto IL_0102;
				}
				}
				num3 = 0.0;
				IL_0102:
				return num3 + this.PostTransferDVfromTargetFleet_mps();
			}
			if (this.targetingFleet && this.destinationFleet.transferAssigned && this.destinationFleet.trajectory.launchTime < this.arrivalTime)
			{
				return this.destinationFleet.trajectory.RemainingDVatTime_mps(time);
			}
			return 0.0;
		}

		// Token: 0x060046D9 RID: 18137 RVA: 0x001CCF74 File Offset: 0x001CB174
		protected double PostTransferDVfromTargetFleet_mps()
		{
			if (!this.targetingFleet)
			{
				return 0.0;
			}
			if (!this.destinationFleet.transferAssigned)
			{
				return 0.0;
			}
			if (this.destinationFleet.trajectory.launchTime > this.arrivalTime)
			{
				return 0.0;
			}
			if (this.destinationFleet.trajectory.destinationFleet == this.fleetAsSpaceFleetState)
			{
				return 0.0;
			}
			if (!MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(this.destinationFleet, this.fleet.faction))
			{
				return 0.0;
			}
			return this.destinationFleet.trajectory.RemainingDVatTime_mps(this.arrivalTime);
		}

		// Token: 0x060046DA RID: 18138
		public abstract bool isPlausible();

		// Token: 0x060046DB RID: 18139
		public abstract string deepDump();

		// Token: 0x060046DC RID: 18140 RVA: 0x001CD030 File Offset: 0x001CB230
		public void appendCommonDeepDump(ref string output)
		{
			TISpaceFleetState tispaceFleetState = this.fleet as TISpaceFleetState;
			if (tispaceFleetState != null)
			{
				output = output + "    fleet     = " + tispaceFleetState.displayName + "\n";
			}
			else
			{
				TIVirtualSpaceFleet tivirtualSpaceFleet = this.fleet as TIVirtualSpaceFleet;
				if (tivirtualSpaceFleet != null)
				{
					output = output + "    virtual fleet:      faction     = " + tivirtualSpaceFleet.faction.displayName + "\n";
				}
			}
			string[] array = new string[22];
			array[0] = output;
			array[1] = "     fleet DV    = ";
			array[2] = this.fleet.currentDeltaV_mps.ToString();
			array[3] = "m/s\n     fleet accel = ";
			array[4] = this.fleet.cruiseAcceleration_mps2.ToString();
			array[5] = "m/s2\n    DV               = ";
			array[6] = this.DV_mps.ToString();
			array[7] = "m/s\n    assignedTime     = ";
			int num = 8;
			TIDateTime assignedTime = this.assignedTime;
			array[num] = ((assignedTime != null) ? assignedTime.ToString() : null);
			array[9] = "\n    launchTime       = ";
			int num2 = 10;
			TIDateTime launchTime = this.launchTime;
			array[num2] = ((launchTime != null) ? launchTime.ToString() : null);
			array[11] = "\n    arrivalTime      = ";
			int num3 = 12;
			TIDateTime arrivalTime = this.arrivalTime;
			array[num3] = ((arrivalTime != null) ? arrivalTime.ToString() : null);
			array[13] = "\n    commonBarycenter = ";
			int num4 = 14;
			TINaturalSpaceObjectState commonBarycenter = this.commonBarycenter;
			array[num4] = ((commonBarycenter != null) ? commonBarycenter.displayName : null) ?? "null";
			array[15] = "\n    originOrbit      = ";
			int num5 = 16;
			TIOrbitState originOrbit = this.originOrbit;
			array[num5] = ((originOrbit != null) ? originOrbit.displayName : null) ?? "null";
			array[17] = "\n    destination      = ";
			int num6 = 18;
			TISpaceGameState destination = this.destination;
			array[num6] = ((destination != null) ? destination.displayName : null) ?? "null";
			array[19] = "\n    destinationOrbit = ";
			int num7 = 20;
			TIOrbitState destinationOrbit = this.destinationOrbit;
			array[num7] = ((destinationOrbit != null) ? destinationOrbit.displayName : null) ?? "null";
			array[21] = "\n";
			output = string.Concat(array);
		}

		// Token: 0x060046DD RID: 18141 RVA: 0x001CD200 File Offset: 0x001CB400
		public void appendCommonDeepDumpPostscript(ref string output)
		{
			if (this.nextTrajectory != null)
			{
				output = output + "    there is a nextTrajectory, as follows:\n" + this.nextTrajectory.deepDump();
				return;
			}
			TISpaceFleetState destinationFleet = this.destinationFleet;
			if (((destinationFleet != null) ? destinationFleet.trajectory : null) != null)
			{
				output = output + "    the destinationFleet has a trajectory, as follows:\n" + this.destinationFleet.trajectory.deepDump();
			}
		}

		// Token: 0x060046DE RID: 18142 RVA: 0x001CD264 File Offset: 0x001CB464
		[return: TupleElementNames(new string[] { "orbit", "time" })]
		public ValueTuple<TIOrbitState, TIDateTime> getFinalOrbitAndArrivalTime()
		{
			if (this.nextTrajectory != null)
			{
				return this.nextTrajectory.getFinalOrbitAndArrivalTime();
			}
			TISpaceFleetState destinationFleet = this.destinationFleet;
			TIDateTime tidateTime;
			if (destinationFleet == null)
			{
				tidateTime = null;
			}
			else
			{
				Trajectory trajectory = destinationFleet.trajectory;
				tidateTime = ((trajectory != null) ? trajectory.arrivalTime : null);
			}
			if (tidateTime > this.arrivalTime)
			{
				return this.destinationFleet.trajectory.getFinalOrbitAndArrivalTime();
			}
			if (this.destroyOnArrival)
			{
				return new ValueTuple<TIOrbitState, TIDateTime>(null, this.arrivalTime);
			}
			return new ValueTuple<TIOrbitState, TIDateTime>(this.destinationOrbit, this.arrivalTime);
		}

		// Token: 0x060046DF RID: 18143 RVA: 0x001CD2E8 File Offset: 0x001CB4E8
		public void DestinationDestroyed()
		{
			if (this.targetingFleet && this.destinationFleet.transferAssigned && this.destinationFleet.trajectory.arrivalTime > this.arrivalTime && this.destinationFleet.trajectory.launchTime < TITimeState.Now())
			{
				this.prevDestinationFleet = this.destinationFleet;
				this.nextTrajectory = this.destinationFleet.trajectory.ShallowCopy(this.fleet);
				this.destinationOrbit = this.destinationFleet.trajectory.destinationOrbit;
				this.destination = this.destinationOrbit;
				this.destinationFleet = null;
				this.destinationFleetTrajectory = null;
				this.SetAsIntercept(true);
				return;
			}
			this.destination = this.destinationOrbit;
			if (this.destination == null)
			{
				TISpaceFleetState tispaceFleetState = this.fleet as TISpaceFleetState;
				if (tispaceFleetState != null)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						tispaceFleetState.displayName,
						"'s target fleet (",
						this.destinationFleet.displayName,
						") was destroyed.  ",
						tispaceFleetState.displayName,
						" doesn't have a destinationOrbit to default to.  Reconstructing destination orbit."
					}));
				}
				else
				{
					Debug.LogWarning(this.destinationFleet.displayName + " was destroyed and a 'fleet' was targeting it, but the 'fleet' doesn't have a destinationOrbit to default to.  That 'fleet' isn't a TISpaceFleetState, and thus is almost certainly a fictional fleet from the Transfer Plotter.  This state should be impossible since trajectories in the Transfer Plotter should not persist over time.  We're reconstructing the destination orbit to keep the trajectory valid, but there is a deeper bug here.");
				}
				this.ReconstructMissingDestinationOrbit();
			}
			this.destinationFleet = null;
			this.destinationStation = null;
			this.destinationFleetTrajectory = null;
			this.SetAsIntercept(true);
		}

		// Token: 0x060046E0 RID: 18144 RVA: 0x001CD458 File Offset: 0x001CB658
		public void ChangeDestinationFleet(TISpaceFleetState newDestination)
		{
			if (newDestination == this.fleet as TISpaceFleetState)
			{
				Log.Error("Attempted to change the destination of a trajectory to the fleet performing the trajectory.  Setting the destination to the target orbit, or no destination, instead.", Array.Empty<object>());
				this.DestinationDestroyed();
				return;
			}
			TISpaceFleetState tispaceFleetState = this.fleet as TISpaceFleetState;
			if (tispaceFleetState != null)
			{
				if (tispaceFleetState.CheckForTransferTargetLoop().Contains(newDestination))
				{
					Log.Error("Attempted to change the destination of a trajectory to a fleet that would cause a transfer target loop.  Setting the destination to the targbet orbit, or no destination, instead.", Array.Empty<object>());
					this.DestinationDestroyed();
					return;
				}
				OperationData operationData = tispaceFleetState.CurrentOperations().FirstOrDefault<OperationData>((OperationData x) => x.operation is TransferOperation);
				if (operationData != null)
				{
					operationData.ChangeTarget(newDestination);
				}
			}
			this.destinationFleet = newDestination;
			this.destination = this.destinationFleet;
		}

		// Token: 0x060046E1 RID: 18145 RVA: 0x001CD50C File Offset: 0x001CB70C
		public void DeTargetFleet()
		{
			if (!this.targetingFleet)
			{
				return;
			}
			if (this.destinationFleetTrajectory != null && this.destinationFleetTrajectory.launchTime < TITimeState.Now() && this.destinationFleetTrajectory.arrivalTime > TITimeState.Now())
			{
				this.nextTrajectory = this.destinationFleetTrajectory.ShallowCopy(this.fleet);
				this.destination = this.nextTrajectory.destination;
				this.destinationOrbit = this.nextTrajectory.destinationOrbit;
				this.destinationFleet = this.nextTrajectory.destinationFleet;
				this.destinationStation = this.nextTrajectory.destinationStation;
				this.destinationFleetTrajectory = null;
				this.destinationFleet = null;
				return;
			}
			if (this.destinationOrbit != null)
			{
				this.destinationFleetTrajectory = null;
				this.destination = this.destinationOrbit;
				this.destinationFleet = null;
				return;
			}
			this.destinationFleetTrajectory = null;
			TISpaceFleetState tispaceFleetState = this.fleet as TISpaceFleetState;
			if (tispaceFleetState != null)
			{
				Debug.LogWarning(tispaceFleetState.displayName + " has de-targeted " + this.destinationFleet.displayName + " but doesn't have a destinationOrbit to default to.  Reconstructing destination orbit.");
			}
			else
			{
				Debug.LogWarning("A 'fleet' has de-targeted " + this.destinationFleet.displayName + " but doesn't have a destinationOrbit to default to.  That 'fleet' isn't a TISpaceFleetState, and thus is almost certainly a fictional fleet from the Transfer Plotter.  This state should be impossible since trajectories in the Transfer Plotter should not persist over time.  We're reconstructing the destination orbit to keep the trajectory valid, but there is a deeper bug here.");
			}
			this.ReconstructMissingDestinationOrbit();
			this.destinationFleet = null;
		}

		// Token: 0x060046E2 RID: 18146 RVA: 0x001CD65C File Offset: 0x001CB85C
		public void EnsureConsistentDestinationOrbitOnLoad()
		{
			if (this.destroyOnArrival)
			{
				return;
			}
			TISpaceFleetState tispaceFleetState = this.destination as TISpaceFleetState;
			if (tispaceFleetState != null && tispaceFleetState.DoIKnowThisFleetIsTransfering(this.fleet.faction) && tispaceFleetState.trajectory.launchTime < this.arrivalTime)
			{
				if (tispaceFleetState.trajectory.destinationOrbit != this.destinationOrbit)
				{
					string[] array = new string[7];
					array[0] = "Save repair: trajectory's destination is ";
					array[1] = this.destination.GetDisplayName(this.fleet.faction);
					array[2] = ", which is a transfering fleet who's destinationOrbit is ";
					int num = 3;
					TIOrbitState destinationOrbit = tispaceFleetState.trajectory.destinationOrbit;
					array[num] = ((destinationOrbit != null) ? destinationOrbit.GetDisplayName(this.fleet.faction) : null) ?? "null";
					array[4] = ".  Our destinationOrbit should match, but is instead: ";
					int num2 = 5;
					TIOrbitState destinationOrbit2 = this.destinationOrbit;
					array[num2] = ((destinationOrbit2 != null) ? destinationOrbit2.GetDisplayName(this.fleet.faction) : null) ?? "null";
					array[6] = ".";
					Log.Warn(string.Concat(array), Array.Empty<object>());
					this.destinationOrbit = tispaceFleetState.trajectory.destinationOrbit;
					return;
				}
			}
			else if (this.destinationOrbit != this.destination.ref_orbit)
			{
				string[] array2 = new string[7];
				array2[0] = "Save repair: trajectory's destination is ";
				array2[1] = this.destination.GetDisplayName(this.fleet.faction);
				array2[2] = " but its destinationOrbit is ";
				int num3 = 3;
				TIOrbitState destinationOrbit3 = this.destinationOrbit;
				array2[num3] = ((destinationOrbit3 != null) ? destinationOrbit3.GetDisplayName(this.fleet.faction) : null) ?? "null";
				array2[4] = ".  This should match the destination's ref_orbit, which is: ";
				int num4 = 5;
				TIOrbitState ref_orbit = this.destination.ref_orbit;
				array2[num4] = ((ref_orbit != null) ? ref_orbit.GetDisplayName(this.fleet.faction) : null) ?? "null";
				array2[6] = ".";
				Log.Warn(string.Concat(array2), Array.Empty<object>());
				this.destinationOrbit = this.destination.ref_orbit;
			}
		}

		// Token: 0x060046E3 RID: 18147 RVA: 0x001CD858 File Offset: 0x001CBA58
		public virtual TINaturalSpaceObjectState GetExactBarycenterAtTime(TIDateTime time)
		{
			TIOrbitState originOrbit = this.originOrbit;
			TINaturalSpaceObjectState tinaturalSpaceObjectState = ((originOrbit != null) ? originOrbit.barycenter : null);
			if (tinaturalSpaceObjectState == null)
			{
				TINaturalSpaceObjectState tinaturalSpaceObjectState2 = this.commonBarycenter;
				Vector3d position = this.ToGlobalCartesianStateAtTime(time).position;
				double num = (this.commonBarycenter.ToGlobalCartesianStateAtTime(time).position - position).sqrMagnitude;
				foreach (TINaturalSpaceObjectState tinaturalSpaceObjectState3 in GameStateManager.IterateByClass<TINaturalSpaceObjectState>(false))
				{
					double sqrMagnitude = (tinaturalSpaceObjectState3.ToGlobalCartesianStateAtTime(time).position - position).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						tinaturalSpaceObjectState2 = tinaturalSpaceObjectState3;
						num = sqrMagnitude;
					}
				}
				if (this.IsInsideBarycenterSOI(tinaturalSpaceObjectState2, position, time))
				{
					tinaturalSpaceObjectState = tinaturalSpaceObjectState2;
				}
				else if (this.IsInsideBarycenterSOI(tinaturalSpaceObjectState2.barycenter, position, time))
				{
					tinaturalSpaceObjectState = tinaturalSpaceObjectState2.barycenter;
				}
				else
				{
					tinaturalSpaceObjectState = tinaturalSpaceObjectState2.barycenter.barycenter;
				}
			}
			if (time <= this.launchTime)
			{
				return tinaturalSpaceObjectState;
			}
			TINaturalSpaceObjectState tinaturalSpaceObjectState4;
			if (this.destinationFleetTrajectory != null)
			{
				tinaturalSpaceObjectState4 = this.destinationFleetTrajectory.GetExactBarycenterAtTime(this.arrivalTime);
			}
			else if (this.destination != null)
			{
				tinaturalSpaceObjectState4 = this.destination.barycenter;
			}
			else if (this.collisionTarget != null)
			{
				tinaturalSpaceObjectState4 = this.collisionTarget;
			}
			else
			{
				tinaturalSpaceObjectState4 = this.commonBarycenter;
			}
			TINaturalSpaceObjectState tinaturalSpaceObjectState5 = tinaturalSpaceObjectState.FindCommonBarycenter(tinaturalSpaceObjectState4);
			TINaturalSpaceObjectState tinaturalSpaceObjectState6;
			if (tinaturalSpaceObjectState == tinaturalSpaceObjectState5)
			{
				tinaturalSpaceObjectState = null;
				tinaturalSpaceObjectState6 = null;
			}
			else if (tinaturalSpaceObjectState.barycenter != tinaturalSpaceObjectState5)
			{
				tinaturalSpaceObjectState6 = tinaturalSpaceObjectState.barycenter;
			}
			else
			{
				tinaturalSpaceObjectState6 = null;
			}
			TINaturalSpaceObjectState tinaturalSpaceObjectState7;
			if (tinaturalSpaceObjectState4 == tinaturalSpaceObjectState5)
			{
				tinaturalSpaceObjectState4 = null;
				tinaturalSpaceObjectState7 = null;
			}
			else if (tinaturalSpaceObjectState4.barycenter != tinaturalSpaceObjectState5)
			{
				tinaturalSpaceObjectState7 = tinaturalSpaceObjectState4.barycenter;
			}
			else
			{
				tinaturalSpaceObjectState7 = null;
			}
			Vector3d position2 = this.ToGlobalCartesianStateAtTime(time).position;
			if (this.IsInsideBarycenterSOI(tinaturalSpaceObjectState, position2, time))
			{
				return tinaturalSpaceObjectState;
			}
			if (this.IsInsideBarycenterSOI(tinaturalSpaceObjectState4, position2, time))
			{
				return tinaturalSpaceObjectState4;
			}
			if (this.IsInsideBarycenterSOI(tinaturalSpaceObjectState6, position2, time))
			{
				return tinaturalSpaceObjectState6;
			}
			if (this.IsInsideBarycenterSOI(tinaturalSpaceObjectState7, position2, time))
			{
				return tinaturalSpaceObjectState7;
			}
			return tinaturalSpaceObjectState5;
		}

		// Token: 0x060046E4 RID: 18148 RVA: 0x001CDA70 File Offset: 0x001CBC70
		private bool IsInsideBarycenterSOI(TINaturalSpaceObjectState barycenter, Vector3d fleetGlobalPosition, TIDateTime time)
		{
			if (barycenter == null)
			{
				return false;
			}
			if (barycenter.isSun)
			{
				return true;
			}
			double magnitude = (barycenter.ToGlobalCartesianStateAtTime(time).position - fleetGlobalPosition).magnitude;
			return barycenter.sphereOfInfluence_m > magnitude;
		}

		// Token: 0x060046E5 RID: 18149 RVA: 0x001CDAB8 File Offset: 0x001CBCB8
		public virtual TINaturalSpaceObjectState GetBarycenterAtTime(TIDateTime time)
		{
			if (!(time <= this.launchTime))
			{
				if (time >= this.arrivalTime)
				{
					if (this.nextTrajectory != null)
					{
						return this.nextTrajectory.GetBarycenterAtTime(time);
					}
					if (this.targetingFleet)
					{
						if (this.destinationFleet.transferAssigned)
						{
							return this.destinationFleet.trajectory.GetBarycenterAtTime(time);
						}
						return this.destinationFleet.barycenter;
					}
					else
					{
						if (this.destination != null)
						{
							return this.destination.barycenter;
						}
						if (this.endsInCrash)
						{
							return this.collisionTarget;
						}
						if (this.exitsSolarSystem)
						{
							return GameStateManager.Sol();
						}
					}
				}
				return this.commonBarycenter;
			}
			if (this.originOrbit != null && this.originOrbit.barycenter != null)
			{
				return this.originOrbit.barycenter;
			}
			if (this.fleet.barycenter() != null)
			{
				return this.fleet.barycenter();
			}
			return this.commonBarycenter;
		}

		// Token: 0x060046E6 RID: 18150 RVA: 0x001CDBB9 File Offset: 0x001CBDB9
		public virtual bool isInMicrothrust(TIDateTime time = null)
		{
			return false;
		}

		// Token: 0x060046E7 RID: 18151 RVA: 0x001CDBBC File Offset: 0x001CBDBC
		public virtual bool CantManeuver(TIDateTime time = null)
		{
			return false;
		}

		// Token: 0x060046E8 RID: 18152 RVA: 0x001CDBBF File Offset: 0x001CBDBF
		public virtual bool isInImpulse(TIDateTime time = null)
		{
			return false;
		}

		// Token: 0x060046E9 RID: 18153
		[return: TupleElementNames(new string[] { "start", "domain" })]
		public abstract List<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>> GetTrajectoryDomainsOverTime();

		// Token: 0x060046EA RID: 18154 RVA: 0x001CDBC4 File Offset: 0x001CBDC4
		public OrbitalElementsState GetOrbitalElementsAtTime(TIDateTime time)
		{
			TISpaceAssetState.MeanAnomalyPrecision meanAnomalyPrecision = (this.fleet.faction.isActivePlayer ? TISpaceAssetState.MeanAnomalyPrecision.Player : TISpaceAssetState.MeanAnomalyPrecision.AI);
			return this.GetOrbitalElementsAtTime(time, meanAnomalyPrecision);
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x001CDBF0 File Offset: 0x001CBDF0
		public virtual OrbitalElementsState GetOrbitalElementsAtTime(TIDateTime time, TISpaceAssetState.MeanAnomalyPrecision precision)
		{
			TIDateTime tidateTime = new TIDateTime();
			tidateTime.SetTime(1900, 1, 1, 0, 0, 0, 0);
			TIDateTime tidateTime2 = new TIDateTime();
			tidateTime2.SetTime(2300, 1, 1, 0, 0, 0, 0);
			if (time < tidateTime || time > tidateTime2)
			{
				Debug.LogWarning("Trajectory.GetOrbitalElementsAtTime: the given time was outside of expected range: " + ((time != null) ? time.ToString() : null));
			}
			tidateTime.ToJulianEpoch();
			tidateTime2.ToJulianEpoch();
			if (time < this.launchTime)
			{
				Debug.LogWarning("Trajectory.GetOrbitalElementsAtTime: requested fleet position prior to launch.  Epoch and mean anomaly will be wrong.");
				return this.originOrbit.ToOrbitalElementsState(this.launchTime, 0.0);
			}
			if (time > this.arrivalTime)
			{
				if (this.nextTrajectory != null)
				{
					return this.nextTrajectory.GetOrbitalElementsAtTime(time, precision);
				}
				TISpaceFleetState tispaceFleetState = this.destination as TISpaceFleetState;
				if (tispaceFleetState != null)
				{
					if (tispaceFleetState.transferAssigned && tispaceFleetState.trajectory.launchTime <= time)
					{
						return tispaceFleetState.trajectory.GetOrbitalElementsAtTime(time, precision);
					}
					TIDateTime epoch_DateTime = tispaceFleetState.epoch_DateTime;
					if (epoch_DateTime < tidateTime || epoch_DateTime > tidateTime2)
					{
						string text = "Trajectory.GetOrbitalElementsAtTime: targetFleet.epoch_DateTime was outside expected range after intercept: ";
						TIDateTime tidateTime3 = epoch_DateTime;
						Debug.LogWarning(text + ((tidateTime3 != null) ? tidateTime3.ToString() : null));
					}
					return new OrbitalElementsState(tispaceFleetState);
				}
				else
				{
					TIOrbitState tiorbitState = this.destination as TIOrbitState;
					if (tiorbitState != null)
					{
						TIDateTime arrivalTime = this.arrivalTime;
						OrbitalElementsState orbitalElementsState = new OrbitalElementsState(tiorbitState, 0.0, arrivalTime);
						Vector3d vector3d = this.ToGlobalCartesianStateAtTime(arrivalTime).position - tiorbitState.barycenter.ToGlobalCartesianStateAtTime(arrivalTime).position;
						vector3d = (Quaterniond.Inverse(tiorbitState.barycenter.SpatialRotation) * vector3d.xzy).xzy;
						double num = TISpaceAssetState.CalculateMeanAnomalyFromPosition(orbitalElementsState, tiorbitState.barycenter, vector3d, arrivalTime, precision);
						if (arrivalTime < tidateTime || arrivalTime > tidateTime2)
						{
							string text2 = "Trajectory.GetOrbitalElementsAtTime: arrivalTime was outside expected range, and would be an invalid epoch: ";
							TIDateTime tidateTime4 = arrivalTime;
							Debug.LogWarning(text2 + ((tidateTime4 != null) ? tidateTime4.ToString() : null));
						}
						return new OrbitalElementsState(tiorbitState, num, arrivalTime);
					}
					TISpaceObjectState tispaceObjectState = this.destination as TISpaceObjectState;
					if (tispaceObjectState != null)
					{
						TIDateTime epoch_DateTime2 = tispaceObjectState.epoch_DateTime;
						if (epoch_DateTime2 < tidateTime || epoch_DateTime2 > tidateTime2)
						{
							string text3 = "Trajectory.GetOrbitalElementsAtTime: destination as TISpaceObjectState had an epoch outside expected range: ";
							TIDateTime tidateTime5 = epoch_DateTime2;
							Debug.LogWarning(text3 + ((tidateTime5 != null) ? tidateTime5.ToString() : null));
						}
						return new OrbitalElementsState(tispaceObjectState);
					}
					if (this.destination == null)
					{
						if (this.arrivalTime < tidateTime || this.arrivalTime > tidateTime2)
						{
							string text4 = "Trajectory.GetOrbitalElementsAtTime: destination was null; arrivalTime was outside expected range, and would be an invalid epoch: ";
							TIDateTime arrivalTime2 = this.arrivalTime;
							Debug.LogWarning(text4 + ((arrivalTime2 != null) ? arrivalTime2.ToString() : null));
						}
						return new OrbitalElementsState(this.GetBarycenterAtTime(new TIDateTime(this.arrivalTime, -1.0)));
					}
					return new OrbitalElementsState(this.destination.barycenter);
				}
			}
			else
			{
				if (this.HasOrbitalElements())
				{
					return (this as Trajectory_WithOrbitalElements).transferOrbit;
				}
				Debug.LogError("Base Trajectory.GetOrbitalElementsAtTime() was not overwritten by trajectory without orbital elements: " + this.ToString());
				if (this.originOrbit != null)
				{
					return new OrbitalElementsState(this.originOrbit, 0.0, time);
				}
				return this.GetOrbitalElementsAtTime(this.launchTime);
			}
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x001CDF28 File Offset: 0x001CC128
		public virtual double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
		{
			if (timeToCheck < this.launchTime)
			{
				barycenter = this.GetBarycenterAtTime(timeToCheck);
				return 0.0;
			}
			if (!(timeToCheck >= this.arrivalTime))
			{
				Debug.LogWarning("Trajectory.getDistFromBarycenterAtTime() was not overwridden by " + ((this != null) ? this.ToString() : null));
				barycenter = this.commonBarycenter;
				return this.GetOrbitalElementsAtTime(timeToCheck).semiMajorAxis_m;
			}
			if (this.targetingFleet)
			{
				if (this.destinationFleet.transferAssigned && this.destinationFleet.trajectory.launchTime < timeToCheck)
				{
					TINaturalSpaceObjectState tinaturalSpaceObjectState;
					double distFromBarycenterAtTime_m = this.destinationFleet.trajectory.getDistFromBarycenterAtTime_m(timeToCheck, out tinaturalSpaceObjectState);
					barycenter = tinaturalSpaceObjectState;
					return distFromBarycenterAtTime_m;
				}
				barycenter = this.destinationFleet.barycenter;
				return this.destinationFleet.semiMajorAxis_m;
			}
			else
			{
				if (this.destination != null)
				{
					barycenter = this.destination.barycenter;
				}
				else
				{
					barycenter = this.GetBarycenterAtTime(new TIDateTime(this.arrivalTime, -1.0));
				}
				ITransferTarget transferTarget = this.destination as ITransferTarget;
				if (transferTarget != null)
				{
					return transferTarget.a_m();
				}
				return 0.0;
			}
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x001CE050 File Offset: 0x001CC250
		public double DVConsumedOnTrajectory_mps(TIDateTime timeToCheck)
		{
			if (timeToCheck <= this.arrivalTime)
			{
				return this.DV_mps - this.RemainingDVatTime_mps(timeToCheck);
			}
			double num = ((this.nextTrajectory != null && timeToCheck > this.arrivalTime) ? this.nextTrajectory.DVConsumedOnTrajectory_mps(timeToCheck) : 0.0);
			return this.DV_mps + num;
		}

		// Token: 0x060046EE RID: 18158 RVA: 0x001CE0B0 File Offset: 0x001CC2B0
		public Vector3d DestinationPositionAtTime(TIDateTime time, TIFactionState ourFaction)
		{
			ITransferTarget transferTarget = null;
			if (this.destinationStation != null)
			{
				transferTarget = this.destinationStation;
			}
			else if (this.destinationFleet != null)
			{
				transferTarget = this.destinationFleet;
			}
			else if (this.destinationOrbit != null)
			{
				transferTarget = this.destinationOrbit;
			}
			if (transferTarget != null)
			{
				return Trajectory.GetDestinationCartesianAroundCommonBarycenterAtTime(transferTarget, time, this.commonBarycenter, ourFaction, this.assignedTime, 0.0).ToGlobal(this.commonBarycenter, time).position;
			}
			if (!this.destroyOnArrival)
			{
				Log.Error("Transfer destination wasn't an orbit, fleet, or station.", Array.Empty<object>());
			}
			if (this.destination == null)
			{
				return this.GetBarycenterAtTime(new TIDateTime(this.arrivalTime, -1.0)).GetGlobalPositionAtTime(time);
			}
			if (this.destination.isSpaceObjectState)
			{
				return this.destination.ref_spaceObject.GetGlobalPositionAtTime(this.arrivalTime);
			}
			return this.destinationOrbit.GetGlobalPositionAtTimeAndAnomaly(this.arrivalTime, 0.0);
		}

		// Token: 0x060046EF RID: 18159 RVA: 0x001CE1C0 File Offset: 0x001CC3C0
		public TrajectoryPhase GetTrajectoryPhase(TIDateTime assignedTime, TIDateTime trajectoryLaunchTime, TIDateTime timeToCheck, bool settingPosition, out double timeSinceStarted_s, out double timeSinceLaunch_s)
		{
			timeSinceStarted_s = (timeToCheck - assignedTime).TotalSeconds;
			timeSinceLaunch_s = (timeToCheck - trajectoryLaunchTime).TotalSeconds;
			if (this.loiterDuration_s > 0.0 && timeSinceStarted_s <= this.loiterDuration_s)
			{
				return TrajectoryPhase.Loiter;
			}
			if (settingPosition && !this.launched)
			{
				return TrajectoryPhase.Loiter;
			}
			if (this.prepositionDuration_s > 0.0 && timeSinceLaunch_s <= this.prepositionDuration_s)
			{
				return TrajectoryPhase.Preposition;
			}
			double num = this.loiterDuration_s + this.prepositionDuration_s + this.boostDuration_s;
			if (this.boostDuration_s > 0.0 && timeSinceStarted_s <= num)
			{
				return TrajectoryPhase.Boost;
			}
			num += this.coastDuration_s;
			if (this.coastDuration_s > 0.0 && timeSinceStarted_s <= num)
			{
				return TrajectoryPhase.Coast;
			}
			num += this.decelDuration_s;
			if (this.decelDuration_s > 0.0 && timeSinceStarted_s <= num)
			{
				return TrajectoryPhase.Deceleration;
			}
			num += this.captureDuration_s;
			if (this.captureDuration_s > 0.0 && timeSinceStarted_s <= num)
			{
				return TrajectoryPhase.Capture;
			}
			return TrajectoryPhase.Arrive;
		}

		// Token: 0x060046F0 RID: 18160 RVA: 0x001CE2D0 File Offset: 0x001CC4D0
		public void BuildSingleTrajectory_Common(IMobileAsset fleet, TISpaceGameState destination, TINaturalSpaceObjectState commonBarycenter, TIDateTime launchTime, double transitDuration_s, bool forceImmediateLaunch = false)
		{
			this.fleetAsSpaceFleetState = fleet as TISpaceFleetState;
			this.fleet = fleet;
			if (this.fleet == null)
			{
				Debug.LogError("Attempted to create a trajectory without a fleet (real or virtual).");
			}
			this.originOrbit = fleet.ref_orbit;
			TISpaceFleetState tispaceFleetState = fleet as TISpaceFleetState;
			if (tispaceFleetState != null && tispaceFleetState.transferAssigned && tispaceFleetState.trajectory.launchTime < launchTime)
			{
				this.originOrbit = tispaceFleetState.trajectory.originOrbit;
			}
			this.destination = destination;
			this.destinationFleet = ((destination != null) ? destination.ref_fleet : null);
			TISpaceFleetState destinationFleet = this.destinationFleet;
			TISpaceFleetState tispaceFleetState2 = fleet as TISpaceFleetState;
			if (MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(destinationFleet, (tispaceFleetState2 != null) ? tispaceFleetState2.faction : null))
			{
				this.destinationFleetTrajectory = this.destinationFleet.trajectory;
			}
			this.destinationStation = ((destination != null) ? destination.ref_hab : null);
			this.destinationOrbit = ((destination != null) ? destination.ref_orbit : null);
			this.commonBarycenter = commonBarycenter;
			this.assignedTime = TITimeState.Now();
			if (launchTime < this.assignedTime)
			{
				launchTime = this.assignedTime;
			}
			double num = (double)((this.assignedTime == launchTime && !forceImmediateLaunch) ? 1 : 0);
			this.launchTime = new TIDateTime(launchTime, num);
			this.loiterDuration_s = launchTime.DifferenceInSeconds(this.assignedTime);
			this.arrivalTime = new TIDateTime(launchTime, transitDuration_s);
			this.launchPosition = fleet.GetGlobalPositionAtTime(launchTime);
			this.destinationPosition = this.DestinationPositionAtTime(this.arrivalTime, fleet.faction);
			this.distanceToDestinationHillSphere_m = this.straightLineDistance_m - ((destination != null) ? destination.ref_naturalSpaceObject.hillRadius_m : 0.0);
		}

		// Token: 0x060046F1 RID: 18161 RVA: 0x001CE478 File Offset: 0x001CC678
		public TimeSpan BuildSingleTrajectory_SetDuration(double duration_s)
		{
			int num = (int)(duration_s % 1.0 * 100.0);
			int num2 = (int)(duration_s / 60.0 % 1.0 * 60.0);
			int num3 = (int)(duration_s / 3600.0 % 1.0 * 60.0);
			int num4 = (int)(duration_s / 86400.0 % 1.0 * 24.0);
			return new TimeSpan((int)(duration_s / 604800.0 * 7.0), num4, num3, num2, num);
		}

		// Token: 0x060046F2 RID: 18162 RVA: 0x001CE520 File Offset: 0x001CC720
		public virtual Vector3d DesiredOrientationVector_Acceleration()
		{
			return (this.destinationPosition - this.launchPosition).normalized;
		}

		// Token: 0x060046F3 RID: 18163 RVA: 0x001CE548 File Offset: 0x001CC748
		public virtual Vector3d DesiredOrientationVector_Deceleration()
		{
			return (this.launchPosition - this.destinationPosition).normalized;
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x060046F4 RID: 18164
		public abstract TrajectoryModel GetTrajectoryModel { get; }

		// Token: 0x060046F5 RID: 18165
		public abstract void BuildSingleTrajectory(IMobileAsset fleet, TISpaceGameState destination, ITransferTarget originValue, ITransferTarget destinationValue, TINaturalSpaceObjectState commonBarycenter, TrajectorySolver solver, double fleetCruiseAcceleration_mps2);

		// Token: 0x060046F6 RID: 18166
		public abstract Vector3d PositionAtTime(TIDateTime timeToCheck, bool setPosition, out bool arrived);

		// Token: 0x060046F7 RID: 18167
		public abstract CartesianState ToGlobalCartesianStateAtTime(TIDateTime timeToCheck);

		// Token: 0x060046F8 RID: 18168 RVA: 0x001CE570 File Offset: 0x001CC770
		public CartesianState DestinationCartesianStateAtTime(TIDateTime timeToCheck)
		{
			if (this.destination == null)
			{
				return this.ToGlobalCartesianStateAtTime(new TIDateTime(this.arrivalTime, -1.0));
			}
			if (this.destination.isSpaceObjectState)
			{
				return this.destination.ref_spaceObject.ToGlobalCartesianStateAtTime(timeToCheck);
			}
			return this.destinationOrbit.relevantCartesianState(this.destination.barycenter, timeToCheck, this.getDestinationMeanAnomalyAtArrival());
		}

		// Token: 0x060046F9 RID: 18169 RVA: 0x001CE5E4 File Offset: 0x001CC7E4
		public double getDestinationMeanAnomalyAtArrival()
		{
			TISpaceAssetState.MeanAnomalyPrecision meanAnomalyPrecision = (this.fleet.faction.isActivePlayer ? TISpaceAssetState.MeanAnomalyPrecision.Player : TISpaceAssetState.MeanAnomalyPrecision.AI);
			return this.getDestinationMeanAnomalyAtArrival(meanAnomalyPrecision);
		}

		// Token: 0x060046FA RID: 18170 RVA: 0x001CE610 File Offset: 0x001CC810
		private double getDestinationMeanAnomalyAtArrival(TISpaceAssetState.MeanAnomalyPrecision precision)
		{
			if (this.destination == null)
			{
				return 0.0;
			}
			if (this.destination.isSpaceObjectState)
			{
				return this.destination.ref_spaceObject.meanAnomaly_Rad(this.arrivalTime);
			}
			bool flag;
			Vector3d vector3d = this.PositionAtTime(this.arrivalTime, false, out flag) - this.destinationOrbit.barycenter.GetGlobalPositionAtTime(this.arrivalTime);
			vector3d = (Quaterniond.Inverse(this.destinationOrbit.barycenter.SpatialRotation) * vector3d.xzy).xzy;
			return TISpaceAssetState.CalculateMeanAnomalyFromPosition(this.destinationOrbit, vector3d, this.arrivalTime, precision);
		}

		// Token: 0x060046FB RID: 18171 RVA: 0x001CE6C4 File Offset: 0x001CC8C4
		public virtual TIDateTime getOrbitEndTime()
		{
			TIDateTime tidateTime = TITimeState.Now();
			if (tidateTime < this.launchTime)
			{
				return this.launchTime;
			}
			if (tidateTime > this.arrivalTime)
			{
				return null;
			}
			return tidateTime;
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x001CE700 File Offset: 0x001CC900
		public bool NeedsPincerToCatchTargetFleet()
		{
			if (this.destinationFleet == null)
			{
				return false;
			}
			TISpaceFleetState tispaceFleetState = this.fleet as TISpaceFleetState;
			if (tispaceFleetState == null)
			{
				return false;
			}
			TIDateTime tidateTime = TITimeState.Now();
			float ourDVspent_mps = (float)this.DV_mps;
			float theirDVspent_mps = 0f;
			float num = tispaceFleetState.currentDeltaV_mps - ourDVspent_mps;
			float num2 = this.destinationFleet.currentDeltaV_mps;
			float num3 = num2;
			if (this.destinationFleet.DoIKnowThisFleetIsTransfering(tispaceFleetState.faction))
			{
				theirDVspent_mps = (float)this.destinationFleet.trajectory.DVConsumedOnTrajectory_mps(this.arrivalTime);
				num3 -= (float)this.destinationFleet.trajectory.RemainingDVatTime_mps(tidateTime);
				if (theirDVspent_mps > num2)
				{
					Debug.LogWarning("Trajectory.NeedsPincerToCatchTargetFleet(): target fleet's DV goes negative.");
					return false;
				}
			}
			num2 -= theirDVspent_mps;
			float num4 = tispaceFleetState.ships.Aggregate(float.PositiveInfinity, (float lowestAccel_mps2, TISpaceShipState ship) => Mathf.Min(ship.CombatAccelerationGivenRemainingDV_mps2(ship.currentDeltaV_kps * 1000f - ourDVspent_mps), lowestAccel_mps2));
			float num5;
			if (theirDVspent_mps == 0f)
			{
				num5 = this.destinationFleet.maxAcceleration_mps2;
			}
			else
			{
				num5 = this.destinationFleet.ships.Aggregate(float.PositiveInfinity, (float lowestAccel_mps2, TISpaceShipState ship) => Mathf.Min(ship.CombatAccelerationGivenRemainingDV_mps2(ship.currentDeltaV_kps * 1000f - theirDVspent_mps), lowestAccel_mps2));
			}
			float pursuitDistance_m = TISpaceCombatState.GetPursuitDistance_m(tispaceFleetState, this.destinationFleet);
			return TISpaceCombatState.OnTieBidDoesTheFirstFleetWin(num5, num3, num4, num, pursuitDistance_m);
		}

		// Token: 0x060046FD RID: 18173 RVA: 0x001CE858 File Offset: 0x001CCA58
		public void ReconstructMissingDestinationOrbit()
		{
			ValueTuple<TIOrbitState, TIDateTime, double> valueTuple = this.EstimateMissingDestinationOrbit();
			TIOrbitState item = valueTuple.Item1;
			TIDateTime item2 = valueTuple.Item2;
			double item3 = valueTuple.Item3;
			this.destinationFleet = null;
			this.destinationStation = null;
			this.destinationOrbit = item;
			this.destination = item;
			this.destinationOrbitEpoch = item2;
			this.destinationOrbitMeanAnomalyAtEpoch = new double?(item3);
		}

		// Token: 0x060046FE RID: 18174 RVA: 0x001CE8B0 File Offset: 0x001CCAB0
		public void ReconstructMissingOriginOrbit()
		{
			TISpaceFleetState tispaceFleetState = this.fleet as TISpaceFleetState;
			if (tispaceFleetState == null)
			{
				return;
			}
			CartesianState cartesianState = this.ToGlobalCartesianStateAtTime(this.launchTime).ToLocal(this.commonBarycenter, this.launchTime);
			OrbitalElementsState orbitalElementsState = cartesianState.ToOrbitalElementsState(this.commonBarycenter.mu, new DateTime?(this.launchTime.ExportTime()));
			if (orbitalElementsState.eccentricity >= 1.0)
			{
				double num = this.commonBarycenter.localEscapeVelocity_mps(cartesianState.position.magnitude);
				cartesianState.velocity = cartesianState.velocity.normalized * (num * 0.9);
				orbitalElementsState = cartesianState.ToOrbitalElementsState(this.commonBarycenter.mu, new DateTime?(this.launchTime.ExportTime()));
			}
			TIAdHocOrbitState tiadHocOrbitState = TIAdHocOrbitState.CreateAdHocOrbitState(this.commonBarycenter, orbitalElementsState, tispaceFleetState);
			this.originOrbit = tiadHocOrbitState;
		}

		// Token: 0x060046FF RID: 18175 RVA: 0x001CE9A0 File Offset: 0x001CCBA0
		[return: TupleElementNames(new string[] { "orbit", "epoch", "meanAnomalyAtEpoch_Rad" })]
		public ValueTuple<TIOrbitState, TIDateTime, double> EstimateMissingDestinationOrbit()
		{
			CartesianState cartesianState = this.ToGlobalCartesianStateAtTime(this.arrivalTime).ToLocal(this.commonBarycenter, this.arrivalTime);
			return this.EstimateMissingDestinationOrbit(this.commonBarycenter, cartesianState);
		}

		// Token: 0x06004700 RID: 18176 RVA: 0x001CE9DC File Offset: 0x001CCBDC
		[return: TupleElementNames(new string[] { "orbit", "epoch", "meanAnomalyAtEpoch_Rad" })]
		public ValueTuple<TIOrbitState, TIDateTime, double> EstimateMissingDestinationOrbit(TINaturalSpaceObjectState barycenter, CartesianState localCartesianAtArrival)
		{
			ValueTuple<TIOrbitState, double, double> valueTuple = new ValueTuple<TIOrbitState, double, double>(null, double.PositiveInfinity, 0.0);
			foreach (TIOrbitState tiorbitState in barycenter.orbits)
			{
				if (tiorbitState.eccentricity < 1.0 && tiorbitState.semiMajorAxis_m > 0.0)
				{
					double num = TISpaceAssetState.CalculateMeanAnomalyFromPosition(tiorbitState, localCartesianAtArrival.position, this.arrivalTime, true);
					Vector3d position = tiorbitState.relevantCartesianState(this.commonBarycenter, this.arrivalTime, num).ToLocal(barycenter, this.arrivalTime).position;
					double magnitude = (localCartesianAtArrival.position - position).magnitude;
					if (magnitude < valueTuple.Item2)
					{
						valueTuple = new ValueTuple<TIOrbitState, double, double>(tiorbitState, magnitude, num);
					}
				}
			}
			ValueTuple<TINaturalSpaceObjectState, double> valueTuple2 = new ValueTuple<TINaturalSpaceObjectState, double>(null, double.PositiveInfinity);
			TISpaceBodyState tispaceBodyState = barycenter as TISpaceBodyState;
			if (tispaceBodyState != null)
			{
				List<TINaturalSpaceObjectState> list = new List<TINaturalSpaceObjectState>();
				list.AddRange(tispaceBodyState.naturalSatellites);
				list.AddRange(tispaceBodyState.lagrangePoints);
				foreach (TINaturalSpaceObjectState tinaturalSpaceObjectState in list)
				{
					Vector3d position2 = tinaturalSpaceObjectState.ToLocalCartesianStateAtTime(this.arrivalTime).position;
					double magnitude2 = (localCartesianAtArrival.position - position2).magnitude;
					if (magnitude2 < valueTuple2.Item2)
					{
						valueTuple2 = new ValueTuple<TINaturalSpaceObjectState, double>(tinaturalSpaceObjectState, magnitude2);
					}
				}
			}
			if (valueTuple.Item2 < valueTuple2.Item2)
			{
				return new ValueTuple<TIOrbitState, TIDateTime, double>(valueTuple.Item1, this.arrivalTime, valueTuple.Item3);
			}
			CartesianState cartesianState = localCartesianAtArrival.ChangeReferenceFrame(barycenter, valueTuple2.Item1, this.arrivalTime);
			return this.EstimateMissingDestinationOrbit(valueTuple2.Item1, cartesianState);
		}

		// Token: 0x06004701 RID: 18177 RVA: 0x001CEBDC File Offset: 0x001CCDDC
		public void SetResupplyPlan(bool resupply)
		{
			TISpaceGameState destination = this.destination;
			if (destination != null && destination.isHabState && this.destinationStation.ref_factions.Contains(this.fleet.faction) && this.destinationStation.AllowsResupply(this.fleet.faction, false, false))
			{
				this.resupplyOnArrival = resupply;
				return;
			}
			this.resupplyOnArrival = false;
		}

		// Token: 0x06004702 RID: 18178 RVA: 0x001CEC43 File Offset: 0x001CCE43
		public void SetAsIntercept(bool intercept)
		{
			this.interceptTrajectory = intercept;
		}

		// Token: 0x06004703 RID: 18179 RVA: 0x001CEC4C File Offset: 0x001CCE4C
		public static void GetDestinationOrbitalElementsAroundLocalBarycenterAtTime(out OrbitalElementsState orbitalElements, out TINaturalSpaceObjectState localBarycenter, ITransferTarget destination, TIDateTime time, TIFactionState ourFaction, TIDateTime now = null, double meanAnomalyOfDestination = 0.0)
		{
			if (now == null)
			{
				now = TITimeState.Now();
			}
			TISpaceFleetState tispaceFleetState = destination as TISpaceFleetState;
			if (tispaceFleetState != null && !MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(tispaceFleetState, ourFaction))
			{
				bool flag;
				tispaceFleetState.getOrbitalElementsState(now, out orbitalElements, out localBarycenter, out flag);
				return;
			}
			bool flag2;
			destination.getOrbitalElementsState(now, out orbitalElements, out localBarycenter, out flag2);
			if (!flag2)
			{
				orbitalElements.meanAnomalyAtEpoch_Rad = meanAnomalyOfDestination;
				orbitalElements.epoch = time.ExportTime();
			}
		}

		// Token: 0x06004704 RID: 18180 RVA: 0x001CECB0 File Offset: 0x001CCEB0
		public static void GetDestinationCartesianAroundLocalBarycenterAtTime(out CartesianState localCartesianState, out TINaturalSpaceObjectState localBarycenter, ITransferTarget destination, TIDateTime time, TIFactionState ourFaction, TIDateTime now = null, double meanAnomalyOfDestination = 0.0)
		{
			if (now == null)
			{
				now = TITimeState.Now();
			}
			TISpaceFleetState tispaceFleetState = destination as TISpaceFleetState;
			if ((tispaceFleetState == null || MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(tispaceFleetState, ourFaction)) && destination.tryToGetLocalCartesianState(time, out localCartesianState, out localBarycenter))
			{
				return;
			}
			OrbitalElementsState orbitalElementsState;
			Trajectory.GetDestinationOrbitalElementsAroundLocalBarycenterAtTime(out orbitalElementsState, out localBarycenter, destination, time, ourFaction, now, meanAnomalyOfDestination);
			localCartesianState = orbitalElementsState.ToCartesianStateAtTime(time.ExportTime(), localBarycenter.mass_kg);
		}

		// Token: 0x06004705 RID: 18181 RVA: 0x001CED18 File Offset: 0x001CCF18
		public static CartesianState GetDestinationCartesianAroundCommonBarycenterAtTime(ITransferTarget destination, TIDateTime time, TINaturalSpaceObjectState commonBarycenter, TIFactionState ourFaction, TIDateTime now = null, double meanAnomalyOfDestination = 0.0)
		{
			if (now == null)
			{
				now = TITimeState.Now();
			}
			CartesianState cartesianState;
			TINaturalSpaceObjectState tinaturalSpaceObjectState;
			Trajectory.GetDestinationCartesianAroundLocalBarycenterAtTime(out cartesianState, out tinaturalSpaceObjectState, destination, time, ourFaction, now, meanAnomalyOfDestination);
			return cartesianState.ChangeReferenceFrame(tinaturalSpaceObjectState, commonBarycenter, time);
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x001CED50 File Offset: 0x001CCF50
		[return: TupleElementNames(new string[] { "orbit", "barycenter", "meanAnomalyIsGood" })]
		public static ValueTuple<OrbitalElementsState, TINaturalSpaceObjectState, bool> GetDestinationLocalOrbitalElementsAtTime(ITransferTarget destination, TIFactionState factionThatIsAsking, TIDateTime time, TIDateTime now = null, double meanAnomalyOfDestination = 0.0)
		{
			if (now == null)
			{
				now = TITimeState.Now();
			}
			TISpaceFleetState tispaceFleetState = destination as TISpaceFleetState;
			if (tispaceFleetState != null && !MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(tispaceFleetState, factionThatIsAsking))
			{
				OrbitalElementsState orbitalElementsState;
				TINaturalSpaceObjectState tinaturalSpaceObjectState;
				bool flag;
				tispaceFleetState.getOrbitalElementsState(now, out orbitalElementsState, out tinaturalSpaceObjectState, out flag);
				return new ValueTuple<OrbitalElementsState, TINaturalSpaceObjectState, bool>(orbitalElementsState, tinaturalSpaceObjectState, flag);
			}
			OrbitalElementsState orbitalElementsState2;
			TINaturalSpaceObjectState tinaturalSpaceObjectState2;
			bool flag2;
			destination.getOrbitalElementsState(time, out orbitalElementsState2, out tinaturalSpaceObjectState2, out flag2);
			if (!flag2)
			{
				orbitalElementsState2.meanAnomalyAtEpoch_Rad = meanAnomalyOfDestination;
				orbitalElementsState2.epoch = time.ExportTime();
			}
			return new ValueTuple<OrbitalElementsState, TINaturalSpaceObjectState, bool>(orbitalElementsState2, tinaturalSpaceObjectState2, flag2);
		}

		// Token: 0x040028B8 RID: 10424
		public TISpaceFleetState fleetAsSpaceFleetState;

		// Token: 0x040028B9 RID: 10425
		[fsIgnore]
		private IMobileAsset _fleet;

		// Token: 0x040028C8 RID: 10440
		public bool launched;

		// Token: 0x040028CB RID: 10443
		public bool involuntary;

		// Token: 0x040028CC RID: 10444
		public TISpaceBodyState collisionTarget;

		// Token: 0x040028CD RID: 10445
		public bool exitsSolarSystem;

		// Token: 0x040028CE RID: 10446
		public const double SOLAR_SYSTEM_EXIT_m = 12000000000000.0;

		// Token: 0x040028CF RID: 10447
		public const double MAX_ABORT_SOLAR_ALTITUDE_m = 9000000000000.0;

		// Token: 0x040028D0 RID: 10448
		public const double MIN_SOLAR_PERIAPSIS_m = 1400000000.0;

		// Token: 0x040028D1 RID: 10449
		public TISpaceObjectState originalDestinationSunOrbiter;

		// Token: 0x040028D2 RID: 10450
		public double? destinationOrbitMeanAnomalyAtEpoch;

		// Token: 0x040028D3 RID: 10451
		public TIDateTime destinationOrbitEpoch;

		// Token: 0x040028D4 RID: 10452
		public Trajectory nextTrajectory;

		// Token: 0x040028D5 RID: 10453
		[SerializeField]
		protected double loiterDuration_s;

		// Token: 0x040028D6 RID: 10454
		[SerializeField]
		protected double prepositionDuration_s;

		// Token: 0x040028D7 RID: 10455
		[SerializeField]
		protected double boostDuration_s;

		// Token: 0x040028D8 RID: 10456
		[SerializeField]
		protected double coastDuration_s;

		// Token: 0x040028D9 RID: 10457
		[SerializeField]
		protected double decelDuration_s;

		// Token: 0x040028DA RID: 10458
		[SerializeField]
		protected double captureDuration_s;

		// Token: 0x040028DB RID: 10459
		private double _straightLineDistance_m = -1.0;

		// Token: 0x040028DC RID: 10460
		public double distanceToDestinationHillSphere_m;

		// Token: 0x040028E2 RID: 10466
		public double DV_targetFleet_mps;

		// Token: 0x040028E3 RID: 10467
		protected const double MAX_PLAUSIBLE_SPEED_mps = 1440000.0;

		// Token: 0x040028E4 RID: 10468
		protected const double MAX_PLAUSIBLE_ACCELERATION_MULTIPLIER = 2.0;

		// Token: 0x040028E5 RID: 10469
		protected const double MAX_PLAUSIBLE_VERTICAL_MICROTHRUST_RATIO = 1.0;

		// Token: 0x040028E6 RID: 10470
		protected const bool CANT_MANEUVER_IF_IN_MICROTHRUST = true;

		// Token: 0x040028E7 RID: 10471
		protected const bool CANT_MANEUVER_IF_IN_IMPULSE = false;

		// Token: 0x040028E8 RID: 10472
		protected const bool CANT_MANEUVER_IF_IN_FINAL_BURN = true;

		// Token: 0x040028E9 RID: 10473
		protected const bool CANT_MANEUVER_IF_IN_ANY_BURN = false;

		// Token: 0x040028EA RID: 10474
		protected const bool CANT_MANEUVER_IF_WITHIN_BURN_DURATION_OF_FINAL_BURN = false;

		// Token: 0x040028EB RID: 10475
		protected const bool CANT_MANEUVER_WHILE_ORBIT_PHASING = true;

		// Token: 0x02000F5C RID: 3932
		public enum TrajectoryDomain
		{
			// Token: 0x04005D6D RID: 23917
			Microthrust,
			// Token: 0x04005D6E RID: 23918
			Impulse,
			// Token: 0x04005D6F RID: 23919
			Torch,
			// Token: 0x04005D70 RID: 23920
			Orbit,
			// Token: 0x04005D71 RID: 23921
			OrbitPhasing
		}
	}
}
