using System;
using System.Collections.Generic;
using System.Reflection;
using FullSerializer.Internal;
using FullSerializer.Internal.DirectConverters;

namespace FullSerializer
{
	// Token: 0x02000453 RID: 1107
	public class fsConverterRegistrar
	{
		// Token: 0x06001756 RID: 5974 RVA: 0x00079620 File Offset: 0x00077820
		static fsConverterRegistrar()
		{
			foreach (FieldInfo fieldInfo in typeof(fsConverterRegistrar).GetDeclaredFields())
			{
				if (fieldInfo.Name.StartsWith("Register_"))
				{
					fsConverterRegistrar.Converters.Add(fieldInfo.FieldType);
				}
			}
			foreach (MethodInfo methodInfo in typeof(fsConverterRegistrar).GetDeclaredMethods())
			{
				if (methodInfo.Name.StartsWith("Register_"))
				{
					methodInfo.Invoke(null, null);
				}
			}
			List<Type> list = new List<Type>(fsConverterRegistrar.Converters);
			foreach (Type type in fsConverterRegistrar.Converters)
			{
				object obj = null;
				try
				{
					obj = Activator.CreateInstance(type);
				}
				catch (Exception)
				{
				}
				fsIAotConverter fsIAotConverter = obj as fsIAotConverter;
				if (fsIAotConverter != null && !fsAotCompilationManager.IsAotModelUpToDate(fsMetaType.Get(new fsConfig(), fsIAotConverter.ModelType), fsIAotConverter))
				{
					list.Remove(type);
				}
			}
			fsConverterRegistrar.Converters = list;
		}

		// Token: 0x04001552 RID: 5458
		public static AnimationCurve_DirectConverter Register_AnimationCurve_DirectConverter;

		// Token: 0x04001553 RID: 5459
		public static Bounds_DirectConverter Register_Bounds_DirectConverter;

		// Token: 0x04001554 RID: 5460
		public static GUIStyleState_DirectConverter Register_GUIStyleState_DirectConverter;

		// Token: 0x04001555 RID: 5461
		public static GUIStyle_DirectConverter Register_GUIStyle_DirectConverter;

		// Token: 0x04001556 RID: 5462
		public static Gradient_DirectConverter Register_Gradient_DirectConverter;

		// Token: 0x04001557 RID: 5463
		public static Keyframe_DirectConverter Register_Keyframe_DirectConverter;

		// Token: 0x04001558 RID: 5464
		public static LayerMask_DirectConverter Register_LayerMask_DirectConverter;

		// Token: 0x04001559 RID: 5465
		public static RectOffset_DirectConverter Register_RectOffset_DirectConverter;

		// Token: 0x0400155A RID: 5466
		public static Rect_DirectConverter Register_Rect_DirectConverter;

		// Token: 0x0400155B RID: 5467
		public static List<Type> Converters = new List<Type>();
	}
}
