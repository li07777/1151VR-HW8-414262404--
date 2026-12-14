using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using System.Linq;
using System.IO;

public static class CloudBuilder
{
    static string dir;
    static Sprite Art(string name, string[] rows)
    {
        string input = "Assets/HW8/Art/" + name + ".png";
        var supplied = AssetDatabase.LoadAssetAtPath<Sprite>(input);
        if (supplied) return supplied;
        int w = rows.Max(r=>r.Length), h = rows.Length;
        var tex = new Texture2D(w,h);
        string palette = "#wpfb";
        Color32[] colors = {new Color32(62,49,83,255),new Color32(255,251,238,255),
            new Color32(255,144,162,255),new Color32(255,191,98,255),new Color32(173,191,247,255)};
        for(int y=0;y<h;y++)
        for(int x=0;x<w;x++)
        {
            int i = x < rows[y].Length ? palette.IndexOf(rows[y][x]) : -1;
            tex.SetPixel(x,h-1-y,i<0 ? Color.clear : (Color)colors[i]);
        }
        string path = dir + name + ".png";
        File.WriteAllBytes(path,tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 12;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static AnimationClip Clip(string name, params Sprite[] frames)
    {
        var clip = new AnimationClip {frameRate=8};
        var keys = frames.Select((s,i)=>new ObjectReferenceKeyframe{time=i/8f,value=s}).ToArray();
        AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("Visual",typeof(SpriteRenderer),"m_Sprite"),keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip,settings);
        AssetDatabase.CreateAsset(clip,dir+name+".anim");
        return clip;
    }

    static void Visual(GameObject parent, Sprite s, float width, float height)
    {
        var g = new GameObject("Visual");
        g.transform.SetParent(parent.transform,false);
        g.transform.localScale = new Vector3(width/s.bounds.size.x,height/s.bounds.size.y,1);
        g.AddComponent<SpriteRenderer>().sprite = s;
    }

    static GameObject Make(string name,float x,float y)
    {
        var g = new GameObject(name);
        g.transform.position = new Vector3(x,y,0);
        return g;
    }

    static Camera Sky()
    {
        var c = Make("Main Camera",0,2).AddComponent<Camera>();
        c.tag="MainCamera";
        c.transform.position = new Vector3(0,2,-10);
        c.orthographic=true;
        c.orthographicSize=5;
        c.clearFlags=CameraClearFlags.SolidColor;
        c.backgroundColor=new Color(.69f,.87f,1);
        var bg=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/HW8/Art/background.png");
        if(!bg)
        {
            string path=dir+"background.png";
            bg=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!bg)
            {
                var sky=new Texture2D(320,180);
                for(int y=0;y<180;y++)
                for(int x=0;x<320;x++)
                {
                    Color color=Color.Lerp(new Color(1,.87f,.85f),new Color(.45f,.76f,1),y/180f);
                    if((x-261)*(x-261)+(y-143)*(y-143)<225) color=new Color(1,.96f,.76f);
                    float dx=x%105-50, dy=y-112-16*Mathf.Sin(x/39f);
                    if(dx*dx/650+dy*dy/42<1) color=Color.Lerp(color,Color.white,.48f);
                    if(y<26+13*Mathf.Sin(x*.05f)) color=new Color(.73f,.73f,.91f);
                    if(y<15+10*Mathf.Cos(x*.067f)) color=new Color(.55f,.63f,.83f);
                    sky.SetPixel(x,y,color);
                }
                File.WriteAllBytes(path,sky.EncodeToPNG());
                Object.DestroyImmediate(sky);
                AssetDatabase.ImportAsset(path);
                var imp=(TextureImporter)AssetImporter.GetAtPath(path);
                imp.textureType=TextureImporterType.Sprite;
                imp.spriteImportMode=SpriteImportMode.Single;
                imp.SaveAndReimport();
                bg=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
        }
        if(bg)
        {
            Visual(c.gameObject,bg,18,10);
            var child=c.transform.GetChild(0);
            child.localPosition = Vector3.forward*15;
            child.GetComponent<SpriteRenderer>().sortingOrder=-10;
        }
        return c;
    }

    [MenuItem("Tools/HW8/Create Cloud Game")]
    static void Build()
    {
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        dir=AssetDatabase.GenerateUniqueAssetPath("Assets/HW8/Generated");
        AssetDatabase.CreateFolder("Assets/HW8",Path.GetFileName(dir));
        dir+="/";
        Sprite[] cats=new Sprite[3];
        for(int i=0;i<3;i++)
            cats[i]=Art("cat_walk"+(i+1),new[]{"...#.....#","...##...##","...#######","..#fffffff#","..#fff#ff##","..#fpwwwwp#","#..#wwww##","#f##ffww#",".#ffffww#","..######",new[]{"..##..##","...####","..#....##"}[i]});
        var cloud=Art("cloud",new[]{"......wwwww","....wwwwwwwww","..wwwwwwwwwwwww",".wwwwwwwwwwwwwww","wwwwwwwwwwwwwwwww",".bbbbbbbbbbbbbbb"});
        var flag=Art("flag",new[]{"ff","#ppppppp","#ppwwpp","#ppppppp","#","#","#","#","#","###"});
        var ac=AnimatorController.CreateAnimatorControllerAtPath(dir+"Cat.controller");
        ac.AddParameter("Walking",AnimatorControllerParameterType.Bool);
        var sm=ac.layers[0].stateMachine;
        var idle=sm.AddState("Idle");
        idle.motion=Clip("Idle",cats[0]);
        sm.defaultState=idle;
        var walk=sm.AddState("Walk",new Vector3(320,170,0));
        walk.motion=Clip("Walk",cats[0],cats[1],cats[2],cats[1]);
        foreach(var state in new[]{idle,walk})
        {
            var t=state.AddTransition(state==idle?walk:idle);
            t.hasExitTime=false;
            t.duration=0;
            t.AddCondition(state==idle?AnimatorConditionMode.If:AnimatorConditionMode.IfNot,0,"Walking");
        }
        AssetDatabase.SaveAssets();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var cam=Sky();
        var cat=Make("Player",0,.8f);
        Visual(cat,cats[0],1,1);
        var rb=cat.AddComponent<Rigidbody2D>();
        rb.gravityScale=3;
        rb.freezeRotation=true;
        rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        cat.AddComponent<CircleCollider2D>().radius=.48f;
        cat.AddComponent<Animator>().runtimeAnimatorController=ac;
        cat.AddComponent<PlayerController>();
        cam.gameObject.AddComponent<CameraController>().player=cat.transform;
        float[] xs={0,2,0,-2,0,2,0};
        for(int i=0;i<xs.Length;i++)
        {
            var g=Make("Cloud_"+i,xs[i],i*1.6f);
            Visual(g,cloud,2.6f,.6f);
            g.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Static;
            var box=g.AddComponent<BoxCollider2D>();
            box.size=new Vector2(2.5f,.25f);
            box.offset=Vector2.up*.12f;
            box.usedByEffector=true;
            g.AddComponent<PlatformEffector2D>().useOneWay=true;
        }
        var goal=Make("Flag",-.6f,10.55f);
        goal.tag="Finish";
        Visual(goal,flag,1,1.5f);
        var trigger=goal.AddComponent<BoxCollider2D>();
        trigger.size=new Vector2(.85f,1.4f);
        trigger.isTrigger=true;
        string game=dir+"GameScene.unity",clear=dir+"ClearScene.unity";
        if(!EditorSceneManager.SaveScene(scene,game)) return;
        scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        Sky().gameObject.AddComponent<ClearController>();
        Visual(Make("Winner",0,3.7f),cats[0],2,2);
        if(!EditorSceneManager.SaveScene(scene,clear)) return;
        var keep=EditorBuildSettings.scenes.Where(s=>!(s.path.StartsWith("Assets/HW8/Generated") && (s.path.EndsWith("/GameScene.unity") || s.path.EndsWith("/ClearScene.unity"))));
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(game,true),new EditorBuildSettingsScene(clear,true)}.Concat(keep).ToArray();
        EditorSceneManager.OpenScene(game);
    }
}
