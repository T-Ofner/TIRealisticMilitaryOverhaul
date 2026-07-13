using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003E4 RID: 996
	[UsedByNativeCode]
	[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
	[NativeHeader("Runtime/Shaders/ShaderKeywords.h")]
	public struct ShaderKeyword
	{
		// Token: 0x06002231 RID: 8753
		[FreeFunction("ShaderScripting::GetGlobalKeywordIndex")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int GetGlobalKeywordIndex(string keyword);

		// Token: 0x06002232 RID: 8754
		[FreeFunction("ShaderScripting::GetKeywordIndex")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int GetKeywordIndex(Shader shader, string keyword);

		// Token: 0x06002233 RID: 8755
		[FreeFunction("ShaderScripting::GetKeywordIndex")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int GetComputeShaderKeywordIndex(ComputeShader shader, string keyword);

		// Token: 0x06002234 RID: 8756 RVA: 0x00039EA3 File Offset: 0x000380A3
		[FreeFunction("ShaderScripting::GetGlobalKeywordName")]
		public static string GetGlobalKeywordName(ShaderKeyword index)
		{
			return ShaderKeyword.GetGlobalKeywordName_Injected(ref index);
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x00039EAC File Offset: 0x000380AC
		[FreeFunction("ShaderScripting::GetGlobalKeywordType")]
		public static ShaderKeywordType GetGlobalKeywordType(ShaderKeyword index)
		{
			return ShaderKeyword.GetGlobalKeywordType_Injected(ref index);
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x00039EB5 File Offset: 0x000380B5
		[FreeFunction("ShaderScripting::IsKeywordLocal")]
		public static bool IsKeywordLocal(ShaderKeyword index)
		{
			return ShaderKeyword.IsKeywordLocal_Injected(ref index);
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x00039EBE File Offset: 0x000380BE
		[FreeFunction("ShaderScripting::GetKeywordName")]
		public static string GetKeywordName(Shader shader, ShaderKeyword index)
		{
			return ShaderKeyword.GetKeywordName_Injected(shader, ref index);
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x00039EC8 File Offset: 0x000380C8
		[FreeFunction("ShaderScripting::GetKeywordType")]
		public static ShaderKeywordType GetKeywordType(Shader shader, ShaderKeyword index)
		{
			return ShaderKeyword.GetKeywordType_Injected(shader, ref index);
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x00039ED2 File Offset: 0x000380D2
		[FreeFunction("ShaderScripting::GetKeywordName")]
		internal static string GetComputeShaderKeywordName(ComputeShader shader, ShaderKeyword index)
		{
			return ShaderKeyword.GetComputeShaderKeywordName_Injected(shader, ref index);
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x00039EDC File Offset: 0x000380DC
		[FreeFunction("ShaderScripting::GetKeywordType")]
		internal static ShaderKeywordType GetComputeShaderKeywordType(ComputeShader shader, ShaderKeyword index)
		{
			return ShaderKeyword.GetComputeShaderKeywordType_Injected(shader, ref index);
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x00039EE8 File Offset: 0x000380E8
		public static string GetKeywordName(ComputeShader shader, ShaderKeyword index)
		{
			return ShaderKeyword.GetComputeShaderKeywordName(shader, index);
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x00039F04 File Offset: 0x00038104
		public static ShaderKeywordType GetKeywordType(ComputeShader shader, ShaderKeyword index)
		{
			return ShaderKeyword.GetComputeShaderKeywordType(shader, index);
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x00039F1D File Offset: 0x0003811D
		internal ShaderKeyword(int keywordIndex)
		{
			this.m_KeywordIndex = keywordIndex;
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x00039F27 File Offset: 0x00038127
		public ShaderKeyword(string keywordName)
		{
			this.m_KeywordIndex = ShaderKeyword.GetGlobalKeywordIndex(keywordName);
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x00039F36 File Offset: 0x00038136
		public ShaderKeyword(Shader shader, string keywordName)
		{
			this.m_KeywordIndex = ShaderKeyword.GetKeywordIndex(shader, keywordName);
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x00039F46 File Offset: 0x00038146
		public ShaderKeyword(ComputeShader shader, string keywordName)
		{
			this.m_KeywordIndex = ShaderKeyword.GetComputeShaderKeywordIndex(shader, keywordName);
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x00039F58 File Offset: 0x00038158
		public bool IsValid()
		{
			return this.m_KeywordIndex >= 0 && this.m_KeywordIndex < 448 && this.m_KeywordIndex != -1;
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06002242 RID: 8770 RVA: 0x00039F90 File Offset: 0x00038190
		public int index
		{
			get
			{
				return this.m_KeywordIndex;
			}
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x00039FA8 File Offset: 0x000381A8
		[Obsolete("GetKeywordType is deprecated. Use ShaderKeyword.GetGlobalKeywordType instead.")]
		public ShaderKeywordType GetKeywordType()
		{
			return ShaderKeyword.GetGlobalKeywordType(this);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x00039FC8 File Offset: 0x000381C8
		[Obsolete("GetKeywordName is deprecated. Use ShaderKeyword.GetGlobalKeywordName instead.")]
		public string GetKeywordName()
		{
			return ShaderKeyword.GetGlobalKeywordName(this);
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x00039FE8 File Offset: 0x000381E8
		[Obsolete("GetName() has been deprecated. Use ShaderKeyword.GetGlobalKeywordName instead.")]
		public string GetName()
		{
			return this.GetKeywordName();
		}

		// Token: 0x06002246 RID: 8774
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetGlobalKeywordName_Injected(ref ShaderKeyword index);

		// Token: 0x06002247 RID: 8775
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern ShaderKeywordType GetGlobalKeywordType_Injected(ref ShaderKeyword index);

		// Token: 0x06002248 RID: 8776
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsKeywordLocal_Injected(ref ShaderKeyword index);

		// Token: 0x06002249 RID: 8777
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetKeywordName_Injected(Shader shader, ref ShaderKeyword index);

		// Token: 0x0600224A RID: 8778
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern ShaderKeywordType GetKeywordType_Injected(Shader shader, ref ShaderKeyword index);

		// Token: 0x0600224B RID: 8779
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetComputeShaderKeywordName_Injected(ComputeShader shader, ref ShaderKeyword index);

		// Token: 0x0600224C RID: 8780
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern ShaderKeywordType GetComputeShaderKeywordType_Injected(ComputeShader shader, ref ShaderKeyword index);

		// Token: 0x04000CB6 RID: 3254
		internal const int k_MaxShaderKeywords = 448;

		// Token: 0x04000CB7 RID: 3255
		private const int k_InvalidKeyword = -1;

		// Token: 0x04000CB8 RID: 3256
		internal int m_KeywordIndex;
	}
}
