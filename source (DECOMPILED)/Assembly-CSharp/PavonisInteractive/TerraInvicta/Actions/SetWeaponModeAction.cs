using System;
using System.Linq;
using PavonisInteractive.TerraInvicta.Ship;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A5C RID: 2652
	public class SetWeaponModeAction : PlayerAction
	{
		// Token: 0x06006499 RID: 25753 RVA: 0x002EF927 File Offset: 0x002EDB27
		public SetWeaponModeAction(TISpaceShipState ship, Weapon weapon, FireMode mode)
		{
			this.shipID = ship.ID;
			this.weapon = weapon;
			this.mode = mode;
		}

		// Token: 0x0600649A RID: 25754 RVA: 0x002EF94C File Offset: 0x002EDB4C
		public override void Execute()
		{
			TISpaceShipState state = this.shipID.GetState<TISpaceShipState>(false);
			IFireMode currentFireMode = this.weapon.currentFireMode;
			this.weapon.currentFireMode = this.weapon.fireModes.First<IFireMode>((IFireMode x) => x.mode == this.mode);
			if (currentFireMode != this.weapon.currentFireMode)
			{
				GameControl.eventManager.TriggerEvent(new ShipWeaponModeChanged(state, this.weapon.weaponData), null, new object[] { state });
			}
		}

		// Token: 0x040046A0 RID: 18080
		private GameStateID shipID;

		// Token: 0x040046A1 RID: 18081
		private readonly Weapon weapon;

		// Token: 0x040046A2 RID: 18082
		private readonly FireMode mode;
	}
}
