using UnityEditor;
using UnityEngine;

namespace Game.Editor.Templates
{
    public static class CreateGameScripts
    {
        [MenuItem (itemName: "Assets/Create/Game/Script/EcsComponent", isValidateFunction: false, priority: 11)]
        public static void CreateEcsComponentFromTemplate ()
        {
            ProjectWindowUtil.CreateScriptAssetFromTemplateFile ("Assets/Game/Scripts/Editor/Templates/EcsComponentTemplate.cs.txt", "Component.cs");
        }

        [MenuItem (itemName: "Assets/Create/Game/Script/EcsTagComponent", isValidateFunction: false, priority: 11)]
        public static void CreateEcsTagComponentFromTemplate ()
        {
            ProjectWindowUtil.CreateScriptAssetFromTemplateFile ("Assets/Game/Scripts/Editor/Templates/EcsTagComponentTemplate.cs.txt", "Tag.cs");
        }

        [MenuItem (itemName: "Assets/Create/Game/Script/EcsComponentProvider", isValidateFunction: false, priority: 11)]
        public static void CreateEcsComponentProviderFromTemplate ()
        {
            ProjectWindowUtil.CreateScriptAssetFromTemplateFile ("Assets/Game/Scripts/Editor/Templates/EcsComponentProviderTemplate.cs.txt", "ComponentProvider.cs");
        }

        [MenuItem (itemName: "Assets/Create/Game/Script/View", isValidateFunction: false, priority: 11)]
        public static void CreateUiViewFromTemplate ()
        {
            ProjectWindowUtil.CreateScriptAssetFromTemplateFile ("Assets/Game/Scripts/Editor/Templates/UiViewTemplate.cs.txt", "View.cs");
        }
    }
}
