using System;
using System.Collections.Generic;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters
{
	// Token: 0x0200048B RID: 1163
	public class LayerMask_DirectConverter : fsDirectConverter<LayerMask>
	{
		// Token: 0x060018E2 RID: 6370 RVA: 0x00080663 File Offset: 0x0007E863
		protected override fsResult DoSerialize(LayerMask model, Dictionary<string, fsData> serialized)
		{
			return fsResult.Success + base.SerializeMember<int>(serialized, null, "value", model.value);
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x00080684 File Offset: 0x0007E884
		protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref LayerMask model)
		{
			fsResult success = fsResult.Success;
			int value = model.value;
			fsResult fsResult = success + base.DeserializeMember<int>(data, null, "value", out value);
			model.value = value;
			return fsResult;
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x000806B8 File Offset: 0x0007E8B8
		public override object CreateInstance(fsData data, Type storageType)
		{
			return default(LayerMask);
		}
	}
}
