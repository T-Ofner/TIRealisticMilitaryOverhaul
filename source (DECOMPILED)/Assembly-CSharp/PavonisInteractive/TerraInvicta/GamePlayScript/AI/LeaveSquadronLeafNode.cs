using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A2C RID: 2604
	public class LeaveSquadronLeafNode : LeafNode
	{
		// Token: 0x06006419 RID: 25625 RVA: 0x002EC23F File Offset: 0x002EA43F
		protected LeaveSquadronLeafNode()
		{
		}

		// Token: 0x0600641A RID: 25626 RVA: 0x002EC247 File Offset: 0x002EA447
		public LeaveSquadronLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x0600641B RID: 25627 RVA: 0x002EC251 File Offset: 0x002EA451
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._localData.SquadronController != null)
			{
				this._localData.SquadronController.RemoveShipFromSquadron(this._sharedData.ShipController.ShipState);
				this._localData.SquadronController = null;
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
