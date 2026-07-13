using System;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004D4 RID: 1236
	public abstract class TriangulationContext
	{
		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x00099872 File Offset: 0x00097A72
		// (set) Token: 0x06001CDA RID: 7386 RVA: 0x0009987A File Offset: 0x00097A7A
		public TriangulationDebugContext DebugContext { get; protected set; }

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x00099883 File Offset: 0x00097A83
		// (set) Token: 0x06001CDC RID: 7388 RVA: 0x0009988B File Offset: 0x00097A8B
		public TriangulationMode TriangulationMode { get; protected set; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x00099894 File Offset: 0x00097A94
		// (set) Token: 0x06001CDE RID: 7390 RVA: 0x0009989C File Offset: 0x00097A9C
		public ITriangulatable Triangulatable { get; private set; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x000998A5 File Offset: 0x00097AA5
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x000998AD File Offset: 0x00097AAD
		public int StepCount { get; private set; }

		// Token: 0x06001CE1 RID: 7393 RVA: 0x000998B8 File Offset: 0x00097AB8
		public void Done()
		{
			int stepCount = this.StepCount;
			this.StepCount = stepCount + 1;
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001CE2 RID: 7394
		public abstract TriangulationAlgorithm Algorithm { get; }

		// Token: 0x06001CE3 RID: 7395 RVA: 0x000998D5 File Offset: 0x00097AD5
		public virtual void PrepareTriangulation(ITriangulatable t)
		{
			this.Triangulatable = t;
			this.TriangulationMode = t.TriangulationMode;
			t.Prepare(this);
		}

		// Token: 0x06001CE4 RID: 7396
		public abstract TriangulationConstraint NewConstraint(TriangulationPoint a, TriangulationPoint b);

		// Token: 0x06001CE5 RID: 7397 RVA: 0x000998F1 File Offset: 0x00097AF1
		public void Update(string message)
		{
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x000998F3 File Offset: 0x00097AF3
		public virtual void Clear()
		{
			this.Points.Clear();
			if (this.DebugContext != null)
			{
				this.DebugContext.Clear();
			}
			this.StepCount = 0;
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x0009991A File Offset: 0x00097B1A
		public DTSweepDebugContext DTDebugContext
		{
			get
			{
				return this.DebugContext as DTSweepDebugContext;
			}
		}

		// Token: 0x04001740 RID: 5952
		public readonly List<DelaunayTriangle> Triangles = new List<DelaunayTriangle>();

		// Token: 0x04001741 RID: 5953
		public readonly List<TriangulationPoint> Points = new List<TriangulationPoint>(200);
	}
}
