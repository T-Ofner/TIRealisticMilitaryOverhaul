using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000796 RID: 1942
	public class AerobreakInfo
	{
		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06003E33 RID: 15923 RVA: 0x00191AF5 File Offset: 0x0018FCF5
		// (set) Token: 0x06003E34 RID: 15924 RVA: 0x00191AFD File Offset: 0x0018FCFD
		public TINaturalSpaceObjectState barycenter { get; set; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06003E35 RID: 15925 RVA: 0x00191B06 File Offset: 0x0018FD06
		// (set) Token: 0x06003E36 RID: 15926 RVA: 0x00191B0E File Offset: 0x0018FD0E
		public OrbitalElementsState hohmannOrbit { get; set; }

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06003E37 RID: 15927 RVA: 0x00191B17 File Offset: 0x0018FD17
		// (set) Token: 0x06003E38 RID: 15928 RVA: 0x00191B1F File Offset: 0x0018FD1F
		public MicrothrustTransferSegmentLERP microthrustSpiral { get; set; }

		// Token: 0x06003E39 RID: 15929 RVA: 0x00191B28 File Offset: 0x0018FD28
		public AerobreakInfo Copy()
		{
			AerobreakInfo aerobreakInfo = new AerobreakInfo();
			aerobreakInfo.barycenter = this.barycenter;
			aerobreakInfo.hohmannOrbit = new OrbitalElementsState(this.hohmannOrbit);
			aerobreakInfo.aerobreakTime = new TIDateTime(this.aerobreakTime);
			aerobreakInfo.arrivalTime = new TIDateTime(this.arrivalTime);
			MicrothrustTransferSegmentLERP microthrustSpiral = this.microthrustSpiral;
			aerobreakInfo.microthrustSpiral = ((microthrustSpiral != null) ? microthrustSpiral.Copy() : null);
			return aerobreakInfo;
		}

		// Token: 0x04002684 RID: 9860
		public TIDateTime aerobreakTime;

		// Token: 0x04002685 RID: 9861
		public TIDateTime arrivalTime;
	}
}
