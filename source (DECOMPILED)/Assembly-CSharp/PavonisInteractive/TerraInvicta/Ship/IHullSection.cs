using System;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x0200096F RID: 2415
	public interface IHullSection : IComponent
	{
		// Token: 0x06005BD0 RID: 23504
		bool Contains(float angle);

		// Token: 0x06005BD1 RID: 23505
		Damage ApplyDamage(Damage damage, float angle, out float internalDamageApplied);

		// Token: 0x06005BD2 RID: 23506
		void AddFacing(Facing facing);
	}
}
