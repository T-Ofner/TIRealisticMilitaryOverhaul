using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling
{
	// Token: 0x02000255 RID: 597
	[UsedByNativeCode]
	[NativeHeader("Runtime/Profiler/Marker.h")]
	[NativeHeader("Runtime/Profiler/ScriptBindings/Sampler.bindings.h")]
	public class Sampler
	{
		// Token: 0x060019DA RID: 6618 RVA: 0x00018CE2 File Offset: 0x00016EE2
		internal Sampler()
		{
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x00029657 File Offset: 0x00027857
		internal Sampler(IntPtr ptr)
		{
			this.m_Ptr = ptr;
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060019DC RID: 6620 RVA: 0x00029668 File Offset: 0x00027868
		public bool isValid
		{
			get
			{
				return this.m_Ptr != IntPtr.Zero;
			}
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x0002968C File Offset: 0x0002788C
		public Recorder GetRecorder()
		{
			IntPtr recorderInternal = Sampler.GetRecorderInternal(this.m_Ptr);
			bool flag = recorderInternal == IntPtr.Zero;
			Recorder recorder;
			if (flag)
			{
				recorder = Recorder.s_InvalidRecorder;
			}
			else
			{
				recorder = new Recorder(recorderInternal);
			}
			return recorder;
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x000296C8 File Offset: 0x000278C8
		public static Sampler Get(string name)
		{
			IntPtr samplerInternal = Sampler.GetSamplerInternal(name);
			bool flag = samplerInternal == IntPtr.Zero;
			Sampler sampler;
			if (flag)
			{
				sampler = Sampler.s_InvalidSampler;
			}
			else
			{
				sampler = new Sampler(samplerInternal);
			}
			return sampler;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x00029700 File Offset: 0x00027900
		public static int GetNames(List<string> names)
		{
			return Sampler.GetSamplerNamesInternal(names);
		}

		// Token: 0x060019E0 RID: 6624
		[NativeMethod(Name = "GetName", IsThreadSafe = true)]
		[NativeConditional("ENABLE_PROFILER")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string GetSamplerName();

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x00029718 File Offset: 0x00027918
		public string name
		{
			get
			{
				return this.isValid ? this.GetSamplerName() : null;
			}
		}

		// Token: 0x060019E2 RID: 6626
		[NativeMethod(Name = "ProfilerBindings::GetRecorderInternal", IsFreeFunction = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetRecorderInternal(IntPtr ptr);

		// Token: 0x060019E3 RID: 6627
		[NativeMethod(Name = "ProfilerBindings::GetSamplerInternal", IsFreeFunction = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetSamplerInternal([NotNull("ArgumentNullException")] string name);

		// Token: 0x060019E4 RID: 6628
		[NativeMethod(Name = "ProfilerBindings::GetSamplerNamesInternal", IsFreeFunction = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetSamplerNamesInternal(List<string> namesScriptingPtr);

		// Token: 0x04000864 RID: 2148
		internal IntPtr m_Ptr;

		// Token: 0x04000865 RID: 2149
		internal static Sampler s_InvalidSampler = new Sampler();
	}
}
