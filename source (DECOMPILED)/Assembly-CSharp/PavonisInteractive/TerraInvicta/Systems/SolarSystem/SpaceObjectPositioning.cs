using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.SolarSystem
{
	// Token: 0x02000997 RID: 2455
	[UpdateInGroup(typeof(PipelineStages.RenderStage))]
	public class SpaceObjectPositioning : StrategyLayerComponentSystem
	{
		// Token: 0x06005C78 RID: 23672 RVA: 0x002B9791 File Offset: 0x002B7991
		public void ResetCounts()
		{
			this.oldSpaceObjectGroupLength = 0;
			this.oldTransfersLength = 0;
			this.oldFleetGroupLength = 0;
		}

		// Token: 0x06005C79 RID: 23673 RVA: 0x002B97A8 File Offset: 0x002B79A8
		public void TriggerForceUpdate()
		{
			this.forceUpdate = true;
			base.UpdateInjectedComponentGroups();
		}

		// Token: 0x06005C7A RID: 23674 RVA: 0x002B97B8 File Offset: 0x002B79B8
		protected override void OnUpdate()
		{
			if (this.spaceObjectGroup.Length != this.oldSpaceObjectGroupLength || this.fleetTransfers.Length != this.oldTransfersLength || this.fleet.Length != this.oldFleetGroupLength || this.cameraManager.ForceVisualizationUpdate)
			{
				this.forceUpdate = true;
			}
			this.now = TITimeState.Now();
			bool flag = false;
			if (this.forceUpdate || this.now != this.lastUpdateDate)
			{
				this.oldTransfersLength = this.fleetTransfers.Length;
				List<ValueTuple<TransferPlanComponent, SpaceObjectComponent>> list = (from x in Enumerable.Range(0, this.fleetTransfers.Length)
					select new ValueTuple<TransferPlanComponent, SpaceObjectComponent>(this.fleetTransfers.TransferPlan[x], this.fleetTransfers.SpaceObject[x])).ToList<ValueTuple<TransferPlanComponent, SpaceObjectComponent>>();
				this.arrivals.Clear();
				foreach (ValueTuple<TransferPlanComponent, SpaceObjectComponent> valueTuple in list)
				{
					if (!(valueTuple.Item1 == null))
					{
						FleetTransferPlan value = valueTuple.Item1.Value;
						if (!value.planningOnly && value.fleet != null && value.fleet.trajectory != null)
						{
							bool flag2;
							valueTuple.Item2.Value.Position = value.fleet.trajectory.PositionAtTime(this.now, true, out flag2);
							if (!flag2 && value.fleet.trajectory.arrivalTime < this.now)
							{
								Debug.LogWarning("A fleet's arrival time has passed, but its trajectory.PositionAtTime(bool arrived) returned false.  This is inconsistent and would result in the fleet's trajectory leaking.  To avoid this, the fleet will arrive now.");
								flag2 = true;
							}
							if (flag2 && value.fleet.trajectory.launched)
							{
								this.arrivals.Add(value.fleet, value.fleet.trajectory.arrivalTime);
								flag = true;
							}
						}
					}
				}
				foreach (KeyValuePair<TISpaceFleetState, TIDateTime> keyValuePair in this.arrivals.OrderBy<KeyValuePair<TISpaceFleetState, TIDateTime>, TIDateTime>((KeyValuePair<TISpaceFleetState, TIDateTime> x) => x.Value))
				{
					keyValuePair.Key.ArriveFleet(false);
				}
				if (this.oldFleetGroupLength != this.fleet.FleetObject.Length || this.oldSpaceObjectGroupLength != this.spaceObjectGroup.Length || flag || this.forceUpdate)
				{
					base.UpdateInjectedComponentGroups();
				}
				this.oldFleetGroupLength = this.fleet.FleetObject.Length;
				for (int i = 0; i < this.fleet.FleetObject.Length; i++)
				{
					TISpaceFleetState tispaceFleetState = this.fleet.FleetObject[i].Fleet;
					if (!(tispaceFleetState == null))
					{
						foreach (TISpaceShipState tispaceShipState in tispaceFleetState.ships)
						{
							tispaceShipState.UpdateCurrentManeuver();
						}
					}
				}
				for (int j = 0; j < this.lagrangePointGroup.Length; j++)
				{
					this.lagrangePointGroup.SpaceObject[j].Value.Position = this.lagrangePointGroup.Navigable[j].State.GetGlobalPositionAtTime(this.now);
				}
				for (int k = 0; k < this.spaceObjectGroup.Length; k++)
				{
					if (!(this.spaceObjectGroup.SpaceObject[k] == null) && !(this.spaceObjectGroup.SpaceObject[k].State == null))
					{
						SpaceObject value2 = this.spaceObjectGroup.SpaceObject[k].Value;
						if (value2.ObjectType != SpaceObjectType.Fleet || (!this.spaceObjectGroup.SpaceObject[k].State.ref_fleet.inTransfer && this.spaceObjectGroup.SpaceObject[k].State.ref_fleet.ships.Count != 0))
						{
							value2.Position = this.spaceObjectGroup.SpaceObject[k].State.GetGlobalPositionAtTime(this.now);
						}
						this.spaceObjectGroup.SpaceObject[k].Value = value2;
					}
				}
				this.oldSpaceObjectGroupLength = this.spaceObjectGroup.Length;
				this.forceUpdate = false;
				this.lastUpdateDate = this.now;
			}
		}

		// Token: 0x06005C7B RID: 23675 RVA: 0x002B9C6C File Offset: 0x002B7E6C
		private static double EaseInOutSine(double value, double start = 0.0, double end = 0.0)
		{
			end -= start;
			return -end * 0.5 * (Mathd.Cos(3.141592653589793 * value) - 1.0) + start;
		}

		// Token: 0x040041DB RID: 16859
		[Inject]
		private SpaceObjectPositioning.SpaceObjectGroup spaceObjectGroup;

		// Token: 0x040041DC RID: 16860
		[Inject]
		private SpaceObjectPositioning.NavigableGroup lagrangePointGroup;

		// Token: 0x040041DD RID: 16861
		[Inject]
		private SpaceObjectPositioning.FleetTransferGroup fleetTransfers;

		// Token: 0x040041DE RID: 16862
		[Inject]
		private SpaceObjectPositioning.FleetGroup fleet;

		// Token: 0x040041DF RID: 16863
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x040041E0 RID: 16864
		[Inject]
		private CameraManager cameraManager;

		// Token: 0x040041E1 RID: 16865
		private bool forceUpdate = true;

		// Token: 0x040041E2 RID: 16866
		private int oldSpaceObjectGroupLength;

		// Token: 0x040041E3 RID: 16867
		private int oldTransfersLength;

		// Token: 0x040041E4 RID: 16868
		private int oldFleetGroupLength;

		// Token: 0x040041E5 RID: 16869
		private TIDateTime now;

		// Token: 0x040041E6 RID: 16870
		private TIDateTime lastUpdateDate;

		// Token: 0x040041E7 RID: 16871
		private Dictionary<TISpaceFleetState, TIDateTime> arrivals = new Dictionary<TISpaceFleetState, TIDateTime>();

		// Token: 0x02001320 RID: 4896
		private struct SpaceObjectGroup
		{
			// Token: 0x04006E4C RID: 28236
			public readonly int Length;

			// Token: 0x04006E4D RID: 28237
			[ReadOnly]
			public ComponentArray<OrbitComponent> Orbit;

			// Token: 0x04006E4E RID: 28238
			public ComponentArray<SpaceObjectComponent> SpaceObject;

			// Token: 0x04006E4F RID: 28239
			private SubtractiveComponent<NavigableComponent> _;

			// Token: 0x04006E50 RID: 28240
			private SubtractiveComponent<TransferPlanComponent> _transferPlan;
		}

		// Token: 0x02001321 RID: 4897
		private struct NavigableGroup
		{
			// Token: 0x04006E51 RID: 28241
			public readonly int Length;

			// Token: 0x04006E52 RID: 28242
			[ReadOnly]
			public ComponentArray<OrbitComponent> Orbit;

			// Token: 0x04006E53 RID: 28243
			[ReadOnly]
			public ComponentArray<NavigableComponent> Navigable;

			// Token: 0x04006E54 RID: 28244
			public ComponentArray<SpaceObjectComponent> SpaceObject;
		}

		// Token: 0x02001322 RID: 4898
		private struct FleetTransferGroup
		{
			// Token: 0x04006E55 RID: 28245
			public readonly int Length;

			// Token: 0x04006E56 RID: 28246
			public GameObjectArray GameObject;

			// Token: 0x04006E57 RID: 28247
			[ReadOnly]
			public ComponentArray<TransferPlanComponent> TransferPlan;

			// Token: 0x04006E58 RID: 28248
			public ComponentArray<SpaceObjectComponent> SpaceObject;
		}

		// Token: 0x02001323 RID: 4899
		private struct FleetGroup
		{
			// Token: 0x04006E59 RID: 28249
			public readonly int Length;

			// Token: 0x04006E5A RID: 28250
			[ReadOnly]
			public ComponentArray<FleetComponent> FleetObject;

			// Token: 0x04006E5B RID: 28251
			public ComponentArray<SpaceObjectComponent> SpaceObject;
		}
	}
}
