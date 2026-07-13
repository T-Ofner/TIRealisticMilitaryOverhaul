using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003E3 RID: 995
	[NativeHeader("Runtime/Shaders/ShaderKeywordSet.h")]
	[UsedByNativeCode]
	public enum ShaderKeywordType
	{
		// Token: 0x04000CB1 RID: 3249
		None,
		// Token: 0x04000CB2 RID: 3250
		BuiltinDefault = 2,
		// Token: 0x04000CB3 RID: 3251
		BuiltinExtra = 6,
		// Token: 0x04000CB4 RID: 3252
		BuiltinAutoStripped = 10,
		// Token: 0x04000CB5 RID: 3253
		UserDefined = 16
	}
}
