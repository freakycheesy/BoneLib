using Il2CppInterop.Runtime.InteropTypes.Fields;
using MelonLoader;
using System;
using UnityEngine;

namespace BoneLib
{
    [RegisterTypeInIl2Cpp]
    public class AssemblyHolder : MonoBehaviour
    {
        public AssemblyHolder(IntPtr ptr) : base(ptr) { }

        private byte[] assembly;

        public void SetAssembly(TextAsset assembly) {
            this.assembly = assembly.bytes;
        }

        public byte[] GetBytes() => assembly;
    }
}
