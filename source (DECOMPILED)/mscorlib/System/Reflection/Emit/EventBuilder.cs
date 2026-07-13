using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x02000356 RID: 854
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_EventBuilder))]
	[ClassInterface(ClassInterfaceType.None)]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class EventBuilder : _EventBuilder
	{
		// Token: 0x06002646 RID: 9798 RVA: 0x00088C26 File Offset: 0x00086E26
		internal EventBuilder(TypeBuilder tb, string eventName, EventAttributes eventAttrs, Type eventType)
		{
			this.name = eventName;
			this.attrs = eventAttrs;
			this.type = eventType;
			this.typeb = tb;
			this.table_idx = this.get_next_table_index(this, 20, true);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x00088C5B File Offset: 0x00086E5B
		internal int get_next_table_index(object obj, int table, bool inc)
		{
			return this.typeb.get_next_table_index(obj, table, inc);
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x00088C6C File Offset: 0x00086E6C
		public void AddOtherMethod(MethodBuilder mdBuilder)
		{
			if (mdBuilder == null)
			{
				throw new ArgumentNullException("mdBuilder");
			}
			this.RejectIfCreated();
			if (this.other_methods != null)
			{
				MethodBuilder[] array = new MethodBuilder[this.other_methods.Length + 1];
				this.other_methods.CopyTo(array, 0);
				this.other_methods = array;
			}
			else
			{
				this.other_methods = new MethodBuilder[1];
			}
			this.other_methods[this.other_methods.Length - 1] = mdBuilder;
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x00088CDF File Offset: 0x00086EDF
		public EventToken GetEventToken()
		{
			return new EventToken(335544320 | this.table_idx);
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x00088CF2 File Offset: 0x00086EF2
		public void SetAddOnMethod(MethodBuilder mdBuilder)
		{
			if (mdBuilder == null)
			{
				throw new ArgumentNullException("mdBuilder");
			}
			this.RejectIfCreated();
			this.add_method = mdBuilder;
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x00088D15 File Offset: 0x00086F15
		public void SetRaiseMethod(MethodBuilder mdBuilder)
		{
			if (mdBuilder == null)
			{
				throw new ArgumentNullException("mdBuilder");
			}
			this.RejectIfCreated();
			this.raise_method = mdBuilder;
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x00088D38 File Offset: 0x00086F38
		public void SetRemoveOnMethod(MethodBuilder mdBuilder)
		{
			if (mdBuilder == null)
			{
				throw new ArgumentNullException("mdBuilder");
			}
			this.RejectIfCreated();
			this.remove_method = mdBuilder;
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x00088D5C File Offset: 0x00086F5C
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			if (customBuilder == null)
			{
				throw new ArgumentNullException("customBuilder");
			}
			this.RejectIfCreated();
			if (customBuilder.Ctor.ReflectedType.FullName == "System.Runtime.CompilerServices.SpecialNameAttribute")
			{
				this.attrs |= EventAttributes.SpecialName;
				return;
			}
			if (this.cattrs != null)
			{
				CustomAttributeBuilder[] array = new CustomAttributeBuilder[this.cattrs.Length + 1];
				this.cattrs.CopyTo(array, 0);
				array[this.cattrs.Length] = customBuilder;
				this.cattrs = array;
				return;
			}
			this.cattrs = new CustomAttributeBuilder[1];
			this.cattrs[0] = customBuilder;
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x00088DF9 File Offset: 0x00086FF9
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			if (con == null)
			{
				throw new ArgumentNullException("con");
			}
			if (binaryAttribute == null)
			{
				throw new ArgumentNullException("binaryAttribute");
			}
			this.SetCustomAttribute(new CustomAttributeBuilder(con, binaryAttribute));
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x00088E2A File Offset: 0x0008702A
		private void RejectIfCreated()
		{
			if (this.typeb.is_created)
			{
				throw new InvalidOperationException("Type definition of the method is complete.");
			}
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EventBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EventBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002652 RID: 9810 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EventBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EventBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal EventBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040013FB RID: 5115
		internal string name;

		// Token: 0x040013FC RID: 5116
		private Type type;

		// Token: 0x040013FD RID: 5117
		private TypeBuilder typeb;

		// Token: 0x040013FE RID: 5118
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x040013FF RID: 5119
		internal MethodBuilder add_method;

		// Token: 0x04001400 RID: 5120
		internal MethodBuilder remove_method;

		// Token: 0x04001401 RID: 5121
		internal MethodBuilder raise_method;

		// Token: 0x04001402 RID: 5122
		internal MethodBuilder[] other_methods;

		// Token: 0x04001403 RID: 5123
		internal EventAttributes attrs;

		// Token: 0x04001404 RID: 5124
		private int table_idx;
	}
}
