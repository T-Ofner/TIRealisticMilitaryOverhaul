using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Bindings;

namespace Unity.Rendering.HybridV2
{
	// Token: 0x02000064 RID: 100
	public class HybridV2ShaderReflection
	{
		// Token: 0x06000180 RID: 384
		[FreeFunction("ShaderScripting::GetDOTSInstancingCbuffersPointer")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetDOTSInstancingCbuffersPointer([NotNull("ArgumentNullException")] Shader shader, ref int cbufferCount);

		// Token: 0x06000181 RID: 385
		[FreeFunction("ShaderScripting::GetDOTSInstancingPropertiesPointer")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetDOTSInstancingPropertiesPointer([NotNull("ArgumentNullException")] Shader shader, ref int propertyCount);

		// Token: 0x06000182 RID: 386
		[FreeFunction("Shader::GetDOTSReflectionVersionNumber")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern uint GetDOTSReflectionVersionNumber();

		// Token: 0x06000183 RID: 387 RVA: 0x00003788 File Offset: 0x00001988
		public unsafe static NativeArray<DOTSInstancingCbuffer> GetDOTSInstancingCbuffers(Shader shader)
		{
			bool flag = shader == null;
			NativeArray<DOTSInstancingCbuffer> nativeArray;
			if (flag)
			{
				nativeArray = default(NativeArray<DOTSInstancingCbuffer>);
			}
			else
			{
				int num = 0;
				IntPtr dotsinstancingCbuffersPointer = HybridV2ShaderReflection.GetDOTSInstancingCbuffersPointer(shader, ref num);
				bool flag2 = dotsinstancingCbuffersPointer == IntPtr.Zero;
				if (flag2)
				{
					nativeArray = default(NativeArray<DOTSInstancingCbuffer>);
				}
				else
				{
					NativeArray<DOTSInstancingCbuffer> nativeArray2 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<DOTSInstancingCbuffer>((void*)dotsinstancingCbuffersPointer, num, Allocator.Temp);
					nativeArray = nativeArray2;
				}
			}
			return nativeArray;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000037F0 File Offset: 0x000019F0
		public unsafe static NativeArray<DOTSInstancingProperty> GetDOTSInstancingProperties(Shader shader)
		{
			bool flag = shader == null;
			NativeArray<DOTSInstancingProperty> nativeArray;
			if (flag)
			{
				nativeArray = default(NativeArray<DOTSInstancingProperty>);
			}
			else
			{
				int num = 0;
				IntPtr dotsinstancingPropertiesPointer = HybridV2ShaderReflection.GetDOTSInstancingPropertiesPointer(shader, ref num);
				bool flag2 = dotsinstancingPropertiesPointer == IntPtr.Zero;
				if (flag2)
				{
					nativeArray = default(NativeArray<DOTSInstancingProperty>);
				}
				else
				{
					NativeArray<DOTSInstancingProperty> nativeArray2 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<DOTSInstancingProperty>((void*)dotsinstancingPropertiesPointer, num, Allocator.Temp);
					nativeArray = nativeArray2;
				}
			}
			return nativeArray;
		}
	}
}
