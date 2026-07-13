using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005AA RID: 1450
	public static class RungeKutta4
	{
		// Token: 0x06002757 RID: 10071 RVA: 0x000D7420 File Offset: 0x000D5620
		public static Matrix rk4(double t, Matrix x, Matrix u, double mu, double dt, RungeKutta4.VectorRkDelegate f)
		{
			double num = 0.5 * dt;
			Matrix matrix = f(t, x, u, mu);
			Matrix matrix2 = f(t + num, x + matrix * num, u, mu);
			Matrix matrix3 = f(t + num, x + matrix2 * num, u, mu);
			Matrix matrix4 = f(t + dt, x + matrix3 * dt, u, mu);
			return x + (matrix + matrix2 * 2.0 + matrix3 * 2.0 + matrix4) * (dt * RungeKutta4.sixth);
		}

		// Token: 0x04001CF3 RID: 7411
		private static double sixth = 0.16666666666666666;

		// Token: 0x02000CFB RID: 3323
		// (Invoke) Token: 0x06006E49 RID: 28233
		public delegate Matrix VectorRkDelegate(double t, Matrix x, Matrix u, double mu);
	}
}
