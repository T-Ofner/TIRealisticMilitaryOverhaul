using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007E6 RID: 2022
	public struct CartesianState
	{
		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x0600487F RID: 18559 RVA: 0x001DBF6A File Offset: 0x001DA16A
		public Vector3d positionDisplay
		{
			get
			{
				return this.position.xzy;
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06004880 RID: 18560 RVA: 0x001DBF77 File Offset: 0x001DA177
		public Vector3d velocityDisplay
		{
			get
			{
				return this.velocity.xzy;
			}
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06004881 RID: 18561 RVA: 0x001DBF84 File Offset: 0x001DA184
		public CartesianState xzy
		{
			get
			{
				return new CartesianState(this.position.xzy, this.velocity.xzy);
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06004882 RID: 18562 RVA: 0x001DBFA1 File Offset: 0x001DA1A1
		public static CartesianState zero
		{
			get
			{
				return new CartesianState(Vector3d.zero, Vector3d.zero);
			}
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x001DBFB2 File Offset: 0x001DA1B2
		public CartesianState(Vector3d position, Vector3d velocity)
		{
			this.position = position;
			this.velocity = velocity;
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x001DBFC2 File Offset: 0x001DA1C2
		public CartesianState(CartesianState a)
		{
			this.position = a.position;
			this.velocity = a.velocity;
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x001DBFDC File Offset: 0x001DA1DC
		public static CartesianState operator +(CartesianState a, CartesianState b)
		{
			return new CartesianState(a.position + b.position, a.velocity + b.velocity);
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x001DC005 File Offset: 0x001DA205
		public static CartesianState operator -(CartesianState a, CartesianState b)
		{
			return new CartesianState(a.position - b.position, a.velocity - b.velocity);
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x001DC02E File Offset: 0x001DA22E
		public static CartesianState operator *(Quaterniond q, CartesianState a)
		{
			return new CartesianState(q * a.position, q * a.velocity);
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x001DC04D File Offset: 0x001DA24D
		public static CartesianState operator *(CartesianState a, Quaterniond q)
		{
			return q * a;
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x001DC058 File Offset: 0x001DA258
		public CartesianState ChangeReferenceFrame(TINaturalSpaceObjectState oldBarycenter, TISpaceObjectState newBarycenter, TIDateTime time)
		{
			if (oldBarycenter == newBarycenter)
			{
				return this;
			}
			return this.ToGlobal(oldBarycenter, time).ToLocal(newBarycenter, time);
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x001DC088 File Offset: 0x001DA288
		public CartesianState ToGlobal(TISpaceObjectState oldBarycenter, TIDateTime time)
		{
			if (time == null)
			{
				time = TITimeState.Now();
			}
			return (oldBarycenter.SpatialRotation * this.xzy).xzy + oldBarycenter.ToGlobalCartesianStateAtTime(time);
		}

		// Token: 0x0600488B RID: 18571 RVA: 0x001DC0CC File Offset: 0x001DA2CC
		public CartesianState ToLocal(TISpaceObjectState newBarycenter, TIDateTime time)
		{
			if (time == null)
			{
				time = TITimeState.Now();
			}
			CartesianState cartesianState = this - newBarycenter.ToGlobalCartesianStateAtTime(time);
			return (Quaterniond.Inverse(newBarycenter.SpatialRotation) * cartesianState.xzy).xzy;
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x001DC120 File Offset: 0x001DA320
		public OrbitalElementsState ToOrbitalElementsState(double mu_barycenter, DateTime? dateTime = null)
		{
			DateTime dateTime2 = TITimeState.SystemNow();
			if (dateTime != null)
			{
				dateTime2 = dateTime.Value;
			}
			Vector3d vector3d = Vector3d.Cross(this.position, this.velocity);
			Vector3d vector3d2 = Vector3d.Cross(this.velocity, vector3d) / mu_barycenter - this.position.normalized;
			double magnitude = vector3d2.magnitude;
			double num = 1.0 / (2.0 / this.position.magnitude - this.velocity.sqrMagnitude / mu_barycenter);
			double num2 = Mathd.Acos(vector3d.z / vector3d.magnitude);
			Vector3d vector3d3 = new Vector3d(-vector3d.y, vector3d.x, 0.0);
			double num3;
			double num4;
			if (vector3d3.sqrMagnitude == 0.0)
			{
				num3 = 0.0;
				num4 = Mathd.Atan2(vector3d2.y, vector3d2.x);
				if (vector3d.z < 0.0)
				{
					num4 = 6.283185307179586 - num4;
				}
			}
			else
			{
				num3 = Mathd.Acos(vector3d3.x / vector3d3.magnitude);
				if (vector3d3.y < 0.0)
				{
					num3 = 6.283185307179586 - num3;
				}
				if (magnitude == 0.0)
				{
					num4 = 0.0;
				}
				else
				{
					num4 = Mathd.Acos(Vector3d.Dot(in vector3d3, in vector3d2) / (vector3d3.magnitude * vector3d2.magnitude));
					if (vector3d2.z < 0.0)
					{
						num4 = 6.283185307179586 - num4;
					}
				}
			}
			double num7;
			if (Mathd.Approximately(magnitude, 1.0))
			{
				double num5 = num * (1.0 - magnitude * magnitude);
				double num6 = Mathd.Tan((6.283185307179586 - Mathd.Acos(Math.Round((num5 - this.position.magnitude) / (magnitude * this.position.magnitude), 5))) / 2.0);
				num7 = num6 + Mathd.Pow(num6, 3.0) / 3.0;
			}
			else if (magnitude == 0.0)
			{
				Vector3d vector3d4 = new Vector3d(Mathd.Cos(num3), Mathd.Sin(num3), 0.0);
				Vector3d vector3d5 = this.position.normalized;
				num7 = Mathd.Acos(Vector3d.Dot(in vector3d5, in vector3d4));
				vector3d5 = Vector3d.Cross(vector3d4, this.position);
				if (Vector3d.Dot(in vector3d5, in vector3d) < 0.0)
				{
					num7 = 6.283185307179586 - num7;
				}
			}
			else if (magnitude < 1.0)
			{
				double num8 = Mathd.Acos(Mathd.Clamp(Vector3d.Dot(in vector3d2, in this.position) / (magnitude * this.position.magnitude), -1.0, 1.0));
				if (Vector3d.Dot(in this.position, in this.velocity) < 0.0)
				{
					num8 = 6.283185307179586 - num8;
				}
				double num9 = 2.0 * Mathd.Atan2(Mathd.Tan(num8 / 2.0), Mathd.Sqrt((1.0 + magnitude) / (1.0 - magnitude)));
				num7 = num9 - magnitude * Mathd.Sin(num9);
			}
			else
			{
				double num10 = num * (1.0 - magnitude * magnitude);
				bool flag = Vector3d.Dot(in this.velocity, in this.position) > 0.0;
				double num11 = Mathd.Acos((num10 - this.position.magnitude) / (magnitude * this.position.magnitude));
				if (double.IsNaN(num11))
				{
					num11 = 0.0;
				}
				if (!flag)
				{
					num11 = 6.283185307179586 - num11;
				}
				double num12 = Mathd.Cos(num11);
				double num13 = Mathd.ACosh((magnitude + num12) / (1.0 + magnitude * num12));
				if (double.IsNaN(num13))
				{
					Log.Warn("Eccentric Anomaly is not a number in hyperbolic orbit", Array.Empty<object>());
				}
				num7 = magnitude * Mathd.Sinh(num13) - num13;
				if (flag ^ (num7 > 0.0))
				{
					num7 = -num7;
				}
			}
			return new OrbitalElementsState(num3, num4, num2, num, magnitude, num7, dateTime2);
		}

		// Token: 0x04002A47 RID: 10823
		public Vector3d position;

		// Token: 0x04002A48 RID: 10824
		public Vector3d velocity;
	}
}
