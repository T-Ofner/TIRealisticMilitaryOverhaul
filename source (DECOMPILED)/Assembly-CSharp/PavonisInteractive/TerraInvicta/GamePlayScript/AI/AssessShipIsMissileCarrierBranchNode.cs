using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A09 RID: 2569
	public class AssessShipIsMissileCarrierBranchNode : BranchNode
	{
		// Token: 0x0600639F RID: 25503 RVA: 0x002E8A08 File Offset: 0x002E6C08
		protected AssessShipIsMissileCarrierBranchNode()
		{
		}

		// Token: 0x060063A0 RID: 25504 RVA: 0x002E8A10 File Offset: 0x002E6C10
		public AssessShipIsMissileCarrierBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063A1 RID: 25505 RVA: 0x002E8A1C File Offset: 0x002E6C1C
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			foreach (ModuleDataEntry moduleDataEntry in this._sharedData.ShipController.ShipState.AllWeaponModuleData())
			{
				if (moduleDataEntry.weaponTemplate.isMissileWeapon && !this._sharedData.ShipController.ShipState.PartDestroyed(moduleDataEntry) && this._sharedData.ShipController.ShipState.WeaponHasAmmo(moduleDataEntry))
				{
					for (int i = 0; i < this._childNodes.Length; i++)
					{
						this._childNodes[i].Execute();
					}
					return CombatShipBehaviourTree.ConditionResponse.Success;
				}
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}
	}
}
