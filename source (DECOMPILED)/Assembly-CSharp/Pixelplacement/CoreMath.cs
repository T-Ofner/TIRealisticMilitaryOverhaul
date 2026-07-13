using System;
using UnityEngine;

namespace Pixelplacement
{
	// Token: 0x02000518 RID: 1304
	public static class CoreMath
	{
		// Token: 0x06002025 RID: 8229 RVA: 0x000A72B1 File Offset: 0x000A54B1
		public static float LinearInterpolate(float from, float to, float percentage)
		{
			return (to - from) * percentage + from;
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000A72BA File Offset: 0x000A54BA
		public static Vector2 LinearInterpolate(Vector2 from, Vector2 to, float percentage)
		{
			return new Vector2(CoreMath.LinearInterpolate(from.x, to.x, percentage), CoreMath.LinearInterpolate(from.y, to.y, percentage));
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x000A72E5 File Offset: 0x000A54E5
		public static Vector3 LinearInterpolate(Vector3 from, Vector3 to, float percentage)
		{
			return new Vector3(CoreMath.LinearInterpolate(from.x, to.x, percentage), CoreMath.LinearInterpolate(from.y, to.y, percentage), CoreMath.LinearInterpolate(from.z, to.z, percentage));
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000A7324 File Offset: 0x000A5524
		public static Vector4 LinearInterpolate(Vector4 from, Vector4 to, float percentage)
		{
			return new Vector4(CoreMath.LinearInterpolate(from.x, to.x, percentage), CoreMath.LinearInterpolate(from.y, to.y, percentage), CoreMath.LinearInterpolate(from.z, to.z, percentage), CoreMath.LinearInterpolate(from.w, to.w, percentage));
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x000A7380 File Offset: 0x000A5580
		public static Rect LinearInterpolate(Rect from, Rect to, float percentage)
		{
			return new Rect(CoreMath.LinearInterpolate(from.x, to.x, percentage), CoreMath.LinearInterpolate(from.y, to.y, percentage), CoreMath.LinearInterpolate(from.width, to.width, percentage), CoreMath.LinearInterpolate(from.height, to.height, percentage));
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x000A73E4 File Offset: 0x000A55E4
		public static Color LinearInterpolate(Color from, Color to, float percentage)
		{
			return new Color(CoreMath.LinearInterpolate(from.r, to.r, percentage), CoreMath.LinearInterpolate(from.g, to.g, percentage), CoreMath.LinearInterpolate(from.b, to.b, percentage), CoreMath.LinearInterpolate(from.a, to.a, percentage));
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x000A7440 File Offset: 0x000A5640
		public static float EvaluateCurve(AnimationCurve curve, float percentage)
		{
			return curve.Evaluate(curve[curve.length - 1].time * percentage);
		}
	}
}
