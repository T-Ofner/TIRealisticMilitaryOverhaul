using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A23 RID: 2595
	public class RemoveShipFromSquadronTrajectoryMatchedShipsLeafNode : LeafNode
	{
		// Token: 0x060063FA RID: 25594 RVA: 0x002EAEA3 File Offset: 0x002E90A3
		protected RemoveShipFromSquadronTrajectoryMatchedShipsLeafNode()
		{
		}

		// Token: 0x060063FB RID: 25595 RVA: 0x002EAEAB File Offset: 0x002E90AB
		public RemoveShipFromSquadronTrajectoryMatchedShipsLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x060063FC RID: 25596 RVA: 0x002EAEB5 File Offset: 0x002E90B5
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._localData.SquadronController.ShipIsTrajectoryMatched(this._sharedData.ShipController))
			{
				this._localData.SquadronController.UpdateTrajectoryMatchedShips(this._sharedData.ShipController, false);
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
