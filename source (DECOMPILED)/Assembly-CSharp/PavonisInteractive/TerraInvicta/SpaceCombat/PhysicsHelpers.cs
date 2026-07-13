using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009DA RID: 2522
	public static class PhysicsHelpers
	{
		// Token: 0x06005F2D RID: 24365 RVA: 0x002C9189 File Offset: 0x002C7389
		public static Vector3 DisplacementFromAccelerationAndTime(Vector3 heading, float a, float t)
		{
			return heading * PhysicsHelpers.DisplacementFromAccelerationAndTime(a, t);
		}

		// Token: 0x06005F2E RID: 24366 RVA: 0x002C9198 File Offset: 0x002C7398
		public static float DisplacementFromVelocityAccelerationAndTime(float v, float a, float t)
		{
			return PhysicsHelpers.DisplacementFromVelocityAndTime(v, t) + PhysicsHelpers.DisplacementFromAccelerationAndTime(a, t);
		}

		// Token: 0x06005F2F RID: 24367 RVA: 0x002C91A9 File Offset: 0x002C73A9
		public static float DisplacementFromAccelerationAndTime(float a, float t)
		{
			return 0.5f * a * t * t;
		}

		// Token: 0x06005F30 RID: 24368 RVA: 0x002C91B6 File Offset: 0x002C73B6
		public static float TimeFromDisplacementAndAcceleration(float d, float a)
		{
			return (float)Math.Sqrt((double)PhysicsHelpers.TimeSquaredFromDisplacementAndAcceleration(d, a));
		}

		// Token: 0x06005F31 RID: 24369 RVA: 0x002C91C6 File Offset: 0x002C73C6
		public static float TimeSquaredFromDisplacementAndAcceleration(float d, float a)
		{
			if (a == 0f)
			{
				return float.PositiveInfinity;
			}
			return 2f * d / a;
		}

		// Token: 0x06005F32 RID: 24370 RVA: 0x002C91DF File Offset: 0x002C73DF
		public static float AccelerationFromDisplacementAndTime(float d, float t)
		{
			if (t <= 0f)
			{
				return float.PositiveInfinity;
			}
			return 2f * d / (t * t);
		}

		// Token: 0x06005F33 RID: 24371 RVA: 0x002C91FA File Offset: 0x002C73FA
		public static float AccelerationFromDisplacementTimeAndBurnDuration(float d, float t, float b)
		{
			if (b <= 0f)
			{
				return float.PositiveInfinity;
			}
			return -d / (b * (0.5f * b - t));
		}

		// Token: 0x06005F34 RID: 24372 RVA: 0x002C9218 File Offset: 0x002C7418
		public static float DisplacementFromVelocityAndTime(float v, float t)
		{
			return v * t;
		}

		// Token: 0x06005F35 RID: 24373 RVA: 0x002C921D File Offset: 0x002C741D
		public static Vector3 DisplacementFromVelocityAndTime(Vector3 v, float t)
		{
			return v * t;
		}

		// Token: 0x06005F36 RID: 24374 RVA: 0x002C9226 File Offset: 0x002C7426
		public static Vector3 PositionFromVelocityAndTime(Vector3 pos, Vector3 v, float t)
		{
			return pos + PhysicsHelpers.DisplacementFromVelocityAndTime(v, t);
		}

		// Token: 0x06005F37 RID: 24375 RVA: 0x002C9235 File Offset: 0x002C7435
		public static Vector3 VelocityFromAccelerationAndTime(Vector3 heading, float a, float t)
		{
			return heading * PhysicsHelpers.VelocityFromAccelerationAndTime(a, t);
		}

		// Token: 0x06005F38 RID: 24376 RVA: 0x002C9244 File Offset: 0x002C7444
		public static float VelocityFromAccelerationAndTime(float a, float t)
		{
			return a * t;
		}

		// Token: 0x06005F39 RID: 24377 RVA: 0x002C9249 File Offset: 0x002C7449
		public static float RadianAngleBetweenQuaternions(Quaternion q1, Quaternion q2)
		{
			return Quaternion.Angle(q1, q2) * 0.017453292f;
		}

		// Token: 0x06005F3A RID: 24378 RVA: 0x002C9258 File Offset: 0x002C7458
		public static float RadianAngleBetweenVectors(Vector3 v1, Vector3 v2)
		{
			return Vector3.Angle(v1, v2) * 0.017453292f;
		}

		// Token: 0x06005F3B RID: 24379 RVA: 0x002C9267 File Offset: 0x002C7467
		public static Vector3 RotateVectorAroundAxis(Vector3 v, Vector3 a, float d)
		{
			return Quaternion.AngleAxis(d, a) * v;
		}
	}
}
