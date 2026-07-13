using System;
using System.Collections.Generic;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters
{
	// Token: 0x02000487 RID: 1159
	public class GUIStyleState_DirectConverter : fsDirectConverter<GUIStyleState>
	{
		// Token: 0x060018D2 RID: 6354 RVA: 0x0007FD2F File Offset: 0x0007DF2F
		protected override fsResult DoSerialize(GUIStyleState model, Dictionary<string, fsData> serialized)
		{
			return fsResult.Success + base.SerializeMember<Texture2D>(serialized, null, "background", model.background) + base.SerializeMember<Color>(serialized, null, "textColor", model.textColor);
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x0007FD68 File Offset: 0x0007DF68
		protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref GUIStyleState model)
		{
			fsResult success = fsResult.Success;
			Texture2D background = model.background;
			fsResult fsResult = success + base.DeserializeMember<Texture2D>(data, null, "background", out background);
			model.background = background;
			Color textColor = model.textColor;
			fsResult fsResult2 = fsResult + base.DeserializeMember<Color>(data, null, "textColor", out textColor);
			model.textColor = textColor;
			return fsResult2;
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x0007FDC2 File Offset: 0x0007DFC2
		public override object CreateInstance(fsData data, Type storageType)
		{
			return new GUIStyleState();
		}
	}
}
