using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

namespace Abecombe.ComputeUtilities
{
    [Serializable]
    public class ComputeProgram
    {
        [SerializeField]
        private ComputeShader _shader;
        public ComputeShader Shader => _shader;
        public bool IsInitialized => _shader != null;

        private Dictionary<string, ComputeKernel> _kernels = new();
#if ENABLE_PROFILER
        private readonly Dictionary<int, string> _kernelNames = new();
#endif

        private Dictionary<string, int> _propertyIdByName = new();
        private Dictionary<(string, string[]), int[]> _propertyIdsByName = new();
        private Dictionary<string, LocalKeyword> _localKeywordByName = new();

        private LocalKeyword _directDispatchKeyword;
        private LocalKeyword _indirectDispatchKeyword;
        private bool _dispatchKeywordsResolved;

        private int[] _intArr = new int[4];

        public void Init()
        {
            _kernels.Clear();
#if ENABLE_PROFILER
            _kernelNames.Clear();
#endif
            _propertyIdByName.Clear();
            _propertyIdsByName.Clear();
            _localKeywordByName.Clear();
            _dispatchKeywordsResolved = false;
            if (_shader == null)
            {
                Debug.LogError("Compute Shader is Null. Please set a Compute Shader to dispatch kernels.");
            }
        }
        public void Init(ComputeShader shader)
        {
            _shader = shader;
            Init();
        }
        public void Init(string shaderResourcePath)
        {
            _shader = string.IsNullOrEmpty(shaderResourcePath) ? null : Resources.Load<ComputeShader>(shaderResourcePath);
            Init();
        }

        public ComputeKernel FindKernel(string name)
        {
            if (_shader == null)
            {
                Debug.LogError($"Cannot find kernel '{name}' because Compute Shader is null.");
                return null;
            }

            if (_kernels.TryGetValue(name, out var kernel))
                return kernel;

            kernel = new ComputeKernel(this, name);
            _kernels.Add(name, kernel);
#if ENABLE_PROFILER
            _kernelNames[kernel.Index] = name;
#endif
            return kernel;
        }

        public int GetPropertyID(string name)
        {
            if (_propertyIdByName.TryGetValue(name, out var id))
                return id;

            id = UnityEngine.Shader.PropertyToID(name);
            _propertyIdByName.Add(name, id);
            return id;
        }

        public int[] GetPropertyIDs(string name, string[] concatNames)
        {
            var key = (name, concatNames);

            if (_propertyIdsByName.TryGetValue(key, out var ids))
                return ids;

            ids = new int[concatNames.Length];
            for (int i = 0; i < concatNames.Length; i++)
                ids[i] = UnityEngine.Shader.PropertyToID(name + concatNames[i]);
            _propertyIdsByName.Add(key, ids);
            return ids;
        }

        #region SetBool
        public void SetBool(int id, bool value)
        {
            Shader.SetBool(id, value);
        }
        public void SetBool(string name, bool value)
        {
            Shader.SetBool(name, value);
        }

        public void SetBool(CommandBuffer cb, int id, bool value)
        {
            cb.SetComputeIntParam(Shader, id, value ? 1 : 0);
        }
        public void SetBool(CommandBuffer cb, string name, bool value)
        {
            cb.SetComputeIntParam(Shader, name, value ? 1 : 0);
        }

        public void SetBool(IComputeCommandBuffer cb, int id, bool value)
        {
            cb.SetComputeIntParam(Shader, id, value ? 1 : 0);
        }
        public void SetBool(IComputeCommandBuffer cb, string name, bool value)
        {
            cb.SetComputeIntParam(Shader, name, value ? 1 : 0);
        }
        #endregion

        #region SetInt
        public void SetInt(int id, int value)
        {
            Shader.SetInt(id, value);
        }
        public void SetInt(int id, uint value)
        {
            Shader.SetInt(id, (int)value);
        }
        public void SetInt(string name, int value)
        {
            Shader.SetInt(name, value);
        }
        public void SetInt(string name, uint value)
        {
            Shader.SetInt(name, (int)value);
        }

        public void SetInt(CommandBuffer cb, int id, int value)
        {
            cb.SetComputeIntParam(Shader, id, value);
        }
        public void SetInt(CommandBuffer cb, int id, uint value)
        {
            cb.SetComputeIntParam(Shader, id, (int)value);
        }
        public void SetInt(CommandBuffer cb, string name, int value)
        {
            cb.SetComputeIntParam(Shader, name, value);
        }
        public void SetInt(CommandBuffer cb, string name, uint value)
        {
            cb.SetComputeIntParam(Shader, name, (int)value);
        }

        public void SetInt(IComputeCommandBuffer cb, int id, int value)
        {
            cb.SetComputeIntParam(Shader, id, value);
        }
        public void SetInt(IComputeCommandBuffer cb, int id, uint value)
        {
            cb.SetComputeIntParam(Shader, id, (int)value);
        }
        public void SetInt(IComputeCommandBuffer cb, string name, int value)
        {
            cb.SetComputeIntParam(Shader, name, value);
        }
        public void SetInt(IComputeCommandBuffer cb, string name, uint value)
        {
            cb.SetComputeIntParam(Shader, name, (int)value);
        }
        #endregion

