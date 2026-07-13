using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A29 RID: 2601
	public class FireMissilesLeafNode : LeafNode
	{
		// Token: 0x06006410 RID: 25616 RVA: 0x002EBDD0 File Offset: 0x002E9FD0
		protected FireMissilesLeafNode()
		{
		}

		// Token: 0x06006411 RID: 25617 RVA: 0x002EBE44 File Offset: 0x002EA044
		public FireMissilesLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006412 RID: 25618 RVA: 0x002EBEB8 File Offset: 0x002EA0B8
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._localData.TargetShip != null && TIGameState.Valid(this._localData.TargetShip.ShipState))
			{
				if (!this._localData.TargetShip.isMissileSaturated || this._sharedData.ShipController.ShipState.ShipStructuralDamage())
				{
					this.selectTarget.OnCommandExecute(this._sharedData.ShipController.ShipState, this._localData.TargetShip.ShipState);
				}
				else
				{
					this.clearTarget.OnCommandExecute(this._sharedData.ShipController.ShipState, null);
					this._localData.TargetShip = null;
				}
			}
			else if (this._localData.TargetModule != null && (!this._localData.TargetModule.isMissileSaturated || this._sharedData.ShipController.ShipState.ShipStructuralDamage()))
			{
				this.selectTarget.OnCommandExecute(this._sharedData.ShipController.ShipState, this._localData.TargetModule.habModule);
			}
			else
			{
				this.clearTarget.OnCommandExecute(this._sharedData.ShipController.ShipState, null);
				this._localData.TargetModule = null;
				this._localData.TargetShip = null;
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x0400463D RID: 17981
		private IShipCommand selectTarget = ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is SelectSalvoTargetCommand);

		// Token: 0x0400463E RID: 17982
		private IShipCommand clearTarget = ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is ClearTargetCommand);
	}
}
