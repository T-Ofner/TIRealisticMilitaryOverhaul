using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001AD RID: 429
	[Il2CppEagerStaticClassConstruction]
	[NativeClass("Vector2f")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	public struct Vector2 : IEquatable<Vector2>, IFormattable
	{
		// Token: 0x170003E2 RID: 994
		public float this[int index]
		{
			get
			{
				float num;
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException("Invalid Vector2 index!");
					}
					num = this.y;
				}
				else
				{
					num = this.x;
				}
				return num;
			}
			set
			{
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException("Invalid Vector2 index!");
					}
					this.y = value;
				}
				else
				{
					this.x = value;
				}
			}
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0001E3EA File Offset: 0x0001C5EA
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector2(float x, float y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0001E3EA File Offset: 0x0001C5EA
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Set(float newX, float newY)
		{
			this.x = newX;
			this.y = newY;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0001E3FC File Offset: 0x0001C5FC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
		{
			t = Mathf.Clamp01(t);
			return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x0001E448 File Offset: 0x0001C648
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t)
		{
			return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x0001E48C File Offset: 0x0001C68C
		public static Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDistanceDelta)
		{
			float num = target.x - current.x;
			float num2 = target.y - current.y;
			float num3 = num * num + num2 * num2;
			bool flag = num3 == 0f || (maxDistanceDelta >= 0f && num3 <= maxDistanceDelta * maxDistanceDelta);
			Vector2 vector;
			if (flag)
			{
				vector = target;
			}
			else
			{
				float num4 = (float)Math.Sqrt((double)num3);
				vector = new Vector2(current.x + num / num4 * maxDistanceDelta, current.y + num2 / num4 * maxDistanceDelta);
			}
			return vector;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x0001E514 File Offset: 0x0001C714
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 Scale(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x * b.x, a.y * b.y);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x0001E545 File Offset: 0x0001C745
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Scale(Vector2 scale)
		{
			this.x *= scale.x;
			this.y *= scale.y;
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x0001E570 File Offset: 0x0001C770
		public void Normalize()
		{
			float magnitude = this.magnitude;
			bool flag = magnitude > 1E-05f;
			if (flag)
			{
				this /= magnitude;
			}
			else
			{
				this = Vector2.zero;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x0001E5B0 File Offset: 0x0001C7B0
		public Vector2 normalized
		{
			get
			{
				Vector2 vector = new Vector2(this.x, this.y);
				vector.Normalize();
				return vector;
			}
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x0001E5E0 File Offset: 0x0001C7E0
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x0001E604 File Offset: 0x0001C804
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x0001E628 File Offset: 0x0001C828
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F1";
			}
			return UnityString.Format("({0}, {1})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider)
			});
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x0001E67C File Offset: 0x0001C87C
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ (this.y.GetHashCode() << 2);
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x0001E6A8 File Offset: 0x0001C8A8
		public override bool Equals(object other)
		{
			bool flag = !(other is Vector2);
			return !flag && this.Equals((Vector2)other);
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x0001E6DC File Offset: 0x0001C8DC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Vector2 other)
		{
			return this.x == other.x && this.y == other.y;
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x0001E710 File Offset: 0x0001C910
		public static Vector2 Reflect(Vector2 inDirection, Vector2 inNormal)
		{
			float num = -2f * Vector2.Dot(inNormal, inDirection);
			return new Vector2(num * inNormal.x + inDirection.x, num * inNormal.y + inDirection.y);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x0001E754 File Offset: 0x0001C954
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 Perpendicular(Vector2 inDirection)
		{
			return new Vector2(-inDirection.y, inDirection.x);
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x0001E778 File Offset: 0x0001C978
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Dot(Vector2 lhs, Vector2 rhs)
		{
			return lhs.x * rhs.x + lhs.y * rhs.y;
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x0001E7A8 File Offset: 0x0001C9A8
		public float magnitude
		{
			get
			{
				return (float)Math.Sqrt((double)(this.x * this.x + this.y * this.y));
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x0001E7DC File Offset: 0x0001C9DC
		public float sqrMagnitude
		{
			get
			{
				return this.x * this.x + this.y * this.y;
			}
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x0001E80C File Offset: 0x0001CA0C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Angle(Vector2 from, Vector2 to)
		{
			float num = (float)Math.Sqrt((double)(from.sqrMagnitude * to.sqrMagnitude));
			bool flag = num < 1E-15f;
			float num2;
			if (flag)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = Mathf.Clamp(Vector2.Dot(from, to) / num, -1f, 1f);
				num2 = (float)Math.Acos((double)num3) * 57.29578f;
			}
			return num2;
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0001E870 File Offset: 0x0001CA70
		public static float SignedAngle(Vector2 from, Vector2 to)
		{
			float num = Vector2.Angle(from, to);
			float num2 = Mathf.Sign(from.x * to.y - from.y * to.x);
			return num * num2;
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0001E8B0 File Offset: 0x0001CAB0
		public static float Distance(Vector2 a, Vector2 b)
		{
			float num = a.x - b.x;
			float num2 = a.y - b.y;
			return (float)Math.Sqrt((double)(num * num + num2 * num2));
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0001E8EC File Offset: 0x0001CAEC
		public static Vector2 ClampMagnitude(Vector2 vector, float maxLength)
		{
			float sqrMagnitude = vector.sqrMagnitude;
			bool flag = sqrMagnitude > maxLength * maxLength;
			Vector2 vector2;
			if (flag)
			{
				float num = (float)Math.Sqrt((double)sqrMagnitude);
				float num2 = vector.x / num;
				float num3 = vector.y / num;
				vector2 = new Vector2(num2 * maxLength, num3 * maxLength);
			}
			else
			{
				vector2 = vector;
			}
			return vector2;
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0001E940 File Offset: 0x0001CB40
		public static float SqrMagnitude(Vector2 a)
		{
			return a.x * a.x + a.y * a.y;
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0001E970 File Offset: 0x0001CB70
		public float SqrMagnitude()
		{
			return this.x * this.x + this.y * this.y;
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0001E9A0 File Offset: 0x0001CBA0
		public static Vector2 Min(Vector2 lhs, Vector2 rhs)
		{
			return new Vector2(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y));
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0001E9DC File Offset: 0x0001CBDC
		public static Vector2 Max(Vector2 lhs, Vector2 rhs)
		{
			return new Vector2(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y));
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0001EA18 File Offset: 0x0001CC18
		[ExcludeFromDocs]
		public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed)
		{
			float deltaTime = Time.deltaTime;
			return Vector2.SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, deltaTime);
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x0001EA3C File Offset: 0x0001CC3C
		[ExcludeFromDocs]
		public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime)
		{
			float deltaTime = Time.deltaTime;
			float positiveInfinity = float.PositiveInfinity;
			return Vector2.SmoothDamp(current, target, ref currentVelocity, smoothTime, positiveInfinity, deltaTime);
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x0001EA68 File Offset: 0x0001CC68
		public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, [DefaultValue("Mathf.Infinity")] float maxSpeed, [DefaultValue("Time.deltaTime")] float deltaTime)
		{
			smoothTime = Mathf.Max(0.0001f, smoothTime);
			float num = 2f / smoothTime;
			float num2 = num * deltaTime;
			float num3 = 1f / (1f + num2 + 0.48f * num2 * num2 + 0.235f * num2 * num2 * num2);
			float num4 = current.x - target.x;
			float num5 = current.y - target.y;
			Vector2 vector = target;
			float num6 = maxSpeed * smoothTime;
			float num7 = num6 * num6;
			float num8 = num4 * num4 + num5 * num5;
			bool flag = num8 > num7;
			if (flag)
			{
				float num9 = (float)Math.Sqrt((double)num8);
				num4 = num4 / num9 * num6;
				num5 = num5 / num9 * num6;
			}
			target.x = current.x - num4;
			target.y = current.y - num5;
			float num10 = (currentVelocity.x + num * num4) * deltaTime;
			float num11 = (currentVelocity.y + num * num5) * deltaTime;
			currentVelocity.x = (currentVelocity.x - num * num10) * num3;
			currentVelocity.y = (currentVelocity.y - num * num11) * num3;
			float num12 = target.x + (num4 + num10) * num3;
			float num13 = target.y + (num5 + num11) * num3;
			float num14 = vector.x - current.x;
			float num15 = vector.y - current.y;
			float num16 = num12 - vector.x;
			float num17 = num13 - vector.y;
			bool flag2 = num14 * num16 + num15 * num17 > 0f;
			if (flag2)
			{
				num12 = vector.x;
				num13 = vector.y;
				currentVelocity.x = (num12 - vector.x) / deltaTime;
				currentVelocity.y = (num13 - vector.y) / deltaTime;
			}
			return new Vector2(num12, num13);
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0001EC34 File Offset: 0x0001CE34
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator +(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x + b.x, a.y + b.y);
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0001EC68 File Offset: 0x0001CE68
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator -(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x - b.x, a.y - b.y);
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0001EC9C File Offset: 0x0001CE9C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator *(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x * b.x, a.y * b.y);
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0001ECD0 File Offset: 0x0001CED0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator /(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x / b.x, a.y / b.y);
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0001ED04 File Offset: 0x0001CF04
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator -(Vector2 a)
		{
			return new Vector2(-a.x, -a.y);
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0001ED2C File Offset: 0x0001CF2C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator *(Vector2 a, float d)
		{
			return new Vector2(a.x * d, a.y * d);
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0001ED54 File Offset: 0x0001CF54
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator *(float d, Vector2 a)
		{
			return new Vector2(a.x * d, a.y * d);
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x0001ED7C File Offset: 0x0001CF7C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator /(Vector2 a, float d)
		{
			return new Vector2(a.x / d, a.y / d);
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0001EDA4 File Offset: 0x0001CFA4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(Vector2 lhs, Vector2 rhs)
		{
			float num = lhs.x - rhs.x;
			float num2 = lhs.y - rhs.y;
			return num * num + num2 * num2 < 9.9999994E-11f;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0001EDE0 File Offset: 0x0001CFE0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(Vector2 lhs, Vector2 rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator Vector2(Vector3 v)
		{
			return new Vector2(v.x, v.y);
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0001EE20 File Offset: 0x0001D020
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator Vector3(Vector2 v)
		{
			return new Vector3(v.x, v.y, 0f);
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001373 RID: 4979 RVA: 0x0001EE48 File Offset: 0x0001D048
		public static Vector2 zero
		{
			get
			{
				return Vector2.zeroVector;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x0001EE60 File Offset: 0x0001D060
		public static Vector2 one
		{
			get
			{
				return Vector2.oneVector;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06001375 RID: 4981 RVA: 0x0001EE78 File Offset: 0x0001D078
		public static Vector2 up
		{
			get
			{
				return Vector2.upVector;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001376 RID: 4982 RVA: 0x0001EE90 File Offset: 0x0001D090
		public static Vector2 down
		{
			get
			{
				return Vector2.downVector;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x0001EEA8 File Offset: 0x0001D0A8
		public static Vector2 left
		{
			get
			{
				return Vector2.leftVector;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x0001EEC0 File Offset: 0x0001D0C0
		public static Vector2 right
		{
			get
			{
				return Vector2.rightVector;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x0001EED8 File Offset: 0x0001D0D8
		public static Vector2 positiveInfinity
		{
			get
			{
				return Vector2.positiveInfinityVector;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x0001EEF0 File Offset: 0x0001D0F0
		public static Vector2 negativeInfinity
		{
			get
			{
				return Vector2.negativeInfinityVector;
			}
		}

		// Token: 0x040006F3 RID: 1779
		public float x;

		// Token: 0x040006F4 RID: 1780
		public float y;

		// Token: 0x040006F5 RID: 1781
		private static readonly Vector2 zeroVector = new Vector2(0f, 0f);

		// Token: 0x040006F6 RID: 1782
		private static readonly Vector2 oneVector = new Vector2(1f, 1f);

		// Token: 0x040006F7 RID: 1783
		private static readonly Vector2 upVector = new Vector2(0f, 1f);

		// Token: 0x040006F8 RID: 1784
		private static readonly Vector2 downVector = new Vector2(0f, -1f);

		// Token: 0x040006F9 RID: 1785
		private static readonly Vector2 leftVector = new Vector2(-1f, 0f);

		// Token: 0x040006FA RID: 1786
		private static readonly Vector2 rightVector = new Vector2(1f, 0f);

		// Token: 0x040006FB RID: 1787
		private static readonly Vector2 positiveInfinityVector = new Vector2(float.PositiveInfinity, float.PositiveInfinity);

		// Token: 0x040006FC RID: 1788
		private static readonly Vector2 negativeInfinityVector = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

		// Token: 0x040006FD RID: 1789
		public const float kEpsilon = 1E-05f;

		// Token: 0x040006FE RID: 1790
		public const float kEpsilonNormalSqrt = 1E-15f;
	}
}
