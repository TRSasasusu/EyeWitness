using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace EyeWitness.patches {
    [HarmonyPatch]
    public static class WarpTransmitterPatch {
        public const float SAND_TIME = 11 * 60;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(NomaiWarpTransmitter), nameof(NomaiWarpTransmitter.ReceiveWarpedBody))]
        public static void NomaiWarpTransmitter_ReceiveWarpedBody_Postfix(NomaiWarpTransmitter __instance) {
            if(__instance.name == "warpTransmitter_db_datura") {
                EyeWitness.Log("Patch ReceiveWarpedBody");
                __instance._objectsOnPlatform.Clear(); // avoid continuous warp. specifically, in DB, continuous warp causes DB entrance warp in some reason.
                Observable.NextFrame().Subscribe(_ => {
                    Observable.NextFrame().Subscribe(_ => {
                        __instance._objectsOnPlatform.Clear();
                    }).AddTo(__instance);
                    Observable.TimerFrame(2, FrameCountType.FixedUpdate).Subscribe(_ => {
                        __instance._objectsOnPlatform.Clear();
                    }).AddTo(__instance);
                }).AddTo(__instance);
            }
        }

        //[HarmonyPrefix]
        //[HarmonyPatch(typeof(NomaiWarpPlatform), nameof(NomaiWarpPlatform.OpenBlackHole))]
        //public static bool NomaiWarpPlatform_OpenBlackHole_Prefix(NomaiWarpPlatform __instance) {
        //    if (__instance.name == "warpTransmitter_db_datura") {
        //        if(!__instance._isPlayerOnPlatform && __instance._isProbeOnPlatform) {
        //            if (TimeLoop.GetSecondsElapsed() <= SAND_TIME + 5) {
        //                return false; // prevent black hole opening if player is not on platform and probe is on platform, and time elapsed is less than 11 minutes + 5 seconds
        //                // i think this fixes probe not warping to AT at initial time issue
        //            }
        //        }
        //    }
        //    return true;
        //}

        static OWRigidbody _probe;
        [HarmonyPrefix]
        [HarmonyPatch(typeof(NomaiWarpPlatform), nameof(NomaiWarpPlatform.FixedUpdate))]
        public static void NomaiWarpPlatform_FixedUpdate_Prefix(NomaiWarpPlatform __instance) {
            if (__instance.name != "warpTransmitter_db_datura") {
                return;
            }
            if (!__instance.IsBlackHoleOpen()) {
                return;
            }
            //if(__instance._blackHole._state == SingularityController.State.)
            if (__instance._isProbeOnPlatform && !__instance._isPlayerOnPlatform) {
                if (_probe == null) {
                    foreach (var obj in __instance._objectsOnPlatform) {
                        if (obj.CompareTag("Probe")) {
                            _probe = obj;
                            EyeWitness.Log("Probe found on warp platform");
                            break;
                        }
                    }
                }
            }
            if(__instance._blackHole.GetState() != SingularityController.State.Creating) {
                var vector = __instance.transform.TransformPoint(__instance._localWarpPosition);
                var removeProbe = false;
                foreach(var obj in __instance._objectsOnPlatform) {
                    if(obj != null && Vector3.SqrMagnitude(obj.GetWorldCenterOfMass() - vector) < __instance._warpRadius * __instance._warpRadius) {
                        if(obj == _probe) {
                            removeProbe = true;
                            break;
                        }
                    }
                }
                if(removeProbe) {
                    __instance._objectsOnPlatform.QuickRemove(_probe);
                    EyeWitness.Log("Probe removed from objects on platform");
                }
                if(_probe != null) {
                    EyeWitness.Log("Probe is not null, transmitting warped body");
                    __instance.TransmitWarpedBody(_probe);
                    _probe = null;
                }
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(NomaiWarpPlatform), nameof(NomaiWarpPlatform.ReceiveWarpedBody))]
        public static void NomaiWarpPlatform_ReceiveWarpedBody_Postfix(NomaiWarpPlatform __instance, OWRigidbody body, NomaiWarpPlatform startPlatform) {
            if (startPlatform.name != "warpTransmitter_db_datura") {
                return;
            }
            if(body == _probe) {
                var vector = startPlatform.GetPlatformCenter().InverseTransformPoint(body.GetPosition());
                EyeWitness.Log("Probe received warped body. vector: " + vector);
                //vector = new Vector3(-0.8356f, 0.584f, -0.1411f);
                vector = new Vector3(0, 2f, 0);
                var quaternion = startPlatform.GetPlatformCenter().InverseTransformRotation(body.GetRotation());
                quaternion = new Quaternion(-0.4884f, 0.5114f, -0.695f, -0.1301f);
                EyeWitness.Log("Probe received warped body. fixed vector: " + vector + ", fixed quaternion: " + quaternion);
                {
                    var vector2 = __instance._platformCenter.TransformPoint(vector);
                    var quaternion2 = __instance._platformCenter.rotation * quaternion;
                    body.WarpToPositionRotation(vector2, quaternion2);
                    body.SetVelocity(__instance._owRigidbody.GetPointVelocity(vector2));
                }
                ////Observable.TimerFrame(1, FrameCountType.FixedUpdate).Subscribe(_ => {
                //Observable.Timer(System.TimeSpan.FromSeconds(0.8f)).Subscribe(_ => {
                //    EyeWitness.Log("Probe received warped body, warping to AT");
                //    var vector2 = __instance._platformCenter.TransformPoint(vector);
                //    var quaternion2 = __instance._platformCenter.rotation * quaternion;
                //    body.WarpToPositionRotation(vector2, quaternion2);
                //    body.SetVelocity(__instance._owRigidbody.GetPointVelocity(vector2));
                //}).AddTo(__instance);
            }
        }
    }
}
