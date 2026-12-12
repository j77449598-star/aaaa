using BepInEx;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.SceneManagement;

[BepInPlugin("modforge.modsmenu", "Menu de Mods (não oficial)", "0.1.0")]
public class ModsMenuPlugin : BasePlugin
{
    public override void Load()
    {
        ClassInjector.RegisterTypeInIl2Cpp<BotaoMods>();
        AddComponent<BotaoMods>();
    }
}

public class BotaoMods : MonoBehaviour
{
    private const string Site = "https://modforge-among-us.netlify.app";
    private bool aberto;

    public BotaoMods(IntPtr ptr) : base(ptr) { }

    private void OnGUI()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
            return;

        float escala = Screen.height / 600f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));

        if (GUI.Button(new Rect(10, 80, 120, 50), "Mods"))
            aberto = !aberto;

        if (!aberto)
            return;

        float y = 140;
        foreach (var mod in IL2CPPChainloader.Instance.Plugins.Values)
        {
            GUI.Box(new Rect(10, y, 260, 30), mod.Metadata.Name);
            y += 34;
        }

        if (GUI.Button(new Rect(10, y, 260, 50), "Abrir o site"))
            Application.OpenURL(Site);
    }
}
