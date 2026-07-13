using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020001C8 RID: 456
	[NativeHeader("Runtime/Export/Random/Random.bindings.h")]
	public static class Random
	{
		// Token: 0x06001466 RID: 5222
		[StaticAccessor("GetScriptingRand()", StaticAccessorType.Dot)]
		[NativeMethod("SetSeed")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void InitState(int seed);

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x00021224 File Offset: 0x0001F424
		// (set) Token: 0x06001468 RID: 5224 RVA: 0x00021239 File Offset: 0x0001F439
		[StaticAccessor("GetScriptingRand()", StaticAccessorType.Dot)]
		public static Random.State state
		{
			get
			{
				Random.State state;
				Random.get_state_Injected(out state);
				return state;
			}
			set
			{
				Random.set_state_Injected(ref value);
			}
		}

		// Token: 0x06001469 RID: 5225
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float Range(float minInclusive, float maxInclusive);

		// Token: 0x0600146A RID: 5226 RVA: 0x00021244 File Offset: 0x0001F444
		public static int Range(int minInclusive, int maxExclusive)
		{
			return Random.RandomRangeInt(minInclusive, maxExclusive);
		}

		// Token: 0x0600146B RID: 5227
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int RandomRangeInt(int minInclusive, int maxExclusive);

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x0600146C RID: 5228
		public static extern float value
		{
			[FreeFunction]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x00021260 File Offset: 0x0001F460
		public static Vector3 insideUnitSphere
		{
			[FreeFunction]
			get
			{
				Vector3 vector;
				Random.get_insideUnitSphere_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x0600146E RID: 5230
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetRandomUnitCircle(out Vector2 output);

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x00021278 File Offset: 0x0001F478
		public static Vector2 insideUnitCircle
		{
			get
			{
				Vector2 vector;
				Random.GetRandomUnitCircle(out vector);
				return vector;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x00021294 File Offset: 0x0001F494
		public static Vector3 onUnitSphere
		{
			[FreeFunction]
			get
			{
				Vector3 vector;
				Random.get_onUnitSphere_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x000212AC File Offset: 0x0001F4AC
		public static Quaternion rotation
		{
			[FreeFunction]
			get
			{
				Quaternion quaternion;
				Random.get_rotation_Injected(out quaternion);
				return quaternion;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x000212C4 File Offset: 0x0001F4C4
		public static Quaternion rotationUniform
		{
			[FreeFunction]
			get
			{
				Quaternion quaternion;
				Random.get_rotationUniform_Injected(out quaternion);
				return quaternion;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001473 RID: 5235
		// (set) Token: 0x06001474 RID: 5236
		[Obsolete("Deprecated. Use InitState() function or Random.state property instead.")]
		[StaticAccessor("GetScriptingRand()", StaticAccessorType.Dot)]
		public static extern int seed
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x000212DC File Offset: 0x0001F4DC
		[Obsolete("Use Random.Range instead")]
		public static float RandomRange(float min, float max)
		{
			return Random.Range(min, max);
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x000212F8 File Offset: 0x0001F4F8
		[Obsolete("Use Random.Range instead")]
		public static int RandomRange(int min, int max)
		{
			return Random.Range(min, max);
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x00021314 File Offset: 0x0001F514
		public static Color ColorHSV()
		{
			return Random.ColorHSV(0f, 1f, 0f, 1f, 0f, 1f, 1f, 1f);
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x00021354 File Offset: 0x0001F554
		public static Color ColorHSV(float hueMin, float hueMax)
		{
			return Random.ColorHSV(hueMin, hueMax, 0f, 1f, 0f, 1f, 1f, 1f);
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0002138C File Offset: 0x0001F58C
		public static Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax)
		{
			return Random.ColorHSV(hueMin, hueMax, saturationMin, saturationMax, 0f, 1f, 1f, 1f);
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x000213BC File Offset: 0x0001F5BC
		public static Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax, float valueMin, float valueMax)
		{
			return Random.ColorHSV(hueMin, hueMax, saturationMin, saturationMax, valueMin, valueMax, 1f, 1f);
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x000213E8 File Offset: 0x0001F5E8
		public static Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax, float valueMin, float valueMax, float alphaMin, float alphaMax)
		{
			float num = Mathf.Lerp(hueMin, hueMax, Random.value);
			float num2 = Mathf.Lerp(saturationMin, saturationMax, Random.value);
			float num3 = Mathf.Lerp(valueMin, valueMax, Random.value);
			Color color = Color.HSVToRGB(num, num2, num3, true);
			color.a = Mathf.Lerp(alphaMin, alphaMax, Random.value);
			return color;
		}

		// Token: 0x0600147C RID: 5244
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_state_Injected(out Random.State ret);

		// Token: 0x0600147D RID: 5245
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void set_state_Injected(ref Random.State value);

		// Token: 0x0600147E RID: 5246
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_insideUnitSphere_Injected(out Vector3 ret);

		// Token: 0x0600147F RID: 5247
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_onUnitSphere_Injected(out Vector3 ret);

		// Token: 0x06001480 RID: 5248
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_rotation_Injected(out Quaternion ret);

		// Token: 0x06001481 RID: 5249
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_rotationUniform_Injected(out Quaternion ret);

		// Token: 0x020001C9 RID: 457
		[Serializable]
		public struct State
		{
			// Token: 0x04000737 RID: 1847
			[SerializeField]
			private int s0;

			// Token: 0x04000738 RID: 1848
			[SerializeField]
			private int s1;

			// Token: 0x04000739 RID: 1849
			[SerializeField]
			private int s2;

			// Token: 0x0400073A RID: 1850
			[SerializeField]
			private int s3;
		}
	}
}
