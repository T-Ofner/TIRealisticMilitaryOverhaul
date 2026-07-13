using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x02000058 RID: 88
	public struct BatchQueryJobStruct<T> where T : struct
	{
		// Token: 0x06000156 RID: 342 RVA: 0x00003538 File Offset: 0x00001738
		public static IntPtr Initialize()
		{
			bool flag = BatchQueryJobStruct<T>.jobReflectionData == IntPtr.Zero;
			if (flag)
			{
				BatchQueryJobStruct<T>.jobReflectionData = JobsUtility.CreateJobReflectionData(typeof(T), null, null, null);
			}
			return BatchQueryJobStruct<T>.jobReflectionData;
		}

		// Token: 0x04000145 RID: 325
		internal static IntPtr jobReflectionData;
	}
}
