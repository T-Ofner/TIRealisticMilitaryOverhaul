using System;

namespace Poly2Tri
{
	// Token: 0x020004D5 RID: 1237
	public abstract class TriangulationDebugContext
	{
		// Token: 0x06001CE9 RID: 7401 RVA: 0x0009994A File Offset: 0x00097B4A
		public TriangulationDebugContext(TriangulationContext tcx)
		{
			this._tcx = tcx;
		}

		// Token: 0x06001CEA RID: 7402
		public abstract void Clear();

		// Token: 0x04001745 RID: 5957
		protected TriangulationContext _tcx;
	}
}
