using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace System
{
	// Token: 0x020001DD RID: 477
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_Type))]
	[Serializable]
	public abstract class Type : MemberInfo, _Type, IReflect
	{
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06001522 RID: 5410 RVA: 0x00057279 File Offset: 0x00055479
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.TypeInfo;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x0000A42E File Offset: 0x0000862E
		public override Type DeclaringType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06001524 RID: 5412 RVA: 0x0000A42E File Offset: 0x0000862E
		public virtual MethodBase DeclaringMethod
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x0000A42E File Offset: 0x0000862E
		public override Type ReflectedType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x00057280 File Offset: 0x00055480
		[MethodImpl(MethodImplOptions.NoInlining)]
		public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver)
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			return TypeNameParser.GetType(typeName, assemblyResolver, typeResolver, false, false, ref stackCrawlMark);
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0005729C File Offset: 0x0005549C
		[MethodImpl(MethodImplOptions.NoInlining)]
		public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError)
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			return TypeNameParser.GetType(typeName, assemblyResolver, typeResolver, throwOnError, false, ref stackCrawlMark);
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x000572B8 File Offset: 0x000554B8
		[MethodImpl(MethodImplOptions.NoInlining)]
		public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase)
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			return TypeNameParser.GetType(typeName, assemblyResolver, typeResolver, throwOnError, ignoreCase, ref stackCrawlMark);
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual Type MakePointerType()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual StructLayoutAttribute StructLayoutAttribute
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual Type MakeByRefType()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual Type MakeArrayType()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual Type MakeArrayType(int rank)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x000572D4 File Offset: 0x000554D4
		[SecurityCritical]
		public static Type GetTypeFromProgID(string progID)
		{
			return RuntimeType.GetTypeFromProgIDImpl(progID, null, false);
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x000572DE File Offset: 0x000554DE
		[SecurityCritical]
		public static Type GetTypeFromProgID(string progID, bool throwOnError)
		{
			return RuntimeType.GetTypeFromProgIDImpl(progID, null, throwOnError);
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x000572E8 File Offset: 0x000554E8
		[SecurityCritical]
		public static Type GetTypeFromProgID(string progID, string server)
		{
			return RuntimeType.GetTypeFromProgIDImpl(progID, server, false);
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x000572F2 File Offset: 0x000554F2
		[SecurityCritical]
		public static Type GetTypeFromProgID(string progID, string server, bool throwOnError)
		{
			return RuntimeType.GetTypeFromProgIDImpl(progID, server, throwOnError);
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x000572FC File Offset: 0x000554FC
		[SecuritySafeCritical]
		public static Type GetTypeFromCLSID(Guid clsid)
		{
			return RuntimeType.GetTypeFromCLSIDImpl(clsid, null, false);
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x00057306 File Offset: 0x00055506
		[SecuritySafeCritical]
		public static Type GetTypeFromCLSID(Guid clsid, bool throwOnError)
		{
			return RuntimeType.GetTypeFromCLSIDImpl(clsid, null, throwOnError);
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x00057310 File Offset: 0x00055510
		[SecuritySafeCritical]
		public static Type GetTypeFromCLSID(Guid clsid, string server)
		{
			return RuntimeType.GetTypeFromCLSIDImpl(clsid, server, false);
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0005731A File Offset: 0x0005551A
		[SecuritySafeCritical]
		public static Type GetTypeFromCLSID(Guid clsid, string server, bool throwOnError)
		{
			return RuntimeType.GetTypeFromCLSIDImpl(clsid, server, throwOnError);
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x00057324 File Offset: 0x00055524
		public static TypeCode GetTypeCode(Type type)
		{
			if (type == null)
			{
				return TypeCode.Empty;
			}
			return type.GetTypeCodeImpl();
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x00057337 File Offset: 0x00055537
		protected virtual TypeCode GetTypeCodeImpl()
		{
			if (this != this.UnderlyingSystemType && this.UnderlyingSystemType != null)
			{
				return Type.GetTypeCode(this.UnderlyingSystemType);
			}
			return TypeCode.Object;
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06001538 RID: 5432
		public abstract Guid GUID { get; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x00057362 File Offset: 0x00055562
		public static Binder DefaultBinder
		{
			get
			{
				if (Type.defaultBinder == null)
				{
					Type.CreateBinder();
				}
				return Type.defaultBinder;
			}
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x00057378 File Offset: 0x00055578
		private static void CreateBinder()
		{
			if (Type.defaultBinder == null)
			{
				DefaultBinder defaultBinder = new DefaultBinder();
				Interlocked.CompareExchange<Binder>(ref Type.defaultBinder, defaultBinder, null);
			}
		}

		// Token: 0x0600153B RID: 5435
		public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

		// Token: 0x0600153C RID: 5436 RVA: 0x000573A0 File Offset: 0x000555A0
		[DebuggerHidden]
		[DebuggerStepThrough]
		public object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, CultureInfo culture)
		{
			return this.InvokeMember(name, invokeAttr, binder, target, args, null, culture, null);
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x000573C0 File Offset: 0x000555C0
		[DebuggerStepThrough]
		[DebuggerHidden]
		public object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args)
		{
			return this.InvokeMember(name, invokeAttr, binder, target, args, null, null, null);
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600153E RID: 5438
		public abstract override Module Module { get; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600153F RID: 5439
		public abstract Assembly Assembly { get; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06001540 RID: 5440 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x000573DD File Offset: 0x000555DD
		internal virtual RuntimeTypeHandle GetTypeHandleInternal()
		{
			return this.TypeHandle;
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x000573E5 File Offset: 0x000555E5
		public static RuntimeTypeHandle GetTypeHandle(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException(null, Environment.GetResourceString("Invalid handle."));
			}
			return new RuntimeTypeHandle((RuntimeType)o.GetType());
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06001543 RID: 5443
		public abstract string FullName { get; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06001544 RID: 5444
		public abstract string Namespace { get; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06001545 RID: 5445
		public abstract string AssemblyQualifiedName { get; }

		// Token: 0x06001546 RID: 5446 RVA: 0x0005740B File Offset: 0x0005560B
		public virtual int GetArrayRank()
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06001547 RID: 5447
		public abstract Type BaseType { get; }

		// Token: 0x06001548 RID: 5448 RVA: 0x0005741C File Offset: 0x0005561C
		[ComVisible(true)]
		public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentNullException("types");
				}
			}
			return this.GetConstructorImpl(bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x0005746C File Offset: 0x0005566C
		[ComVisible(true)]
		public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentNullException("types");
				}
			}
			return this.GetConstructorImpl(bindingAttr, binder, CallingConventions.Any, types, modifiers);
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x000574B7 File Offset: 0x000556B7
		[ComVisible(true)]
		public ConstructorInfo GetConstructor(Type[] types)
		{
			return this.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, types, null);
		}

		// Token: 0x0600154B RID: 5451
		protected abstract ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x0600154C RID: 5452 RVA: 0x000574C4 File Offset: 0x000556C4
		[ComVisible(true)]
		public ConstructorInfo[] GetConstructors()
		{
			return this.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
		}

		// Token: 0x0600154D RID: 5453
		[ComVisible(true)]
		public abstract ConstructorInfo[] GetConstructors(BindingFlags bindingAttr);

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x000574CE File Offset: 0x000556CE
		[ComVisible(true)]
		public ConstructorInfo TypeInitializer
		{
			get
			{
				return this.GetConstructorImpl(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, CallingConventions.Any, Type.EmptyTypes, null);
			}
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x000574E0 File Offset: 0x000556E0
		public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentNullException("types");
				}
			}
			return this.GetMethodImpl(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x00057540 File Offset: 0x00055740
		public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentNullException("types");
				}
			}
			return this.GetMethodImpl(name, bindingAttr, binder, CallingConventions.Any, types, modifiers);
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x000575A0 File Offset: 0x000557A0
		public MethodInfo GetMethod(string name, Type[] types, ParameterModifier[] modifiers)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentNullException("types");
				}
			}
			return this.GetMethodImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, types, modifiers);
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x000575FC File Offset: 0x000557FC
		public MethodInfo GetMethod(string name, Type[] types)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentNullException("types");
				}
			}
			return this.GetMethodImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, types, null);
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x00057656 File Offset: 0x00055856
		public MethodInfo GetMethod(string name, BindingFlags bindingAttr)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.GetMethodImpl(name, bindingAttr, null, CallingConventions.Any, null, null);
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x00057672 File Offset: 0x00055872
		public MethodInfo GetMethod(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.GetMethodImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, null, null);
		}

		// Token: 0x06001555 RID: 5461
		protected abstract MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x06001556 RID: 5462 RVA: 0x0005768F File Offset: 0x0005588F
		public MethodInfo[] GetMethods()
		{
			return this.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06001557 RID: 5463
		public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr);

		// Token: 0x06001558 RID: 5464
		public abstract FieldInfo GetField(string name, BindingFlags bindingAttr);

		// Token: 0x06001559 RID: 5465 RVA: 0x00057699 File Offset: 0x00055899
		public FieldInfo GetField(string name)
		{
			return this.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x000576A4 File Offset: 0x000558A4
		public FieldInfo[] GetFields()
		{
			return this.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x0600155B RID: 5467
		public abstract FieldInfo[] GetFields(BindingFlags bindingAttr);

		// Token: 0x0600155C RID: 5468 RVA: 0x000576AE File Offset: 0x000558AE
		public Type GetInterface(string name)
		{
			return this.GetInterface(name, false);
		}

		// Token: 0x0600155D RID: 5469
		public abstract Type GetInterface(string name, bool ignoreCase);

		// Token: 0x0600155E RID: 5470
		public abstract Type[] GetInterfaces();

		// Token: 0x0600155F RID: 5471 RVA: 0x000576B8 File Offset: 0x000558B8
		public virtual Type[] FindInterfaces(TypeFilter filter, object filterCriteria)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			Type[] interfaces = this.GetInterfaces();
			int num = 0;
			for (int i = 0; i < interfaces.Length; i++)
			{
				if (!filter(interfaces[i], filterCriteria))
				{
					interfaces[i] = null;
				}
				else
				{
					num++;
				}
			}
			if (num == interfaces.Length)
			{
				return interfaces;
			}
			Type[] array = new Type[num];
			num = 0;
			for (int j = 0; j < interfaces.Length; j++)
			{
				if (interfaces[j] != null)
				{
					array[num++] = interfaces[j];
				}
			}
			return array;
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0005773B File Offset: 0x0005593B
		public EventInfo GetEvent(string name)
		{
			return this.GetEvent(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06001561 RID: 5473
		public abstract EventInfo GetEvent(string name, BindingFlags bindingAttr);

		// Token: 0x06001562 RID: 5474 RVA: 0x00057746 File Offset: 0x00055946
		public virtual EventInfo[] GetEvents()
		{
			return this.GetEvents(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06001563 RID: 5475
		public abstract EventInfo[] GetEvents(BindingFlags bindingAttr);

		// Token: 0x06001564 RID: 5476 RVA: 0x00057750 File Offset: 0x00055950
		public PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			return this.GetPropertyImpl(name, bindingAttr, binder, returnType, types, modifiers);
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x0005777E File Offset: 0x0005597E
		public PropertyInfo GetProperty(string name, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			return this.GetPropertyImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, returnType, types, modifiers);
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x000577AA File Offset: 0x000559AA
		public PropertyInfo GetProperty(string name, BindingFlags bindingAttr)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.GetPropertyImpl(name, bindingAttr, null, null, null, null);
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x000577C6 File Offset: 0x000559C6
		public PropertyInfo GetProperty(string name, Type returnType, Type[] types)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			return this.GetPropertyImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, returnType, types, null);
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x000577F1 File Offset: 0x000559F1
		public PropertyInfo GetProperty(string name, Type[] types)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			return this.GetPropertyImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, types, null);
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x0005781C File Offset: 0x00055A1C
		public PropertyInfo GetProperty(string name, Type returnType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (returnType == null)
			{
				throw new ArgumentNullException("returnType");
			}
			return this.GetPropertyImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, returnType, null, null);
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x0005784D File Offset: 0x00055A4D
		internal PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Type returnType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (returnType == null)
			{
				throw new ArgumentNullException("returnType");
			}
			return this.GetPropertyImpl(name, bindingAttr, null, returnType, null, null);
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x0005787D File Offset: 0x00055A7D
		public PropertyInfo GetProperty(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.GetPropertyImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, null, null);
		}

		// Token: 0x0600156C RID: 5484
		protected abstract PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x0600156D RID: 5485
		public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr);

		// Token: 0x0600156E RID: 5486 RVA: 0x0005789A File Offset: 0x00055A9A
		public PropertyInfo[] GetProperties()
		{
			return this.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000578A4 File Offset: 0x00055AA4
		public Type[] GetNestedTypes()
		{
			return this.GetNestedTypes(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06001570 RID: 5488
		public abstract Type[] GetNestedTypes(BindingFlags bindingAttr);

		// Token: 0x06001571 RID: 5489 RVA: 0x000578AE File Offset: 0x00055AAE
		public Type GetNestedType(string name)
		{
			return this.GetNestedType(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06001572 RID: 5490
		public abstract Type GetNestedType(string name, BindingFlags bindingAttr);

		// Token: 0x06001573 RID: 5491 RVA: 0x000578B9 File Offset: 0x00055AB9
		public MemberInfo[] GetMember(string name)
		{
			return this.GetMember(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x000578C4 File Offset: 0x00055AC4
		public virtual MemberInfo[] GetMember(string name, BindingFlags bindingAttr)
		{
			return this.GetMember(name, MemberTypes.All, bindingAttr);
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x0005740B File Offset: 0x0005560B
		public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x000578D3 File Offset: 0x00055AD3
		public MemberInfo[] GetMembers()
		{
			return this.GetMembers(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06001577 RID: 5495
		public abstract MemberInfo[] GetMembers(BindingFlags bindingAttr);

		// Token: 0x06001578 RID: 5496 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual MemberInfo[] GetDefaultMembers()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x000578E0 File Offset: 0x00055AE0
		public virtual MemberInfo[] FindMembers(MemberTypes memberType, BindingFlags bindingAttr, MemberFilter filter, object filterCriteria)
		{
			MethodInfo[] array = null;
			ConstructorInfo[] array2 = null;
			FieldInfo[] array3 = null;
			PropertyInfo[] array4 = null;
			EventInfo[] array5 = null;
			Type[] array6 = null;
			int num = 0;
			if ((memberType & MemberTypes.Method) != (MemberTypes)0)
			{
				array = this.GetMethods(bindingAttr);
				if (filter != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (!filter(array[i], filterCriteria))
						{
							array[i] = null;
						}
						else
						{
							num++;
						}
					}
				}
				else
				{
					num += array.Length;
				}
			}
			if ((memberType & MemberTypes.Constructor) != (MemberTypes)0)
			{
				array2 = this.GetConstructors(bindingAttr);
				if (filter != null)
				{
					for (int i = 0; i < array2.Length; i++)
					{
						if (!filter(array2[i], filterCriteria))
						{
							array2[i] = null;
						}
						else
						{
							num++;
						}
					}
				}
				else
				{
					num += array2.Length;
				}
			}
			if ((memberType & MemberTypes.Field) != (MemberTypes)0)
			{
				array3 = this.GetFields(bindingAttr);
				if (filter != null)
				{
					for (int i = 0; i < array3.Length; i++)
					{
						if (!filter(array3[i], filterCriteria))
						{
							array3[i] = null;
						}
						else
						{
							num++;
						}
					}
				}
				else
				{
					num += array3.Length;
				}
			}
			if ((memberType & MemberTypes.Property) != (MemberTypes)0)
			{
				array4 = this.GetProperties(bindingAttr);
				if (filter != null)
				{
					for (int i = 0; i < array4.Length; i++)
					{
						if (!filter(array4[i], filterCriteria))
						{
							array4[i] = null;
						}
						else
						{
							num++;
						}
					}
				}
				else
				{
					num += array4.Length;
				}
			}
			if ((memberType & MemberTypes.Event) != (MemberTypes)0)
			{
				array5 = this.GetEvents(bindingAttr);
				if (filter != null)
				{
					for (int i = 0; i < array5.Length; i++)
					{
						if (!filter(array5[i], filterCriteria))
						{
							array5[i] = null;
						}
						else
						{
							num++;
						}
					}
				}
				else
				{
					num += array5.Length;
				}
			}
			if ((memberType & MemberTypes.NestedType) != (MemberTypes)0)
			{
				array6 = this.GetNestedTypes(bindingAttr);
				if (filter != null)
				{
					for (int i = 0; i < array6.Length; i++)
					{
						if (!filter(array6[i], filterCriteria))
						{
							array6[i] = null;
						}
						else
						{
							num++;
						}
					}
				}
				else
				{
					num += array6.Length;
				}
			}
			MemberInfo[] array7 = new MemberInfo[num];
			num = 0;
			if (array != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null)
					{
						array7[num++] = array[i];
					}
				}
			}
			if (array2 != null)
			{
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] != null)
					{
						array7[num++] = array2[i];
					}
				}
			}
			if (array3 != null)
			{
				for (int i = 0; i < array3.Length; i++)
				{
					if (array3[i] != null)
					{
						array7[num++] = array3[i];
					}
				}
			}
			if (array4 != null)
			{
				for (int i = 0; i < array4.Length; i++)
				{
					if (array4[i] != null)
					{
						array7[num++] = array4[i];
					}
				}
			}
			if (array5 != null)
			{
				for (int i = 0; i < array5.Length; i++)
				{
					if (array5[i] != null)
					{
						array7[num++] = array5[i];
					}
				}
			}
			if (array6 != null)
			{
				for (int i = 0; i < array6.Length; i++)
				{
					if (array6[i] != null)
					{
						array7[num++] = array6[i];
					}
				}
			}
			return array7;
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x00057BEA File Offset: 0x00055DEA
		public bool IsNested
		{
			get
			{
				return this.DeclaringType != null;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x00057BF8 File Offset: 0x00055DF8
		public TypeAttributes Attributes
		{
			get
			{
				return this.GetAttributeFlagsImpl();
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual GenericParameterAttributes GenericParameterAttributes
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x00057C00 File Offset: 0x00055E00
		public bool IsVisible
		{
			get
			{
				if (this.IsGenericParameter)
				{
					return true;
				}
				if (this.HasElementType)
				{
					return this.GetElementType().IsVisible;
				}
				Type type = this;
				while (type.IsNested)
				{
					if (!type.IsNestedPublic)
					{
						return false;
					}
					type = type.DeclaringType;
				}
				if (!type.IsPublic)
				{
					return false;
				}
				if (this.IsGenericType && !this.IsGenericTypeDefinition)
				{
					Type[] genericArguments = this.GetGenericArguments();
					for (int i = 0; i < genericArguments.Length; i++)
					{
						if (!genericArguments[i].IsVisible)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x00057C84 File Offset: 0x00055E84
		public bool IsNotPublic
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.VisibilityMask) == TypeAttributes.NotPublic;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x00057C91 File Offset: 0x00055E91
		public bool IsPublic
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.VisibilityMask) == TypeAttributes.Public;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x00057C9E File Offset: 0x00055E9E
		public bool IsNestedPublic
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.VisibilityMask) == TypeAttributes.NestedPublic;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x00057CAB File Offset: 0x00055EAB
		public bool IsNestedPrivate
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.VisibilityMask) == TypeAttributes.NestedPrivate;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x00057CB8 File Offset: 0x00055EB8
		public bool IsNestedFamily
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.VisibilityMask) == TypeAttributes.NestedFamily;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x00057CC5 File Offset: 0x00055EC5
		public bool IsNestedAssembly
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.VisibilityMask) == TypeAttributes.NestedAssembly;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x00057CD2 File Offset: 0x00055ED2
		public bool IsNestedFamANDAssem
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.VisibilityMask) == TypeAttributes.NestedFamANDAssem;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x00057CDF File Offset: 0x00055EDF
		public bool IsNestedFamORAssem
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.VisibilityMask) == TypeAttributes.VisibilityMask;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x00057CEC File Offset: 0x00055EEC
		public bool IsAutoLayout
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.LayoutMask) == TypeAttributes.NotPublic;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x00057CFA File Offset: 0x00055EFA
		public bool IsLayoutSequential
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.LayoutMask) == TypeAttributes.SequentialLayout;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x00057D08 File Offset: 0x00055F08
		public bool IsExplicitLayout
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.LayoutMask) == TypeAttributes.ExplicitLayout;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x00057D17 File Offset: 0x00055F17
		public bool IsClass
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.ClassSemanticsMask) == TypeAttributes.NotPublic && !this.IsValueType;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x00057D30 File Offset: 0x00055F30
		public bool IsInterface
		{
			[SecuritySafeCritical]
			get
			{
				RuntimeType runtimeType = this as RuntimeType;
				if (runtimeType != null)
				{
					return RuntimeTypeHandle.IsInterface(runtimeType);
				}
				return (this.GetAttributeFlagsImpl() & TypeAttributes.ClassSemanticsMask) == TypeAttributes.ClassSemanticsMask;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600158B RID: 5515 RVA: 0x00057D61 File Offset: 0x00055F61
		public bool IsValueType
		{
			get
			{
				return this.IsValueTypeImpl();
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x00057D69 File Offset: 0x00055F69
		public bool IsAbstract
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.Abstract) > TypeAttributes.NotPublic;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600158D RID: 5517 RVA: 0x00057D7A File Offset: 0x00055F7A
		public bool IsSealed
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.Sealed) > TypeAttributes.NotPublic;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x00057D8B File Offset: 0x00055F8B
		public virtual bool IsEnum
		{
			get
			{
				return this.IsSubclassOf(RuntimeType.EnumType);
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600158F RID: 5519 RVA: 0x00057D98 File Offset: 0x00055F98
		public bool IsSpecialName
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.SpecialName) > TypeAttributes.NotPublic;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x00057DA9 File Offset: 0x00055FA9
		public bool IsImport
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.Import) > TypeAttributes.NotPublic;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06001591 RID: 5521 RVA: 0x00057DBC File Offset: 0x00055FBC
		public virtual bool IsSerializable
		{
			get
			{
				if ((this.GetAttributeFlagsImpl() & TypeAttributes.Serializable) != TypeAttributes.NotPublic)
				{
					return true;
				}
				RuntimeType runtimeType = this.UnderlyingSystemType as RuntimeType;
				return runtimeType != null && runtimeType.IsSpecialSerializableType();
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x00057DF6 File Offset: 0x00055FF6
		public bool IsAnsiClass
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.StringFormatMask) == TypeAttributes.NotPublic;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06001593 RID: 5523 RVA: 0x00057E07 File Offset: 0x00056007
		public bool IsUnicodeClass
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.StringFormatMask) == TypeAttributes.UnicodeClass;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06001594 RID: 5524 RVA: 0x00057E1C File Offset: 0x0005601C
		public bool IsAutoClass
		{
			get
			{
				return (this.GetAttributeFlagsImpl() & TypeAttributes.StringFormatMask) == TypeAttributes.AutoClass;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001595 RID: 5525 RVA: 0x00057E31 File Offset: 0x00056031
		public bool IsArray
		{
			get
			{
				return this.IsArrayImpl();
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001596 RID: 5526 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal virtual bool IsSzArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06001597 RID: 5527 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsGenericType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsGenericTypeDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool IsConstructedGenericType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsGenericParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600159B RID: 5531 RVA: 0x00057E39 File Offset: 0x00056039
		public virtual int GenericParameterPosition
		{
			get
			{
				throw new InvalidOperationException(Environment.GetResourceString("Method may only be called on a Type for which Type.IsGenericParameter is true."));
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600159C RID: 5532 RVA: 0x00057E4C File Offset: 0x0005604C
		public virtual bool ContainsGenericParameters
		{
			get
			{
				if (this.HasElementType)
				{
					return this.GetRootElementType().ContainsGenericParameters;
				}
				if (this.IsGenericParameter)
				{
					return true;
				}
				if (!this.IsGenericType)
				{
					return false;
				}
				Type[] genericArguments = this.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					if (genericArguments[i].ContainsGenericParameters)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x00057EA3 File Offset: 0x000560A3
		public virtual Type[] GetGenericParameterConstraints()
		{
			if (!this.IsGenericParameter)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Method may only be called on a Type for which Type.IsGenericParameter is true."));
			}
			throw new InvalidOperationException();
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x00057EC2 File Offset: 0x000560C2
		public bool IsByRef
		{
			get
			{
				return this.IsByRefImpl();
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x00057ECA File Offset: 0x000560CA
		public bool IsPointer
		{
			get
			{
				return this.IsPointerImpl();
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x00057ED2 File Offset: 0x000560D2
		public bool IsPrimitive
		{
			get
			{
				return this.IsPrimitiveImpl();
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x00057EDA File Offset: 0x000560DA
		public bool IsCOMObject
		{
			get
			{
				return this.IsCOMObjectImpl();
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060015A2 RID: 5538 RVA: 0x00057EE2 File Offset: 0x000560E2
		internal bool IsWindowsRuntimeObject
		{
			get
			{
				return this.IsWindowsRuntimeObjectImpl();
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x00057EEA File Offset: 0x000560EA
		internal bool IsExportedToWindowsRuntime
		{
			get
			{
				return this.IsExportedToWindowsRuntimeImpl();
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x00057EF2 File Offset: 0x000560F2
		public bool HasElementType
		{
			get
			{
				return this.HasElementTypeImpl();
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x00057EFA File Offset: 0x000560FA
		public bool IsContextful
		{
			get
			{
				return this.IsContextfulImpl();
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x00057F02 File Offset: 0x00056102
		public bool IsMarshalByRef
		{
			get
			{
				return this.IsMarshalByRefImpl();
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x00057F0A File Offset: 0x0005610A
		internal bool HasProxyAttribute
		{
			get
			{
				return this.HasProxyAttributeImpl();
			}
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x00057F12 File Offset: 0x00056112
		protected virtual bool IsValueTypeImpl()
		{
			return this.IsSubclassOf(RuntimeType.ValueType);
		}

		// Token: 0x060015A9 RID: 5545
		protected abstract TypeAttributes GetAttributeFlagsImpl();

		// Token: 0x060015AA RID: 5546
		protected abstract bool IsArrayImpl();

		// Token: 0x060015AB RID: 5547
		protected abstract bool IsByRefImpl();

		// Token: 0x060015AC RID: 5548
		protected abstract bool IsPointerImpl();

		// Token: 0x060015AD RID: 5549
		protected abstract bool IsPrimitiveImpl();

		// Token: 0x060015AE RID: 5550
		protected abstract bool IsCOMObjectImpl();

		// Token: 0x060015AF RID: 5551 RVA: 0x0002126B File Offset: 0x0001F46B
		internal virtual bool IsWindowsRuntimeObjectImpl()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x0002126B File Offset: 0x0001F46B
		internal virtual bool IsExportedToWindowsRuntimeImpl()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x0005740B File Offset: 0x0005560B
		public virtual Type MakeGenericType(params Type[] typeArguments)
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00057F1F File Offset: 0x0005611F
		protected virtual bool IsContextfulImpl()
		{
			return typeof(ContextBoundObject).IsAssignableFrom(this);
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00057F31 File Offset: 0x00056131
		protected virtual bool IsMarshalByRefImpl()
		{
			return typeof(MarshalByRefObject).IsAssignableFrom(this);
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal virtual bool HasProxyAttributeImpl()
		{
			return false;
		}

		// Token: 0x060015B5 RID: 5557
		public abstract Type GetElementType();

		// Token: 0x060015B6 RID: 5558 RVA: 0x0005740B File Offset: 0x0005560B
		public virtual Type[] GetGenericArguments()
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x00057F43 File Offset: 0x00056143
		public virtual Type[] GenericTypeArguments
		{
			get
			{
				if (this.IsGenericType && !this.IsGenericTypeDefinition)
				{
					return this.GetGenericArguments();
				}
				return Type.EmptyTypes;
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x0005740B File Offset: 0x0005560B
		public virtual Type GetGenericTypeDefinition()
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x060015B9 RID: 5561
		protected abstract bool HasElementTypeImpl();

		// Token: 0x060015BA RID: 5562 RVA: 0x00057F64 File Offset: 0x00056164
		internal Type GetRootElementType()
		{
			Type type = this;
			while (type.HasElementType)
			{
				type = type.GetElementType();
			}
			return type;
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00057F88 File Offset: 0x00056188
		public virtual string[] GetEnumNames()
		{
			if (!this.IsEnum)
			{
				throw new ArgumentException(Environment.GetResourceString("Type provided must be an Enum."), "enumType");
			}
			string[] array;
			Array array2;
			this.GetEnumData(out array, out array2);
			return array;
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00057FBD File Offset: 0x000561BD
		public virtual Array GetEnumValues()
		{
			if (!this.IsEnum)
			{
				throw new ArgumentException(Environment.GetResourceString("Type provided must be an Enum."), "enumType");
			}
			throw new NotImplementedException();
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00057FE4 File Offset: 0x000561E4
		private Array GetEnumRawConstantValues()
		{
			string[] array;
			Array array2;
			this.GetEnumData(out array, out array2);
			return array2;
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00057FFC File Offset: 0x000561FC
		private void GetEnumData(out string[] enumNames, out Array enumValues)
		{
			FieldInfo[] fields = this.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			object[] array = new object[fields.Length];
			string[] array2 = new string[fields.Length];
			for (int i = 0; i < fields.Length; i++)
			{
				array2[i] = fields[i].Name;
				array[i] = fields[i].GetRawConstantValue();
			}
			IComparer @default = Comparer.Default;
			for (int j = 1; j < array.Length; j++)
			{
				int num = j;
				string text = array2[j];
				object obj = array[j];
				bool flag = false;
				while (@default.Compare(array[num - 1], obj) > 0)
				{
					array2[num] = array2[num - 1];
					array[num] = array[num - 1];
					num--;
					flag = true;
					if (num == 0)
					{
						break;
					}
				}
				if (flag)
				{
					array2[num] = text;
					array[num] = obj;
				}
			}
			enumNames = array2;
			enumValues = array;
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x000580C8 File Offset: 0x000562C8
		public virtual Type GetEnumUnderlyingType()
		{
			if (!this.IsEnum)
			{
				throw new ArgumentException(Environment.GetResourceString("Type provided must be an Enum."), "enumType");
			}
			FieldInfo[] fields = this.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (fields == null || fields.Length != 1)
			{
				throw new ArgumentException(Environment.GetResourceString("The Enum type should contain one and only one instance field."), "enumType");
			}
			return fields[0].FieldType;
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x00058124 File Offset: 0x00056324
		public virtual bool IsEnumDefined(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!this.IsEnum)
			{
				throw new ArgumentException(Environment.GetResourceString("Type provided must be an Enum."), "enumType");
			}
			Type type = value.GetType();
			if (type.IsEnum)
			{
				if (!type.IsEquivalentTo(this))
				{
					throw new ArgumentException(Environment.GetResourceString("Object must be the same type as the enum. The type passed in was '{0}'; the enum type was '{1}'.", new object[]
					{
						type.ToString(),
						this.ToString()
					}));
				}
				type = type.GetEnumUnderlyingType();
			}
			if (type == typeof(string))
			{
				return Array.IndexOf<object>(this.GetEnumNames(), value) >= 0;
			}
			if (Type.IsIntegerType(type))
			{
				Type enumUnderlyingType = this.GetEnumUnderlyingType();
				if (enumUnderlyingType.GetTypeCodeImpl() != type.GetTypeCodeImpl())
				{
					throw new ArgumentException(Environment.GetResourceString("Enum underlying type and the object must be same type or object must be a String. Type passed in was '{0}'; the enum underlying type was '{1}'.", new object[]
					{
						type.ToString(),
						enumUnderlyingType.ToString()
					}));
				}
				return Type.BinarySearch(this.GetEnumRawConstantValues(), value) >= 0;
			}
			else
			{
				if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
				{
					throw new ArgumentException(Environment.GetResourceString("Enum underlying type and the object must be same type or object must be a String. Type passed in was '{0}'; the enum underlying type was '{1}'.", new object[]
					{
						type.ToString(),
						this.GetEnumUnderlyingType()
					}));
				}
				throw new InvalidOperationException(Environment.GetResourceString("Unknown enum type."));
			}
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x00058260 File Offset: 0x00056460
		public virtual string GetEnumName(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!this.IsEnum)
			{
				throw new ArgumentException(Environment.GetResourceString("Type provided must be an Enum."), "enumType");
			}
			Type type = value.GetType();
			if (!type.IsEnum && !Type.IsIntegerType(type))
			{
				throw new ArgumentException(Environment.GetResourceString("The value passed in must be an enum base or an underlying type for an enum, such as an Int32."), "value");
			}
			int num = Type.BinarySearch(this.GetEnumRawConstantValues(), value);
			if (num >= 0)
			{
				return this.GetEnumNames()[num];
			}
			return null;
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x000582E0 File Offset: 0x000564E0
		private static int BinarySearch(Array array, object value)
		{
			ulong[] array2 = new ulong[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = Enum.ToUInt64(array.GetValue(i));
			}
			ulong num = Enum.ToUInt64(value);
			return Array.BinarySearch<ulong>(array2, num);
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x00058328 File Offset: 0x00056528
		internal static bool IsIntegerType(Type t)
		{
			return t == typeof(int) || t == typeof(short) || t == typeof(ushort) || t == typeof(byte) || t == typeof(sbyte) || t == typeof(uint) || t == typeof(long) || t == typeof(ulong) || t == typeof(char) || t == typeof(bool);
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool IsSecurityCritical
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060015C5 RID: 5573 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool IsSecuritySafeCritical
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool IsSecurityTransparent
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060015C7 RID: 5575 RVA: 0x000583F0 File Offset: 0x000565F0
		internal bool NeedsReflectionSecurityCheck
		{
			get
			{
				if (!this.IsVisible)
				{
					return true;
				}
				if (this.IsSecurityCritical && !this.IsSecuritySafeCritical)
				{
					return true;
				}
				if (this.IsGenericType)
				{
					Type[] genericArguments = this.GetGenericArguments();
					for (int i = 0; i < genericArguments.Length; i++)
					{
						if (genericArguments[i].NeedsReflectionSecurityCheck)
						{
							return true;
						}
					}
				}
				else if (this.IsArray || this.IsPointer)
				{
					return this.GetElementType().NeedsReflectionSecurityCheck;
				}
				return false;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060015C8 RID: 5576
		public abstract Type UnderlyingSystemType { get; }

		// Token: 0x060015C9 RID: 5577 RVA: 0x00058464 File Offset: 0x00056664
		[ComVisible(true)]
		public virtual bool IsSubclassOf(Type c)
		{
			Type type = this;
			if (type == c)
			{
				return false;
			}
			while (type != null)
			{
				if (type == c)
				{
					return true;
				}
				type = type.BaseType;
			}
			return false;
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x0005849A File Offset: 0x0005669A
		public virtual bool IsInstanceOfType(object o)
		{
			return o != null && this.IsAssignableFrom(o.GetType());
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x000584B0 File Offset: 0x000566B0
		public virtual bool IsAssignableFrom(Type c)
		{
			if (c == null)
			{
				return false;
			}
			if (this == c)
			{
				return true;
			}
			RuntimeType runtimeType = this.UnderlyingSystemType as RuntimeType;
			if (runtimeType != null)
			{
				return runtimeType.IsAssignableFrom(c);
			}
			if (c.IsSubclassOf(this))
			{
				return true;
			}
			if (this.IsInterface)
			{
				return c.ImplementInterface(this);
			}
			if (this.IsGenericParameter)
			{
				Type[] genericParameterConstraints = this.GetGenericParameterConstraints();
				for (int i = 0; i < genericParameterConstraints.Length; i++)
				{
					if (!genericParameterConstraints[i].IsAssignableFrom(c))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x00058538 File Offset: 0x00056738
		public virtual bool IsEquivalentTo(Type other)
		{
			return this == other;
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x00058544 File Offset: 0x00056744
		internal bool ImplementInterface(Type ifaceType)
		{
			Type type = this;
			while (type != null)
			{
				Type[] interfaces = type.GetInterfaces();
				if (interfaces != null)
				{
					for (int i = 0; i < interfaces.Length; i++)
					{
						if (interfaces[i] == ifaceType || (interfaces[i] != null && interfaces[i].ImplementInterface(ifaceType)))
						{
							return true;
						}
					}
				}
				type = type.BaseType;
			}
			return false;
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x000585A1 File Offset: 0x000567A1
		internal string FormatTypeName()
		{
			return this.FormatTypeName(false);
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x0002126B File Offset: 0x0001F46B
		internal virtual string FormatTypeName(bool serialization)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x000585AA File Offset: 0x000567AA
		public override string ToString()
		{
			return "Type: " + this.Name;
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x000585BC File Offset: 0x000567BC
		public static Type[] GetTypeArray(object[] args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			Type[] array = new Type[args.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (args[i] == null)
				{
					throw new ArgumentNullException();
				}
				array[i] = args[i].GetType();
			}
			return array;
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x00058605 File Offset: 0x00056805
		public override bool Equals(object o)
		{
			return o != null && this.Equals(o as Type);
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x00058618 File Offset: 0x00056818
		public virtual bool Equals(Type o)
		{
			return o != null && this.UnderlyingSystemType == o.UnderlyingSystemType;
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x0003CBCA File Offset: 0x0003ADCA
		public static bool operator ==(Type left, Type right)
		{
			return left == right;
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x0003CBD0 File Offset: 0x0003ADD0
		public static bool operator !=(Type left, Type right)
		{
			return left != right;
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x00058630 File Offset: 0x00056830
		public override int GetHashCode()
		{
			Type underlyingSystemType = this.UnderlyingSystemType;
			if (underlyingSystemType != this)
			{
				return underlyingSystemType.GetHashCode();
			}
			return base.GetHashCode();
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x0005740B File Offset: 0x0005560B
		[ComVisible(true)]
		public virtual InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x00033A19 File Offset: 0x00031C19
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x0002126B File Offset: 0x0001F46B
		void _Type.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x0002126B File Offset: 0x0001F46B
		void _Type.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x0002126B File Offset: 0x0001F46B
		void _Type.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x0002126B File Offset: 0x0001F46B
		void _Type.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool IsSZArray
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060015DE RID: 5598
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Type internal_from_name(string name, bool throwOnError, bool ignoreCase);

		// Token: 0x060015DF RID: 5599 RVA: 0x00058655 File Offset: 0x00056855
		public static Type GetType(string typeName)
		{
			return Type.GetType(typeName, false, false);
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x0005865F File Offset: 0x0005685F
		public static Type GetType(string typeName, bool throwOnError)
		{
			return Type.GetType(typeName, throwOnError, false);
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x0005866C File Offset: 0x0005686C
		public static Type GetType(string typeName, bool throwOnError, bool ignoreCase)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("TypeName");
			}
			if (typeName == string.Empty)
			{
				if (throwOnError)
				{
					throw new TypeLoadException("A null or zero length string does not represent a valid Type.");
				}
				return null;
			}
			else
			{
				Type type = Type.internal_from_name(typeName, throwOnError, ignoreCase);
				if (throwOnError && type == null)
				{
					throw new TypeLoadException("Error loading '" + typeName + "'");
				}
				return type;
			}
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x000586D0 File Offset: 0x000568D0
		public static Type ReflectionOnlyGetType(string typeName, bool throwIfNotFound, bool ignoreCase)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (typeName == string.Empty && throwIfNotFound)
			{
				throw new TypeLoadException("A null or zero length string does not represent a valid Type");
			}
			int num = typeName.IndexOf(',');
			if (num < 0 || num == 0 || num == typeName.Length - 1)
			{
				throw new ArgumentException("Assembly qualifed type name is required", "typeName");
			}
			string text = typeName.Substring(num + 1);
			Assembly assembly;
			try
			{
				assembly = Assembly.ReflectionOnlyLoad(text);
			}
			catch
			{
				if (throwIfNotFound)
				{
					throw;
				}
				return null;
			}
			return assembly.GetType(typeName.Substring(0, num), throwIfNotFound, ignoreCase);
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x00058770 File Offset: 0x00056970
		internal virtual Type InternalResolve()
		{
			return this.UnderlyingSystemType;
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x0002126B File Offset: 0x0001F46B
		internal virtual Type RuntimeResolve()
		{
			throw new NotImplementedException();
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00003B29 File Offset: 0x00001D29
		internal virtual bool IsUserType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x00058778 File Offset: 0x00056978
		internal virtual MethodInfo GetMethod(MethodInfo fromNoninstanciated)
		{
			throw new InvalidOperationException("can only be called in generic type");
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x00058778 File Offset: 0x00056978
		internal virtual ConstructorInfo GetConstructor(ConstructorInfo fromNoninstanciated)
		{
			throw new InvalidOperationException("can only be called in generic type");
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x00058778 File Offset: 0x00056978
		internal virtual FieldInfo GetField(FieldInfo fromNoninstanciated)
		{
			throw new InvalidOperationException("can only be called in generic type");
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00058784 File Offset: 0x00056984
		public static Type GetTypeFromHandle(RuntimeTypeHandle handle)
		{
			if (handle.Value == IntPtr.Zero)
			{
				return null;
			}
			return Type.internal_from_handle(handle.Value);
		}

		// Token: 0x060015EA RID: 5610
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Type internal_from_handle(IntPtr handle);

		// Token: 0x04000BA8 RID: 2984
		public static readonly MemberFilter FilterAttribute = new MemberFilter(__Filters.Instance.FilterAttribute);

		// Token: 0x04000BA9 RID: 2985
		public static readonly MemberFilter FilterName = new MemberFilter(__Filters.Instance.FilterName);

		// Token: 0x04000BAA RID: 2986
		public static readonly MemberFilter FilterNameIgnoreCase = new MemberFilter(__Filters.Instance.FilterIgnoreCase);

		// Token: 0x04000BAB RID: 2987
		public static readonly object Missing = global::System.Reflection.Missing.Value;

		// Token: 0x04000BAC RID: 2988
		public static readonly char Delimiter = '.';

		// Token: 0x04000BAD RID: 2989
		public static readonly Type[] EmptyTypes = EmptyArray<Type>.Value;

		// Token: 0x04000BAE RID: 2990
		private static Binder defaultBinder;

		// Token: 0x04000BAF RID: 2991
		private const BindingFlags DefaultLookup = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

		// Token: 0x04000BB0 RID: 2992
		internal const BindingFlags DeclaredOnlyLookup = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x04000BB1 RID: 2993
		internal RuntimeTypeHandle _impl;
	}
}
