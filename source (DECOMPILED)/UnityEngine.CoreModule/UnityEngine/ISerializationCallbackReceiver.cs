using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000214 RID: 532
	[RequiredByNativeCode]
	public interface ISerializationCallbackReceiver
	{
		// Token: 0x0600165C RID: 5724
		[RequiredByNativeCode]
		void OnBeforeSerialize();

		// Token: 0x0600165D RID: 5725
		[RequiredByNativeCode]
		void OnAfterDeserialize();
	}
}
