using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000970 RID: 2416
	public class HullSection : IHullSection, IComponent
	{
		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06005BD3 RID: 23507 RVA: 0x002B5505 File Offset: 0x002B3705
		// (set) Token: 0x06005BD4 RID: 23508 RVA: 0x002B550D File Offset: 0x002B370D
		public ComponentMap map { get; private set; }

		// Token: 0x06005BD5 RID: 23509 RVA: 0x002B5516 File Offset: 0x002B3716
		public HullSection(TISpaceShipState state, Facing facing)
		{
			this.shipState = state;
			this.AddFacing(facing);
		}

		// Token: 0x06005BD6 RID: 23510 RVA: 0x002B552C File Offset: 0x002B372C
		public HullSection(TISpaceShipState state)
		{
			this.shipState = state;
			this.map = ComponentMap.single;
		}

		// Token: 0x06005BD7 RID: 23511 RVA: 0x002B5548 File Offset: 0x002B3748
		public void AddFacing(Facing facing)
		{
			if (this.facings == null)
			{
				this.facings = new List<Facing>();
			}
			if (this.facings.Contains(facing))
			{
				Error.Log("Tried to add duplicate facing: {0}", new object[] { facing });
				return;
			}
			this.facings.Add(facing);
		}

		// Token: 0x06005BD8 RID: 23512 RVA: 0x002B559C File Offset: 0x002B379C
		public bool Contains(float angle)
		{
			return this.facings.Any<Facing>((Facing facing) => facing.Contains(angle));
		}

		// Token: 0x06005BD9 RID: 23513 RVA: 0x002B55D0 File Offset: 0x002B37D0
		public Damage ApplyDamage(Damage damage, float angle, out float internalDamageApplied)
		{
			Facing facing = this.facings.Single<Facing>((Facing f) => f.Contains(angle));
			internalDamageApplied = 0f;
			if (Error.IsNull<Facing>(facing))
			{
				return Damage.None;
			}
			float amount = damage.amount;
			float num;
			this.shipState.ApplyDamage(damage.weapon, facing.armorFacing, damage.range_km, amount, damage.chippingAmount, damage.type, angle, damage.applyingFaction, out internalDamageApplied, out num, damage.shreddingAmount);
			GameControl.eventManager.TriggerEvent(new ShipArmorFacingStruckInCombat(this.shipState, facing.armorFacing, damage.weapon, amount, internalDamageApplied, num), null, new object[] { this.shipState });
			return Damage.None;
		}

		// Token: 0x04004142 RID: 16706
		public IList<Facing> facings;

		// Token: 0x04004143 RID: 16707
		public TISpaceShipState shipState;
	}
}