        #region SetInts
        private void SetInts(int id)
        {
            Shader.SetInts(id, _intArr);
        }
        public void SetInts(int id, int x, int y)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            SetInts(id);
        }
        public void SetInts(int id, int x, int y, int z)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            SetInts(id);
        }
        public void SetInts(int id, int x, int y, int z, int w)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            _intArr[3] = w;
            SetInts(id);
        }
        public void SetInts(int id, int2 value)
        {
            SetInts(id, value.x, value.y);
        }
        public void SetInts(int id, int3 value)
        {
            SetInts(id, value.x, value.y, value.z);
        }
        public void SetInts(int id, int4 value)
        {
            SetInts(id, value.x, value.y, value.z, value.w);
        }
        public void SetInts(int id, uint x, uint y)
        {
            SetInts(id, (int)x, (int)y);
        }
        public void SetInts(int id, uint x, uint y, uint z)
        {
            SetInts(id, (int)x, (int)y, (int)z);
        }
        public void SetInts(int id, uint x, uint y, uint z, uint w)
        {
            SetInts(id, (int)x, (int)y, (int)z, (int)w);
        }
        public void SetInts(int id, uint2 value)
        {
            SetInts(id, (int)value.x, (int)value.y);
        }
        public void SetInts(int id, uint3 value)
        {
            SetInts(id, (int)value.x, (int)value.y, (int)value.z);
        }
        public void SetInts(int id, uint4 value)
        {
            SetInts(id, (int)value.x, (int)value.y, (int)value.z, (int)value.w);
        }
        private void SetInts(string name)
        {
            Shader.SetInts(name, _intArr);
        }
        public void SetInts(string name, int x, int y)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            SetInts(name);
        }
        public void SetInts(string name, int x, int y, int z)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            SetInts(name);
        }
        public void SetInts(string name, int x, int y, int z, int w)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            _intArr[3] = w;
            SetInts(name);
        }
        public void SetInts(string name, int2 value)
        {
            SetInts(name, value.x, value.y);
        }
        public void SetInts(string name, int3 value)
        {
            SetInts(name, value.x, value.y, value.z);
        }
        public void SetInts(string name, int4 value)
        {
            SetInts(name, value.x, value.y, value.z, value.w);
        }
        public void SetInts(string name, uint x, uint y)
        {
            SetInts(name, (int)x, (int)y);
        }
        public void SetInts(string name, uint x, uint y, uint z)
        {
            SetInts(name, (int)x, (int)y, (int)z);
        }
        public void SetInts(string name, uint x, uint y, uint z, uint w)
        {
            SetInts(name, (int)x, (int)y, (int)z, (int)w);
        }
        public void SetInts(string name, uint2 value)
        {
            SetInts(name, (int)value.x, (int)value.y);
        }
        public void SetInts(string name, uint3 value)
        {
            SetInts(name, (int)value.x, (int)value.y, (int)value.z);
        }
        public void SetInts(string name, uint4 value)
        {
            SetInts(name, (int)value.x, (int)value.y, (int)value.z, (int)value.w);
        }

        private void SetInts(CommandBuffer cb, int id)
        {
            cb.SetComputeIntParams(Shader, id, _intArr);
        }
        public void SetInts(CommandBuffer cb, int id, int x, int y)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            SetInts(cb, id);
        }
        public void SetInts(CommandBuffer cb, int id, int x, int y, int z)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            SetInts(cb, id);
        }
        public void SetInts(CommandBuffer cb, int id, int x, int y, int z, int w)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            _intArr[3] = w;
            SetInts(cb, id);
        }
        public void SetInts(CommandBuffer cb, int id, int2 value)
        {
            SetInts(cb, id, value.x, value.y);
        }
        public void SetInts(CommandBuffer cb, int id, int3 value)
        {
            SetInts(cb, id, value.x, value.y, value.z);
        }
        public void SetInts(CommandBuffer cb, int id, int4 value)
        {
            SetInts(cb, id, value.x, value.y, value.z, value.w);
        }
        public void SetInts(CommandBuffer cb, int id, uint x, uint y)
        {
            SetInts(cb, id, (int)x, (int)y);
        }
        public void SetInts(CommandBuffer cb, int id, uint x, uint y, uint z)
        {
            SetInts(cb, id, (int)x, (int)y, (int)z);
        }
        public void SetInts(CommandBuffer cb, int id, uint x, uint y, uint z, uint w)
        {
            SetInts(cb, id, (int)x, (int)y, (int)z, (int)w);
        }
        public void SetInts(CommandBuffer cb, int id, uint2 value)
        {
            SetInts(cb, id, (int)value.x, (int)value.y);
        }
        public void SetInts(CommandBuffer cb, int id, uint3 value)
        {
            SetInts(cb, id, (int)value.x, (int)value.y, (int)value.z);
        }
        public void SetInts(CommandBuffer cb, int id, uint4 value)
        {
            SetInts(cb, id, (int)value.x, (int)value.y, (int)value.z, (int)value.w);
        }
        private void SetInts(CommandBuffer cb, string name)
        {
            cb.SetComputeIntParams(Shader, name, _intArr);
        }
        public void SetInts(CommandBuffer cb, string name, int x, int y)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            SetInts(cb, name);
        }
        public void SetInts(CommandBuffer cb, string name, int x, int y, int z)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            SetInts(cb, name);
        }
        public void SetInts(CommandBuffer cb, string name, int x, int y, int z, int w)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            _intArr[3] = w;
            SetInts(cb, name);
        }
        public void SetInts(CommandBuffer cb, string name, int2 value)
        {
            SetInts(cb, name, value.x, value.y);
        }
        public void SetInts(CommandBuffer cb, string name, int3 value)
        {
            SetInts(cb, name, value.x, value.y, value.z);
        }
        public void SetInts(CommandBuffer cb, string name, int4 value)
        {
            SetInts(cb, name, value.x, value.y, value.z, value.w);
        }
        public void SetInts(CommandBuffer cb, string name, uint x, uint y)
        {
            SetInts(cb, name, (int)x, (int)y);
        }
        public void SetInts(CommandBuffer cb, string name, uint x, uint y, uint z)
        {
            SetInts(cb, name, (int)x, (int)y, (int)z);
        }
        public void SetInts(CommandBuffer cb, string name, uint x, uint y, uint z, uint w)
        {
            SetInts(cb, name, (int)x, (int)y, (int)z, (int)w);
        }
        public void SetInts(CommandBuffer cb, string name, uint2 value)
        {
            SetInts(cb, name, (int)value.x, (int)value.y);
        }
        public void SetInts(CommandBuffer cb, string name, uint3 value)
        {
            SetInts(cb, name, (int)value.x, (int)value.y, (int)value.z);
        }
        public void SetInts(CommandBuffer cb, string name, uint4 value)
        {
            SetInts(cb, name, (int)value.x, (int)value.y, (int)value.z, (int)value.w);
        }

        private void SetInts(IComputeCommandBuffer cb, int id)
        {
            cb.SetComputeIntParams(Shader, id, _intArr);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, int x, int y)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            SetInts(cb, id);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, int x, int y, int z)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            SetInts(cb, id);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, int x, int y, int z, int w)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            _intArr[3] = w;
            SetInts(cb, id);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, int2 value)
        {
            SetInts(cb, id, value.x, value.y);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, int3 value)
        {
            SetInts(cb, id, value.x, value.y, value.z);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, int4 value)
        {
            SetInts(cb, id, value.x, value.y, value.z, value.w);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, uint x, uint y)
        {
            SetInts(cb, id, (int)x, (int)y);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, uint x, uint y, uint z)
        {
            SetInts(cb, id, (int)x, (int)y, (int)z);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, uint x, uint y, uint z, uint w)
        {
            SetInts(cb, id, (int)x, (int)y, (int)z, (int)w);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, uint2 value)
        {
            SetInts(cb, id, (int)value.x, (int)value.y);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, uint3 value)
        {
            SetInts(cb, id, (int)value.x, (int)value.y, (int)value.z);
        }
        public void SetInts(IComputeCommandBuffer cb, int id, uint4 value)
        {
            SetInts(cb, id, (int)value.x, (int)value.y, (int)value.z, (int)value.w);
        }
        private void SetInts(IComputeCommandBuffer cb, string name)
        {
            cb.SetComputeIntParams(Shader, name, _intArr);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, int x, int y)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            SetInts(cb, name);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, int x, int y, int z)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            SetInts(cb, name);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, int x, int y, int z, int w)
        {
            _intArr[0] = x;
            _intArr[1] = y;
            _intArr[2] = z;
            _intArr[3] = w;
            SetInts(cb, name);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, int2 value)
        {
            SetInts(cb, name, value.x, value.y);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, int3 value)
        {
            SetInts(cb, name, value.x, value.y, value.z);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, int4 value)
        {
            SetInts(cb, name, value.x, value.y, value.z, value.w);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, uint x, uint y)
        {
            SetInts(cb, name, (int)x, (int)y);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, uint x, uint y, uint z)
        {
            SetInts(cb, name, (int)x, (int)y, (int)z);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, uint x, uint y, uint z, uint w)
        {
            SetInts(cb, name, (int)x, (int)y, (int)z, (int)w);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, uint2 value)
        {
            SetInts(cb, name, (int)value.x, (int)value.y);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, uint3 value)
        {
            SetInts(cb, name, (int)value.x, (int)value.y, (int)value.z);
        }
        public void SetInts(IComputeCommandBuffer cb, string name, uint4 value)
        {
            SetInts(cb, name, (int)value.x, (int)value.y, (int)value.z, (int)value.w);
        }
        #endregion

        #region SetFloat
        public void SetFloat(int id, float value)
        {
            Shader.SetFloat(id, value);
        }
        public void SetFloat(string name, float value)
        {
            Shader.SetFloat(name, value);
        }

        public void SetFloat(CommandBuffer cb, int id, float value)
        {
            cb.SetComputeFloatParam(Shader, id, value);
        }
        public void SetFloat(CommandBuffer cb, string name, float value)
        {
            cb.SetComputeFloatParam(Shader, name, value);
        }

        public void SetFloat(IComputeCommandBuffer cb, int id, float value)
        {
            cb.SetComputeFloatParam(Shader, id, value);
        }
        public void SetFloat(IComputeCommandBuffer cb, string name, float value)
        {
            cb.SetComputeFloatParam(Shader, name, value);
        }
        #endregion

        #region SetVector
        public void SetVector(int id, float x, float y)
        {
            Shader.SetVector(id, new Vector4(x, y));
        }
        public void SetVector(int id, float x, float y, float z)
        {
            Shader.SetVector(id, new Vector4(x, y, z));
        }
        public void SetVector(int id, float x, float y, float z, float w)
        {
            Shader.SetVector(id, new Vector4(x, y, z, w));
        }
        public void SetVector(int id, float2 value)
        {
            Shader.SetVector(id, new Vector4(value.x, value.y));
        }
        public void SetVector(int id, float3 value)
        {
            Shader.SetVector(id, new Vector4(value.x, value.y, value.z));
        }
        public void SetVector(int id, float4 value)
        {
            Shader.SetVector(id, new Vector4(value.x, value.y, value.z, value.w));
        }
        public void SetVector(int id, Vector2 value)
        {
            Shader.SetVector(id, value);
        }
        public void SetVector(int id, Vector3 value)
        {
            Shader.SetVector(id, value);
        }
        public void SetVector(int id, Vector4 value)
        {
            Shader.SetVector(id, value);
        }
        public void SetVector(string name, float x, float y)
        {
            Shader.SetVector(name, new Vector4(x, y));
        }
        public void SetVector(string name, float x, float y, float z)
        {
            Shader.SetVector(name, new Vector4(x, y, z));
        }
        public void SetVector(string name, float x, float y, float z, float w)
        {
            Shader.SetVector(name, new Vector4(x, y, z, w));
        }
        public void SetVector(string name, float2 value)
        {
            Shader.SetVector(name, new Vector4(value.x, value.y));
        }
        public void SetVector(string name, float3 value)
        {
            Shader.SetVector(name, new Vector4(value.x, value.y, value.z));
        }
        public void SetVector(string name, float4 value)
        {
            Shader.SetVector(name, new Vector4(value.x, value.y, value.z, value.w));
        }
        public void SetVector(string name, Vector2 value)
        {
            Shader.SetVector(name, value);
        }
        public void SetVector(string name, Vector3 value)
        {
            Shader.SetVector(name, value);
        }
        public void SetVector(string name, Vector4 value)
        {
            Shader.SetVector(name, value);
        }

        public void SetVector(CommandBuffer cb, int id, float x, float y)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(x, y));
        }
        public void SetVector(CommandBuffer cb, int id, float x, float y, float z)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(x, y, z));
        }
        public void SetVector(CommandBuffer cb, int id, float x, float y, float z, float w)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(x, y, z, w));
        }
        public void SetVector(CommandBuffer cb, int id, float2 value)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(value.x, value.y));
        }
        public void SetVector(CommandBuffer cb, int id, float3 value)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(value.x, value.y, value.z));
        }
        public void SetVector(CommandBuffer cb, int id, float4 value)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(value.x, value.y, value.z, value.w));
        }
        public void SetVector(CommandBuffer cb, int id, Vector2 value)
        {
            cb.SetComputeVectorParam(Shader, id, value);
        }
        public void SetVector(CommandBuffer cb, int id, Vector3 value)
        {
            cb.SetComputeVectorParam(Shader, id, value);
        }
        public void SetVector(CommandBuffer cb, int id, Vector4 value)
        {
            cb.SetComputeVectorParam(Shader, id, value);
        }
        public void SetVector(CommandBuffer cb, string name, float x, float y)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(x, y));
        }
        public void SetVector(CommandBuffer cb, string name, float x, float y, float z)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(x, y, z));
        }
        public void SetVector(CommandBuffer cb, string name, float x, float y, float z, float w)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(x, y, z, w));
        }
        public void SetVector(CommandBuffer cb, string name, float2 value)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(value.x, value.y));
        }
        public void SetVector(CommandBuffer cb, string name, float3 value)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(value.x, value.y, value.z));
        }
        public void SetVector(CommandBuffer cb, string name, float4 value)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(value.x, value.y, value.z, value.w));
        }
        public void SetVector(CommandBuffer cb, string name, Vector2 value)
        {
            cb.SetComputeVectorParam(Shader, name, value);
        }
        public void SetVector(CommandBuffer cb, string name, Vector3 value)
        {
            cb.SetComputeVectorParam(Shader, name, value);
        }
        public void SetVector(CommandBuffer cb, string name, Vector4 value)
        {
            cb.SetComputeVectorParam(Shader, name, value);
        }

        public void SetVector(IComputeCommandBuffer cb, int id, float x, float y)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(x, y));
        }
        public void SetVector(IComputeCommandBuffer cb, int id, float x, float y, float z)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(x, y, z));
        }
        public void SetVector(IComputeCommandBuffer cb, int id, float x, float y, float z, float w)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(x, y, z, w));
        }
        public void SetVector(IComputeCommandBuffer cb, int id, float2 value)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(value.x, value.y));
        }
        public void SetVector(IComputeCommandBuffer cb, int id, float3 value)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(value.x, value.y, value.z));
        }
        public void SetVector(IComputeCommandBuffer cb, int id, float4 value)
        {
            cb.SetComputeVectorParam(Shader, id, new Vector4(value.x, value.y, value.z, value.w));
        }
        public void SetVector(IComputeCommandBuffer cb, int id, Vector2 value)
        {
            cb.SetComputeVectorParam(Shader, id, value);
        }
        public void SetVector(IComputeCommandBuffer cb, int id, Vector3 value)
        {
            cb.SetComputeVectorParam(Shader, id, value);
        }
        public void SetVector(IComputeCommandBuffer cb, int id, Vector4 value)
        {
            cb.SetComputeVectorParam(Shader, id, value);
        }
        public void SetVector(IComputeCommandBuffer cb, string name, float x, float y)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(x, y));
        }
        public void SetVector(IComputeCommandBuffer cb, string name, float x, float y, float z)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(x, y, z));
        }
        public void SetVector(IComputeCommandBuffer cb, string name, float x, float y, float z, float w)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(x, y, z, w));
        }
        public void SetVector(IComputeCommandBuffer cb, string name, float2 value)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(value.x, value.y));
        }
        public void SetVector(IComputeCommandBuffer cb, string name, float3 value)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(value.x, value.y, value.z));
        }
        public void SetVector(IComputeCommandBuffer cb, string name, float4 value)
        {
            cb.SetComputeVectorParam(Shader, name, new Vector4(value.x, value.y, value.z, value.w));
        }
        public void SetVector(IComputeCommandBuffer cb, string name, Vector2 value)
        {
            cb.SetComputeVectorParam(Shader, name, value);
        }
        public void SetVector(IComputeCommandBuffer cb, string name, Vector3 value)
        {
            cb.SetComputeVectorParam(Shader, name, value);
        }
        public void SetVector(IComputeCommandBuffer cb, string name, Vector4 value)
        {
            cb.SetComputeVectorParam(Shader, name, value);
        }
        #endregion

        #region SetMatrix
        public void SetMatrix(int id, Matrix4x4 matrix)
        {
            Shader.SetMatrix(id, matrix);
        }
        public void SetMatrix(int id, float4x4 matrix)
        {
            Shader.SetMatrix(id, matrix);
        }
        public void SetMatrix(string name, Matrix4x4 matrix)
        {
            Shader.SetMatrix(name, matrix);
        }
        public void SetMatrix(string name, float4x4 matrix)
        {
            Shader.SetMatrix(name, matrix);
        }

        public void SetMatrix(CommandBuffer cb, int id, Matrix4x4 matrix)
        {
            cb.SetComputeMatrixParam(Shader, id, matrix);
        }
        public void SetMatrix(CommandBuffer cb, int id, float4x4 matrix)
        {
            cb.SetComputeMatrixParam(Shader, id, matrix);
        }
        public void SetMatrix(CommandBuffer cb, string name, Matrix4x4 matrix)
        {
            cb.SetComputeMatrixParam(Shader, name, matrix);
        }
        public void SetMatrix(CommandBuffer cb, string name, float4x4 matrix)
        {
            cb.SetComputeMatrixParam(Shader, name, matrix);
        }

        public void SetMatrix(IComputeCommandBuffer cb, int id, Matrix4x4 matrix)
        {
            cb.SetComputeMatrixParam(Shader, id, matrix);
        }
        public void SetMatrix(IComputeCommandBuffer cb, int id, float4x4 matrix)
        {
            cb.SetComputeMatrixParam(Shader, id, matrix);
        }
        public void SetMatrix(IComputeCommandBuffer cb, string name, Matrix4x4 matrix)
        {
            cb.SetComputeMatrixParam(Shader, name, matrix);
        }
        public void SetMatrix(IComputeCommandBuffer cb, string name, float4x4 matrix)
        {
            cb.SetComputeMatrixParam(Shader, name, matrix);
        }
        #endregion

        #region SetBuffer
        public void SetBuffer(int kernelIndex, int id, GraphicsBuffer buffer)
        {
            Shader.SetBuffer(kernelIndex, id, buffer);
        }
        public void SetBuffer(ComputeKernel kernel, int id, GraphicsBuffer buffer)
        {
            SetBuffer(kernel.Index, id, buffer);
        }
        public void SetBuffer(int kernelIndex, string name, GraphicsBuffer buffer)
        {
            Shader.SetBuffer(kernelIndex, name, buffer);
        }
        public void SetBuffer(ComputeKernel kernel, string name, GraphicsBuffer buffer)
        {
            SetBuffer(kernel.Index, name, buffer);
        }

        public void SetBuffer(CommandBuffer cb, int kernelIndex, int id, GraphicsBuffer buffer)
        {
            cb.SetComputeBufferParam(Shader, kernelIndex, id, buffer);
        }
        public void SetBuffer(CommandBuffer cb, ComputeKernel kernel, int id, GraphicsBuffer buffer)
        {
            SetBuffer(cb, kernel.Index, id, buffer);
        }
        public void SetBuffer(CommandBuffer cb, int kernelIndex, string name, GraphicsBuffer buffer)
        {
            cb.SetComputeBufferParam(Shader, kernelIndex, name, buffer);
        }
        public void SetBuffer(CommandBuffer cb, ComputeKernel kernel, string name, GraphicsBuffer buffer)
        {
            SetBuffer(cb, kernel.Index, name, buffer);
        }

        public void SetBuffer(IComputeCommandBuffer cb, int kernelIndex, int id, GraphicsBuffer buffer)
        {
            cb.SetComputeBufferParam(Shader, kernelIndex, id, buffer);
        }
        public void SetBuffer(IComputeCommandBuffer cb, ComputeKernel kernel, int id, GraphicsBuffer buffer)
        {
            SetBuffer(cb, kernel.Index, id, buffer);
        }
        public void SetBuffer(IComputeCommandBuffer cb, int kernelIndex, string name, GraphicsBuffer buffer)
        {
            cb.SetComputeBufferParam(Shader, kernelIndex, name, buffer);
        }
        public void SetBuffer(IComputeCommandBuffer cb, ComputeKernel kernel, string name, GraphicsBuffer buffer)
        {
            SetBuffer(cb, kernel.Index, name, buffer);
        }
        #endregion

        #region SetConstantBuffer
        public void SetConstantBuffer(int id, GraphicsBuffer buffer, int offset = 0, int size = -1)
        {
            if (buffer.target != GraphicsBuffer.Target.Constant)
            {
                Debug.LogError("Buffer is not a constant buffer");
                return;
            }
            if (buffer.count != 1)
            {
                Debug.LogError("Constant Buffer should be a single element");
                return;
            }
            size = size == -1 ? buffer.stride - offset : size;
            Shader.SetConstantBuffer(id, buffer, offset, size);
        }
        public void SetConstantBuffer(string name, GraphicsBuffer buffer, int offset = 0, int size = -1)
        {
            if (buffer.target != GraphicsBuffer.Target.Constant)
            {
                Debug.LogError("Buffer is not a constant buffer");
                return;
            }
            if (buffer.count != 1)
            {
                Debug.LogError("Constant Buffer should be a single element");
                return;
            }
            size = size == -1 ? buffer.stride - offset : size;
            Shader.SetConstantBuffer(name, buffer, offset, size);
        }

        public void SetConstantBuffer(CommandBuffer cb, int id, GraphicsBuffer buffer, int offset = 0, int size = -1)
        {
            if (buffer.target != GraphicsBuffer.Target.Constant)
            {
                Debug.LogError("Buffer is not a constant buffer");
                return;
            }
            if (buffer.count != 1)
            {
                Debug.LogError("Constant Buffer should be a single element");
                return;
            }
            size = size == -1 ? buffer.stride - offset : size;
            cb.SetComputeConstantBufferParam(Shader, id, buffer, offset, size);
        }
        public void SetConstantBuffer(CommandBuffer cb, string name, GraphicsBuffer buffer, int offset = 0, int size = -1)
        {
            if (buffer.target != GraphicsBuffer.Target.Constant)
            {
                Debug.LogError("Buffer is not a constant buffer");
                return;
            }
            if (buffer.count != 1)
            {
                Debug.LogError("Constant Buffer should be a single element");
                return;
            }
            size = size == -1 ? buffer.stride - offset : size;
            cb.SetComputeConstantBufferParam(Shader, name, buffer, offset, size);
        }

        public void SetConstantBuffer(IComputeCommandBuffer cb, int id, GraphicsBuffer buffer, int offset = 0, int size = -1)
        {
            if (buffer.target != GraphicsBuffer.Target.Constant)
            {
                Debug.LogError("Buffer is not a constant buffer");
                return;
            }
            if (buffer.count != 1)
            {
                Debug.LogError("Constant Buffer should be a single element");
                return;
            }
            size = size == -1 ? buffer.stride - offset : size;
            cb.SetComputeConstantBufferParam(Shader, id, buffer, offset, size);
        }
        public void SetConstantBuffer(IComputeCommandBuffer cb, string name, GraphicsBuffer buffer, int offset = 0, int size = -1)
        {
            if (buffer.target != GraphicsBuffer.Target.Constant)
            {
                Debug.LogError("Buffer is not a constant buffer");
                return;
            }
            if (buffer.count != 1)
            {
                Debug.LogError("Constant Buffer should be a single element");
                return;
            }
            size = size == -1 ? buffer.stride - offset : size;
            cb.SetComputeConstantBufferParam(Shader, name, buffer, offset, size);
        }
        #endregion

        #region SetTexture
        public void SetTexture(int kernelIndex, int id, Texture tex)
        {
            Shader.SetTexture(kernelIndex, id, tex);
        }
        public void SetTexture(ComputeKernel kernel, int id, Texture tex)
        {
            SetTexture(kernel.Index, id, tex);
        }
        public void SetTexture(int kernelIndex, string name, Texture tex)
        {
            Shader.SetTexture(kernelIndex, name, tex);
        }
        public void SetTexture(ComputeKernel kernel, string name, Texture tex)
        {
            SetTexture(kernel.Index, name, tex);
        }

        public void SetTexture(CommandBuffer cb, int kernelIndex, int id, Texture tex)
        {
            cb.SetComputeTextureParam(Shader, kernelIndex, id, tex);
        }
        public void SetTexture(CommandBuffer cb, ComputeKernel kernel, int id, Texture tex)
        {
            SetTexture(cb, kernel.Index, id, tex);
        }
        public void SetTexture(CommandBuffer cb, int kernelIndex, string name, Texture tex)
        {
            cb.SetComputeTextureParam(Shader, kernelIndex, name, tex);
        }
        public void SetTexture(CommandBuffer cb, ComputeKernel kernel, string name, Texture tex)
        {
            SetTexture(cb, kernel.Index, name, tex);
        }

        public void SetTexture(IComputeCommandBuffer cb, int kernelIndex, int id, TextureHandle tex)
        {
            cb.SetComputeTextureParam(Shader, kernelIndex, id, tex);
        }
        public void SetTexture(IComputeCommandBuffer cb, ComputeKernel kernel, int id, TextureHandle tex)
        {
            SetTexture(cb, kernel.Index, id, tex);
        }
        public void SetTexture(IComputeCommandBuffer cb, int kernelIndex, string name, TextureHandle tex)
        {
            cb.SetComputeTextureParam(Shader, kernelIndex, name, tex);
        }
        public void SetTexture(IComputeCommandBuffer cb, ComputeKernel kernel, string name, TextureHandle tex)
        {
            SetTexture(cb, kernel.Index, name, tex);
        }
        #endregion

        #region SetRayTracingAccelerationStructure
        public void SetRayTracingAccelerationStructure(int kernelIndex, int id, RayTracingAccelerationStructure rtas)
        {
            Shader.SetRayTracingAccelerationStructure(kernelIndex, id, rtas);
        }
        public void SetRayTracingAccelerationStructure(ComputeKernel kernel, int id, RayTracingAccelerationStructure rtas)
        {
            SetRayTracingAccelerationStructure(kernel.Index, id, rtas);
        }
        public void SetRayTracingAccelerationStructure(int kernelIndex, string name, RayTracingAccelerationStructure rtas)
        {
            Shader.SetRayTracingAccelerationStructure(kernelIndex, name, rtas);
        }
        public void SetRayTracingAccelerationStructure(ComputeKernel kernel, string name, RayTracingAccelerationStructure rtas)
        {
            SetRayTracingAccelerationStructure(kernel.Index, name, rtas);
        }

        public void SetRayTracingAccelerationStructure(CommandBuffer cb, int kernelIndex, int id, RayTracingAccelerationStructure rtas)
        {
            cb.SetRayTracingAccelerationStructure(Shader, kernelIndex, id, rtas);
        }
        public void SetRayTracingAccelerationStructure(CommandBuffer cb, ComputeKernel kernel, int id, RayTracingAccelerationStructure rtas)
        {
            SetRayTracingAccelerationStructure(cb, kernel.Index, id, rtas);
        }
        public void SetRayTracingAccelerationStructure(CommandBuffer cb, int kernelIndex, string name, RayTracingAccelerationStructure rtas)
        {
            cb.SetRayTracingAccelerationStructure(Shader, kernelIndex, name, rtas);
        }
        public void SetRayTracingAccelerationStructure(CommandBuffer cb, ComputeKernel kernel, string name, RayTracingAccelerationStructure rtas)
        {
            SetRayTracingAccelerationStructure(cb, kernel.Index, name, rtas);
        }

        public void SetRayTracingAccelerationStructure(IComputeCommandBuffer cb, int kernelIndex, int id, RayTracingAccelerationStructure rtas)
        {
            cb.SetRayTracingAccelerationStructure(Shader, kernelIndex, id, rtas);
        }
        public void SetRayTracingAccelerationStructure(IComputeCommandBuffer cb, ComputeKernel kernel, int id, RayTracingAccelerationStructure rtas)
        {
            SetRayTracingAccelerationStructure(cb, kernel.Index, id, rtas);
        }
        public void SetRayTracingAccelerationStructure(IComputeCommandBuffer cb, int kernelIndex, string name, RayTracingAccelerationStructure rtas)
        {
            cb.SetRayTracingAccelerationStructure(Shader, kernelIndex, name, rtas);
        }
        public void SetRayTracingAccelerationStructure(IComputeCommandBuffer cb, ComputeKernel kernel, string name, RayTracingAccelerationStructure rtas)
        {
            SetRayTracingAccelerationStructure(cb, kernel.Index, name, rtas);
        }
        #endregion

        #region SetKeyword
        public LocalKeyword GetLocalKeyword(string name)
        {
            return FindLocalKeyword(name, true);
        }

        private LocalKeyword FindLocalKeyword(string name, bool warnIfMissing)
        {
            if (_localKeywordByName.TryGetValue(name, out var keyword))
                return keyword;

            keyword = Shader != null ? Shader.keywordSpace.FindKeyword(name) : default;
            _localKeywordByName.Add(name, keyword);
            if (!keyword.isValid && warnIfMissing)
                Debug.LogWarning($"Keyword '{name}' is not declared in compute shader '{(Shader != null ? Shader.name : "null")}'.");
            return keyword;
        }

        public void EnableKeyword(string keyword)
        {
            SetKeyword(GetLocalKeyword(keyword), true);
        }
        public void DisableKeyword(string keyword)
        {
            SetKeyword(GetLocalKeyword(keyword), false);
        }
        public void SetKeyword(string keyword, bool enabled)
        {
            SetKeyword(GetLocalKeyword(keyword), enabled);
        }
        public void EnableKeyword(in LocalKeyword keyword)
        {
            SetKeyword(keyword, true);
        }
        public void DisableKeyword(in LocalKeyword keyword)
        {
            SetKeyword(keyword, false);
        }
        public void SetKeyword(in LocalKeyword keyword, bool enabled)
        {
            if (keyword.isValid)
                Shader.SetKeyword(keyword, enabled);
        }

        public void EnableKeyword(CommandBuffer cb, string keyword)
        {
            SetKeyword(cb, GetLocalKeyword(keyword), true);
        }
        public void DisableKeyword(CommandBuffer cb, string keyword)
        {
            SetKeyword(cb, GetLocalKeyword(keyword), false);
        }
        public void SetKeyword(CommandBuffer cb, string keyword, bool enabled)
        {
            SetKeyword(cb, GetLocalKeyword(keyword), enabled);
        }
        public void EnableKeyword(CommandBuffer cb, in LocalKeyword keyword)
        {
            SetKeyword(cb, keyword, true);
        }
        public void DisableKeyword(CommandBuffer cb, in LocalKeyword keyword)
        {
            SetKeyword(cb, keyword, false);
        }
        public void SetKeyword(CommandBuffer cb, in LocalKeyword keyword, bool enabled)
        {
            if (keyword.isValid)
                cb.SetKeyword(Shader, keyword, enabled);
        }

        public void EnableKeyword(IComputeCommandBuffer cb, string keyword)
        {
            SetKeyword(cb, GetLocalKeyword(keyword), true);
        }
        public void DisableKeyword(IComputeCommandBuffer cb, string keyword)
        {
            SetKeyword(cb, GetLocalKeyword(keyword), false);
        }
        public void SetKeyword(IComputeCommandBuffer cb, string keyword, bool enabled)
        {
            SetKeyword(cb, GetLocalKeyword(keyword), enabled);
        }
        public void EnableKeyword(IComputeCommandBuffer cb, in LocalKeyword keyword)
        {
            SetKeyword(cb, keyword, true);
        }
        public void DisableKeyword(IComputeCommandBuffer cb, in LocalKeyword keyword)
        {
            SetKeyword(cb, keyword, false);
        }
        public void SetKeyword(IComputeCommandBuffer cb, in LocalKeyword keyword, bool enabled)
        {
            if (keyword.isValid)
                cb.SetKeyword(Shader, keyword, enabled);
        }

        private void ResolveDispatchKeywords()
        {
            if (_dispatchKeywordsResolved)
                return;

            _directDispatchKeyword = FindLocalKeyword(ComputeShaderUtility.DirectDispatch, false);
            _indirectDispatchKeyword = FindLocalKeyword(ComputeShaderUtility.IndirectDispatch, false);
            _dispatchKeywordsResolved = true;
        }
        private void SetDispatchKeywords(bool indirect)
        {
            ResolveDispatchKeywords();
            SetKeyword(_directDispatchKeyword, !indirect);
            SetKeyword(_indirectDispatchKeyword, indirect);
        }
        private void SetDispatchKeywords(CommandBuffer cb, bool indirect)
        {
            ResolveDispatchKeywords();
            SetKeyword(cb, _directDispatchKeyword, !indirect);
            SetKeyword(cb, _indirectDispatchKeyword, indirect);
        }
        private void SetDispatchKeywords(IComputeCommandBuffer cb, bool indirect)
        {
            ResolveDispatchKeywords();
            SetKeyword(cb, _directDispatchKeyword, !indirect);
            SetKeyword(cb, _indirectDispatchKeyword, indirect);
        }
        #endregion

