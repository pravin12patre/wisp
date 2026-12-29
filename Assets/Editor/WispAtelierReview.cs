#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using WispGame;

// Run inside Unity: WISP > Art review > Validate imported assets or Capture live home.
// This does not modify the player's save, unlocks, or scene assets.
[InitializeOnLoad]
public static class WispAtelierReview
{
    const string Pending="WISP_ATELIER_CAPTURE";
    static double captureAt;
    static WispAtelierReview()
    {
        EditorApplication.playModeStateChanged+=OnPlayMode;
        EditorApplication.update+=Tick;
    }
    [MenuItem("WISP/Art review/Validate imported assets")]
    public static void ValidateAssets()
    {
        var model=Resources.Load<GameObject>("Art/WispV3");
        Require(model!=null,"WispV3 FBX imports as a prefab");
        Require(WispModelAsset.Find(model.transform,"Wing Left")!=null,"left wing pivot");
        Require(WispModelAsset.Find(model.transform,"Wing Right")!=null,"right wing pivot");
        Require(model.GetComponentsInChildren<MeshFilter>(true).Length>10,"sculpted model mesh parts");
        foreach(var name in new[]{"MeadowV3Mobile","CourseGateV3"})
            Require(Resources.Load<GameObject>("Art/"+name)!=null,name+" FBX");
        foreach(var name in new[]{"AtelierLogo","AtelierGarden","AtelierHome","AtelierEvening","WispV3Body","MintV3Body","PipV3Body","AtelierPlay","AtelierBlue","AtelierCream","AtelierNav","AtelierCard","AtelierTile","AtelierSelected","AtelierChip","AtelierSleepWisp","AtelierSleepMint","AtelierSleepPip"})
            Require(Resources.Load<Texture2D>("Art/"+name)!=null,name+" texture");
        Debug.Log("WISP Atelier import validation passed. Play Mode and device validation remain separate.");
    }
    [MenuItem("WISP/Art review/Capture live home")]
    public static void CaptureHome()
    {
        ValidateAssets();
        SessionState.SetBool(Pending,true);
        if(EditorApplication.isPlaying)captureAt=EditorApplication.timeSinceStartup+1;
        else EditorApplication.isPlaying=true;
    }
    static void OnPlayMode(PlayModeStateChange mode)
    {
        if(mode==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Pending,false))
            captureAt=EditorApplication.timeSinceStartup+2;
    }
    static void Tick()
    {
        if(!EditorApplication.isPlaying||!SessionState.GetBool(Pending,false)||captureAt<=0||EditorApplication.timeSinceStartup<captureAt)return;
        try
        {
            var game=WispBootstrap.Instance;
            Require(game!=null,"runtime bootstrap");
            Require(game.State==WispBootstrap.Mode.Home,"home is active");
            var live=GameObject.Find("Live Atelier mascot");
            Require(live!=null,"live mascot object");
            var raw=live.GetComponent<RawImage>();
            Require(raw!=null&&raw.texture is RenderTexture,"live mascot RenderTexture");
            Require(GameObject.Find("Play")!=null,"working home play control");
            string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../ArtReview"));
            Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,"Unity-Home.png");
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("WISP actual Game View capture requested: "+path+". Review the image for layout, asset orientation and safe areas.");
        }
        catch(Exception e){Debug.LogException(e);}
        finally{SessionState.SetBool(Pending,false);captureAt=0;}
    }
    static void Require(bool pass,string name){if(!pass)throw new InvalidOperationException("WISP art review failed: "+name);}
}
#endif
