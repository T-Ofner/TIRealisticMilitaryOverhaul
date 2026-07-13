using System;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x0200098A RID: 2442
	[Serializable]
	public struct SpaceObjectLOD : IComponentData
	{
		// Token: 0x040041B6 RID: 16822
		public bool DisplayModel;

		// Token: 0x040041B7 RID: 16823
		public bool DisplaySymbol;

		// Token: 0x040041B8 RID: 16824
		public bool DisplaySymbolName;

		// Token: 0x040041B9 RID: 16825
		public bool DisplaySurface;

		// Token: 0x040041BA RID: 16826
		public bool DisplayOrbitTrail;

		// Token: 0x040041BB RID: 16827
		public bool JustPoppedIn;
	}
}
