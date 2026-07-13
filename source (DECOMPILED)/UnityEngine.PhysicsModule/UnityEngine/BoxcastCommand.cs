using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000037 RID: 55
	[NativeHeader("Modules/Physics/BatchCommands/BoxcastCommand.h")]
	[NativeHeader("Runtime/Jobs/ScriptBindings/JobsBindingsTypes.h")]
	public struct BoxcastCommand
	{
		// Token: 0x06000432 RID: 1074 RVA: 0x00005E3D File Offset: 0x0000403D
		public BoxcastCommand(Vector3 center, Vector3 halfExtents, Quaternion orientation, Vector3 direction, float distance = 3.4028235E+38f, int layerMask = -5)
		{
			this.center = center;
			this.halfExtents = halfExtents;
			this.orientation = orientation;
			this.direction = direction;
			this.distance = distance;
			this.layerMask = layerMask;
			this.maxHits = 1;
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00005E7B File Offset: 0x0000407B
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00005E83 File Offset: 0x00004083
		public Vector3 center { readonly get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00005E8C File Offset: 0x0000408C
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00005E94 File Offset: 0x00004094
		public Vector3 halfExtents { readonly get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00005E9D File Offset: 0x0000409D
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00005EA5 File Offset: 0x000040A5
		public Quaternion orientation { readonly get; set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00005EAE File Offset: 0x000040AE
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00005EB6 File Offset: 0x000040B6
		public Vector3 direction { readonly get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00005EBF File Offset: 0x000040BF
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00005EC7 File Offset: 0x000040C7
		public float distance { readonly get; set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00005ED0 File Offset: 0x000040D0
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00005ED8 File Offset: 0x000040D8
		public int layerMask { readonly get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00005EE1 File Offset: 0x000040E1
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00005EE9 File Offset: 0x000040E9
		internal int maxHits { readonly get; set; }

		// Token: 0x06000441 RID: 1089 RVA: 0x00005EF4 File Offset: 0x000040F4
		public static JobHandle ScheduleBatch(NativeArray<BoxcastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, JobHandle dependsOn = default(JobHandle))
		{
			BatchQueryJob<BoxcastCommand, RaycastHit> batchQueryJob = new BatchQueryJob<BoxcastCommand, RaycastHit>(commands, results);
			JobsUtility.JobScheduleParameters jobScheduleParameters = new JobsUtility.JobScheduleParameters(UnsafeUtility.AddressOf<BatchQueryJob<BoxcastCommand, RaycastHit>>(ref batchQueryJob), BatchQueryJobStruct<BatchQueryJob<BoxcastCommand, RaycastHit>>.Initialize(), dependsOn, ScheduleMode.Batched);
			return BoxcastCommand.ScheduleBoxcastBatch(ref jobScheduleParameters, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<BoxcastCommand>(commands), commands.Length, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<RaycastHit>(results), results.Length, minCommandsPerJob);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00005F48 File Offset: 0x00004148
		[FreeFunction("ScheduleBoxcastCommandBatch", ThrowsException = true)]
		private unsafe static JobHandle ScheduleBoxcastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob)
		{
			JobHandle jobHandle;
			BoxcastCommand.ScheduleBoxcastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06000443 RID: 1091
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void ScheduleBoxcastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, out JobHandle ret);
	}
}
