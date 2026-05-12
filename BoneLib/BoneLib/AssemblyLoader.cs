using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSLZ.Marrow.Warehouse;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace BoneLib
{
    public static class AssemblyLoader
    {
        public static void LoadAssembliesFromCrates(SpawnableCrate[] crates)
        {
            int length = crates.Length;
            assemblies = new();
            for (int i = 0; i < length; i++) {
                SpawnableCrate crate = crates[i];
                HelperMethods.SpawnCrate(crate.Barcode.ID, Vector3.zero, spawnAction: OnSpawnAssembly);
            }
            LoadAssembliesFromList();
        }

        private static void LoadAssembliesFromList()
        {
            int length = assemblies.Count;
            for(int i = 0; i < length; i++)
            {
                var assembly = Assembly.Load(assemblies[i]);
                RegisterAssemblyMonoBehaviours(assembly);
                HarmonyPatchAssembly(assembly, assembly.FullName);
            }
        }
        public static void HarmonyPatchAssembly(Assembly assembly, string harmonyInstanceName) => HarmonyLib.Harmony.CreateAndPatchAll(assembly, harmonyInstanceId: harmonyInstanceName);
        public static void RegisterAssemblyMonoBehaviours(Assembly assembly)
        {
            foreach (Type type in assembly.GetTypes())
            {
                if (type.Name.Contains("Mono") && type.Name.Contains("Security"))
                {
                    continue;
                }

                if (typeof(MonoBehaviour).IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface)
                {
                    ClassInjector.RegisterTypeInIl2Cpp(type);
                }
            }
        }

        public static List<byte[]> assemblies;
        private static void OnSpawnAssembly(GameObject @object)
        {
            AssemblyHolder holder = @object.GetComponent<AssemblyHolder>();
            assemblies.Add(holder.GetBytes());
        }
    }
}
