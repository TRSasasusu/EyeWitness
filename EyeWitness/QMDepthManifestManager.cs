using NewHorizons.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UniRx;
using UniRx.Triggers;

namespace EyeWitness {
    public class QMDepthManifestManager {
        GameObject _launchTower;
        GameObject _rock;
        VisibilityObject _visibilityObject;
        bool _visible;

        public QMDepthManifestManager() {
            _launchTower = SearchUtilities.Find("QuantumMoon_Body/Sector_QuantumMoon/State_EYE/QMDepth/GameObject/qm_depth_launch_tower");
            _rock = SearchUtilities.Find("QuantumMoon_Body/Sector_QuantumMoon/State_EYE/QMDepth/GameObject/qm_depth_manifest_rock");

            if(_launchTower != null) {
                var collider0 = new GameObject("Collider0").AddComponent<BoxCollider>();
                collider0.transform.parent = _launchTower.transform;
                collider0.transform.localPosition = new Vector3(48.2921f, 18.743f, 16.0098f);
                collider0.transform.localEulerAngles = new Vector3(0f, 0f, 351.5053f);
                collider0.size = new Vector3(1, 2, 1);

                var collider1 = new GameObject("Collider1").AddComponent<BoxCollider>();
                collider1.transform.parent = _launchTower.transform;
                collider1.transform.localPosition = new Vector3(47.421f, 32.5979f, -7.9218f);
                collider1.transform.localEulerAngles = new Vector3(0f, 0f, 346.4377f);
                collider1.size = new Vector3(0.5f, 2.5f, 0.5f);

                _launchTower.SetActive(false);
            }

            if(_rock != null) {
                var tracker = new GameObject("Tracker");
                tracker.transform.parent = _rock.transform;
                tracker.transform.localPosition = new Vector3(0.0012f, 0.0869f, -0.0246f);
                tracker.transform.localEulerAngles = new Vector3(344.1621f, 357.4277f, 0f);
                tracker.transform.parent = _rock.transform.parent;
                var shape = tracker.AddComponent<BoxShape>();
                shape.size = new Vector3(1, 1, 2);
                tracker.AddComponent<ShapeVisibilityTracker>();
                _visibilityObject = tracker.AddComponent<VisibilityObject>();
            }

            _visibilityObject.UpdateAsObservable().Subscribe(_ => {
                UpdateRoutine();
            });
        }

        void UpdateRoutine() {
            if (_visibilityObject != null) {
                if(_visibilityObject.IsVisible() != _visible) {
                    _visible = _visibilityObject.IsVisible();
                    if(_visible) {
                        _rock.SetActive(!_rock.activeSelf);
                        _launchTower.SetActive(!_launchTower.activeSelf);
                    }
                    //EyeWitness.Log("QMDepthManifestManager visibility changed: " + _visible);
                }
            }
        }
    }
}
