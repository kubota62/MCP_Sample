#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using Project.View;
using Project.Presenter;

public class SceneSetupUtility : EditorWindow
{
    [MenuItem("Tools/Setup All Scenes")]
    public static void SetupAllScenes()
    {
        SetupScene("Assets/_Project/Scenes/TitleScene.unity", "Assets/_Project/UI/Views/Title/TitleView.uxml", typeof(TitleBootstrapper), typeof(TitleView));
        SetupScene("Assets/_Project/Scenes/HomeScene.unity", "Assets/_Project/UI/Views/Home/HomeView.uxml", typeof(HomeBootstrapper), typeof(HomeView));
        SetupScene("Assets/_Project/Scenes/OptionScene.unity", "Assets/_Project/UI/Views/Option/OptionView.uxml", typeof(OptionBootstrapper), typeof(OptionView));
        SetupScene("Assets/_Project/Scenes/GameScene.unity", "Assets/_Project/UI/Views/Game/GameHUD.uxml", typeof(GameBootstrapper), typeof(GameHUD));
        SetupScene("Assets/_Project/Scenes/ResultScene.unity", "Assets/_Project/UI/Views/Result/ResultView.uxml", typeof(ResultBootstrapper), typeof(ResultView));
        
        Debug.Log("All scenes setup completed!");
    }

    private static void SetupScene(string scenePath, string uxmlPath, System.Type bootstrapperType, System.Type viewType)
    {
        var scene = EditorSceneManager.OpenScene(scenePath);
        
        // Find or create PanelSettings
        string panelSettingsPath = "Assets/_Project/UI/Themes/Default/GlobalPanelSettings.asset";
        var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(panelSettingsPath);
        if (panelSettings == null)
        {
            panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            // 初期のスケーリング設定などをここで行うことも可能
            AssetDatabase.CreateAsset(panelSettings, panelSettingsPath);
            AssetDatabase.SaveAssets();
        }

        // Find or create Bootstrapper
        var bootstrapperObj = GameObject.Find("Bootstrapper");
        if (bootstrapperObj == null) bootstrapperObj = new GameObject("Bootstrapper");
        
        var bootstrapper = bootstrapperObj.GetComponent(bootstrapperType);
        if (bootstrapper == null) bootstrapper = bootstrapperObj.AddComponent(bootstrapperType);
        
        // Find or create UI
        var uiObj = GameObject.Find("UI_Canvas");
        if (uiObj == null) uiObj = new GameObject("UI_Canvas");
        
        var uiDoc = uiObj.GetComponent<UIDocument>();
        if (uiDoc == null) uiDoc = uiObj.AddComponent<UIDocument>();
        uiDoc.panelSettings = panelSettings; // Assign Panel Settings
        
        var view = uiObj.GetComponent(viewType);
        if (view == null) view = uiObj.AddComponent(viewType);
        
        // Assign UXML
        var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(uxmlPath);
        if (uxml != null)
        {
            uiDoc.visualTreeAsset = uxml;
        }
        else
        {
            Debug.LogError($"UXML not found at {uxmlPath}");
        }
        
        // Link Bootstrapper to View
        var so = new SerializedObject(bootstrapper);
        var viewProp = so.FindProperty("_view");
        if (viewProp != null)
        {
            viewProp.objectReferenceValue = view;
            so.ApplyModifiedProperties();
        }
        
        EditorSceneManager.SaveScene(scene);
    }
}
#endif
