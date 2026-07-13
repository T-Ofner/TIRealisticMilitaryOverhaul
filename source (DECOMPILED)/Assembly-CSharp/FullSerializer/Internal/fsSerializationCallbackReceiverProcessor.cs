using System;
using UnityEngine;

namespace FullSerializer.Internal
{
	// Token: 0x02000483 RID: 1155
	public class fsSerializationCallbackReceiverProcessor : fsObjectProcessor
	{
		// Token: 0x060018C1 RID: 6337 RVA: 0x0007FAE8 File Offset: 0x0007DCE8
		public override bool CanProcess(Type type)
		{
			return typeof(ISerializationCallbackReceiver).IsAssignableFrom(type);
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x0007FAFA File Offset: 0x0007DCFA
		public override void OnBeforeSerialize(Type storageType, object instance)
		{
			if (instance == null)
			{
				return;
			}
			((ISerializationCallbackReceiver)instance).OnBeforeSerialize();
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x0007FB0B File Offset: 0x0007DD0B
		public override void OnAfterDeserialize(Type storageType, object instance)
		{
			if (instance == null)
			{
				return;
			}
			((ISerializationCallbackReceiver)instance).OnAfterDeserialize();
		}
	}
}
