using System;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004DA RID: 1242
	public class PointGenerator
	{
		// Token: 0x06001D08 RID: 7432 RVA: 0x00099C94 File Offset: 0x00097E94
		public static List<TriangulationPoint> UniformDistribution(int n, double scale)
		{
			List<TriangulationPoint> list = new List<TriangulationPoint>();
			for (int i = 0; i < n; i++)
			{
				list.Add(new TriangulationPoint(scale * (0.5 - PointGenerator.RNG.NextDouble()), scale * (0.5 - PointGenerator.RNG.NextDouble())));
			}
			return list;
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x00099CEC File Offset: 0x00097EEC
		public static List<TriangulationPoint> UniformGrid(int n, double scale)
		{
			double num = scale / (double)n;
			double num2 = 0.5 * scale;
			List<TriangulationPoint> list = new List<TriangulationPoint>();
			for (int i = 0; i < n + 1; i++)
			{
				double num3 = num2 - (double)i * num;
				for (int j = 0; j < n + 1; j++)
				{
					list.Add(new TriangulationPoint(num3, num2 - (double)j * num));
				}
			}
			return list;
		}

		// Token: 0x0400174F RID: 5967
		private static readonly Random RNG = new Random();
	}
}
