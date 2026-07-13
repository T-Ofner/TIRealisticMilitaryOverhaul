using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200054C RID: 1356
	public interface IMarkerControl
	{
		// Token: 0x06002368 RID: 9064
		void InitializeWithRegion(RegionController region, MarkerContainerController container);

		// Token: 0x06002369 RID: 9065
		void UpdateMarker();
	}
}
