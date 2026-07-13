using System;

namespace HarmonyLib
{
	// Token: 0x0200004D RID: 77
	[AttributeUsage(AttributeTargets.Delegate, AllowMultiple = true)]
	public class HarmonyDelegate : HarmonyPatch
	{
		// Token: 0x0600016E RID: 366 RVA: 0x0000B6AD File Offset: 0x000098AD
		public HarmonyDelegate(Type declaringType)
			: base(declaringType)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000B6B6 File Offset: 0x000098B6
		public HarmonyDelegate(Type declaringType, Type[] argumentTypes)
			: base(declaringType, argumentTypes)
		{
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000B6C0 File Offset: 0x000098C0
		public HarmonyDelegate(Type declaringType, string methodName)
			: base(declaringType, methodName)
		{
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000B6CA File Offset: 0x000098CA
		public HarmonyDelegate(Type declaringType, string methodName, params Type[] argumentTypes)
			: base(declaringType, methodName, argumentTypes)
		{
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000B6D5 File Offset: 0x000098D5
		public HarmonyDelegate(Type declaringType, string methodName, Type[] argumentTypes, ArgumentType[] argumentVariations)
			: base(declaringType, methodName, argumentTypes, argumentVariations)
		{
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000B6E2 File Offset: 0x000098E2
		public HarmonyDelegate(Type declaringType, MethodDispatchType methodDispatchType)
			: base(declaringType, MethodType.Normal)
		{
			this.info.nonVirtualDelegate = methodDispatchType == MethodDispatchType.Call;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000B6FB File Offset: 0x000098FB
		public HarmonyDelegate(Type declaringType, MethodDispatchType methodDispatchType, params Type[] argumentTypes)
			: base(declaringType, MethodType.Normal, argumentTypes)
		{
			this.info.nonVirtualDelegate = methodDispatchType == MethodDispatchType.Call;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000B715 File Offset: 0x00009915
		public HarmonyDelegate(Type declaringType, MethodDispatchType methodDispatchType, Type[] argumentTypes, ArgumentType[] argumentVariations)
			: base(declaringType, MethodType.Normal, argumentTypes, argumentVariations)
		{
			this.info.nonVirtualDelegate = methodDispatchType == MethodDispatchType.Call;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000B731 File Offset: 0x00009931
		public HarmonyDelegate(Type declaringType, string methodName, MethodDispatchType methodDispatchType)
			: base(declaringType, methodName, MethodType.Normal)
		{
			this.info.nonVirtualDelegate = methodDispatchType == MethodDispatchType.Call;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000B74B File Offset: 0x0000994B
		public HarmonyDelegate(string methodName)
			: base(methodName)
		{
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000B754 File Offset: 0x00009954
		public HarmonyDelegate(string methodName, params Type[] argumentTypes)
			: base(methodName, argumentTypes)
		{
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000B75E File Offset: 0x0000995E
		public HarmonyDelegate(string methodName, Type[] argumentTypes, ArgumentType[] argumentVariations)
			: base(methodName, argumentTypes, argumentVariations)
		{
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000B769 File Offset: 0x00009969
		public HarmonyDelegate(string methodName, MethodDispatchType methodDispatchType)
			: base(methodName, MethodType.Normal)
		{
			this.info.nonVirtualDelegate = methodDispatchType == MethodDispatchType.Call;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000B782 File Offset: 0x00009982
		public HarmonyDelegate(MethodDispatchType methodDispatchType)
		{
			this.info.nonVirtualDelegate = methodDispatchType == MethodDispatchType.Call;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000B799 File Offset: 0x00009999
		public HarmonyDelegate(MethodDispatchType methodDispatchType, params Type[] argumentTypes)
			: base(MethodType.Normal, argumentTypes)
		{
			this.info.nonVirtualDelegate = methodDispatchType == MethodDispatchType.Call;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000B7B2 File Offset: 0x000099B2
		public HarmonyDelegate(MethodDispatchType methodDispatchType, Type[] argumentTypes, ArgumentType[] argumentVariations)
			: base(MethodType.Normal, argumentTypes, argumentVariations)
		{
			this.info.nonVirtualDelegate = methodDispatchType == MethodDispatchType.Call;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000B7CC File Offset: 0x000099CC
		public HarmonyDelegate(Type[] argumentTypes)
			: base(argumentTypes)
		{
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000B7D5 File Offset: 0x000099D5
		public HarmonyDelegate(Type[] argumentTypes, ArgumentType[] argumentVariations)
			: base(argumentTypes, argumentVariations)
		{
		}
	}
}
