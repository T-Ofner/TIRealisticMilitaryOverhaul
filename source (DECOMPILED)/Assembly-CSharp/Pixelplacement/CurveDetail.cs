using System;

namespace Pixelplacement
{
	// Token: 0x0200050F RID: 1295
	public struct CurveDetail
	{
		// Token: 0x06001FED RID: 8173 RVA: 0x000A5FD8 File Offset: 0x000A41D8
		public CurveDetail(int currentCurve, float currentCurvePercentage)
		{
			this.currentCurve = currentCurve;
			this.currentCurvePercentage = currentCurvePercentage;
		}

		// Token: 0x0400185D RID: 6237
		public int currentCurve;

		// Token: 0x0400185E RID: 6238
		public float currentCurvePercentage;
	}
}
