using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A2B RID: 2603
	public class CheckRadiatorsLeafNode : LeafNode
	{
		// Token: 0x06006416 RID: 25622 RVA: 0x002EC0CC File Offset: 0x002EA2CC
		protected CheckRadiatorsLeafNode()
		{
		}

		// Token: 0x06006417 RID: 25623 RVA: 0x002EC140 File Offset: 0x002EA340
		public CheckRadiatorsLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006418 RID: 25624 RVA: 0x002EC1B4 File Offset: 0x002EA3B4
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			TISpaceShipState shipState = this._sharedData.ShipController.ShipState;
			if (shipState.radiators.vulnerability <= 1)
			{
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			if (shipState.heatFraction > 4f && this.extendCommand.ActorCanPerformCommand(shipState))
			{
				this.extendCommand.OnCommandExecute(shipState, null);
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			if ((shipState.heatFraction < 2f || shipState.thrustersActive) && this.retractCommand.ActorCanPerformCommand(shipState))
			{
				this.retractCommand.OnCommandExecute(shipState, null);
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Running;
		}

		// Token: 0x0400463F RID: 17983
		private IShipCommand retractCommand = ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is RetractRadiatorsCommand);

		// Token: 0x04004640 RID: 17984
		private IShipCommand extendCommand = ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is ExtendRadiatorsCommand);
	}
}
