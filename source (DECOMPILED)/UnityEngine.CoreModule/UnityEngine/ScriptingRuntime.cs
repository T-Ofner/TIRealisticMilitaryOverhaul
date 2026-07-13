using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020001F2 RID: 498
	[NativeHeader("Runtime/Export/Scripting/ScriptingRuntime.h")]
	[VisibleToOtherModules]
	internal class ScriptingRuntime
	{
		// Token: 0x060015B9 RID: 5561
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern string[] GetAllUserAssemblies();
	}
}
