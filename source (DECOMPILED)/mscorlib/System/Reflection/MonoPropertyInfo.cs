using System;
using System.Runtime.CompilerServices;

namespace System.Reflection
{
	// Token: 0x02000332 RID: 818
	internal struct MonoPropertyInfo
	{
		// Token: 0x0600241E RID: 9246
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void get_property_info(MonoProperty prop, ref MonoPropertyInfo info, PInfo req_info);

		// Token: 0x0600241F RID: 9247
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern Type[] GetTypeModifiers(MonoProperty prop, bool optional);

		// Token: 0x06002420 RID: 9248
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern object get_default_value(MonoProperty prop);

		// Token: 0x04001355 RID: 4949
		public Type parent;

		// Token: 0x04001356 RID: 4950
		public Type declaring_type;

		// Token: 0x04001357 RID: 4951
		public string name;

		// Token: 0x04001358 RID: 4952
		public MethodInfo get_method;

		// Token: 0x04001359 RID: 4953
		public MethodInfo set_method;

		// Token: 0x0400135A RID: 4954
		public PropertyAttributes attrs;
	}
}
