using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003BA RID: 954
	[UsedByNativeCode]
	public struct ScriptableCullingParameters : IEquatable<ScriptableCullingParameters>
	{
		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001FEB RID: 8171 RVA: 0x00035570 File Offset: 0x00033770
		// (set) Token: 0x06001FEC RID: 8172 RVA: 0x00035588 File Offset: 0x00033788
		public int maximumVisibleLights
		{
			get
			{
				return this.m_maximumVisibleLights;
			}
			set
			{
				this.m_maximumVisibleLights = value;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001FED RID: 8173 RVA: 0x00035594 File Offset: 0x00033794
		// (set) Token: 0x06001FEE RID: 8174 RVA: 0x000355AC File Offset: 0x000337AC
		public int cullingPlaneCount
		{
			get
			{
				return this.m_CullingPlaneCount;
			}
			set
			{
				bool flag = value < 0 || value > 10;
				if (flag)
				{
					throw new ArgumentOutOfRangeException(string.Format("{0} was {1}, but must be at least 0 and less than {2}", "value", value, 10));
				}
				this.m_CullingPlaneCount = value;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x000355F4 File Offset: 0x000337F4
		// (set) Token: 0x06001FF0 RID: 8176 RVA: 0x00035611 File Offset: 0x00033811
		public bool isOrthographic
		{
			get
			{
				return Convert.ToBoolean(this.m_IsOrthographic);
			}
			set
			{
				this.m_IsOrthographic = Convert.ToInt32(value);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x00035620 File Offset: 0x00033820
		// (set) Token: 0x06001FF2 RID: 8178 RVA: 0x00035638 File Offset: 0x00033838
		public LODParameters lodParameters
		{
			get
			{
				return this.m_LODParameters;
			}
			set
			{
				this.m_LODParameters = value;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x00035644 File Offset: 0x00033844
		// (set) Token: 0x06001FF4 RID: 8180 RVA: 0x0003565C File Offset: 0x0003385C
		public uint cullingMask
		{
			get
			{
				return this.m_CullingMask;
			}
			set
			{
				this.m_CullingMask = value;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x00035668 File Offset: 0x00033868
		// (set) Token: 0x06001FF6 RID: 8182 RVA: 0x00035680 File Offset: 0x00033880
		public Matrix4x4 cullingMatrix
		{
			get
			{
				return this.m_CullingMatrix;
			}
			set
			{
				this.m_CullingMatrix = value;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x0003568C File Offset: 0x0003388C
		// (set) Token: 0x06001FF8 RID: 8184 RVA: 0x000356A4 File Offset: 0x000338A4
		public Vector3 origin
		{
			get
			{
				return this.m_Origin;
			}
			set
			{
				this.m_Origin = value;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x000356B0 File Offset: 0x000338B0
		// (set) Token: 0x06001FFA RID: 8186 RVA: 0x000356C8 File Offset: 0x000338C8
		public float shadowDistance
		{
			get
			{
				return this.m_ShadowDistance;
			}
			set
			{
				this.m_ShadowDistance = value;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001FFB RID: 8187 RVA: 0x000356D4 File Offset: 0x000338D4
		// (set) Token: 0x06001FFC RID: 8188 RVA: 0x000356EC File Offset: 0x000338EC
		public CullingOptions cullingOptions
		{
			get
			{
				return this.m_CullingOptions;
			}
			set
			{
				this.m_CullingOptions = value;
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001FFD RID: 8189 RVA: 0x000356F8 File Offset: 0x000338F8
		// (set) Token: 0x06001FFE RID: 8190 RVA: 0x00035710 File Offset: 0x00033910
		public ReflectionProbeSortingCriteria reflectionProbeSortingCriteria
		{
			get
			{
				return this.m_ReflectionProbeSortingCriteria;
			}
			set
			{
				this.m_ReflectionProbeSortingCriteria = value;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001FFF RID: 8191 RVA: 0x0003571C File Offset: 0x0003391C
		// (set) Token: 0x06002000 RID: 8192 RVA: 0x00035734 File Offset: 0x00033934
		public CameraProperties cameraProperties
		{
			get
			{
				return this.m_CameraProperties;
			}
			set
			{
				this.m_CameraProperties = value;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x00035740 File Offset: 0x00033940
		// (set) Token: 0x06002002 RID: 8194 RVA: 0x00035758 File Offset: 0x00033958
		public Matrix4x4 stereoViewMatrix
		{
			get
			{
				return this.m_StereoViewMatrix;
			}
			set
			{
				this.m_StereoViewMatrix = value;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x00035764 File Offset: 0x00033964
		// (set) Token: 0x06002004 RID: 8196 RVA: 0x0003577C File Offset: 0x0003397C
		public Matrix4x4 stereoProjectionMatrix
		{
			get
			{
				return this.m_StereoProjectionMatrix;
			}
			set
			{
				this.m_StereoProjectionMatrix = value;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x00035788 File Offset: 0x00033988
		// (set) Token: 0x06002006 RID: 8198 RVA: 0x000357A0 File Offset: 0x000339A0
		public float stereoSeparationDistance
		{
			get
			{
				return this.m_StereoSeparationDistance;
			}
			set
			{
				this.m_StereoSeparationDistance = value;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06002007 RID: 8199 RVA: 0x000357AC File Offset: 0x000339AC
		// (set) Token: 0x06002008 RID: 8200 RVA: 0x000357C4 File Offset: 0x000339C4
		public float accurateOcclusionThreshold
		{
			get
			{
				return this.m_AccurateOcclusionThreshold;
			}
			set
			{
				this.m_AccurateOcclusionThreshold = Mathf.Max(-1f, value);
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x000357D8 File Offset: 0x000339D8
		// (set) Token: 0x0600200A RID: 8202 RVA: 0x000357F0 File Offset: 0x000339F0
		public int maximumPortalCullingJobs
		{
			get
			{
				return this.m_MaximumPortalCullingJobs;
			}
			set
			{
				bool flag = value < 1 || value > 16;
				if (flag)
				{
					throw new ArgumentOutOfRangeException(string.Format("{0} was {1}, but must be in range {2} to {3}", new object[] { "maximumPortalCullingJobs", this.maximumPortalCullingJobs, 1, 16 }));
				}
				this.m_MaximumPortalCullingJobs = value;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x00035854 File Offset: 0x00033A54
		public static int cullingJobsLowerLimit
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x00035868 File Offset: 0x00033A68
		public static int cullingJobsUpperLimit
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x0003587C File Offset: 0x00033A7C
		public unsafe float GetLayerCullingDistance(int layerIndex)
		{
			bool flag = layerIndex < 0 || layerIndex >= 32;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("{0} was {1}, but must be at least 0 and less than {2}", "layerIndex", layerIndex, 32));
			}
			fixed (float* ptr = &this.m_LayerFarCullDistances.FixedElementField)
			{
				float* ptr2 = ptr;
				return ptr2[layerIndex];
			}
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000358DC File Offset: 0x00033ADC
		public unsafe void SetLayerCullingDistance(int layerIndex, float distance)
		{
			bool flag = layerIndex < 0 || layerIndex >= 32;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("{0} was {1}, but must be at least 0 and less than {2}", "layerIndex", layerIndex, 32));
			}
			fixed (float* ptr = &this.m_LayerFarCullDistances.FixedElementField)
			{
				float* ptr2 = ptr;
				ptr2[layerIndex] = distance;
			}
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x0003593C File Offset: 0x00033B3C
		public unsafe Plane GetCullingPlane(int index)
		{
			bool flag = index < 0 || index >= this.cullingPlaneCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("{0} was {1}, but must be at least 0 and less than {2}", "index", index, this.cullingPlaneCount));
			}
			fixed (byte* ptr = &this.m_CullingPlanes.FixedElementField)
			{
				byte* ptr2 = ptr;
				Plane* ptr3 = (Plane*)ptr2;
				return ptr3[index];
			}
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000359B0 File Offset: 0x00033BB0
		public unsafe void SetCullingPlane(int index, Plane plane)
		{
			bool flag = index < 0 || index >= this.cullingPlaneCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("{0} was {1}, but must be at least 0 and less than {2}", "index", index, this.cullingPlaneCount));
			}
			fixed (byte* ptr = &this.m_CullingPlanes.FixedElementField)
			{
				byte* ptr2 = ptr;
				Plane* ptr3 = (Plane*)ptr2;
				ptr3[index] = plane;
			}
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x00035A24 File Offset: 0x00033C24
		public bool Equals(ScriptableCullingParameters other)
		{
			for (int i = 0; i < 32; i++)
			{
				bool flag = !this.GetLayerCullingDistance(i).Equals(other.GetLayerCullingDistance(i));
				if (flag)
				{
					return false;
				}
			}
			for (int j = 0; j < this.cullingPlaneCount; j++)
			{
				bool flag2 = !this.GetCullingPlane(j).Equals(other.GetCullingPlane(j));
				if (flag2)
				{
					return false;
				}
			}
			return this.m_IsOrthographic == other.m_IsOrthographic && this.m_LODParameters.Equals(other.m_LODParameters) && this.m_CullingPlaneCount == other.m_CullingPlaneCount && this.m_CullingMask == other.m_CullingMask && this.m_SceneMask == other.m_SceneMask && this.m_LayerCull == other.m_LayerCull && this.m_CullingMatrix.Equals(other.m_CullingMatrix) && this.m_Origin.Equals(other.m_Origin) && this.m_ShadowDistance.Equals(other.m_ShadowDistance) && this.m_CullingOptions == other.m_CullingOptions && this.m_ReflectionProbeSortingCriteria == other.m_ReflectionProbeSortingCriteria && this.m_CameraProperties.Equals(other.m_CameraProperties) && this.m_AccurateOcclusionThreshold.Equals(other.m_AccurateOcclusionThreshold) && this.m_StereoViewMatrix.Equals(other.m_StereoViewMatrix) && this.m_StereoProjectionMatrix.Equals(other.m_StereoProjectionMatrix) && this.m_StereoSeparationDistance.Equals(other.m_StereoSeparationDistance) && this.m_maximumVisibleLights == other.m_maximumVisibleLights;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x00035BFC File Offset: 0x00033DFC
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is ScriptableCullingParameters && this.Equals((ScriptableCullingParameters)obj);
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x00035C34 File Offset: 0x00033E34
		public override int GetHashCode()
		{
			int num = this.m_IsOrthographic;
			num = (num * 397) ^ this.m_LODParameters.GetHashCode();
			num = (num * 397) ^ this.m_CullingPlaneCount;
			num = (num * 397) ^ (int)this.m_CullingMask;
			num = (num * 397) ^ this.m_SceneMask.GetHashCode();
			num = (num * 397) ^ this.m_LayerCull;
			num = (num * 397) ^ this.m_CullingMatrix.GetHashCode();
			num = (num * 397) ^ this.m_Origin.GetHashCode();
			num = (num * 397) ^ this.m_ShadowDistance.GetHashCode();
			num = (num * 397) ^ (int)this.m_CullingOptions;
			num = (num * 397) ^ (int)this.m_ReflectionProbeSortingCriteria;
			num = (num * 397) ^ this.m_CameraProperties.GetHashCode();
			num = (num * 397) ^ this.m_AccurateOcclusionThreshold.GetHashCode();
			num = (num * 397) ^ this.m_MaximumPortalCullingJobs.GetHashCode();
			num = (num * 397) ^ this.m_StereoViewMatrix.GetHashCode();
			num = (num * 397) ^ this.m_StereoProjectionMatrix.GetHashCode();
			num = (num * 397) ^ this.m_StereoSeparationDistance.GetHashCode();
			return (num * 397) ^ this.m_maximumVisibleLights;
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x00035DAC File Offset: 0x00033FAC
		public static bool operator ==(ScriptableCullingParameters left, ScriptableCullingParameters right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x00035DC8 File Offset: 0x00033FC8
		public static bool operator !=(ScriptableCullingParameters left, ScriptableCullingParameters right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000BC1 RID: 3009
		private int m_IsOrthographic;

		// Token: 0x04000BC2 RID: 3010
		private LODParameters m_LODParameters;

		// Token: 0x04000BC3 RID: 3011
		private const int k_MaximumCullingPlaneCount = 10;

		// Token: 0x04000BC4 RID: 3012
		public static readonly int maximumCullingPlaneCount = 10;

		// Token: 0x04000BC5 RID: 3013
		[FixedBuffer(typeof(byte), 160)]
		internal ScriptableCullingParameters.<m_CullingPlanes>e__FixedBuffer m_CullingPlanes;

		// Token: 0x04000BC6 RID: 3014
		private int m_CullingPlaneCount;

		// Token: 0x04000BC7 RID: 3015
		private uint m_CullingMask;

		// Token: 0x04000BC8 RID: 3016
		private ulong m_SceneMask;

		// Token: 0x04000BC9 RID: 3017
		private const int k_LayerCount = 32;

		// Token: 0x04000BCA RID: 3018
		public static readonly int layerCount = 32;

		// Token: 0x04000BCB RID: 3019
		[FixedBuffer(typeof(float), 32)]
		internal ScriptableCullingParameters.<m_LayerFarCullDistances>e__FixedBuffer m_LayerFarCullDistances;

		// Token: 0x04000BCC RID: 3020
		private int m_LayerCull;

		// Token: 0x04000BCD RID: 3021
		private Matrix4x4 m_CullingMatrix;

		// Token: 0x04000BCE RID: 3022
		private Vector3 m_Origin;

		// Token: 0x04000BCF RID: 3023
		private float m_ShadowDistance;

		// Token: 0x04000BD0 RID: 3024
		private CullingOptions m_CullingOptions;

		// Token: 0x04000BD1 RID: 3025
		private ReflectionProbeSortingCriteria m_ReflectionProbeSortingCriteria;

		// Token: 0x04000BD2 RID: 3026
		private CameraProperties m_CameraProperties;

		// Token: 0x04000BD3 RID: 3027
		private float m_AccurateOcclusionThreshold;

		// Token: 0x04000BD4 RID: 3028
		private int m_MaximumPortalCullingJobs;

		// Token: 0x04000BD5 RID: 3029
		private const int k_CullingJobCountLowerLimit = 1;

		// Token: 0x04000BD6 RID: 3030
		private const int k_CullingJobCountUpperLimit = 16;

		// Token: 0x04000BD7 RID: 3031
		private Matrix4x4 m_StereoViewMatrix;

		// Token: 0x04000BD8 RID: 3032
		private Matrix4x4 m_StereoProjectionMatrix;

		// Token: 0x04000BD9 RID: 3033
		private float m_StereoSeparationDistance;

		// Token: 0x04000BDA RID: 3034
		private int m_maximumVisibleLights;

		// Token: 0x020003BB RID: 955
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 160)]
		public struct <m_CullingPlanes>e__FixedBuffer
		{
			// Token: 0x04000BDB RID: 3035
			public byte FixedElementField;
		}

		// Token: 0x020003BC RID: 956
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 128)]
		public struct <m_LayerFarCullDistances>e__FixedBuffer
		{
			// Token: 0x04000BDC RID: 3036
			public float FixedElementField;
		}
	}
}
