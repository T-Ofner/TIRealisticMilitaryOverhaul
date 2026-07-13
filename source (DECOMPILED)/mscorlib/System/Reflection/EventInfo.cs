using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mono;

namespace System.Reflection
{
	// Token: 0x02000315 RID: 789
	[ComDefaultInterface(typeof(_EventInfo))]
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public abstract class EventInfo : MemberInfo, _EventInfo
	{
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600227F RID: 8831
		public abstract EventAttributes Attributes { get; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x00081ABC File Offset: 0x0007FCBC
		public virtual Type EventHandlerType
		{
			get
			{
				ParameterInfo[] parametersInternal = this.GetAddMethod(true).GetParametersInternal();
				if (parametersInternal.Length != 0)
				{
					return parametersInternal[0].ParameterType;
				}
				return null;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x00003B29 File Offset: 0x00001D29
		public virtual bool IsMulticast
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06002282 RID: 8834 RVA: 0x00081AE4 File Offset: 0x0007FCE4
		public bool IsSpecialName
		{
			get
			{
				return (this.Attributes & EventAttributes.SpecialName) > EventAttributes.None;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x0001EFC9 File Offset: 0x0001D1C9
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Event;
			}
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x00081AF8 File Offset: 0x0007FCF8
		[DebuggerStepThrough]
		[DebuggerHidden]
		public virtual void AddEventHandler(object target, Delegate handler)
		{
			if (this.cached_add_event == null)
			{
				MethodInfo addMethod = this.GetAddMethod();
				if (addMethod == null)
				{
					throw new InvalidOperationException("Cannot add a handler to an event that doesn't have a visible add method");
				}
				if (addMethod.DeclaringType.IsValueType)
				{
					if (target == null && !addMethod.IsStatic)
					{
						throw new TargetException("Cannot add a handler to a non static event with a null target");
					}
					addMethod.Invoke(target, new object[] { handler });
					return;
				}
				else
				{
					this.cached_add_event = EventInfo.CreateAddEventDelegate(addMethod);
				}
			}
			this.cached_add_event(target, handler);
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x00081B77 File Offset: 0x0007FD77
		public MethodInfo GetAddMethod()
		{
			return this.GetAddMethod(false);
		}

		// Token: 0x06002287 RID: 8839
		public abstract MethodInfo GetAddMethod(bool nonPublic);

		// Token: 0x06002288 RID: 8840 RVA: 0x00081B80 File Offset: 0x0007FD80
		public MethodInfo GetRaiseMethod()
		{
			return this.GetRaiseMethod(false);
		}

		// Token: 0x06002289 RID: 8841
		public abstract MethodInfo GetRaiseMethod(bool nonPublic);

		// Token: 0x0600228A RID: 8842 RVA: 0x00081B89 File Offset: 0x0007FD89
		public MethodInfo GetRemoveMethod()
		{
			return this.GetRemoveMethod(false);
		}

		// Token: 0x0600228B RID: 8843
		public abstract MethodInfo GetRemoveMethod(bool nonPublic);

		// Token: 0x0600228C RID: 8844 RVA: 0x00081B92 File Offset: 0x0007FD92
		public virtual MethodInfo[] GetOtherMethods(bool nonPublic)
		{
			return EmptyArray<MethodInfo>.Value;
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x00081B99 File Offset: 0x0007FD99
		public MethodInfo[] GetOtherMethods()
		{
			return this.GetOtherMethods(false);
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x00081BA2 File Offset: 0x0007FDA2
		[DebuggerStepThrough]
		[DebuggerHidden]
		public virtual void RemoveEventHandler(object target, Delegate handler)
		{
			MethodInfo removeMethod = this.GetRemoveMethod();
			if (removeMethod == null)
			{
				throw new InvalidOperationException("Cannot remove a handler to an event that doesn't have a visible remove method");
			}
			removeMethod.Invoke(target, new object[] { handler });
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x0004BD58 File Offset: 0x00049F58
		public override bool Equals(object obj)
		{
			return obj == this;
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x0007EC31 File Offset: 0x0007CE31
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x00080649 File Offset: 0x0007E849
		public static bool operator ==(EventInfo left, EventInfo right)
		{
			return left == right || (!((left == null) ^ (right == null)) && left.Equals(right));
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x00080665 File Offset: 0x0007E865
		public static bool operator !=(EventInfo left, EventInfo right)
		{
			return left != right && (((left == null) ^ (right == null)) || !left.Equals(right));
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EventInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x00033A19 File Offset: 0x00031C19
		Type _EventInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EventInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EventInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EventInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x00081BCF File Offset: 0x0007FDCF
		private static void AddEventFrame<T, D>(EventInfo.AddEvent<T, D> addEvent, object obj, object dele)
		{
			if (obj == null)
			{
				throw new TargetException("Cannot add a handler to a non static event with a null target");
			}
			if (!(obj is T))
			{
				throw new TargetException("Object doesn't match target");
			}
			addEvent((T)((object)obj), (D)((object)dele));
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x00081C04 File Offset: 0x0007FE04
		private static void StaticAddEventAdapterFrame<D>(EventInfo.StaticAddEvent<D> addEvent, object obj, object dele)
		{
			addEvent((D)((object)dele));
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x00081C14 File Offset: 0x0007FE14
		private static EventInfo.AddEventAdapter CreateAddEventDelegate(MethodInfo method)
		{
			Type[] array;
			Type type;
			string text;
			if (method.IsStatic)
			{
				array = new Type[] { method.GetParametersInternal()[0].ParameterType };
				type = typeof(EventInfo.StaticAddEvent<>);
				text = "StaticAddEventAdapterFrame";
			}
			else
			{
				array = new Type[]
				{
					method.DeclaringType,
					method.GetParametersInternal()[0].ParameterType
				};
				type = typeof(EventInfo.AddEvent<, >);
				text = "AddEventFrame";
			}
			object obj = Delegate.CreateDelegate(type.MakeGenericType(array), method);
			MethodInfo methodInfo = typeof(EventInfo).GetMethod(text, BindingFlags.Static | BindingFlags.NonPublic);
			methodInfo = methodInfo.MakeGenericMethod(array);
			return (EventInfo.AddEventAdapter)Delegate.CreateDelegate(typeof(EventInfo.AddEventAdapter), obj, methodInfo, true);
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600229B RID: 8859 RVA: 0x00081CC7 File Offset: 0x0007FEC7
		public virtual MethodInfo AddMethod
		{
			get
			{
				return this.GetAddMethod(true);
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x00081CD0 File Offset: 0x0007FED0
		public virtual MethodInfo RaiseMethod
		{
			get
			{
				return this.GetRaiseMethod(true);
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x0600229D RID: 8861 RVA: 0x00081CD9 File Offset: 0x0007FED9
		public virtual MethodInfo RemoveMethod
		{
			get
			{
				return this.GetRemoveMethod(true);
			}
		}

		// Token: 0x0600229E RID: 8862
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern EventInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle);

		// Token: 0x0600229F RID: 8863 RVA: 0x00081CE2 File Offset: 0x0007FEE2
		internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle)
		{
			if (handle.Value == IntPtr.Zero)
			{
				throw new ArgumentException("The handle is invalid.");
			}
			return EventInfo.internal_from_handle_type(handle.Value, IntPtr.Zero);
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x00081D14 File Offset: 0x0007FF14
		internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle, RuntimeTypeHandle reflectedType)
		{
			if (handle.Value == IntPtr.Zero)
			{
				throw new ArgumentException("The handle is invalid.");
			}
			EventInfo eventInfo = EventInfo.internal_from_handle_type(handle.Value, reflectedType.Value);
			if (eventInfo == null)
			{
				throw new ArgumentException("The event handle and the type handle are incompatible.");
			}
			return eventInfo;
		}

		// Token: 0x04001317 RID: 4887
		private EventInfo.AddEventAdapter cached_add_event;

		// Token: 0x02000316 RID: 790
		// (Invoke) Token: 0x060022A2 RID: 8866
		private delegate void AddEventAdapter(object _this, Delegate dele);

		// Token: 0x02000317 RID: 791
		// (Invoke) Token: 0x060022A6 RID: 8870
		private delegate void AddEvent<T, D>(T _this, D dele);

		// Token: 0x02000318 RID: 792
		// (Invoke) Token: 0x060022AA RID: 8874
		private delegate void StaticAddEvent<D>(D dele);
	}
}
