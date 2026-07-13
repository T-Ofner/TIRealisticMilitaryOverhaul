using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling
{
	// Token: 0x02000256 RID: 598
	[NativeHeader("Runtime/Profiler/ScriptBindings/Sampler.bindings.h")]
	[UsedByNativeCode]
	[NativeHeader("Runtime/Profiler/Marker.h")]
	public sealed class CustomSampler : Sampler
	{
		// Token: 0x060019E6 RID: 6630 RVA: 0x00029747 File Offset: 0x00027947
		internal CustomSampler()
		{
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x00029751 File Offset: 0x00027951
		internal CustomSampler(IntPtr ptr)
		{
			this.m_Ptr = ptr;
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00029764 File Offset: 0x00027964
		public static CustomSampler Create(string name, bool collectGpuData = false)
		{
			IntPtr intPtr = CustomSampler.CreateInternal(name, collectGpuData);
			bool flag = intPtr == IntPtr.Zero;
			CustomSampler customSampler;
			if (flag)
			{
				customSampler = CustomSampler.s_InvalidCustomSampler;
			}
			else
			{
				customSampler = new CustomSampler(intPtr);
			}
			return customSampler;
		}

		// Token: 0x060019E9 RID: 6633
		[NativeMethod(Name = "ProfilerBindings::CreateCustomSamplerInternal", IsFreeFunction = true, ThrowsException = true, IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr CreateInternal([NotNull("ArgumentNullException")] string name, bool collectGpuData);

		// Token: 0x060019EA RID: 6634 RVA: 0x0002979B File Offset: 0x0002799B
		[Conditional("ENABLE_PROFILER")]
		public void Begin()
		{
			CustomSampler.Begin_Internal(this.m_Ptr);
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000297AA File Offset: 0x000279AA
		[Conditional("ENABLE_PROFILER")]
		public void Begin(Object targetObject)
		{
			CustomSampler.BeginWithObject_Internal(this.m_Ptr, targetObject);
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000297BA File Offset: 0x000279BA
		[Conditional("ENABLE_PROFILER")]
		public void End()
		{
			CustomSampler.End_Internal(this.m_Ptr);
		}

		// Token: 0x060019ED RID: 6637
		[NativeMethod(Name = "ProfilerBindings::CustomSampler_Begin", IsFreeFunction = true, IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Begin_Internal(IntPtr ptr);

		// Token: 0x060019EE RID: 6638
		[NativeMethod(Name = "ProfilerBindings::CustomSampler_BeginWithObject", IsFreeFunction = true, IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void BeginWithObject_Internal(IntPtr ptr, Object targetObject);

		// Token: 0x060019EF RID: 6639
		[NativeMethod(Name = "ProfilerBindings::CustomSampler_End", IsFreeFunction = true, IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void End_Internal(IntPtr ptr);

		// Token: 0x04000866 RID: 2150
		internal static CustomSampler s_InvalidCustomSampler = new CustomSampler();
	}
}
