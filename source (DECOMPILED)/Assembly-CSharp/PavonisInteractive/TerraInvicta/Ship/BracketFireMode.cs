using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x0200095D RID: 2397
	public class BracketFireMode : IFireMode
	{
		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06005B33 RID: 23347 RVA: 0x002B3E51 File Offset: 0x002B2051
		public FireMode mode
		{
			get
			{
				return FireMode.Bracket;
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06005B34 RID: 23348 RVA: 0x002B3E54 File Offset: 0x002B2054
		public string displayName
		{
			get
			{
				return Loc.T("UI.SpaceCombat.Bracket");
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06005B35 RID: 23349 RVA: 0x002B3E60 File Offset: 0x002B2060
		public string description
		{
			get
			{
				return Loc.T("UI.SpaceCombat.Bracket.description");
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06005B36 RID: 23350 RVA: 0x002B3E6C File Offset: 0x002B206C
		public string iconPath
		{
			get
			{
				return "ui_spacecombat/BUT_mode_bracketing";
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06005B37 RID: 23351 RVA: 0x002B3E73 File Offset: 0x002B2073
		// (set) Token: 0x06005B38 RID: 23352 RVA: 0x002B3E7B File Offset: 0x002B207B
		public IWeapon weapon { get; private set; }

		// Token: 0x06005B39 RID: 23353 RVA: 0x002B3E84 File Offset: 0x002B2084
		public BracketFireMode(IWeapon weapon)
		{
			this.weapon = weapon;
			this.offense = new OffenseFireMode(weapon);
		}

		// Token: 0x06005B3A RID: 23354 RVA: 0x002B3EA0 File Offset: 0x002B20A0
		public IDamageable AcquireTarget(DateTime currentTime, out Vector3 targetPosition, out float distanceToTarget_km)
		{
			IDamageable damageable = this.offense.AcquireTarget(currentTime, out targetPosition, out distanceToTarget_km);
			if (this.priorTarget != damageable || damageable == null || damageable.damageableType != IDamageableType.Ship || this.shotCycler >= 6)
			{
				this.shotCycler = 0;
			}
			else
			{
				Vector3 vector = BracketFireMode.<AcquireTarget>g__GetOrthogonalVector|16_0(damageable.velocityVector);
				float magnitude = damageable.velocityVector.magnitude;
				float num = 30f;
				switch (this.shotCycler)
				{
				case 1:
					targetPosition += damageable.velocityVector * num;
					break;
				case 2:
					targetPosition += num * magnitude * vector;
					break;
				case 3:
					targetPosition += Quaternion.AngleAxis(90f, damageable.velocityVector) * (num * magnitude * vector);
					break;
				case 4:
					targetPosition += Quaternion.AngleAxis(180f, damageable.velocityVector) * (num * magnitude * vector);
					break;
				case 5:
					targetPosition += Quaternion.AngleAxis(270f, damageable.velocityVector) * (num * magnitude * vector);
					break;
				}
				this.shotCycler++;
			}
			this.priorTarget = damageable;
			return damageable;
		}

		// Token: 0x06005B3B RID: 23355 RVA: 0x002B401C File Offset: 0x002B221C
		[CompilerGenerated]
		internal static Vector3 <AcquireTarget>g__GetOrthogonalVector|16_0(Vector3 v)
		{
			Vector3 vector = new Vector3(-v.y, v.x, 0f);
			if (vector == Vector3.zero)
			{
				vector = new Vector3(0f, -v.z, v.y);
			}
			return vector.normalized;
		}

		// Token: 0x04004104 RID: 16644
		private readonly OffenseFireMode offense;

		// Token: 0x04004105 RID: 16645
		private IDamageable priorTarget;

		// Token: 0x04004106 RID: 16646
		private int shotCycler;
	}
}
