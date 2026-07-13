using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000035 RID: 53
	[NativeHeader("Modules/Physics/BatchCommands/SpherecastCommand.h")]
	[NativeHeader("Runtime/Jobs/ScriptBindings/JobsBindingsTypes.h")]
	public struct SpherecastCommand
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x00005C09 File Offset: 0x00003E09
		public SpherecastCommand(Vector3 origin, float radius, Vector3 direction, float distance = 3.4028235E+38f, int layerMask = -5)
		{
			this.origin = origin;
			this.direction = direction;
			this.radius = radius;
			this.distance = distance;
			this.layerMask = layerMask;
			this.maxHits = 1;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00005C3E File Offset: 0x00003E3E
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00005C46 File Offset: 0x00003E46
		public Vector3 origin { readonly get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00005C4F File Offset: 0x00003E4F
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00005C57 File Offset: 0x00003E57
		public float radius { readonly get; set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00005C60 File Offset: 0x00003E60
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00005C68 File Offset: 0x00003E68
		public Vector3 direction { readonly get; set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00005C71 File Offset: 0x00003E71
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00005C79 File Offset: 0x00003E79
		public float distance { readonly get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00005C82 File Offset: 0x00003E82
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00005C8A File Offset: 0x00003E8A
		public int layerMask { readonly get; set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00005C93 File Offset: 0x00003E93
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00005C9B File Offset: 0x00003E9B
		internal int maxHits { readonly get; set; }

		// Token: 0x0600041D RID: 1053 RVA: 0x00005CA4 File Offset: 0x00003EA4
		public static JobHandle ScheduleBatch(NativeArray<SpherecastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, JobHandle dependsOn = default(JobHandle))
		{
			BatchQueryJob<SpherecastCommand, RaycastHit> batchQueryJob = new BatchQueryJob<SpherecastCommand, RaycastHit>(commands, results);
			JobsUtility.JobScheduleParameters jobScheduleParameters = new JobsUtility.JobScheduleParameters(UnsafeUtility.AddressOf<BatchQueryJob<SpherecastCommand, RaycastHit>>(ref batchQueryJob), BatchQueryJobStruct<BatchQueryJob<SpherecastCommand, RaycastHit>>.Initialize(), dependsOn, ScheduleMode.Batched);
			return SpherecastCommand.ScheduleSpherecastBatch(ref jobScheduleParameters, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<SpherecastCommand>(commands), commands.Length, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<RaycastHit>(results), results.Length, minCommandsPerJob);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00005CF8 File Offset: 0x00003EF8
		[FreeFunction("ScheduleSpherecastCommandBatch", ThrowsException = true)]
		private unsafe static JobHandle ScheduleSpherecastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob)
		{
			JobHandle jobHandle;
			SpherecastCommand.ScheduleSpherecastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, out jobHandle);
			return jobHandle;
		}

		// Token: 0x0600041F RID: 1055
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void ScheduleSpherecastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, out JobHandle ret);
	}
}
