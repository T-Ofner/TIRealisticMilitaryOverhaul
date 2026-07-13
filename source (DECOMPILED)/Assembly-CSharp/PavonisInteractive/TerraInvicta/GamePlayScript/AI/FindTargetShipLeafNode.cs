using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A27 RID: 2599
	public class FindTargetShipLeafNode : LeafNode
	{
		// Token: 0x06006406 RID: 25606 RVA: 0x002EB1A0 File Offset: 0x002E93A0
		protected FindTargetShipLeafNode()
		{
		}

		// Token: 0x06006407 RID: 25607 RVA: 0x002EB214 File Offset: 0x002E9414
		public FindTargetShipLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
			switch (this._sharedData.ShipController.ShipState.role)
			{
			case ShipRole.LS_Penetrator:
			case ShipRole.MS_Strike:
			case ShipRole.SS_Interceptor:
				this._localData.CombatReady = true;
				this._localData.TargetType = CombatTargetPriority.Weakest;
				return;
			case ShipRole.LM_Protector:
			case ShipRole.LM_Interdictor:
			case ShipRole.LL_Bomber:
			case ShipRole.MM_SpaceSuperiority:
			case ShipRole.SM_Patrol:
				this._localData.CombatReady = true;
				this._localData.TargetType = CombatTargetPriority.Closest;
				return;
			case ShipRole.LL_Intruder:
			case ShipRole.ML_Standoff:
			case ShipRole.SL_Defender:
				this._localData.CombatReady = true;
				this._localData.TargetType = CombatTargetPriority.Strongest;
				return;
			default:
				return;
			}
		}

		// Token: 0x06006408 RID: 25608 RVA: 0x002EB31C File Offset: 0x002E951C
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._localData.TargetShip && (this._localData.TargetShip.isDestroyed || this._localData.TargetShip.destructionTriggered || this._localData.TargetShip.departed))
			{
				this._localData.TargetShip = null;
			}
			if (this._localData.TargetModule && (this._localData.TargetModule.isDestroyed || this._localData.TargetModule.destructionTriggered))
			{
				this._localData.TargetModule = null;
			}
			if (this.TryAssignTargetShip())
			{
				this.selectTarget.OnCommandExecute(this._sharedData.ShipController.ShipState, this._localData.TargetShip.ShipState);
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			if (this.TryAssignTargetModule())
			{
				this.selectTarget.OnCommandExecute(this._sharedData.ShipController.ShipState, this._localData.TargetModule.habModule);
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			this.clearTarget.OnCommandExecute(this._sharedData.ShipController.ShipState, null);
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}

		// Token: 0x06006409 RID: 25609 RVA: 0x002EB448 File Offset: 0x002E9648
		protected virtual bool TryAssignTargetShip()
		{
			switch (this._localData.TargetType)
			{
			case CombatTargetPriority.Weakest:
			{
				float num = float.MaxValue;
				if (this._sharedData.OpposingFleetController == null)
				{
					goto IL_020D;
				}
				using (IEnumerator<CombatShipController> enumerator = this._sharedData.OpposingFleetController.activeShipControllers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CombatShipController combatShipController = enumerator.Current;
						if (!combatShipController.isDestroyed && !combatShipController.destructionTriggered && (!this._sharedData.ShipController.AI_IsMissileBoat || !combatShipController.isMissileSaturated))
						{
							float worstArmor = combatShipController.ShipState.GetWorstArmor();
							if (num > worstArmor)
							{
								num = worstArmor;
								this._localData.TargetShip = combatShipController;
							}
						}
					}
					goto IL_020D;
				}
				break;
			}
			case CombatTargetPriority.Closest:
				break;
			case CombatTargetPriority.Strongest:
				goto IL_0170;
			default:
				return false;
			}
			float num2 = float.MaxValue;
			if (this._sharedData.OpposingFleetController == null)
			{
				goto IL_020D;
			}
			using (IEnumerator<CombatShipController> enumerator = this._sharedData.OpposingFleetController.activeShipControllers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CombatShipController combatShipController2 = enumerator.Current;
					if (!combatShipController2.isDestroyed && !combatShipController2.destructionTriggered && (!this._sharedData.ShipController.AI_IsMissileBoat || !combatShipController2.isMissileSaturated))
					{
						float magnitude = (combatShipController2.position - this._sharedData.ShipController.position).magnitude;
						if (num2 > magnitude)
						{
							num2 = magnitude;
							this._localData.TargetShip = combatShipController2;
						}
					}
				}
				goto IL_020D;
			}
			IL_0170:
			float num3 = 0f;
			if (this._sharedData.OpposingFleetController != null)
			{
				foreach (CombatShipController combatShipController3 in this._sharedData.OpposingFleetController.activeShipControllers)
				{
					if (!combatShipController3.isDestroyed && !combatShipController3.destructionTriggered && (!this._sharedData.ShipController.AI_IsMissileBoat || !combatShipController3.isMissileSaturated))
					{
						float bestArmor = combatShipController3.ShipState.GetBestArmor();
						if (num3 < bestArmor)
						{
							num3 = bestArmor;
							this._localData.TargetShip = combatShipController3;
						}
					}
				}
			}
			IL_020D:
			return this._localData.TargetShip;
		}

		// Token: 0x0600640A RID: 25610 RVA: 0x002EB6A0 File Offset: 0x002E98A0
		protected virtual bool TryAssignTargetModule()
		{
			TIDateTime tidateTime = new TIDateTime(this._sharedData.ShipController.TimeOfNextWaypoint);
			for (int i = 0; i < 5; i++)
			{
				tidateTime.AddSeconds(60.0);
			}
			Vector3 vector = this._sharedData.ShipController.positionAtTime(tidateTime.ExportTime());
			float num = float.MaxValue;
			foreach (CombatHabModuleController combatHabModuleController in this._sharedData.HabModuleControllers)
			{
				if (this._sharedData.FactionState != combatHabModuleController.faction && !combatHabModuleController.isDestroyed && !combatHabModuleController.destructionTriggered && combatHabModuleController.weapons != null && combatHabModuleController.weapons.Count > 0)
				{
					if (this._localData.TargetModule == null)
					{
						this._localData.TargetModule = combatHabModuleController;
						num = (combatHabModuleController.positionAtTime(tidateTime.ExportTime()) - vector).magnitude;
					}
					else
					{
						float magnitude = (combatHabModuleController.positionAtTime(tidateTime.ExportTime()) - vector).magnitude;
						if (num > magnitude)
						{
							this._localData.TargetModule = combatHabModuleController;
							num = magnitude;
						}
					}
				}
			}
			return this._localData.TargetModule;
		}

		// Token: 0x04004639 RID: 17977
		private IShipCommand selectTarget = ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is SelectTargetCommand);

		// Token: 0x0400463A RID: 17978
		private IShipCommand clearTarget = ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is ClearTargetCommand);
	}
}
