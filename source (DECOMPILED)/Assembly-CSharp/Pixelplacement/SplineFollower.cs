using System;
using UnityEngine;

namespace Pixelplacement
{
	// Token: 0x02000514 RID: 1300
	[Serializable]
	public class SplineFollower
	{
		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06002014 RID: 8212 RVA: 0x000A6ECD File Offset: 0x000A50CD
		public bool WasMoved
		{
			get
			{
				if (this.percentage != this._previousPercentage || this.faceDirection != this._previousFaceDirection)
				{
					this._previousPercentage = this.percentage;
					this._previousFaceDirection = this.faceDirection;
					return true;
				}
				return false;
			}
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x000A6F08 File Offset: 0x000A5108
		public void UpdateOrientation(Spline spline)
		{
			if (this.target == null)
			{
				return;
			}
			if (!spline.loop)
			{
				this.percentage = Mathf.Clamp01(this.percentage);
			}
			if (this.faceDirection)
			{
				if (spline.direction == SplineDirection.Forward)
				{
					this.target.LookAt(this.target.position + spline.GetDirection(this.percentage, true));
				}
				else
				{
					this.target.LookAt(this.target.position - spline.GetDirection(this.percentage, true));
				}
			}
			this.target.position = spline.GetPosition(this.percentage, true);
		}

		// Token: 0x0400188B RID: 6283
		public Transform target;

		// Token: 0x0400188C RID: 6284
		public float percentage = -1f;

		// Token: 0x0400188D RID: 6285
		public bool faceDirection;

		// Token: 0x0400188E RID: 6286
		private float _previousPercentage;

		// Token: 0x0400188F RID: 6287
		private bool _previousFaceDirection;

		// Token: 0x04001890 RID: 6288
		private bool _detached;
	}
}
