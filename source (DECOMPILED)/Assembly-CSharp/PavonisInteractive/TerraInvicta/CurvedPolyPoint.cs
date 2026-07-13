using System;
using Poly2Tri;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000554 RID: 1364
	[Serializable]
	public struct CurvedPolyPoint
	{
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x000BF8CC File Offset: 0x000BDACC
		// (set) Token: 0x0600240E RID: 9230 RVA: 0x000BF8D9 File Offset: 0x000BDAD9
		public float x
		{
			get
			{
				return this.anchor.x;
			}
			set
			{
				this.anchor.x = value;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x000BF8E7 File Offset: 0x000BDAE7
		// (set) Token: 0x06002410 RID: 9232 RVA: 0x000BF8F4 File Offset: 0x000BDAF4
		public float y
		{
			get
			{
				return this.anchor.y;
			}
			set
			{
				this.anchor.y = value;
			}
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x000BF902 File Offset: 0x000BDB02
		public CurvedPolyPoint(Vector2 val)
		{
			this.bezier = false;
			this.anchor = new Vector2(val.x, val.y);
			this.bezier1 = Vector2.zero;
			this.bezier2 = Vector2.zero;
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000BF938 File Offset: 0x000BDB38
		public CurvedPolyPoint(float x, float y)
		{
			this.bezier = false;
			this.anchor = new Vector2(x, y);
			this.bezier1 = Vector2.zero;
			this.bezier2 = Vector2.zero;
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x000BF964 File Offset: 0x000BDB64
		public CurvedPolyPoint(float x, float y, float b1x, float b1y, float b2x, float b2y)
		{
			this.bezier = true;
			this.anchor = new Vector2(x, y);
			this.bezier1 = new Vector2(b1x, b1y);
			this.bezier2 = new Vector2(b2x, b2y);
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x000BF997 File Offset: 0x000BDB97
		public CurvedPolyPoint(double x, double y, double b1x, double b1y, double b2x, double b2y)
		{
			this.bezier = true;
			this.anchor = new Vector2((float)x, (float)y);
			this.bezier1 = new Vector2((float)b1x, (float)b1y);
			this.bezier2 = new Vector2((float)b2x, (float)b2y);
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x000BF9D0 File Offset: 0x000BDBD0
		public CurvedPolyPoint(Vector6d val)
		{
			this.bezier = true;
			this.bezier1 = new Vector2((float)val.v[0], (float)val.v[1]);
			this.bezier2 = new Vector2((float)val.v[2], (float)val.v[3]);
			this.anchor = new Vector2((float)val.v[4], (float)val.v[5]);
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x000BFA3C File Offset: 0x000BDC3C
		public CurvedPolyPoint NormalizeToRadial(float width, float height)
		{
			this.anchor.x = this.ScaleWidth(this.anchor.x, width);
			this.anchor.y = this.ScaleHeight(this.anchor.y, height);
			if (this.bezier)
			{
				this.bezier1.x = this.ScaleWidth(this.bezier1.x, width);
				this.bezier1.y = this.ScaleHeight(this.bezier1.y, height);
				this.bezier2.x = this.ScaleWidth(this.bezier2.x, width);
				this.bezier2.y = this.ScaleHeight(this.bezier2.y, height);
			}
			return this;
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x000BFB08 File Offset: 0x000BDD08
		public CurvedPolyPoint Scale(float xScale, float yScale, float zScale = 1f)
		{
			if (this.bezier)
			{
				return new CurvedPolyPoint(xScale * this.anchor.x, -yScale * this.anchor.y, xScale * this.bezier1.x, -yScale * this.bezier1.y, xScale * this.bezier2.x, -yScale * this.bezier2.y);
			}
			return new CurvedPolyPoint(xScale * this.x, -yScale * this.y);
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x000BFB8A File Offset: 0x000BDD8A
		private float ScaleWidth(float x, float width)
		{
			return 6.2831855f * (x / width - 0.5f);
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x000BFB9B File Offset: 0x000BDD9B
		private float ScaleHeight(float y, float height)
		{
			return 3.1415927f * (y / height - 0.5f);
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x000BFBAC File Offset: 0x000BDDAC
		public static explicit operator Vector2(CurvedPolyPoint p)
		{
			return new Vector2(p.anchor.x, p.anchor.x);
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x000BFBC9 File Offset: 0x000BDDC9
		public static explicit operator PolygonPoint(CurvedPolyPoint p)
		{
			return new PolygonPoint((double)p.anchor.x, (double)p.anchor.x);
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x000BFBE8 File Offset: 0x000BDDE8
		public static bool operator ==(CurvedPolyPoint lhs, CurvedPolyPoint rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x000BFBFD File Offset: 0x000BDDFD
		public static bool operator !=(CurvedPolyPoint lhs, CurvedPolyPoint rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x000BFC18 File Offset: 0x000BDE18
		public override bool Equals(object other)
		{
			if (other is CurvedPolyPoint)
			{
				CurvedPolyPoint curvedPolyPoint = (CurvedPolyPoint)other;
				return this.bezier.Equals(curvedPolyPoint.bezier) && this.anchor.Equals(curvedPolyPoint.anchor) && (!this.bezier || (this.bezier1.Equals(curvedPolyPoint.bezier1) && this.bezier2.Equals(curvedPolyPoint.bezier2)));
			}
			return false;
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000BFC94 File Offset: 0x000BDE94
		public override int GetHashCode()
		{
			int num = this.anchor.GetHashCode();
			if (this.bezier)
			{
				num += (this.bezier1.GetHashCode() << 2) ^ (this.bezier1.GetHashCode() >> 2);
			}
			return num;
		}

		// Token: 0x04001AE0 RID: 6880
		[SerializeField]
		public bool bezier;

		// Token: 0x04001AE1 RID: 6881
		[SerializeField]
		public Vector2 anchor;

		// Token: 0x04001AE2 RID: 6882
		[SerializeField]
		public Vector2 bezier1;

		// Token: 0x04001AE3 RID: 6883
		[SerializeField]
		public Vector2 bezier2;
	}
}