#if ENABLE_PROFILER
        [ThreadStatic] private static CommandBuffer _profiledBuffer;
        [ThreadStatic] private static Func<ComputeShader, int, string, CustomSampler> _getSampler;
#endif

        /// <summary>
        /// Profiles direct and indirect CommandBuffer dispatches on this thread until disposed.
        /// The callback receives the shader, kernel index and name (null for an unknown index).
        /// Return a cached GPU sampler or null to skip a dispatch. Dispose in reverse order.
        /// This scope is inert when ENABLE_PROFILER is not defined.
        /// </summary>
        public readonly struct DispatchProfilingScope : IDisposable
        {
#if ENABLE_PROFILER
            private readonly CommandBuffer _previousBuffer;
            private readonly Func<ComputeShader, int, string, CustomSampler> _previousSampler;
#endif

            public DispatchProfilingScope(CommandBuffer buffer, Func<ComputeShader, int, string, CustomSampler> getSampler)
            {
#if ENABLE_PROFILER
                _previousBuffer = _profiledBuffer;
                _previousSampler = _getSampler;
                _profiledBuffer = buffer;
                _getSampler = getSampler;
#endif
            }

            public void Dispose()
            {
#if ENABLE_PROFILER
                _profiledBuffer = _previousBuffer;
                _getSampler = _previousSampler;
#endif
            }
        }

