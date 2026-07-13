using System;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.PlayerLoop
{
	// Token: 0x020002C9 RID: 713
	[MovedFrom("UnityEngine.Experimental.PlayerLoop")]
	[RequiredByNativeCode]
	public struct Initialization
	{
		// Token: 0x020002CA RID: 714
		[Obsolete("PlayerUpdateTime player loop component has been moved to its own category called TimeUpdate. (UnityUpgradable) -> UnityEngine.PlayerLoop.TimeUpdate/WaitForLastPresentationAndUpdateTime", true)]
		public struct PlayerUpdateTime
		{
		}

		// Token: 0x020002CB RID: 715
		[RequiredByNativeCode]
		public struct UpdateCameraMotionVectors
		{
		}

		// Token: 0x020002CC RID: 716
		[RequiredByNativeCode]
		public struct DirectorSampleTime
		{
		}

		// Token: 0x020002CD RID: 717
		[RequiredByNativeCode]
		public struct AsyncUploadTimeSlicedUpdate
		{
		}

		// Token: 0x020002CE RID: 718
		[RequiredByNativeCode]
		public struct SynchronizeState
		{
		}

		// Token: 0x020002CF RID: 719
		[RequiredByNativeCode]
		public struct SynchronizeInputs
		{
		}

		// Token: 0x020002D0 RID: 720
		[RequiredByNativeCode]
		public struct XREarlyUpdate
		{
		}
	}
}
