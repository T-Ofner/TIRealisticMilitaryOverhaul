using System;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A2A RID: 2602
	public class IdleMissilesLeafNode : LeafNode
	{
		// Token: 0x06006413 RID: 25619 RVA: 0x002EC019 File Offset: 0x002EA219
		protected IdleMissilesLeafNode()
		{
		}

		// Token: 0x06006414 RID: 25620 RVA: 0x002EC021 File Offset: 0x002EA221
		public IdleMissilesLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006415 RID: 25621 RVA: 0x002EC02C File Offset: 0x002EA22C
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			foreach (IWeapon weapon in this._sharedData.ShipController.hull.IterateByClass<IWeapon>())
			{
				Weapon weapon2 = weapon as Weapon;
				if (weapon2.weaponTemplate.isMissileWeapon)
				{
					this._sharedData.ShipController.ShipState.faction.playerControl.StartAction(new SetWeaponModeAction(this._sharedData.ShipController.ShipState, weapon2, FireMode.Idle));
				}
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
