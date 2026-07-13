using System;
using PavonisInteractive.TerraInvicta.Actions;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000975 RID: 2421
	public class SalvoFireMode : FocusFireMode
	{
		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06005BF4 RID: 23540 RVA: 0x002B5B04 File Offset: 0x002B3D04
		public override string displayName
		{
			get
			{
				return Loc.T("UI.SpaceCombat.Salvo");
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06005BF5 RID: 23541 RVA: 0x002B5B10 File Offset: 0x002B3D10
		public override string description
		{
			get
			{
				return Loc.T("UI.SpaceCombat.Salvo.description");
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06005BF6 RID: 23542 RVA: 0x002B5B1C File Offset: 0x002B3D1C
		public override string iconPath
		{
			get
			{
				return "ui_spacecombat/BUT_mode_salvo_fire";
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06005BF7 RID: 23543 RVA: 0x002B5B23 File Offset: 0x002B3D23
		public override FireMode mode
		{
			get
			{
				return FireMode.Salvo;
			}
		}

		// Token: 0x06005BF8 RID: 23544 RVA: 0x002B5B28 File Offset: 0x002B3D28
		public SalvoFireMode(IWeapon weapon)
			: base(weapon)
		{
			this._totalSalvo = this.weaponTemplate.ref_projectileWeapon.FullAmmoCount_Max(this.ship.ShipState.template) / 4;
			GameControl.eventManager.AddListener<ShipWeaponFired>(new EventManager.EventDelegate<ShipWeaponFired>(this.OnWeaponFired), null, this.ship.ShipState, false, false);
			GameControl.eventManager.AddListener<ShipWeaponModeChanged>(new EventManager.EventDelegate<ShipWeaponModeChanged>(this.OnWeaponModeChanged), null, this.ship.ShipState, false, false);
		}

		// Token: 0x06005BF9 RID: 23545 RVA: 0x002B5BAC File Offset: 0x002B3DAC
		~SalvoFireMode()
		{
			GameControl.eventManager.RemoveListener<ShipWeaponFired>(new EventManager.EventDelegate<ShipWeaponFired>(this.OnWeaponFired), null);
			GameControl.eventManager.RemoveListener<ShipWeaponModeChanged>(new EventManager.EventDelegate<ShipWeaponModeChanged>(this.OnWeaponModeChanged), null);
		}

		// Token: 0x06005BFA RID: 23546 RVA: 0x002B5C00 File Offset: 0x002B3E00
		private void OnWeaponModeChanged(ShipWeaponModeChanged e)
		{
			if (e.weaponData == this.weaponAsset.weaponData && base.weapon.currentFireMode.mode == this.mode)
			{
				this._shotsFired = 0;
			}
		}

		// Token: 0x06005BFB RID: 23547 RVA: 0x002B5C34 File Offset: 0x002B3E34
		private void OnWeaponFired(ShipWeaponFired e)
		{
			if (e.weaponData == this.weaponAsset.weaponData && base.weapon.currentFireMode.mode == this.mode)
			{
				this._shotsFired++;
				if (this._shotsFired == this._totalSalvo)
				{
					this.ship.faction.playerControl.StartAction(new SetWeaponModeAction(this.ship.ShipState, this.weaponAsset, FireMode.Idle));
					this._shotsFired = 0;
				}
			}
		}

		// Token: 0x0400414D RID: 16717
		private int _totalSalvo;

		// Token: 0x0400414E RID: 16718
		private int _shotsFired;
	}
}
