using System;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs.LowLevel.Unsafe;

namespace Unity.Jobs
{
	// Token: 0x0200004B RID: 75
	public static class IJobExtensions
	{
		// Token: 0x06000125 RID: 293 RVA: 0x00003038 File Offset: 0x00001238
		public static JobHandle Schedule<T>(this T jobData, JobHandle dependsOn = default(JobHandle)) where T : struct, IJob
		{
			JobsUtility.JobScheduleParameters jobScheduleParameters = new JobsUtility.JobScheduleParameters(UnsafeUtility.AddressOf<T>(ref jobData), IJobExtensions.JobStruct<T>.Initialize(), dependsOn, ScheduleMode.Single);
			return JobsUtility.Schedule(ref jobScheduleParameters);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00003068 File Offset: 0x00001268
		public static void Run<T>(this T jobData) where T : struct, IJob
		{
			JobsUtility.JobScheduleParameters jobScheduleParameters = new JobsUtility.JobScheduleParameters(UnsafeUtility.AddressOf<T>(ref jobData), IJobExtensions.JobStruct<T>.Initialize(), default(JobHandle), ScheduleMode.Run);
			JobsUtility.Schedule(ref jobScheduleParameters);
		}

		// Token: 0x0200004C RID: 76
		internal struct JobStruct<T> where T : struct, IJob
		{
			// Token: 0x06000127 RID: 295 RVA: 0x0000309C File Offset: 0x0000129C
			public static IntPtr Initialize()
			{
				bool flag = IJobExtensions.JobStruct<T>.jobReflectionData == IntPtr.Zero;
				if (flag)
				{
					IJobExtensions.JobStruct<T>.jobReflectionData = JobsUtility.CreateJobReflectionData(typeof(T), new IJobExtensions.JobStruct<T>.ExecuteJobFunction(IJobExtensions.JobStruct<T>.Execute), null, null);
				}
				return IJobExtensions.JobStruct<T>.jobReflectionData;
			}

			// Token: 0x06000128 RID: 296 RVA: 0x000030E8 File Offset: 0x000012E8
			public static void Execute(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex)
			{
				data.Execute();
			}

			// Token: 0x0400013E RID: 318
			public static IntPtr jobReflectionData;

			// Token: 0x0200004D RID: 77
			// (Invoke) Token: 0x0600012A RID: 298
			public delegate void ExecuteJobFunction(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex);
		}
	}
}
