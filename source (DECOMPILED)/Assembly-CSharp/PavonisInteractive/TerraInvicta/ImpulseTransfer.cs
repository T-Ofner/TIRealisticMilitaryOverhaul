using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000786 RID: 1926
	public abstract class ImpulseTransfer : TrajectorySolver
	{
		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06003D4C RID: 15692 RVA: 0x00180821 File Offset: 0x0017EA21
		public OrbitalElementsState transferOrbit
		{
			get
			{
				return this._transferOrbit;
			}
		}

		// Token: 0x0400261F RID: 9759
		protected OrbitalElementsState _transferOrbit;
	}
}
