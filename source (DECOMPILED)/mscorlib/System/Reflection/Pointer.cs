using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Reflection
{
	// Token: 0x020002FB RID: 763
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Serializable]
	public sealed class Pointer : ISerializable
	{
		// Token: 0x06002103 RID: 8451 RVA: 0x00002111 File Offset: 0x00000311
		private Pointer()
		{
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x0007F0C8 File Offset: 0x0007D2C8
		[SecurityCritical]
		private Pointer(SerializationInfo info, StreamingContext context)
		{
			this._ptr = ((IntPtr)info.GetValue("_ptr", typeof(IntPtr))).ToPointer();
			this._ptrType = (RuntimeType)info.GetValue("_ptrType", typeof(RuntimeType));
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x0007F124 File Offset: 0x0007D324
		[SecurityCritical]
		public unsafe static object Box(void* ptr, Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (!type.IsPointer)
			{
				throw new ArgumentException(Environment.GetResourceString("Type must be a Pointer."), "ptr");
			}
			RuntimeType runtimeType = type as RuntimeType;
			if (runtimeType == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Type must be a Pointer."), "ptr");
			}
			return new Pointer
			{
				_ptr = ptr,
				_ptrType = runtimeType
			};
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x0007F19A File Offset: 0x0007D39A
		[SecurityCritical]
		public unsafe static void* Unbox(object ptr)
		{
			if (!(ptr is Pointer))
			{
				throw new ArgumentException(Environment.GetResourceString("Type must be a Pointer."), "ptr");
			}
			return ((Pointer)ptr)._ptr;
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x0007F1C4 File Offset: 0x0007D3C4
		internal RuntimeType GetPointerType()
		{
			return this._ptrType;
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0007F1CC File Offset: 0x0007D3CC
		[SecurityCritical]
		internal object GetPointerValue()
		{
			return (IntPtr)this._ptr;
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x0007F1DE File Offset: 0x0007D3DE
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("_ptr", new IntPtr(this._ptr));
			info.AddValue("_ptrType", this._ptrType);
		}

		// Token: 0x040012A1 RID: 4769
		[SecurityCritical]
		private unsafe void* _ptr;

		// Token: 0x040012A2 RID: 4770
		private RuntimeType _ptrType;
	}
}
