using System.Collections.Generic;
using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Content;

namespace XFramework.Editor {
    public class CheckDependency : IBuildTask {
        [InjectContext(ContextUsage.InOut)] IBundleBuildContent m_BuildContent;
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;

        [InjectContext(ContextUsage.In)] IBuildContent m_Content;

        [InjectContext] IDependencyData m_DependencyData;

        [InjectContext(ContextUsage.In, true)] IBuildLogger m_Log;

        [InjectContext(ContextUsage.In, true)] IBuildSpriteData m_SpriteData;

        public int Version => 1;

        public ReturnCode Run() {
            StringBuilder builder = new StringBuilder();
            //Debug.Log("start checkDepend");

            CheckAssetInfo();

            // if (m_SpriteData != null) {
            //     Debug.Log("sprite data:" + m_SpriteData.ImporterData.Count);
            //
            //     foreach (var item in m_SpriteData.ImporterData) {
            //         builder.Clear();
            //         builder.Append("path:" + AssetDatabase.GUIDToAssetPath(item.Key));
            //         builder.Append("depend:" + AssetDatabase.GUIDToAssetPath(item.Value.SourceTexture.guid));
            //     }
            // } else {
            //     Debug.Log("sprite data null");
            // }

            return ReturnCode.Success;
        }

        private void CheckAssetInfo() {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var asset in m_DependencyData.AssetInfo) {
                stringBuilder.Clear();
                var sourcePath = AssetDatabase.GUIDToAssetPath(asset.Key);
                stringBuilder.Append(sourcePath);
                stringBuilder.Append("[include]");
                foreach (var includedObject in asset.Value.includedObjects) {
                    stringBuilder.Append("|" + AssetDatabase.GUIDToAssetPath(includedObject.guid));
                }

                stringBuilder.Append("[ref]");
                foreach (var referencedObject in asset.Value.referencedObjects) {
                    stringBuilder.Append("|" + AssetDatabase.GUIDToAssetPath(referencedObject.guid));
                }

                //Debug.Log(stringBuilder.ToString());
            }
        }

        private void CheckSameDepend() {
            Dictionary<GUID, ObjectIdentifier> assetLoadInfos = new Dictionary<GUID, ObjectIdentifier>();
            // Dictionary<GUID>
            foreach (var asset in m_DependencyData.AssetInfo) {
                var sourcePath = AssetDatabase.GUIDToAssetPath(asset.Key);
                foreach (var item in asset.Value.referencedObjects) {
                    var path = AssetDatabase.GUIDToAssetPath(item.guid);
                    if (path.StartsWith("Resources") || path.StartsWith("Library") || path.EndsWith(".cs") ||
                        m_BuildContent.Assets.Contains(item.guid)) {
                        Debug.LogWarning("input or cs or unity assets:" + path);
                        continue;
                    }

                    //builder.Append("|" + AssetDatabase.GUIDToAssetPath(item.guid));
                    if (assetLoadInfos.ContainsKey(item.guid)) {
                        Debug.Log("重复依赖:" + AssetDatabase.GUIDToAssetPath(item.guid));
                        // asset.Value.referencedObjects.Remove(item);
                    } else {
                        assetLoadInfos[item.guid] = item;
                    }
                }
            }
        }
    }
}