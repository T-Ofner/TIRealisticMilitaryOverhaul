using System;
using System.Collections.Generic;
using System.Text;

namespace Poly2Tri
{
	// Token: 0x020004CD RID: 1229
	public class SplitComplexPolygonNode
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x00097FCD File Offset: 0x000961CD
		public int NumConnected
		{
			get
			{
				return this.mConnected.Count;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x00097FDA File Offset: 0x000961DA
		// (set) Token: 0x06001C6C RID: 7276 RVA: 0x00097FE2 File Offset: 0x000961E2
		public Point2D Position
		{
			get
			{
				return this.mPosition;
			}
			set
			{
				this.mPosition = value;
			}
		}

		// Token: 0x170003FB RID: 1019
		public SplitComplexPolygonNode this[int index]
		{
			get
			{
				return this.mConnected[index];
			}
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x00097FF9 File Offset: 0x000961F9
		public SplitComplexPolygonNode()
		{
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x0009800C File Offset: 0x0009620C
		public SplitComplexPolygonNode(Point2D pos)
		{
			this.mPosition = pos;
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x00098028 File Offset: 0x00096228
		public override bool Equals(object obj)
		{
			SplitComplexPolygonNode splitComplexPolygonNode = obj as SplitComplexPolygonNode;
			if (splitComplexPolygonNode == null)
			{
				return base.Equals(obj);
			}
			return this.Equals(splitComplexPolygonNode);
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x00098054 File Offset: 0x00096254
		public bool Equals(SplitComplexPolygonNode pn)
		{
			return pn != null && this.mPosition != null && pn.Position != null && this.mPosition.Equals(pn.Position);
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x0009807E File Offset: 0x0009627E
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x00098086 File Offset: 0x00096286
		public static bool operator ==(SplitComplexPolygonNode lhs, SplitComplexPolygonNode rhs)
		{
			if (lhs != null)
			{
				return lhs.Equals(rhs);
			}
			return rhs == null;
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00098099 File Offset: 0x00096299
		public static bool operator !=(SplitComplexPolygonNode lhs, SplitComplexPolygonNode rhs)
		{
			if (lhs != null)
			{
				return !lhs.Equals(rhs);
			}
			return rhs != null;
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000980B0 File Offset: 0x000962B0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append(this.mPosition.ToString());
			stringBuilder.Append(" -> ");
			for (int i = 0; i < this.NumConnected; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(this.mConnected[i].Position.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00098129 File Offset: 0x00096329
		private bool IsRighter(double sinA, double cosA, double sinB, double cosB)
		{
			if (sinA < 0.0)
			{
				return sinB > 0.0 || cosA <= cosB;
			}
			return sinB >= 0.0 && cosA > cosB;
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x00098160 File Offset: 0x00096360
		private int remainder(int x, int modulus)
		{
			int i;
			for (i = x % modulus; i < 0; i += modulus)
			{
			}
			return i;
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x0009817C File Offset: 0x0009637C
		public void AddConnection(SplitComplexPolygonNode toMe)
		{
			if (!this.mConnected.Contains(toMe) && toMe != this)
			{
				this.mConnected.Add(toMe);
			}
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000981A1 File Offset: 0x000963A1
		public void RemoveConnection(SplitComplexPolygonNode fromMe)
		{
			this.mConnected.Remove(fromMe);
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000981B0 File Offset: 0x000963B0
		private void RemoveConnectionByIndex(int index)
		{
			if (index < 0 || index >= this.mConnected.Count)
			{
				return;
			}
			this.mConnected.RemoveAt(index);
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x000981D1 File Offset: 0x000963D1
		public void ClearConnections()
		{
			this.mConnected.Clear();
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000981DE File Offset: 0x000963DE
		private bool IsConnectedTo(SplitComplexPolygonNode me)
		{
			return this.mConnected.Contains(me);
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x000981EC File Offset: 0x000963EC
		public SplitComplexPolygonNode GetRightestConnection(SplitComplexPolygonNode incoming)
		{
			if (this.NumConnected == 0)
			{
				throw new Exception("the connection graph is inconsistent");
			}
			if (this.NumConnected == 1)
			{
				return incoming;
			}
			Point2D point2D = this.mPosition - incoming.mPosition;
			double num = point2D.Magnitude();
			point2D.Normalize();
			if (num <= MathUtil.EPSILON)
			{
				throw new Exception("Length too small");
			}
			SplitComplexPolygonNode splitComplexPolygonNode = null;
			for (int i = 0; i < this.NumConnected; i++)
			{
				if (!(this.mConnected[i] == incoming))
				{
					Point2D point2D2 = this.mConnected[i].mPosition - this.mPosition;
					double num2 = point2D2.MagnitudeSquared();
					point2D2.Normalize();
					if (num2 <= MathUtil.EPSILON * MathUtil.EPSILON)
					{
						throw new Exception("Length too small");
					}
					double num3 = Point2D.Dot(point2D, point2D2);
					double num4 = Point2D.Cross(point2D, point2D2);
					if (splitComplexPolygonNode != null)
					{
						Point2D point2D3 = splitComplexPolygonNode.mPosition - this.mPosition;
						point2D3.Normalize();
						double num5 = Point2D.Dot(point2D, point2D3);
						double num6 = Point2D.Cross(point2D, point2D3);
						if (this.IsRighter(num4, num3, num6, num5))
						{
							splitComplexPolygonNode = this.mConnected[i];
						}
					}
					else
					{
						splitComplexPolygonNode = this.mConnected[i];
					}
				}
			}
			return splitComplexPolygonNode;
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x00098338 File Offset: 0x00096538
		public SplitComplexPolygonNode GetRightestConnection(Point2D incomingDir)
		{
			SplitComplexPolygonNode splitComplexPolygonNode = new SplitComplexPolygonNode(this.mPosition - incomingDir);
			return this.GetRightestConnection(splitComplexPolygonNode);
		}

		// Token: 0x04001724 RID: 5924
		private List<SplitComplexPolygonNode> mConnected = new List<SplitComplexPolygonNode>();

		// Token: 0x04001725 RID: 5925
		private Point2D mPosition;
	}
}
