using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using Godot;

namespace FixDefectOnlyCrash;

[ModInitializer("Init")]
public class Entry
{
    private static Harmony? _harmony;
    public static void Init()
    {
        _harmony = new Harmony("sts.fangchu.fixdefectonlycrash");
        _harmony.PatchAll();
        Log.Info("FixDefectOnlyCrash loaded");

        var root = (SceneTree)Engine.GetMainLoop();
        
        var crashMonitor = root.Root.GetNodeOrNull("DefectOnlyCrashMonitor");
        if (crashMonitor != null)
        {
            crashMonitor.QueueFree();
            Log.Info("found Defect Only Crash Monitor node, removed !");
            return;
        }    
        
        root.Root.ChildEnteredTree += OnChildEnteredTree;
    }
    
    private static void DisconnectSignal(Node rootNode)
    {
        rootNode.ChildEnteredTree -= OnChildEnteredTree;
    }
    
    private static async void OnChildEnteredTree(Node node)
    {
        await node.ToSignal(node, Node.SignalName.Ready);
        if (node.Name == "DefectOnlyCrashMonitor")
        {
            node.QueueFree();
            Log.Info("node DefectOnlyCrashMonitor removed !");
            
            var root = (SceneTree)Engine.GetMainLoop();
            DisconnectSignal(root.Root);
        }
    }
}