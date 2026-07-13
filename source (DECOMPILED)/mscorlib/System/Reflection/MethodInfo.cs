using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x020002F5 RID: 757
	[ComDefaultInterface(typeof(_MethodInfo))]
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.None)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class MethodInfo : MethodBase, _MethodInfo
	{
		// Token: 0x060020DB RID: 8411 RVA: 0x0007EF87 File Offset: 0x0007D187
		public static bool operator ==(MethodInfo left, MethodInfo right)
		{
			return left == right || (left != null && right != null && !(left is RuntimeMethodInfo) && !(right is RuntimeMethodInfo) && left.Equals(right));
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x0007EFAE File Offset: 0x0007D1AE
		public static bool operator !=(MethodInfo left, MethodInfo right)
		{
			return !(left == right);
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x0007EFBA File Offset: 0x0007D1BA
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x0007EFC3 File Offset: 0x0007D1C3
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060020DF RID: 8415 RVA: 0x00058EC1 File Offset: 0x000570C1
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Method;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual Type ReturnType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual ParameterInfo ReturnParameter
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060020E2 RID: 8418
		public abstract ICustomAttributeProvider ReturnTypeCustomAttributes { get; }

		// Token: 0x060020E3 RID: 8419
		public abstract MethodInfo GetBaseDefinition();

		// Token: 0x060020E4 RID: 8420 RVA: 0x0005740B File Offset: 0x0005560B
		[ComVisible(true)]
		public override Type[] GetGenericArguments()
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x0005740B File Offset: 0x0005560B
		[ComVisible(true)]
		public virtual MethodInfo GetGenericMethodDefinition()
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x060020E6 RID: 8422 RVA: 0x0005740B File Offset: 0x0005560B
		public virtual MethodInfo MakeGenericMethod(params Type[] typeArguments)
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x0005740B File Offset: 0x0005560B
		public virtual Delegate CreateDelegate(Type delegateType)
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x0005740B File Offset: 0x0005560B
		public virtual Delegate CreateDelegate(Type delegateType, object target)
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x00033A19 File Offset: 0x00031C19
		Type _MethodInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x00002119 File Offset: 0x00000319
		internal virtual MethodInfo GetBaseMethod()
		{
			return this;
		}
	}
}
