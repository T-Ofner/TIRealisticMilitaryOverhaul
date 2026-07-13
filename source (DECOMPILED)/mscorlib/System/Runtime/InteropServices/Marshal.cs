using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Mono.Interop;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200091F RID: 2335
	public static class Marshal
	{
		// Token: 0x0600560A RID: 22026
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int AddRefInternal(IntPtr pUnk);

		// Token: 0x0600560B RID: 22027 RVA: 0x001298E6 File Offset: 0x00127AE6
		public static int AddRef(IntPtr pUnk)
		{
			if (pUnk == IntPtr.Zero)
			{
				throw new ArgumentException("Value cannot be null.", "pUnk");
			}
			return Marshal.AddRefInternal(pUnk);
		}

		// Token: 0x0600560C RID: 22028 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO]
		public static bool AreComObjectsAvailableForCleanup()
		{
			return false;
		}

		// Token: 0x0600560D RID: 22029 RVA: 0x0012990B File Offset: 0x00127B0B
		[MonoTODO]
		public static void CleanupUnusedObjectsInCurrentContext()
		{
			if (Environment.IsRunningOnWindows)
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x0600560E RID: 22030
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr AllocCoTaskMem(int cb);

		// Token: 0x0600560F RID: 22031
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr AllocCoTaskMemSize(UIntPtr sizet);

		// Token: 0x06005610 RID: 22032
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr AllocHGlobal(IntPtr cb);

		// Token: 0x06005611 RID: 22033 RVA: 0x0012991A File Offset: 0x00127B1A
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public static IntPtr AllocHGlobal(int cb)
		{
			return Marshal.AllocHGlobal((IntPtr)cb);
		}

		// Token: 0x06005612 RID: 22034 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static object BindToMoniker(string monikerName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005613 RID: 22035 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static void ChangeWrapperHandleStrength(object otp, bool fIsWeak)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005614 RID: 22036
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void copy_to_unmanaged(Array source, int startIndex, IntPtr destination, int length);

		// Token: 0x06005615 RID: 22037
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void copy_from_unmanaged(IntPtr source, int startIndex, Array destination, int length);

		// Token: 0x06005616 RID: 22038 RVA: 0x00129927 File Offset: 0x00127B27
		public static void Copy(byte[] source, int startIndex, IntPtr destination, int length)
		{
			Marshal.copy_to_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005617 RID: 22039 RVA: 0x00129927 File Offset: 0x00127B27
		public static void Copy(char[] source, int startIndex, IntPtr destination, int length)
		{
			Marshal.copy_to_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005618 RID: 22040 RVA: 0x00129927 File Offset: 0x00127B27
		public static void Copy(short[] source, int startIndex, IntPtr destination, int length)
		{
			Marshal.copy_to_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005619 RID: 22041 RVA: 0x00129927 File Offset: 0x00127B27
		public static void Copy(int[] source, int startIndex, IntPtr destination, int length)
		{
			Marshal.copy_to_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x0600561A RID: 22042 RVA: 0x00129927 File Offset: 0x00127B27
		public static void Copy(long[] source, int startIndex, IntPtr destination, int length)
		{
			Marshal.copy_to_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x0600561B RID: 22043 RVA: 0x00129927 File Offset: 0x00127B27
		public static void Copy(float[] source, int startIndex, IntPtr destination, int length)
		{
			Marshal.copy_to_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x0600561C RID: 22044 RVA: 0x00129927 File Offset: 0x00127B27
		public static void Copy(double[] source, int startIndex, IntPtr destination, int length)
		{
			Marshal.copy_to_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x0600561D RID: 22045 RVA: 0x00129927 File Offset: 0x00127B27
		public static void Copy(IntPtr[] source, int startIndex, IntPtr destination, int length)
		{
			Marshal.copy_to_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x0600561E RID: 22046 RVA: 0x00129932 File Offset: 0x00127B32
		public static void Copy(IntPtr source, byte[] destination, int startIndex, int length)
		{
			Marshal.copy_from_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x0600561F RID: 22047 RVA: 0x00129932 File Offset: 0x00127B32
		public static void Copy(IntPtr source, char[] destination, int startIndex, int length)
		{
			Marshal.copy_from_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005620 RID: 22048 RVA: 0x00129932 File Offset: 0x00127B32
		public static void Copy(IntPtr source, short[] destination, int startIndex, int length)
		{
			Marshal.copy_from_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005621 RID: 22049 RVA: 0x00129932 File Offset: 0x00127B32
		public static void Copy(IntPtr source, int[] destination, int startIndex, int length)
		{
			Marshal.copy_from_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005622 RID: 22050 RVA: 0x00129932 File Offset: 0x00127B32
		public static void Copy(IntPtr source, long[] destination, int startIndex, int length)
		{
			Marshal.copy_from_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005623 RID: 22051 RVA: 0x00129932 File Offset: 0x00127B32
		public static void Copy(IntPtr source, float[] destination, int startIndex, int length)
		{
			Marshal.copy_from_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005624 RID: 22052 RVA: 0x00129932 File Offset: 0x00127B32
		public static void Copy(IntPtr source, double[] destination, int startIndex, int length)
		{
			Marshal.copy_from_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005625 RID: 22053 RVA: 0x00129932 File Offset: 0x00127B32
		public static void Copy(IntPtr source, IntPtr[] destination, int startIndex, int length)
		{
			Marshal.copy_from_unmanaged(source, startIndex, destination, length);
		}

		// Token: 0x06005626 RID: 22054 RVA: 0x0002126B File Offset: 0x0001F46B
		public static IntPtr CreateAggregatedObject(IntPtr pOuter, object o)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005627 RID: 22055 RVA: 0x0012993D File Offset: 0x00127B3D
		public static IntPtr CreateAggregatedObject<T>(IntPtr pOuter, T o)
		{
			return Marshal.CreateAggregatedObject(pOuter, o);
		}

		// Token: 0x06005628 RID: 22056 RVA: 0x0012994C File Offset: 0x00127B4C
		public static object CreateWrapperOfType(object o, Type t)
		{
			__ComObject _ComObject = o as __ComObject;
			if (_ComObject == null)
			{
				throw new ArgumentException("o must derive from __ComObject", "o");
			}
			if (t == null)
			{
				throw new ArgumentNullException("t");
			}
			foreach (Type type in o.GetType().GetInterfaces())
			{
				if (type.IsImport && _ComObject.GetInterface(type) == IntPtr.Zero)
				{
					throw new InvalidCastException();
				}
			}
			return ComInteropProxy.GetProxy(_ComObject.IUnknown, t).GetTransparentProxy();
		}

		// Token: 0x06005629 RID: 22057 RVA: 0x001299D7 File Offset: 0x00127BD7
		public static TWrapper CreateWrapperOfType<T, TWrapper>(T o)
		{
			return (TWrapper)((object)Marshal.CreateWrapperOfType(o, typeof(TWrapper)));
		}

		// Token: 0x0600562A RID: 22058
		[ComVisible(true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void DestroyStructure(IntPtr ptr, Type structuretype);

		// Token: 0x0600562B RID: 22059 RVA: 0x001299F3 File Offset: 0x00127BF3
		public static void DestroyStructure<T>(IntPtr ptr)
		{
			Marshal.DestroyStructure(ptr, typeof(T));
		}

		// Token: 0x0600562C RID: 22060
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void FreeBSTR(IntPtr ptr);

		// Token: 0x0600562D RID: 22061
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void FreeCoTaskMem(IntPtr ptr);

		// Token: 0x0600562E RID: 22062
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void FreeHGlobal(IntPtr hglobal);

		// Token: 0x0600562F RID: 22063 RVA: 0x00129A08 File Offset: 0x00127C08
		private static void ClearBSTR(IntPtr ptr)
		{
			int num = Marshal.ReadInt32(ptr, -4);
			for (int i = 0; i < num; i++)
			{
				Marshal.WriteByte(ptr, i, 0);
			}
		}

		// Token: 0x06005630 RID: 22064 RVA: 0x00129A32 File Offset: 0x00127C32
		public static void ZeroFreeBSTR(IntPtr s)
		{
			Marshal.ClearBSTR(s);
			Marshal.FreeBSTR(s);
		}

		// Token: 0x06005631 RID: 22065 RVA: 0x00129A40 File Offset: 0x00127C40
		private static void ClearAnsi(IntPtr ptr)
		{
			int num = 0;
			while (Marshal.ReadByte(ptr, num) != 0)
			{
				Marshal.WriteByte(ptr, num, 0);
				num++;
			}
		}

		// Token: 0x06005632 RID: 22066 RVA: 0x00129A68 File Offset: 0x00127C68
		private static void ClearUnicode(IntPtr ptr)
		{
			int num = 0;
			while (Marshal.ReadInt16(ptr, num) != 0)
			{
				Marshal.WriteInt16(ptr, num, 0);
				num += 2;
			}
		}

		// Token: 0x06005633 RID: 22067 RVA: 0x00129A8E File Offset: 0x00127C8E
		public static void ZeroFreeCoTaskMemAnsi(IntPtr s)
		{
			Marshal.ClearAnsi(s);
			Marshal.FreeCoTaskMem(s);
		}

		// Token: 0x06005634 RID: 22068 RVA: 0x00129A9C File Offset: 0x00127C9C
		public static void ZeroFreeCoTaskMemUnicode(IntPtr s)
		{
			Marshal.ClearUnicode(s);
			Marshal.FreeCoTaskMem(s);
		}

		// Token: 0x06005635 RID: 22069 RVA: 0x00129A8E File Offset: 0x00127C8E
		public static void ZeroFreeCoTaskMemUTF8(IntPtr s)
		{
			Marshal.ClearAnsi(s);
			Marshal.FreeCoTaskMem(s);
		}

		// Token: 0x06005636 RID: 22070 RVA: 0x00129AAA File Offset: 0x00127CAA
		public static void ZeroFreeGlobalAllocAnsi(IntPtr s)
		{
			Marshal.ClearAnsi(s);
			Marshal.FreeHGlobal(s);
		}

		// Token: 0x06005637 RID: 22071 RVA: 0x00129AB8 File Offset: 0x00127CB8
		public static void ZeroFreeGlobalAllocUnicode(IntPtr s)
		{
			Marshal.ClearUnicode(s);
			Marshal.FreeHGlobal(s);
		}

		// Token: 0x06005638 RID: 22072 RVA: 0x00129AC6 File Offset: 0x00127CC6
		public static Guid GenerateGuidForType(Type type)
		{
			return type.GUID;
		}

		// Token: 0x06005639 RID: 22073 RVA: 0x00129AD0 File Offset: 0x00127CD0
		public static string GenerateProgIdForType(Type type)
		{
			foreach (CustomAttributeData customAttributeData in CustomAttributeData.GetCustomAttributes(type))
			{
				if (customAttributeData.Constructor.DeclaringType.Name == "ProgIdAttribute")
				{
					IList<CustomAttributeTypedArgument> constructorArguments = customAttributeData.ConstructorArguments;
					string text = customAttributeData.ConstructorArguments[0].Value as string;
					if (text == null)
					{
						text = string.Empty;
					}
					return text;
				}
			}
			return type.FullName;
		}

		// Token: 0x0600563A RID: 22074 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static object GetActiveObject(string progID)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600563B RID: 22075
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetCCW(object o, Type T);

		// Token: 0x0600563C RID: 22076 RVA: 0x00129B6C File Offset: 0x00127D6C
		private static IntPtr GetComInterfaceForObjectInternal(object o, Type T)
		{
			if (Marshal.IsComObject(o))
			{
				return ((__ComObject)o).GetInterface(T);
			}
			return Marshal.GetCCW(o, T);
		}

		// Token: 0x0600563D RID: 22077 RVA: 0x00129B8A File Offset: 0x00127D8A
		public static IntPtr GetComInterfaceForObject(object o, Type T)
		{
			IntPtr comInterfaceForObjectInternal = Marshal.GetComInterfaceForObjectInternal(o, T);
			Marshal.AddRef(comInterfaceForObjectInternal);
			return comInterfaceForObjectInternal;
		}

		// Token: 0x0600563E RID: 22078 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static IntPtr GetComInterfaceForObject(object o, Type T, CustomQueryInterfaceMode mode)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600563F RID: 22079 RVA: 0x00129B9A File Offset: 0x00127D9A
		public static IntPtr GetComInterfaceForObject<T, TInterface>(T o)
		{
			return Marshal.GetComInterfaceForObject(o, typeof(T));
		}

		// Token: 0x06005640 RID: 22080 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static IntPtr GetComInterfaceForObjectInContext(object o, Type t)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005641 RID: 22081 RVA: 0x00129BB1 File Offset: 0x00127DB1
		[MonoNotSupported("MSDN states user code should never need to call this method.")]
		public static object GetComObjectData(object obj, object key)
		{
			throw new NotSupportedException("MSDN states user code should never need to call this method.");
		}

		// Token: 0x06005642 RID: 22082
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetComSlotForMethodInfoInternal(MemberInfo m);

		// Token: 0x06005643 RID: 22083 RVA: 0x00129BC0 File Offset: 0x00127DC0
		public static int GetComSlotForMethodInfo(MemberInfo m)
		{
			if (m == null)
			{
				throw new ArgumentNullException("m");
			}
			if (!(m is MethodInfo))
			{
				throw new ArgumentException("The MemberInfo must be an interface method.", "m");
			}
			if (!m.DeclaringType.IsInterface)
			{
				throw new ArgumentException("The MemberInfo must be an interface method.", "m");
			}
			return Marshal.GetComSlotForMethodInfoInternal(m);
		}

		// Token: 0x06005644 RID: 22084 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static int GetEndComSlot(Type t)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005645 RID: 22085 RVA: 0x0002126B File Offset: 0x0001F46B
		[ComVisible(true)]
		[MonoTODO]
		public static IntPtr GetExceptionPointers()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005646 RID: 22086 RVA: 0x00129C1C File Offset: 0x00127E1C
		public static IntPtr GetHINSTANCE(Module m)
		{
			if (m == null)
			{
				throw new ArgumentNullException("m");
			}
			return m.GetHINSTANCE();
		}

		// Token: 0x06005647 RID: 22087 RVA: 0x000C9071 File Offset: 0x000C7271
		public static int GetExceptionCode()
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06005648 RID: 22088 RVA: 0x00129C38 File Offset: 0x00127E38
		public static int GetHRForException(Exception e)
		{
			if (e == null)
			{
				return 0;
			}
			ManagedErrorInfo managedErrorInfo = new ManagedErrorInfo(e);
			Marshal.SetErrorInfo(0, managedErrorInfo);
			return e._HResult;
		}

		// Token: 0x06005649 RID: 22089 RVA: 0x0002126B File Offset: 0x0001F46B
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[MonoTODO]
		public static int GetHRForLastWin32Error()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600564A RID: 22090
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetIDispatchForObjectInternal(object o);

		// Token: 0x0600564B RID: 22091 RVA: 0x00129C5F File Offset: 0x00127E5F
		public static IntPtr GetIDispatchForObject(object o)
		{
			IntPtr idispatchForObjectInternal = Marshal.GetIDispatchForObjectInternal(o);
			Marshal.AddRef(idispatchForObjectInternal);
			return idispatchForObjectInternal;
		}

		// Token: 0x0600564C RID: 22092 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static IntPtr GetIDispatchForObjectInContext(object o)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600564D RID: 22093 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static IntPtr GetITypeInfoForType(Type t)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600564E RID: 22094 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static IntPtr GetIUnknownForObjectInContext(object o)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600564F RID: 22095 RVA: 0x0002126B File Offset: 0x0001F46B
		[Obsolete("This method has been deprecated")]
		[MonoTODO]
		public static IntPtr GetManagedThunkForUnmanagedMethodPtr(IntPtr pfnMethodToWrap, IntPtr pbSignature, int cbSignature)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005650 RID: 22096 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static MemberInfo GetMethodInfoForComSlot(Type t, int slot, ref ComMemberType memberType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005651 RID: 22097
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetIUnknownForObjectInternal(object o);

		// Token: 0x06005652 RID: 22098 RVA: 0x00129C6E File Offset: 0x00127E6E
		public static IntPtr GetIUnknownForObject(object o)
		{
			IntPtr iunknownForObjectInternal = Marshal.GetIUnknownForObjectInternal(o);
			Marshal.AddRef(iunknownForObjectInternal);
			return iunknownForObjectInternal;
		}

		// Token: 0x06005653 RID: 22099 RVA: 0x00129C80 File Offset: 0x00127E80
		public static void GetNativeVariantForObject(object obj, IntPtr pDstNativeVariant)
		{
			Variant variant = default(Variant);
			variant.SetValue(obj);
			Marshal.StructureToPtr<Variant>(variant, pDstNativeVariant, false);
		}

		// Token: 0x06005654 RID: 22100 RVA: 0x00129CA5 File Offset: 0x00127EA5
		public static void GetNativeVariantForObject<T>(T obj, IntPtr pDstNativeVariant)
		{
			Marshal.GetNativeVariantForObject(obj, pDstNativeVariant);
		}

		// Token: 0x06005655 RID: 22101
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern object GetObjectForCCW(IntPtr pUnk);

		// Token: 0x06005656 RID: 22102 RVA: 0x00129CB4 File Offset: 0x00127EB4
		public static object GetObjectForIUnknown(IntPtr pUnk)
		{
			object obj = Marshal.GetObjectForCCW(pUnk);
			if (obj == null)
			{
				obj = ComInteropProxy.GetProxy(pUnk, typeof(__ComObject)).GetTransparentProxy();
			}
			return obj;
		}

		// Token: 0x06005657 RID: 22103 RVA: 0x00129CE4 File Offset: 0x00127EE4
		public static object GetObjectForNativeVariant(IntPtr pSrcNativeVariant)
		{
			return ((Variant)Marshal.PtrToStructure(pSrcNativeVariant, typeof(Variant))).GetValue();
		}

		// Token: 0x06005658 RID: 22104 RVA: 0x00129D10 File Offset: 0x00127F10
		public static T GetObjectForNativeVariant<T>(IntPtr pSrcNativeVariant)
		{
			return (T)((object)((Variant)Marshal.PtrToStructure(pSrcNativeVariant, typeof(Variant))).GetValue());
		}

		// Token: 0x06005659 RID: 22105 RVA: 0x00129D40 File Offset: 0x00127F40
		public static object[] GetObjectsForNativeVariants(IntPtr aSrcNativeVariant, int cVars)
		{
			if (cVars < 0)
			{
				throw new ArgumentOutOfRangeException("cVars", "cVars cannot be a negative number.");
			}
			object[] array = new object[cVars];
			for (int i = 0; i < cVars; i++)
			{
				array[i] = Marshal.GetObjectForNativeVariant((IntPtr)(aSrcNativeVariant.ToInt64() + (long)(i * Marshal.SizeOf(typeof(Variant)))));
			}
			return array;
		}

		// Token: 0x0600565A RID: 22106 RVA: 0x00129D9C File Offset: 0x00127F9C
		public static T[] GetObjectsForNativeVariants<T>(IntPtr aSrcNativeVariant, int cVars)
		{
			if (cVars < 0)
			{
				throw new ArgumentOutOfRangeException("cVars", "cVars cannot be a negative number.");
			}
			T[] array = new T[cVars];
			for (int i = 0; i < cVars; i++)
			{
				array[i] = Marshal.GetObjectForNativeVariant<T>((IntPtr)(aSrcNativeVariant.ToInt64() + (long)(i * Marshal.SizeOf(typeof(Variant)))));
			}
			return array;
		}

		// Token: 0x0600565B RID: 22107 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static int GetStartComSlot(Type t)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600565C RID: 22108 RVA: 0x0002126B File Offset: 0x0001F46B
		[Obsolete("This method has been deprecated")]
		[MonoTODO]
		public static Thread GetThreadFromFiberCookie(int cookie)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600565D RID: 22109 RVA: 0x00129DFC File Offset: 0x00127FFC
		public static object GetTypedObjectForIUnknown(IntPtr pUnk, Type t)
		{
			__ComObject _ComObject = (__ComObject)new ComInteropProxy(pUnk, t).GetTransparentProxy();
			foreach (Type type in t.GetInterfaces())
			{
				if ((type.Attributes & TypeAttributes.Import) == TypeAttributes.Import && _ComObject.GetInterface(type) == IntPtr.Zero)
				{
					return null;
				}
			}
			return _ComObject;
		}

		// Token: 0x0600565E RID: 22110 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static Type GetTypeForITypeInfo(IntPtr piTypeInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600565F RID: 22111 RVA: 0x0002126B File Offset: 0x0001F46B
		[Obsolete]
		[MonoTODO]
		public static string GetTypeInfoName(UCOMITypeInfo pTI)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005660 RID: 22112 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[Obsolete]
		public static Guid GetTypeLibGuid(UCOMITypeLib pTLB)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005661 RID: 22113 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static Guid GetTypeLibGuid(ITypeLib typelib)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005662 RID: 22114 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static Guid GetTypeLibGuidForAssembly(Assembly asm)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005663 RID: 22115 RVA: 0x0002126B File Offset: 0x0001F46B
		[Obsolete]
		[MonoTODO]
		public static int GetTypeLibLcid(UCOMITypeLib pTLB)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005664 RID: 22116 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static int GetTypeLibLcid(ITypeLib typelib)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005665 RID: 22117 RVA: 0x0002126B File Offset: 0x0001F46B
		[Obsolete]
		[MonoTODO]
		public static string GetTypeLibName(UCOMITypeLib pTLB)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005666 RID: 22118 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static string GetTypeLibName(ITypeLib typelib)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005667 RID: 22119 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static void GetTypeLibVersionForAssembly(Assembly inputAssembly, out int majorVersion, out int minorVersion)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005668 RID: 22120 RVA: 0x0002126B File Offset: 0x0001F46B
		[Obsolete("This method has been deprecated")]
		[MonoTODO]
		public static IntPtr GetUnmanagedThunkForManagedMethodPtr(IntPtr pfnMethodToWrap, IntPtr pbSignature, int cbSignature)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005669 RID: 22121 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static bool IsTypeVisibleFromCom(Type t)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600566A RID: 22122 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static int NumParamBytes(MethodInfo m)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600566B RID: 22123 RVA: 0x000C9071 File Offset: 0x000C7271
		public static Type GetTypeFromCLSID(Guid clsid)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600566C RID: 22124 RVA: 0x000C9071 File Offset: 0x000C7271
		public static string GetTypeInfoName(ITypeInfo typeInfo)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600566D RID: 22125 RVA: 0x000C9071 File Offset: 0x000C7271
		public static object GetUniqueObjectForIUnknown(IntPtr unknown)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600566E RID: 22126
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool IsComObject(object o);

		// Token: 0x0600566F RID: 22127
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern int GetLastWin32Error();

		// Token: 0x06005670 RID: 22128
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr OffsetOf(Type t, string fieldName);

		// Token: 0x06005671 RID: 22129 RVA: 0x00129E5D File Offset: 0x0012805D
		public static IntPtr OffsetOf<T>(string fieldName)
		{
			return Marshal.OffsetOf(typeof(T), fieldName);
		}

		// Token: 0x06005672 RID: 22130
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Prelink(MethodInfo m);

		// Token: 0x06005673 RID: 22131
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void PrelinkAll(Type c);

		// Token: 0x06005674 RID: 22132
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern string PtrToStringAnsi(IntPtr ptr);

		// Token: 0x06005675 RID: 22133
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern string PtrToStringAnsi(IntPtr ptr, int len);

		// Token: 0x06005676 RID: 22134 RVA: 0x00129E6F File Offset: 0x0012806F
		public static string PtrToStringUTF8(IntPtr ptr)
		{
			return Marshal.PtrToStringAnsi(ptr);
		}

		// Token: 0x06005677 RID: 22135 RVA: 0x00129E77 File Offset: 0x00128077
		public static string PtrToStringUTF8(IntPtr ptr, int byteLen)
		{
			return Marshal.PtrToStringAnsi(ptr, byteLen);
		}

		// Token: 0x06005678 RID: 22136 RVA: 0x00129E80 File Offset: 0x00128080
		public static string PtrToStringAuto(IntPtr ptr)
		{
			if (Marshal.SystemDefaultCharSize != 2)
			{
				return Marshal.PtrToStringAnsi(ptr);
			}
			return Marshal.PtrToStringUni(ptr);
		}

		// Token: 0x06005679 RID: 22137 RVA: 0x00129E97 File Offset: 0x00128097
		public static string PtrToStringAuto(IntPtr ptr, int len)
		{
			if (Marshal.SystemDefaultCharSize != 2)
			{
				return Marshal.PtrToStringAnsi(ptr, len);
			}
			return Marshal.PtrToStringUni(ptr, len);
		}

		// Token: 0x0600567A RID: 22138
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern string PtrToStringUni(IntPtr ptr);

		// Token: 0x0600567B RID: 22139
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern string PtrToStringUni(IntPtr ptr, int len);

		// Token: 0x0600567C RID: 22140
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern string PtrToStringBSTR(IntPtr ptr);

		// Token: 0x0600567D RID: 22141
		[ComVisible(true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void PtrToStructure(IntPtr ptr, object structure);

		// Token: 0x0600567E RID: 22142
		[ComVisible(true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern object PtrToStructure(IntPtr ptr, Type structureType);

		// Token: 0x0600567F RID: 22143 RVA: 0x00129EB0 File Offset: 0x001280B0
		public static void PtrToStructure<T>(IntPtr ptr, T structure)
		{
			Marshal.PtrToStructure(ptr, structure);
		}

		// Token: 0x06005680 RID: 22144 RVA: 0x00129EBE File Offset: 0x001280BE
		public static T PtrToStructure<T>(IntPtr ptr)
		{
			return (T)((object)Marshal.PtrToStructure(ptr, typeof(T)));
		}

		// Token: 0x06005681 RID: 22145
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int QueryInterfaceInternal(IntPtr pUnk, ref Guid iid, out IntPtr ppv);

		// Token: 0x06005682 RID: 22146 RVA: 0x00129ED5 File Offset: 0x001280D5
		public static int QueryInterface(IntPtr pUnk, ref Guid iid, out IntPtr ppv)
		{
			if (pUnk == IntPtr.Zero)
			{
				throw new ArgumentException("Value cannot be null.", "pUnk");
			}
			return Marshal.QueryInterfaceInternal(pUnk, ref iid, out ppv);
		}

		// Token: 0x06005683 RID: 22147 RVA: 0x00129EFC File Offset: 0x001280FC
		public unsafe static byte ReadByte(IntPtr ptr)
		{
			return *(byte*)(void*)ptr;
		}

		// Token: 0x06005684 RID: 22148 RVA: 0x00129F05 File Offset: 0x00128105
		public unsafe static byte ReadByte(IntPtr ptr, int ofs)
		{
			return ((byte*)(void*)ptr)[ofs];
		}

		// Token: 0x06005685 RID: 22149 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[SuppressUnmanagedCodeSecurity]
		public static byte ReadByte([MarshalAs(UnmanagedType.AsAny)] [In] object ptr, int ofs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005686 RID: 22150 RVA: 0x00129F10 File Offset: 0x00128110
		public unsafe static short ReadInt16(IntPtr ptr)
		{
			byte* ptr2 = (byte*)(void*)ptr;
			if ((ptr2 & 1U) == 0U)
			{
				return *(short*)ptr2;
			}
			short num;
			Buffer.Memcpy((byte*)(&num), (byte*)(void*)ptr, 2);
			return num;
		}

		// Token: 0x06005687 RID: 22151 RVA: 0x00129F40 File Offset: 0x00128140
		public unsafe static short ReadInt16(IntPtr ptr, int ofs)
		{
			byte* ptr2 = (byte*)(void*)ptr + ofs;
			if ((ptr2 & 1U) == 0U)
			{
				return *(short*)ptr2;
			}
			short num;
			Buffer.Memcpy((byte*)(&num), ptr2, 2);
			return num;
		}

		// Token: 0x06005688 RID: 22152 RVA: 0x0002126B File Offset: 0x0001F46B
		[SuppressUnmanagedCodeSecurity]
		[MonoTODO]
		public static short ReadInt16([MarshalAs(UnmanagedType.AsAny)] [In] object ptr, int ofs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005689 RID: 22153 RVA: 0x00129F6C File Offset: 0x0012816C
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public unsafe static int ReadInt32(IntPtr ptr)
		{
			byte* ptr2 = (byte*)(void*)ptr;
			if ((ptr2 & 3U) == 0U)
			{
				return *(int*)ptr2;
			}
			int num;
			Buffer.Memcpy((byte*)(&num), ptr2, 4);
			return num;
		}

		// Token: 0x0600568A RID: 22154 RVA: 0x00129F94 File Offset: 0x00128194
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public unsafe static int ReadInt32(IntPtr ptr, int ofs)
		{
			byte* ptr2 = (byte*)(void*)ptr + ofs;
			if ((ptr2 & 3) == 0)
			{
				return *(int*)ptr2;
			}
			int num;
			Buffer.Memcpy((byte*)(&num), ptr2, 4);
			return num;
		}

		// Token: 0x0600568B RID: 22155 RVA: 0x0002126B File Offset: 0x0001F46B
		[SuppressUnmanagedCodeSecurity]
		[MonoTODO]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static int ReadInt32([MarshalAs(UnmanagedType.AsAny)] [In] object ptr, int ofs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600568C RID: 22156 RVA: 0x00129FC0 File Offset: 0x001281C0
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public unsafe static long ReadInt64(IntPtr ptr)
		{
			byte* ptr2 = (byte*)(void*)ptr;
			if ((ptr2 & 7U) == 0U)
			{
				return *(long*)(void*)ptr;
			}
			long num;
			Buffer.Memcpy((byte*)(&num), ptr2, 8);
			return num;
		}

		// Token: 0x0600568D RID: 22157 RVA: 0x00129FF0 File Offset: 0x001281F0
		public unsafe static long ReadInt64(IntPtr ptr, int ofs)
		{
			byte* ptr2 = (byte*)(void*)ptr + ofs;
			if ((ptr2 & 7U) == 0U)
			{
				return *(long*)ptr2;
			}
			long num;
			Buffer.Memcpy((byte*)(&num), ptr2, 8);
			return num;
		}

		// Token: 0x0600568E RID: 22158 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static long ReadInt64([MarshalAs(UnmanagedType.AsAny)] [In] object ptr, int ofs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600568F RID: 22159 RVA: 0x0012A01A File Offset: 0x0012821A
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static IntPtr ReadIntPtr(IntPtr ptr)
		{
			if (IntPtr.Size == 4)
			{
				return (IntPtr)Marshal.ReadInt32(ptr);
			}
			return (IntPtr)Marshal.ReadInt64(ptr);
		}

		// Token: 0x06005690 RID: 22160 RVA: 0x0012A03B File Offset: 0x0012823B
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static IntPtr ReadIntPtr(IntPtr ptr, int ofs)
		{
			if (IntPtr.Size == 4)
			{
				return (IntPtr)Marshal.ReadInt32(ptr, ofs);
			}
			return (IntPtr)Marshal.ReadInt64(ptr, ofs);
		}

		// Token: 0x06005691 RID: 22161 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static IntPtr ReadIntPtr([MarshalAs(UnmanagedType.AsAny)] [In] object ptr, int ofs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005692 RID: 22162
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr ReAllocCoTaskMem(IntPtr pv, int cb);

		// Token: 0x06005693 RID: 22163
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr ReAllocHGlobal(IntPtr pv, IntPtr cb);

		// Token: 0x06005694 RID: 22164
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int ReleaseInternal(IntPtr pUnk);

		// Token: 0x06005695 RID: 22165 RVA: 0x0012A05E File Offset: 0x0012825E
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static int Release(IntPtr pUnk)
		{
			if (pUnk == IntPtr.Zero)
			{
				throw new ArgumentException("Value cannot be null.", "pUnk");
			}
			return Marshal.ReleaseInternal(pUnk);
		}

		// Token: 0x06005696 RID: 22166
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int ReleaseComObjectInternal(object co);

		// Token: 0x06005697 RID: 22167 RVA: 0x0012A083 File Offset: 0x00128283
		public static int ReleaseComObject(object o)
		{
			if (o == null)
			{
				throw new ArgumentException("Value cannot be null.", "o");
			}
			if (!Marshal.IsComObject(o))
			{
				throw new ArgumentException("Value must be a Com object.", "o");
			}
			return Marshal.ReleaseComObjectInternal(o);
		}

		// Token: 0x06005698 RID: 22168 RVA: 0x0002126B File Offset: 0x0001F46B
		[Obsolete]
		[MonoTODO]
		public static void ReleaseThreadCache()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005699 RID: 22169 RVA: 0x00129BB1 File Offset: 0x00127DB1
		[MonoNotSupported("MSDN states user code should never need to call this method.")]
		public static bool SetComObjectData(object obj, object key, object data)
		{
			throw new NotSupportedException("MSDN states user code should never need to call this method.");
		}

		// Token: 0x0600569A RID: 22170 RVA: 0x0012A0B6 File Offset: 0x001282B6
		[ComVisible(true)]
		public static int SizeOf(object structure)
		{
			return Marshal.SizeOf(structure.GetType());
		}

		// Token: 0x0600569B RID: 22171
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern int SizeOf(Type t);

		// Token: 0x0600569C RID: 22172 RVA: 0x0012A0C3 File Offset: 0x001282C3
		public static int SizeOf<T>()
		{
			return Marshal.SizeOf(typeof(T));
		}

		// Token: 0x0600569D RID: 22173 RVA: 0x0012A0D4 File Offset: 0x001282D4
		public static int SizeOf<T>(T structure)
		{
			return Marshal.SizeOf(structure.GetType());
		}

		// Token: 0x0600569E RID: 22174 RVA: 0x0012A0E8 File Offset: 0x001282E8
		internal static uint SizeOfType(Type type)
		{
			return (uint)Marshal.SizeOf(type);
		}

		// Token: 0x0600569F RID: 22175 RVA: 0x0012A0F0 File Offset: 0x001282F0
		internal static uint AlignedSizeOf<T>() where T : struct
		{
			uint num = Marshal.SizeOfType(typeof(T));
			if (num == 1U || num == 2U)
			{
				return num;
			}
			if (IntPtr.Size == 8 && num == 4U)
			{
				return num;
			}
			return (num + 3U) & 4294967292U;
		}

		// Token: 0x060056A0 RID: 22176
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr StringToBSTR(string s);

		// Token: 0x060056A1 RID: 22177 RVA: 0x0012A12B File Offset: 0x0012832B
		public static IntPtr StringToCoTaskMemAnsi(string s)
		{
			return Marshal.StringToAllocatedMemoryUTF8(s);
		}

		// Token: 0x060056A2 RID: 22178 RVA: 0x0012A133 File Offset: 0x00128333
		public static IntPtr StringToCoTaskMemAuto(string s)
		{
			if (Marshal.SystemDefaultCharSize != 2)
			{
				return Marshal.StringToCoTaskMemAnsi(s);
			}
			return Marshal.StringToCoTaskMemUni(s);
		}

		// Token: 0x060056A3 RID: 22179 RVA: 0x0012A14C File Offset: 0x0012834C
		public static IntPtr StringToCoTaskMemUni(string s)
		{
			int num = s.Length + 1;
			IntPtr intPtr = Marshal.AllocCoTaskMem(num * 2);
			char[] array = new char[num];
			s.CopyTo(0, array, 0, s.Length);
			array[s.Length] = '\0';
			Marshal.copy_to_unmanaged(array, 0, intPtr, num);
			return intPtr;
		}

		// Token: 0x060056A4 RID: 22180
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr StringToHGlobalAnsi(string s);

		// Token: 0x060056A5 RID: 22181 RVA: 0x0012A194 File Offset: 0x00128394
		public unsafe static IntPtr StringToAllocatedMemoryUTF8(string s)
		{
			if (s == null)
			{
				return IntPtr.Zero;
			}
			int num = (s.Length + 1) * 3;
			if (num < s.Length)
			{
				throw new ArgumentOutOfRangeException("s");
			}
			IntPtr intPtr = Marshal.AllocCoTaskMemSize(new UIntPtr((uint)(num + 1)));
			if (intPtr == IntPtr.Zero)
			{
				throw new OutOfMemoryException();
			}
			byte* ptr = (byte*)(void*)intPtr;
			int bytesFromEncoding = s.GetBytesFromEncoding(ptr, num, Encoding.UTF8);
			ptr[bytesFromEncoding] = 0;
			return intPtr;
		}

		// Token: 0x060056A6 RID: 22182 RVA: 0x0012A203 File Offset: 0x00128403
		public static IntPtr StringToHGlobalAuto(string s)
		{
			if (Marshal.SystemDefaultCharSize != 2)
			{
				return Marshal.StringToHGlobalAnsi(s);
			}
			return Marshal.StringToHGlobalUni(s);
		}

		// Token: 0x060056A7 RID: 22183
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr StringToHGlobalUni(string s);

		// Token: 0x060056A8 RID: 22184 RVA: 0x0012A21C File Offset: 0x0012841C
		public static IntPtr SecureStringToBSTR(SecureString s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			byte[] buffer = s.GetBuffer();
			int length = s.Length;
			if (BitConverter.IsLittleEndian)
			{
				for (int i = 0; i < buffer.Length; i += 2)
				{
					byte b = buffer[i];
					buffer[i] = buffer[i + 1];
					buffer[i + 1] = b;
				}
			}
			return Marshal.BufferToBSTR(buffer, length);
		}

		// Token: 0x060056A9 RID: 22185 RVA: 0x0012A274 File Offset: 0x00128474
		public static IntPtr SecureStringToCoTaskMemAnsi(SecureString s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			int length = s.Length;
			IntPtr intPtr = Marshal.AllocCoTaskMem(length + 1);
			byte[] array = new byte[length + 1];
			try
			{
				byte[] buffer = s.GetBuffer();
				int i = 0;
				int num = 0;
				while (i < length)
				{
					array[i] = buffer[num + 1];
					buffer[num] = 0;
					buffer[num + 1] = 0;
					i++;
					num += 2;
				}
				array[i] = 0;
				Marshal.copy_to_unmanaged(array, 0, intPtr, length + 1);
			}
			finally
			{
				int j = length;
				while (j > 0)
				{
					j--;
					array[j] = 0;
				}
			}
			return intPtr;
		}

		// Token: 0x060056AA RID: 22186 RVA: 0x0012A318 File Offset: 0x00128518
		public static IntPtr SecureStringToCoTaskMemUnicode(SecureString s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			int length = s.Length;
			IntPtr intPtr = Marshal.AllocCoTaskMem(length * 2 + 2);
			byte[] array = null;
			try
			{
				array = s.GetBuffer();
				for (int i = 0; i < length; i++)
				{
					Marshal.WriteInt16(intPtr, i * 2, (short)(((int)array[i * 2] << 8) | (int)array[i * 2 + 1]));
				}
				Marshal.WriteInt16(intPtr, array.Length, 0);
			}
			finally
			{
				if (array != null)
				{
					int j = array.Length;
					while (j > 0)
					{
						j--;
						array[j] = 0;
					}
				}
			}
			return intPtr;
		}

		// Token: 0x060056AB RID: 22187 RVA: 0x0012A3AC File Offset: 0x001285AC
		public static IntPtr SecureStringToGlobalAllocAnsi(SecureString s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			return Marshal.SecureStringToCoTaskMemAnsi(s);
		}

		// Token: 0x060056AC RID: 22188 RVA: 0x0012A3C2 File Offset: 0x001285C2
		public static IntPtr SecureStringToGlobalAllocUnicode(SecureString s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			return Marshal.SecureStringToCoTaskMemUnicode(s);
		}

		// Token: 0x060056AD RID: 22189
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[ComVisible(true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void StructureToPtr(object structure, IntPtr ptr, bool fDeleteOld);

		// Token: 0x060056AE RID: 22190 RVA: 0x0012A3D8 File Offset: 0x001285D8
		public static void StructureToPtr<T>(T structure, IntPtr ptr, bool fDeleteOld)
		{
			Marshal.StructureToPtr(structure, ptr, fDeleteOld);
		}

		// Token: 0x060056AF RID: 22191 RVA: 0x0012A3E8 File Offset: 0x001285E8
		public static void ThrowExceptionForHR(int errorCode)
		{
			Exception exceptionForHR = Marshal.GetExceptionForHR(errorCode);
			if (exceptionForHR != null)
			{
				throw exceptionForHR;
			}
		}

		// Token: 0x060056B0 RID: 22192 RVA: 0x0012A404 File Offset: 0x00128604
		public static void ThrowExceptionForHR(int errorCode, IntPtr errorInfo)
		{
			Exception exceptionForHR = Marshal.GetExceptionForHR(errorCode, errorInfo);
			if (exceptionForHR != null)
			{
				throw exceptionForHR;
			}
		}

		// Token: 0x060056B1 RID: 22193
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr BufferToBSTR(Array ptr, int slen);

		// Token: 0x060056B2 RID: 22194
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr UnsafeAddrOfPinnedArrayElement(Array arr, int index);

		// Token: 0x060056B3 RID: 22195 RVA: 0x0012A41E File Offset: 0x0012861E
		public static IntPtr UnsafeAddrOfPinnedArrayElement<T>(T[] arr, int index)
		{
			return Marshal.UnsafeAddrOfPinnedArrayElement(arr, index);
		}

		// Token: 0x060056B4 RID: 22196 RVA: 0x0012A427 File Offset: 0x00128627
		public unsafe static void WriteByte(IntPtr ptr, byte val)
		{
			*(byte*)(void*)ptr = val;
		}

		// Token: 0x060056B5 RID: 22197 RVA: 0x0012A431 File Offset: 0x00128631
		public unsafe static void WriteByte(IntPtr ptr, int ofs, byte val)
		{
			*(byte*)(void*)IntPtr.Add(ptr, ofs) = val;
		}

		// Token: 0x060056B6 RID: 22198 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[SuppressUnmanagedCodeSecurity]
		public static void WriteByte([MarshalAs(UnmanagedType.AsAny)] [In] [Out] object ptr, int ofs, byte val)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056B7 RID: 22199 RVA: 0x0012A444 File Offset: 0x00128644
		public unsafe static void WriteInt16(IntPtr ptr, short val)
		{
			byte* ptr2 = (byte*)(void*)ptr;
			if ((ptr2 & 1U) == 0U)
			{
				*(short*)ptr2 = val;
				return;
			}
			Buffer.Memcpy(ptr2, (byte*)(&val), 2);
		}

		// Token: 0x060056B8 RID: 22200 RVA: 0x0012A46C File Offset: 0x0012866C
		public unsafe static void WriteInt16(IntPtr ptr, int ofs, short val)
		{
			byte* ptr2 = (byte*)(void*)ptr + ofs;
			if ((ptr2 & 1U) == 0U)
			{
				*(short*)ptr2 = val;
				return;
			}
			Buffer.Memcpy(ptr2, (byte*)(&val), 2);
		}

		// Token: 0x060056B9 RID: 22201 RVA: 0x0002126B File Offset: 0x0001F46B
		[SuppressUnmanagedCodeSecurity]
		[MonoTODO]
		public static void WriteInt16([MarshalAs(UnmanagedType.AsAny)] [In] [Out] object ptr, int ofs, short val)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056BA RID: 22202 RVA: 0x0012A496 File Offset: 0x00128696
		public static void WriteInt16(IntPtr ptr, char val)
		{
			Marshal.WriteInt16(ptr, 0, (short)val);
		}

		// Token: 0x060056BB RID: 22203 RVA: 0x0012A4A1 File Offset: 0x001286A1
		public static void WriteInt16(IntPtr ptr, int ofs, char val)
		{
			Marshal.WriteInt16(ptr, ofs, (short)val);
		}

		// Token: 0x060056BC RID: 22204 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static void WriteInt16([In] [Out] object ptr, int ofs, char val)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056BD RID: 22205 RVA: 0x0012A4AC File Offset: 0x001286AC
		public unsafe static void WriteInt32(IntPtr ptr, int val)
		{
			byte* ptr2 = (byte*)(void*)ptr;
			if ((ptr2 & 3U) == 0U)
			{
				*(int*)ptr2 = val;
				return;
			}
			Buffer.Memcpy(ptr2, (byte*)(&val), 4);
		}

		// Token: 0x060056BE RID: 22206 RVA: 0x0012A4D4 File Offset: 0x001286D4
		public unsafe static void WriteInt32(IntPtr ptr, int ofs, int val)
		{
			byte* ptr2 = (byte*)(void*)ptr + ofs;
			if ((ptr2 & 3U) == 0U)
			{
				*(int*)ptr2 = val;
				return;
			}
			Buffer.Memcpy(ptr2, (byte*)(&val), 4);
		}

		// Token: 0x060056BF RID: 22207 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[SuppressUnmanagedCodeSecurity]
		public static void WriteInt32([MarshalAs(UnmanagedType.AsAny)] [In] [Out] object ptr, int ofs, int val)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056C0 RID: 22208 RVA: 0x0012A500 File Offset: 0x00128700
		public unsafe static void WriteInt64(IntPtr ptr, long val)
		{
			byte* ptr2 = (byte*)(void*)ptr;
			if ((ptr2 & 7U) == 0U)
			{
				*(long*)ptr2 = val;
				return;
			}
			Buffer.Memcpy(ptr2, (byte*)(&val), 8);
		}

		// Token: 0x060056C1 RID: 22209 RVA: 0x0012A528 File Offset: 0x00128728
		public unsafe static void WriteInt64(IntPtr ptr, int ofs, long val)
		{
			byte* ptr2 = (byte*)(void*)ptr + ofs;
			if ((ptr2 & 7U) == 0U)
			{
				*(long*)ptr2 = val;
				return;
			}
			Buffer.Memcpy(ptr2, (byte*)(&val), 8);
		}

		// Token: 0x060056C2 RID: 22210 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[SuppressUnmanagedCodeSecurity]
		public static void WriteInt64([MarshalAs(UnmanagedType.AsAny)] [In] [Out] object ptr, int ofs, long val)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056C3 RID: 22211 RVA: 0x0012A552 File Offset: 0x00128752
		public static void WriteIntPtr(IntPtr ptr, IntPtr val)
		{
			if (IntPtr.Size == 4)
			{
				Marshal.WriteInt32(ptr, (int)val);
				return;
			}
			Marshal.WriteInt64(ptr, (long)val);
		}

		// Token: 0x060056C4 RID: 22212 RVA: 0x0012A575 File Offset: 0x00128775
		public static void WriteIntPtr(IntPtr ptr, int ofs, IntPtr val)
		{
			if (IntPtr.Size == 4)
			{
				Marshal.WriteInt32(ptr, ofs, (int)val);
				return;
			}
			Marshal.WriteInt64(ptr, ofs, (long)val);
		}

		// Token: 0x060056C5 RID: 22213 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static void WriteIntPtr([MarshalAs(UnmanagedType.AsAny)] [In] [Out] object ptr, int ofs, IntPtr val)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056C6 RID: 22214 RVA: 0x0012A59C File Offset: 0x0012879C
		private static Exception ConvertHrToException(int errorCode)
		{
			if (errorCode > -2147024362)
			{
				if (errorCode <= -2146232828)
				{
					if (errorCode <= -2146893792)
					{
						if (errorCode != -2147023895)
						{
							if (errorCode != -2146893792)
							{
								goto IL_03A9;
							}
							return new CryptographicException();
						}
					}
					else
					{
						if (errorCode == -2146234348)
						{
							return new AppDomainUnloadedException();
						}
						switch (errorCode)
						{
						case -2146233088:
							return new Exception();
						case -2146233087:
							return new SystemException();
						case -2146233086:
							return new ArgumentOutOfRangeException();
						case -2146233085:
							return new ArrayTypeMismatchException();
						case -2146233084:
							return new ContextMarshalException();
						case -2146233083:
						case -2146233074:
						case -2146233073:
						case -2146233061:
						case -2146233060:
						case -2146233059:
						case -2146233058:
						case -2146233057:
						case -2146233055:
						case -2146233053:
						case -2146233052:
						case -2146233051:
						case -2146233050:
						case -2146233046:
						case -2146233045:
						case -2146233044:
						case -2146233043:
						case -2146233042:
						case -2146233041:
						case -2146233040:
						case -2146233035:
						case -2146233034:
							goto IL_03A9;
						case -2146233082:
							return new ExecutionEngineException();
						case -2146233081:
							return new FieldAccessException();
						case -2146233080:
							return new IndexOutOfRangeException();
						case -2146233079:
							return new InvalidOperationException();
						case -2146233078:
							return new SecurityException();
						case -2146233077:
							return new RemotingException();
						case -2146233076:
							return new SerializationException();
						case -2146233075:
							return new VerificationException();
						case -2146233072:
							return new MethodAccessException();
						case -2146233071:
							return new MissingFieldException();
						case -2146233070:
							return new MissingMemberException();
						case -2146233069:
							return new MissingMethodException();
						case -2146233068:
							return new MulticastNotSupportedException();
						case -2146233067:
							return new NotSupportedException();
						case -2146233066:
							return new OverflowException();
						case -2146233065:
							return new RankException();
						case -2146233064:
							return new SynchronizationLockException();
						case -2146233063:
							return new ThreadInterruptedException();
						case -2146233062:
							return new MemberAccessException();
						case -2146233056:
							return new ThreadStateException();
						case -2146233054:
							return new TypeLoadException();
						case -2146233049:
							return new InvalidComObjectException();
						case -2146233048:
							return new NotFiniteNumberException();
						case -2146233047:
							return new DuplicateWaitObjectException();
						case -2146233039:
							return new InvalidOleVariantTypeException();
						case -2146233038:
							return new MissingManifestResourceException();
						case -2146233037:
							return new SafeArrayTypeMismatchException();
						case -2146233036:
							return new TypeInitializationException("", null);
						case -2146233033:
							return new FormatException();
						default:
							switch (errorCode)
							{
							case -2146232832:
								return new ApplicationException();
							case -2146232831:
								return new InvalidFilterCriteriaException();
							case -2146232830:
								return new ReflectionTypeLoadException(new Type[0], new Exception[0]);
							case -2146232829:
								return new TargetException();
							case -2146232828:
								return new TargetInvocationException(null);
							default:
								goto IL_03A9;
							}
							break;
						}
					}
				}
				else if (errorCode <= 3)
				{
					if (errorCode == -2146232800)
					{
						return new IOException();
					}
					if (errorCode == 2)
					{
						goto IL_02A6;
					}
					if (errorCode != 3)
					{
						goto IL_03A9;
					}
					goto IL_027C;
				}
				else
				{
					if (errorCode == 11)
					{
						goto IL_026A;
					}
					if (errorCode == 206)
					{
						goto IL_032A;
					}
					if (errorCode != 1001)
					{
						goto IL_03A9;
					}
				}
				return new StackOverflowException();
			}
			if (errorCode <= -2147024893)
			{
				if (errorCode <= -2147352562)
				{
					switch (errorCode)
					{
					case -2147467263:
						return new NotImplementedException();
					case -2147467262:
						return new InvalidCastException();
					case -2147467261:
						return new NullReferenceException();
					default:
						if (errorCode != -2147352562)
						{
							goto IL_03A9;
						}
						return new TargetParameterCountException();
					}
				}
				else
				{
					if (errorCode == -2147352558)
					{
						return new DivideByZeroException();
					}
					if (errorCode == -2147024894)
					{
						goto IL_02A6;
					}
					if (errorCode != -2147024893)
					{
						goto IL_03A9;
					}
					goto IL_027C;
				}
			}
			else if (errorCode <= -2147024858)
			{
				if (errorCode != -2147024885)
				{
					if (errorCode == -2147024882)
					{
						return new OutOfMemoryException();
					}
					if (errorCode != -2147024858)
					{
						goto IL_03A9;
					}
					return new EndOfStreamException();
				}
			}
			else
			{
				if (errorCode == -2147024809)
				{
					return new ArgumentException();
				}
				if (errorCode == -2147024690)
				{
					goto IL_032A;
				}
				if (errorCode != -2147024362)
				{
					goto IL_03A9;
				}
				return new ArithmeticException();
			}
			IL_026A:
			return new BadImageFormatException();
			IL_027C:
			return new DirectoryNotFoundException();
			IL_02A6:
			return new FileNotFoundException();
			IL_032A:
			return new PathTooLongException();
			IL_03A9:
			if (errorCode < 0)
			{
				return new COMException("", errorCode);
			}
			return null;
		}

		// Token: 0x060056C7 RID: 22215
		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode, EntryPoint = "SetErrorInfo")]
		private static extern int _SetErrorInfo(int dwReserved, [MarshalAs(UnmanagedType.Interface)] IErrorInfo pIErrorInfo);

		// Token: 0x060056C8 RID: 22216
		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetErrorInfo")]
		private static extern int _GetErrorInfo(int dwReserved, [MarshalAs(UnmanagedType.Interface)] out IErrorInfo ppIErrorInfo);

		// Token: 0x060056C9 RID: 22217 RVA: 0x0012A964 File Offset: 0x00128B64
		internal static int SetErrorInfo(int dwReserved, IErrorInfo errorInfo)
		{
			int num = 0;
			errorInfo = null;
			if (Marshal.SetErrorInfoNotAvailable)
			{
				return -1;
			}
			try
			{
				num = Marshal._SetErrorInfo(dwReserved, errorInfo);
			}
			catch (Exception)
			{
				Marshal.SetErrorInfoNotAvailable = true;
			}
			return num;
		}

		// Token: 0x060056CA RID: 22218 RVA: 0x0012A9A4 File Offset: 0x00128BA4
		internal static int GetErrorInfo(int dwReserved, out IErrorInfo errorInfo)
		{
			int num = 0;
			errorInfo = null;
			if (Marshal.GetErrorInfoNotAvailable)
			{
				return -1;
			}
			try
			{
				num = Marshal._GetErrorInfo(dwReserved, out errorInfo);
			}
			catch (Exception)
			{
				Marshal.GetErrorInfoNotAvailable = true;
			}
			return num;
		}

		// Token: 0x060056CB RID: 22219 RVA: 0x0012A9E4 File Offset: 0x00128BE4
		public static Exception GetExceptionForHR(int errorCode)
		{
			return Marshal.GetExceptionForHR(errorCode, IntPtr.Zero);
		}

		// Token: 0x060056CC RID: 22220 RVA: 0x0012A9F4 File Offset: 0x00128BF4
		public static Exception GetExceptionForHR(int errorCode, IntPtr errorInfo)
		{
			IErrorInfo errorInfo2 = null;
			if (errorInfo != (IntPtr)(-1))
			{
				if (errorInfo == IntPtr.Zero)
				{
					if (Marshal.GetErrorInfo(0, out errorInfo2) != 0)
					{
						errorInfo2 = null;
					}
				}
				else
				{
					errorInfo2 = Marshal.GetObjectForIUnknown(errorInfo) as IErrorInfo;
				}
			}
			if (errorInfo2 is ManagedErrorInfo && ((ManagedErrorInfo)errorInfo2).Exception._HResult == errorCode)
			{
				return ((ManagedErrorInfo)errorInfo2).Exception;
			}
			Exception ex = Marshal.ConvertHrToException(errorCode);
			if (errorInfo2 != null && ex != null)
			{
				uint num;
				errorInfo2.GetHelpContext(out num);
				string text;
				errorInfo2.GetSource(out text);
				ex.Source = text;
				errorInfo2.GetDescription(out text);
				ex.SetMessage(text);
				errorInfo2.GetHelpFile(out text);
				if (num == 0U)
				{
					ex.HelpLink = text;
				}
				else
				{
					ex.HelpLink = string.Format("{0}#{1}", text, num);
				}
			}
			return ex;
		}

		// Token: 0x060056CD RID: 22221 RVA: 0x0012AAC2 File Offset: 0x00128CC2
		public static int FinalReleaseComObject(object o)
		{
			while (Marshal.ReleaseComObject(o) != 0)
			{
			}
			return 0;
		}

		// Token: 0x060056CE RID: 22222
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Delegate GetDelegateForFunctionPointerInternal(IntPtr ptr, Type t);

		// Token: 0x060056CF RID: 22223 RVA: 0x0012AAD0 File Offset: 0x00128CD0
		public static Delegate GetDelegateForFunctionPointer(IntPtr ptr, Type t)
		{
			if (t == null)
			{
				throw new ArgumentNullException("t");
			}
			if (!t.IsSubclassOf(typeof(MulticastDelegate)) || t == typeof(MulticastDelegate))
			{
				throw new ArgumentException("Type is not a delegate", "t");
			}
			if (t.IsGenericType)
			{
				throw new ArgumentException("The specified Type must not be a generic type definition.");
			}
			if (ptr == IntPtr.Zero)
			{
				throw new ArgumentNullException("ptr");
			}
			return Marshal.GetDelegateForFunctionPointerInternal(ptr, t);
		}

		// Token: 0x060056D0 RID: 22224 RVA: 0x0012AB57 File Offset: 0x00128D57
		public static TDelegate GetDelegateForFunctionPointer<TDelegate>(IntPtr ptr)
		{
			return (TDelegate)((object)Marshal.GetDelegateForFunctionPointer(ptr, typeof(TDelegate)));
		}

		// Token: 0x060056D1 RID: 22225
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetFunctionPointerForDelegateInternal(Delegate d);

		// Token: 0x060056D2 RID: 22226 RVA: 0x0012AB6E File Offset: 0x00128D6E
		public static IntPtr GetFunctionPointerForDelegate(Delegate d)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			return Marshal.GetFunctionPointerForDelegateInternal(d);
		}

		// Token: 0x060056D3 RID: 22227 RVA: 0x0012AB84 File Offset: 0x00128D84
		public static IntPtr GetFunctionPointerForDelegate<TDelegate>(TDelegate d)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			return Marshal.GetFunctionPointerForDelegateInternal((Delegate)((object)d));
		}

		// Token: 0x060056D4 RID: 22228 RVA: 0x00002194 File Offset: 0x00000394
		internal static void SetLastWin32Error(int error)
		{
		}

		// Token: 0x060056D5 RID: 22229
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr GetRawIUnknownForComObjectNoAddRef(object o);

		// Token: 0x060056D6 RID: 22230
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int GetHRForException_WinRT(Exception e);

		// Token: 0x060056D7 RID: 22231
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern object GetNativeActivationFactory(Type type);

		// Token: 0x04002DB0 RID: 11696
		public static readonly int SystemMaxDBCSCharSize = 2;

		// Token: 0x04002DB1 RID: 11697
		public static readonly int SystemDefaultCharSize = (Environment.IsRunningOnWindows ? 2 : 1);

		// Token: 0x04002DB2 RID: 11698
		private static bool SetErrorInfoNotAvailable;

		// Token: 0x04002DB3 RID: 11699
		private static bool GetErrorInfoNotAvailable;
	}
}
