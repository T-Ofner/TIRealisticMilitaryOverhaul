using System;
using System.Collections.Generic;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters
{
	// Token: 0x0200048C RID: 1164
	public class RectOffset_DirectConverter : fsDirectConverter<RectOffset>
	{
		// Token: 0x060018E6 RID: 6374 RVA: 0x000806DC File Offset: 0x0007E8DC
		protected override fsResult DoSerialize(RectOffset model, Dictionary<string, fsData> serialized)
		{
			return fsResult.Success + base.SerializeMember<int>(serialized, null, "bottom", model.bottom) + base.SerializeMember<int>(serialized, null, "left", model.left) + base.SerializeMember<int>(serialized, null, "right", model.right) + base.SerializeMember<int>(serialized, null, "top", model.top);
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x00080750 File Offset: 0x0007E950
		protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref RectOffset model)
		{
			fsResult success = fsResult.Success;
			int bottom = model.bottom;
			fsResult fsResult = success + base.DeserializeMember<int>(data, null, "bottom", out bottom);
			model.bottom = bottom;
			int left = model.left;
			fsResult fsResult2 = fsResult + base.DeserializeMember<int>(data, null, "left", out left);
			model.left = left;
			int right = model.right;
			fsResult fsResult3 = fsResult2 + base.DeserializeMember<int>(data, null, "right", out right);
			model.right = right;
			int top = model.top;
			fsResult fsResult4 = fsResult3 + base.DeserializeMember<int>(data, null, "top", out top);
			model.top = top;
			return fsResult4;
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x000807F2 File Offset: 0x0007E9F2
		public override object CreateInstance(fsData data, Type storageType)
		{
			return new RectOffset();
		}
	}
}
