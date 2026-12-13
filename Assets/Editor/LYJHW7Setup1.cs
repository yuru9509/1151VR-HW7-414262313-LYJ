#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class LYJHW7Setup
{
    const string Root="Assets/LYJ_HW7";
    [MenuItem("LYJ HW7/Create Coin Factory Scene")]
    public static void CreateProjectScene()
    {
        EnsureFolder(Root);EnsureFolder(Root+"/Materials");EnsureFolder(Root+"/Prefabs");EnsureFolder(Root+"/Data");EnsureFolder("Assets/Scenes");
        var gold=MaterialAsset("Gold",new Color(1f,.69f,.08f));var silver=MaterialAsset("Silver",new Color(.68f,.79f,.9f));var copper=MaterialAsset("Copper",new Color(.72f,.31f,.11f));
        var goldPrefab=CoinPrefab("GoldCoin",gold,.72f,1000);var silverPrefab=CoinPrefab("SilverCoin",silver,.53f,100);var copperPrefab=CoinPrefab("CopperCoin",copper,.36f,10);
        CreateCoinData("Gold", "Gold coin",1000,new Color(1f,.69f,.08f),.72f,goldPrefab);CreateCoinData("Silver","Silver coin",100,new Color(.68f,.79f,.9f),.53f,silverPrefab);CreateCoinData("Copper","Copper coin",10,new Color(.72f,.31f,.11f),.36f,copperPrefab);
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        RenderSettings.ambientLight=new Color(.6f,.62f,.67f);
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Collection Arena Floor";floor.transform.position=new Vector3(0,-.3f,0);floor.transform.localScale=new Vector3(18,.5f,14);floor.GetComponent<Renderer>().sharedMaterial=MaterialAsset("ArenaFloor",new Color(.18f,.24f,.31f));
        var back=GameObject.CreatePrimitive(PrimitiveType.Cube);back.name="Back Boundary";back.transform.position=new Vector3(0,2,5.8f);back.transform.localScale=new Vector3(18,4,.4f);back.GetComponent<Renderer>().sharedMaterial=MaterialAsset("Boundary",new Color(.11f,.16f,.22f));
        Boundary("Left Boundary",-8.9f);Boundary("Right Boundary",8.9f);
        var light=new GameObject("Soft Key Light").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.3f;light.transform.rotation=Quaternion.Euler(45,-25,0);
        var player=new GameObject("Player - Coin Collector");player.transform.position=new Vector3(0,.7f,-4f);player.AddComponent<PlayerCoinCollector>();var pc=player.AddComponent<CapsuleCollider>();pc.height=1.8f;pc.radius=.55f;var rb=player.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;
        var visual=GameObject.CreatePrimitive(PrimitiveType.Capsule);visual.name="Temporary Character Placeholder";visual.transform.SetParent(player.transform,false);visual.transform.localPosition=Vector3.zero;visual.GetComponent<Renderer>().sharedMaterial=MaterialAsset("PlaceholderCharacter",new Color(.18f,.62f,.82f));Object.DestroyImmediate(visual.GetComponent<Collider>());
        GameObject characterPrefab=FindCharacterPrefab();if(characterPrefab!=null){player.GetComponent<PlayerCoinCollector>().characterVisualPrefab=characterPrefab;Object.DestroyImmediate(visual);Debug.Log("Found character prefab: "+AssetDatabase.GetAssetPath(characterPrefab));}
        var cameraGo=new GameObject("Main Camera");cameraGo.tag="MainCamera";var cam=cameraGo.AddComponent<Camera>();cameraGo.transform.position=new Vector3(0,12,-9);cameraGo.transform.rotation=Quaternion.Euler(52,0,0);cam.orthographic=true;cam.orthographicSize=9.5f;cam.backgroundColor=new Color(.12f,.18f,.25f);
        var directorGo=new GameObject("Director - Score and Timer");var director=directorGo.AddComponent<Director>();
        var factoryGo=new GameObject("Coin Factory - Random Dropper");var factory=factoryGo.AddComponent<CoinFactory>();factory.goldPrefab=goldPrefab;factory.silverPrefab=silverPrefab;factory.copperPrefab=copperPrefab;factory.interval=1f;factory.speed=1f;factory.rareCoinRate=.25f;factory.playerLaneZ=player.transform.position.z;
        BuildCanvas(director);
        var spawnerMark=GameObject.CreatePrimitive(PrimitiveType.Cube);spawnerMark.name="Coin Drop Zone - x randomized";spawnerMark.transform.position=new Vector3(0,8,-4);spawnerMark.transform.localScale=new Vector3(16,.08f,.12f);spawnerMark.GetComponent<Renderer>().sharedMaterial=MaterialAsset("DropGuide",new Color(.95f,.42f,.12f));Object.DestroyImmediate(spawnerMark.GetComponent<Collider>());
        Selection.activeGameObject=player;EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene,"Assets/Scenes/LYJ_HW7_CoinCollector.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/LYJ_HW7_CoinCollector.unity",true)};AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("LYJ HW7 Scene Ready","Scene and coin prefabs created. Replace the temporary character with your Lowpoly Universal Character prefab if it was not found automatically. Save the project after checking the scene.","OK");
    }
    static void Boundary(string n,float x){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.position=new Vector3(x,2,0);o.transform.localScale=new Vector3(.4f,4,12);o.GetComponent<Renderer>().sharedMaterial=MaterialAsset("Boundary",new Color(.11f,.16f,.22f));}
    static void BuildCanvas(Director d){
        var go=new GameObject("HUD - Money and Timer",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var c=go.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;var scale=go.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1280,720);
        d.moneyText=MakeText(go.transform,"Money  $0",new Vector2(30,-25),new Vector2(370,70),32,TextAnchor.MiddleLeft);
        d.timerText=MakeText(go.transform,"Time  60 s",new Vector2(-30,-25),new Vector2(300,70),32,TextAnchor.MiddleRight);d.timerText.rectTransform.anchorMin=new Vector2(1,1);d.timerText.rectTransform.anchorMax=new Vector2(1,1);
        d.resultText=MakeText(go.transform,"",new Vector2(0,0),new Vector2(700,240),48,TextAnchor.MiddleCenter);d.resultText.rectTransform.anchorMin=new Vector2(.5f,.5f);d.resultText.rectTransform.anchorMax=new Vector2(.5f,.5f);
        var instr=MakeText(go.transform,"A / D or ← / →  Move",new Vector2(0,28),new Vector2(500,50),23,TextAnchor.MiddleCenter);instr.rectTransform.anchorMin=new Vector2(.5f,0);instr.rectTransform.anchorMax=new Vector2(.5f,0);
    }
    static Text MakeText(Transform parent,string value,Vector2 pos,Vector2 size,int fontSize,TextAnchor anchor){var go=new GameObject(value,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=new Vector2(0,1);r.anchorMax=new Vector2(0,1);float pivotX=anchor==TextAnchor.MiddleRight?1f:(anchor==TextAnchor.MiddleCenter?0.5f:0f);r.pivot=new Vector2(pivotX,0.5f);r.anchoredPosition=pos;r.sizeDelta=size;var t=go.GetComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=fontSize;t.color=Color.white;t.alignment=anchor;return t;}
    static GameObject CoinPrefab(string name,Material mat,float size,int value){var temp=GameObject.CreatePrimitive(PrimitiveType.Cylinder);temp.name=name;temp.transform.localScale=new Vector3(size,.12f,size);temp.GetComponent<Renderer>().sharedMaterial=mat;var collider=temp.GetComponent<CapsuleCollider>();collider.isTrigger=true;var body=temp.AddComponent<Rigidbody>();body.useGravity=true;body.mass=.25f;body.collisionDetectionMode=CollisionDetectionMode.Continuous;var item=temp.AddComponent<CoinCollectible>();item.value=value;var prefab=PrefabUtility.SaveAsPrefabAsset(temp,Root+"/Prefabs/"+name+".prefab");Object.DestroyImmediate(temp);return prefab;}
    static Material MaterialAsset(string name,Color color){string path=Root+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null){m=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(m,path);}m.color=color;EditorUtility.SetDirty(m);return m;}
    static void CreateCoinData(string file,string label,int value,Color color,float size,GameObject prefab){string path=Root+"/Data/"+file+"Coin.asset";var d=AssetDatabase.LoadAssetAtPath<CoinData>(path);if(d==null){d=ScriptableObject.CreateInstance<CoinData>();AssetDatabase.CreateAsset(d,path);}d.displayName=label;d.value=value;d.color=color;d.size=size;d.prefab=prefab;EditorUtility.SetDirty(d);}
    static GameObject FindCharacterPrefab(){foreach(string id in AssetDatabase.FindAssets("t:Prefab")){string path=AssetDatabase.GUIDToAssetPath(id);string n=System.IO.Path.GetFileNameWithoutExtension(path).ToLowerInvariant();if(n.Contains("character")&&(n.Contains("universal")||n.Contains("lowpoly")||n.Contains("modular")))return AssetDatabase.LoadAssetAtPath<GameObject>(path);}return null;}
    static void EnsureFolder(string path){if(AssetDatabase.IsValidFolder(path))return;var parent=System.IO.Path.GetDirectoryName(path).Replace('\\','/');var name=System.IO.Path.GetFileName(path);if(!AssetDatabase.IsValidFolder(parent))EnsureFolder(parent);AssetDatabase.CreateFolder(parent,name);}
}
#endif


