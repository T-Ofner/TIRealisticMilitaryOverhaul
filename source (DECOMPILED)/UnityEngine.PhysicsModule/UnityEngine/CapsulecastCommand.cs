using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000036 RID: 54
	[NativeHeader("Runtime/Jobs/ScriptBindings/JobsBindingsTypes.h")]
	[NativeHeader("Modules/Physics/BatchCommands/CapsulecastCommand.h")]
	public struct CapsulecastCommand
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x00005D15 File Offset: 0x00003F15
		public CapsulecastCommand(Vector3 p1, Vector3 p2, float radius, Vector3 direction, float distance = 3.4028235E+38f, int layerMask = -5)
		{
			this.point1 = p1;
			this.point2 = p2;
			this.direction = direction;
			this.radius = radius;
			this.distance = distance;
			this.layerMask = layerMask;
			this.maxHits = 1;
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00005D53 File Offset: 0x00003F53
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00005D5B File Offset: 0x00003F5B
		public Vector3 point1 { readonly get; set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00005D64 File Offset: 0x00003F64
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00005D6C File Offset: 0x00003F6C
		public Vector3 point2 { readonly get; set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00005D75 File Offset: 0x00003F75
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00005D7D File Offset: 0x00003F7D
		public float radius { readonly get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00005D86 File Offset: 0x00003F86
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00005D8E File Offset: 0x00003F8E
		public Vector3 direction { readonly get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00005D97 File Offset: 0x00003F97
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00005D9F File Offset: 0x00003F9F
		public float distance { readonly get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00005DA8 File Offset: 0x00003FA8
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x00005DB0 File Offset: 0x00003FB0
		public int layerMask { readonly get; set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00005DB9 File Offset: 0x00003FB9
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x00005DC1 File Offset: 0x00003FC1
		internal int maxHits { readonly get; set; }

		// Token: 0x0600042F RID: 1071 RVA: 0x00005DCC File Offset: 0x00003FCC
		public static JobHandle ScheduleBatch(NativeArray<CapsulecastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, JobHandle dependsOn = default(JobHandle))
		{
			BatchQueryJob<CapsulecastCommand, RaycastHit> batchQueryJob = new BatchQueryJob<CapsulecastCommand, RaycastHit>(commands, results);
			JobsUtility.JobScheduleParameters jobScheduleParameters = new JobsUtility.JobScheduleParameters(UnsafeUtility.AddressOf<BatchQueryJob<CapsulecastCommand, RaycastHit>>(ref batchQueryJob), BatchQueryJobStruct<BatchQueryJob<CapsulecastCommand, RaycastHit>>.Initialize(), dependsOn, ScheduleMode.Batched);
			return CapsulecastCommand.ScheduleCapsulecastBatch(ref jobScheduleParameters, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<CapsulecastCommand>(commands), commands.Length, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<RaycastHit>(results), results.Length, minCommandsPerJob);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00005E20 File Offset: 0x00004020
		[FreeFunction("ScheduleCapsulecastCommandBatch", ThrowsException = true)]
		private unsafe static JobHandle ScheduleCapsulecastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob)
		{
			JobHandle jobHandle;
			CapsulecastCommand.ScheduleCapsulecastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06000431 RID: 1073
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void ScheduleCapsulecastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, out JobHandle ret);
	}
}
