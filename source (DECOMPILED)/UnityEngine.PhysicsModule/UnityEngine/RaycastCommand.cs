using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000034 RID: 52
	[NativeHeader("Modules/Physics/BatchCommands/RaycastCommand.h")]
	[NativeHeader("Runtime/Jobs/ScriptBindings/JobsBindingsTypes.h")]
	public struct RaycastCommand
	{
		// Token: 0x06000402 RID: 1026 RVA: 0x00005B15 File Offset: 0x00003D15
		public RaycastCommand(Vector3 from, Vector3 direction, float distance = 3.4028235E+38f, int layerMask = -5, int maxHits = 1)
		{
			this.from = from;
			this.direction = direction;
			this.distance = distance;
			this.layerMask = layerMask;
			this.maxHits = maxHits;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00005B42 File Offset: 0x00003D42
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00005B4A File Offset: 0x00003D4A
		public Vector3 from { readonly get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00005B53 File Offset: 0x00003D53
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00005B5B File Offset: 0x00003D5B
		public Vector3 direction { readonly get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00005B64 File Offset: 0x00003D64
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00005B6C File Offset: 0x00003D6C
		public float distance { readonly get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00005B75 File Offset: 0x00003D75
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x00005B7D File Offset: 0x00003D7D
		public int layerMask { readonly get; set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00005B86 File Offset: 0x00003D86
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00005B8E File Offset: 0x00003D8E
		public int maxHits { readonly get; set; }

		// Token: 0x0600040D RID: 1037 RVA: 0x00005B98 File Offset: 0x00003D98
		public static JobHandle ScheduleBatch(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, JobHandle dependsOn = default(JobHandle))
		{
			BatchQueryJob<RaycastCommand, RaycastHit> batchQueryJob = new BatchQueryJob<RaycastCommand, RaycastHit>(commands, results);
			JobsUtility.JobScheduleParameters jobScheduleParameters = new JobsUtility.JobScheduleParameters(UnsafeUtility.AddressOf<BatchQueryJob<RaycastCommand, RaycastHit>>(ref batchQueryJob), BatchQueryJobStruct<BatchQueryJob<RaycastCommand, RaycastHit>>.Initialize(), dependsOn, ScheduleMode.Batched);
			return RaycastCommand.ScheduleRaycastBatch(ref jobScheduleParameters, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<RaycastCommand>(commands), commands.Length, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<RaycastHit>(results), results.Length, minCommandsPerJob);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00005BEC File Offset: 0x00003DEC
		[FreeFunction("ScheduleRaycastCommandBatch", ThrowsException = true)]
		private unsafe static JobHandle ScheduleRaycastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob)
		{
			JobHandle jobHandle;
			RaycastCommand.ScheduleRaycastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, out jobHandle);
			return jobHandle;
		}

		// Token: 0x0600040F RID: 1039
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void ScheduleRaycastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, out JobHandle ret);
	}
}
