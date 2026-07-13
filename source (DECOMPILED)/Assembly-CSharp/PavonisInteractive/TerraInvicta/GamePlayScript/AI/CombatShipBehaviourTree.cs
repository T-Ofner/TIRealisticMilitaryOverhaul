using System;
using System.Runtime.CompilerServices;
using PavonisInteractive.TerraInvicta.GamePlayScript.PathFinding;
using PavonisInteractive.TerraInvicta.SpaceCombat;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A12 RID: 2578
	public abstract class CombatShipBehaviourTree
	{
		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060063BC RID: 25532 RVA: 0x002E8F2C File Offset: 0x002E712C
		// (set) Token: 0x060063BB RID: 25531 RVA: 0x002E8F23 File Offset: 0x002E7123
		public CombatShipBehaviourTree.SharedBehaviourData SharedData { get; protected set; }

		// Token: 0x060063BD RID: 25533 RVA: 0x002E8F34 File Offset: 0x002E7134
		protected CombatShipBehaviourTree()
		{
		}

		// Token: 0x060063BE RID: 25534 RVA: 0x002E8F3C File Offset: 0x002E713C
		public CombatShipBehaviourTree(Pathfinding pathfinder, CombatFleetController fleetController, [Nullable(2)] CombatFleetController opposingFleetController, float secondsBetweenWaypoints, CombatShipBehaviourTree.SharedBehaviourData.FleetPriority priority, TIDateTime time, CombatShipController shipController, CombatHabModuleController[] habControllers)
		{
			this.SharedData = new CombatShipBehaviourTree.SharedBehaviourData
			{
				PathFinder = pathfinder,
				FleetController = fleetController,
				OpposingFleetController = opposingFleetController,
				SecondsBetweenWaypoints = secondsBetweenWaypoints,
				Priority = priority,
				CurrentTime = time,
				FactionState = shipController.faction,
				ShipController = shipController,
				HabModuleControllers = habControllers
			};
			this._localData = new CombatShipBehaviourTree.LocalBehaviourData();
			this.CreateTree();
		}

		// Token: 0x060063BF RID: 25535 RVA: 0x002E8FB5 File Offset: 0x002E71B5
		public void Update(TIDateTime time)
		{
			this.SharedData.CurrentTime = time;
			this._rootNode.Execute();
		}

		// Token: 0x060063C0 RID: 25536
		protected abstract void CreateTree();

		// Token: 0x04004623 RID: 17955
		protected RootNode _rootNode;

		// Token: 0x04004625 RID: 17957
		protected CombatShipBehaviourTree.LocalBehaviourData _localData;

		// Token: 0x02001398 RID: 5016
		public enum ConditionResponse
		{
			// Token: 0x04007171 RID: 29041
			Failed,
			// Token: 0x04007172 RID: 29042
			Running,
			// Token: 0x04007173 RID: 29043
			Success
		}

		// Token: 0x02001399 RID: 5017
		public class SharedBehaviourData
		{
			// Token: 0x04007174 RID: 29044
			public Pathfinding PathFinder;

			// Token: 0x04007175 RID: 29045
			public CombatFleetController FleetController;

			// Token: 0x04007176 RID: 29046
			public CombatFleetController OpposingFleetController;

			// Token: 0x04007177 RID: 29047
			public float SecondsBetweenWaypoints;

			// Token: 0x04007178 RID: 29048
			public CombatShipBehaviourTree.SharedBehaviourData.FleetPriority Priority;

			// Token: 0x04007179 RID: 29049
			public TIDateTime CurrentTime;

			// Token: 0x0400717A RID: 29050
			public TIFactionState FactionState;

			// Token: 0x0400717B RID: 29051
			public CombatShipController ShipController;

			// Token: 0x0400717C RID: 29052
			public CombatHabModuleController[] HabModuleControllers;

			// Token: 0x0400717D RID: 29053
			public float MinimumDVThreshold = 2.5f;

			// Token: 0x020013CB RID: 5067
			public enum FleetPriority
			{
				// Token: 0x0400720B RID: 29195
				Aggression,
				// Token: 0x0400720C RID: 29196
				Defensive,
				// Token: 0x0400720D RID: 29197
				BestForShip
			}
		}

		// Token: 0x0200139A RID: 5018
		public class LocalBehaviourData
		{
			// Token: 0x0400717E RID: 29054
			public CombatShipController TargetShip;

			// Token: 0x0400717F RID: 29055
			public CombatHabModuleController TargetModule;

			// Token: 0x04007180 RID: 29056
			public CombatSquadronController SquadronController;

			// Token: 0x04007181 RID: 29057
			public float MinimumScaledCombatRange = SpaceCombatManager.km_to_scale(200f);

			// Token: 0x04007182 RID: 29058
			public CombatTargetPriority TargetType = CombatTargetPriority.Strongest;

			// Token: 0x04007183 RID: 29059
			public bool CombatReady;

			// Token: 0x04007184 RID: 29060
			public bool IsRammingTargetShip;

			// Token: 0x04007185 RID: 29061
			public bool IsDisengaging;

			// Token: 0x04007186 RID: 29062
			public int SecondsPerTrajectoryUpdate = 61;

			// Token: 0x04007187 RID: 29063
			public float TargetHeadingTestAngle = 7.5f;
		}
	}
}
