using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200078E RID: 1934
	public interface IPatchedTransferSegment
	{
		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06003DF3 RID: 15859
		TIDateTime startTime { get; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06003DF4 RID: 15860
		TIDateTime endTime { get; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06003DF5 RID: 15861
		TINaturalSpaceObjectState barycenter { get; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06003DF6 RID: 15862
		double DV_mps { get; }
	}
}
