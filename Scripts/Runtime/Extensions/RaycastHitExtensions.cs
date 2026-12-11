using System;
using UnityEngine;

#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace BrunoMikoski.Core.DevelopmentTools
{
    #if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
    #endif
    public static partial class RaycastHitExtensions
    {
        private static readonly RaycastHitDistanceFromPointComparer RAYCAST_HIT_DISTANCE_FROM_POINT_COMPARER = new();

        public static void SortByClosestTo(this RaycastHit[] hits, Vector3 worldPosition)
        {
            RAYCAST_HIT_DISTANCE_FROM_POINT_COMPARER.SetOrigin(worldPosition);
            Array.Sort(hits, 0, hits.Length, RAYCAST_HIT_DISTANCE_FROM_POINT_COMPARER);
        }

        public static void SortByFurthestFrom(this RaycastHit[] hits, Vector3 worldPosition)
        {
            RAYCAST_HIT_DISTANCE_FROM_POINT_COMPARER.SetOrigin(worldPosition, false);
            Array.Sort(hits, 0, hits.Length, RAYCAST_HIT_DISTANCE_FROM_POINT_COMPARER);
        }
    }
}