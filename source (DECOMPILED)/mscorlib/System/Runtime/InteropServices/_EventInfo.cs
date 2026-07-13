using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000942 RID: 2370
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("9DE59C64-D889-35A1-B897-587D74469E5B")]
	[ComVisible(true)]
	[CLSCompliant(false)]
	[TypeLibImportClass(typeof(EventInfo))]
	public interface _EventInfo
	{
		// Token: 0x060057C3 RID: 22467
		void AddEventHandler(object target, Delegate handler);

		// Token: 0x060057C4 RID: 22468
		bool Equals(object other);

		// Token: 0x060057C5 RID: 22469
		MethodInfo GetAddMethod();

		// Token: 0x060057C6 RID: 22470
		MethodInfo GetAddMethod(bool nonPublic);

		// Token: 0x060057C7 RID: 22471
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x060057C8 RID: 22472
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x060057C9 RID: 22473
		int GetHashCode();

		// Token: 0x060057CA RID: 22474
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x060057CB RID: 22475
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x060057CC RID: 22476
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x060057CD RID: 22477
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x060057CE RID: 22478
		MethodInfo GetRaiseMethod();

		// Token: 0x060057CF RID: 22479
		MethodInfo GetRaiseMethod(bool nonPublic);

		// Token: 0x060057D0 RID: 22480
		MethodInfo GetRemoveMethod();

		// Token: 0x060057D1 RID: 22481
		MethodInfo GetRemoveMethod(bool nonPublic);

		// Token: 0x060057D2 RID: 22482
		Type GetType();

		// Token: 0x060057D3 RID: 22483
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x060057D4 RID: 22484
		void RemoveEventHandler(object target, Delegate handler);

		// Token: 0x060057D5 RID: 22485
		string ToString();

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x060057D6 RID: 22486
		EventAttributes Attributes { get; }

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x060057D7 RID: 22487
		Type DeclaringType { get; }

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x060057D8 RID: 22488
		Type EventHandlerType { get; }

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x060057D9 RID: 22489
		bool IsMulticast { get; }

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x060057DA RID: 22490
		bool IsSpecialName { get; }

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x060057DB RID: 22491
		MemberTypes MemberType { get; }

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x060057DC RID: 22492
		string Name { get; }

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x060057DD RID: 22493
		Type ReflectedType { get; }
	}
}
