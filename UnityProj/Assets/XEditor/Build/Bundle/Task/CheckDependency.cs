using System.Text;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;
using UnityEditor;

namespace XEditor {
    public class CheckDependency : IBuildTask {
        [InjectContext(ContextUsage.In)] IBundleBuildParameters m_Parameters;

        [InjectContext(ContextUsage.In)] IBuildContent m_Content;

        [InjectContext] IDependencyData m_DependencyData;

        [InjectContext(ContextUsage.In, true)] IBuildLogger m_Log;

        [InjectContext(ContextUsage.In, true)] IBuildSpriteData m_SpriteData;

        public int Version => 1;

        public ReturnCode Run() {
            StringBuilder builder = new StringBuilder();
            Debug.Log("start assetInfo");
            foreach (var asset in m_DependencyData.AssetInfo) {
                var path = AssetDatabase.GUIDToAssetPath(asset.Key);
                foreach (var item in asset.Value.referencedObjects) {
                    builder.Append("|" + AssetDatabase.GUIDToAssetPath(item.guid));
                }

                Debug.Log($"path:{path} depend:{builder.ToString()}");
                builder.Clear();
            }

            if (m_SpriteData != null) {
                Debug.Log("sprite data:" + m_SpriteData.ImporterData.Count);

                foreach (var item in m_SpriteData.ImporterData) {
                    builder.Clear();
                    builder.Append("path:" + AssetDatabase.GUIDToAssetPath(item.Key));
                    builder.Append("depend:" + AssetDatabase.GUIDToAssetPath(item.Value.SourceTexture.guid));
                }
            }

            return ReturnCode.Success;
        }
    }
}