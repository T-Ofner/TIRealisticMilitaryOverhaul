using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000972 RID: 2418
	public class IdleFireMode : IFireMode
	{
		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06005BE0 RID: 23520 RVA: 0x002B56A1 File Offset: 0x002B38A1
		// (set) Token: 0x06005BE1 RID: 23521 RVA: 0x002B56A9 File Offset: 0x002B38A9
		public IWeapon weapon { get; private set; }

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06005BE2 RID: 23522 RVA: 0x002B56B2 File Offset: 0x002B38B2
		public FireMode mode
		{
			get
			{
				return FireMode.Idle;
			}
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06005BE3 RID: 23523 RVA: 0x002B56B5 File Offset: 0x002B38B5
		public string displayName
		{
			get
			{
				return Loc.T("UI.SpaceCombat.Idle");
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06005BE4 RID: 23524 RVA: 0x002B56C1 File Offset: 0x002B38C1
		public string description
		{
			get
			{
				return Loc.T("UI.SpaceCombat.Idle.description");
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06005BE5 RID: 23525 RVA: 0x002B56CD File Offset: 0x002B38CD
		public string iconPath
		{
			get
			{
				return "ui_spacecombat/BUT_mode_idle";
			}
		}

		// Token: 0x06005BE6 RID: 23526 RVA: 0x002B56D4 File Offset: 0x002B38D4
		public IdleFireMode(IWeapon weapon)
		{
			this.weapon = weapon;
		}

		// Token: 0x06005BE7 RID: 23527 RVA: 0x002B56E3 File Offset: 0x002B38E3
		public IDamageable AcquireTarget(DateTime currentTime, out Vector3 targetLocation, out float distance_km)
		{
			targetLocation = Vector3.zero;
			distance_km = float.MaxValue;
			return null;
		}
	}
}
