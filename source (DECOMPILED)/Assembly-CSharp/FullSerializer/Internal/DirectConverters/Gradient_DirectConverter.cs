using System;
using System.Collections.Generic;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters
{
	// Token: 0x02000489 RID: 1161
	public class Gradient_DirectConverter : fsDirectConverter<Gradient>
	{
		// Token: 0x060018DA RID: 6362 RVA: 0x0008044D File Offset: 0x0007E64D
		protected override fsResult DoSerialize(Gradient model, Dictionary<string, fsData> serialized)
		{
			return fsResult.Success + base.SerializeMember<GradientAlphaKey[]>(serialized, null, "alphaKeys", model.alphaKeys) + base.SerializeMember<GradientColorKey[]>(serialized, null, "colorKeys", model.colorKeys);
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x00080484 File Offset: 0x0007E684
		protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Gradient model)
		{
			fsResult success = fsResult.Success;
			GradientAlphaKey[] alphaKeys = model.alphaKeys;
			fsResult fsResult = success + base.DeserializeMember<GradientAlphaKey[]>(data, null, "alphaKeys", out alphaKeys);
			model.alphaKeys = alphaKeys;
			GradientColorKey[] colorKeys = model.colorKeys;
			fsResult fsResult2 = fsResult + base.DeserializeMember<GradientColorKey[]>(data, null, "colorKeys", out colorKeys);
			model.colorKeys = colorKeys;
			return fsResult2;
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x000804DE File Offset: 0x0007E6DE
		public override object CreateInstance(fsData data, Type storageType)
		{
			return new Gradient();
		}
	}
}