#if ENABLE_PROFILER
        private readonly struct DispatchSample : IDisposable
        {
            private readonly CommandBuffer _buffer;
            private readonly CustomSampler _sampler;

            public DispatchSample(CommandBuffer buffer, CustomSampler sampler)
            {
                _buffer = buffer;
                _sampler = sampler;
                if (sampler != null) buffer.BeginSample(sampler);
            }

            public void Dispose()
            {
                if (_sampler != null) _buffer.EndSample(_sampler);
            }
        }

        private DispatchSample BeginDispatchSample(CommandBuffer cb, int kernelIndex)
        {
            if (_getSampler == null || !ReferenceEquals(cb, _profiledBuffer))
                return default;

            _kernelNames.TryGetValue(kernelIndex, out var name);
            return new DispatchSample(cb, _getSampler(Shader, kernelIndex, name));
        }
#endif

        #region DispatchGroups
        public void DispatchGroups(int kernelIndex, int threadGroupsX, int threadGroupsY = 1, int threadGroupsZ = 1)
        {
            SetDispatchKeywords(false);
            Shader.Dispatch(kernelIndex, threadGroupsX, threadGroupsY, threadGroupsZ);
        }
        public void DispatchGroups(ComputeKernel kernel, int threadGroupsX, int threadGroupsY = 1, int threadGroupsZ = 1)
        {
            DispatchGroups(kernel.Index, threadGroupsX, threadGroupsY, threadGroupsZ);
        }

        public void DispatchGroups(CommandBuffer cb, int kernelIndex, int threadGroupsX, int threadGroupsY = 1, int threadGroupsZ = 1)
        {
            SetDispatchKeywords(cb, false);
#if ENABLE_PROFILER
            using var sample = BeginDispatchSample(cb, kernelIndex);
#endif
            cb.DispatchCompute(Shader, kernelIndex, threadGroupsX, threadGroupsY, threadGroupsZ);
        }
        public void DispatchGroups(CommandBuffer cb, ComputeKernel kernel, int threadGroupsX, int threadGroupsY = 1, int threadGroupsZ = 1)
        {
            DispatchGroups(cb, kernel.Index, threadGroupsX, threadGroupsY, threadGroupsZ);
        }

        public void DispatchGroups(IComputeCommandBuffer cb, int kernelIndex, int threadGroupsX, int threadGroupsY = 1, int threadGroupsZ = 1)
        {
            SetDispatchKeywords(cb, false);
            cb.DispatchCompute(Shader, kernelIndex, threadGroupsX, threadGroupsY, threadGroupsZ);
        }
        public void DispatchGroups(IComputeCommandBuffer cb, ComputeKernel kernel, int threadGroupsX, int threadGroupsY = 1, int threadGroupsZ = 1)
        {
            DispatchGroups(cb, kernel.Index, threadGroupsX, threadGroupsY, threadGroupsZ);
        }
        #endregion

        #region DispatchIndirect
        public void DispatchIndirect(int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset = 0)
        {
            SetDispatchKeywords(true);
            Shader.DispatchIndirect(kernelIndex, argsBuffer, argsOffset);
        }
        public void DispatchIndirect(ComputeKernel kernel, GraphicsBuffer argsBuffer, uint argsOffset = 0)
        {
            DispatchIndirect(kernel.Index, argsBuffer, argsOffset);
        }

        public void DispatchIndirect(CommandBuffer cb, int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset = 0)
        {
            SetDispatchKeywords(cb, true);
#if ENABLE_PROFILER
            using var sample = BeginDispatchSample(cb, kernelIndex);
#endif
            cb.DispatchCompute(Shader, kernelIndex, argsBuffer, argsOffset);
        }
        public void DispatchIndirect(CommandBuffer cb, ComputeKernel kernel, GraphicsBuffer argsBuffer, uint argsOffset = 0)
        {
            DispatchIndirect(cb, kernel.Index, argsBuffer, argsOffset);
        }

        public void DispatchIndirect(IComputeCommandBuffer cb, int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset = 0)
        {
            SetDispatchKeywords(cb, true);
            cb.DispatchCompute(Shader, kernelIndex, argsBuffer, argsOffset);
        }
        public void DispatchIndirect(IComputeCommandBuffer cb, ComputeKernel kernel, GraphicsBuffer argsBuffer, uint argsOffset = 0)
        {
            DispatchIndirect(cb, kernel.Index, argsBuffer, argsOffset);
        }
        #endregion
    }
}