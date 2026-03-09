using Godot;
using System;

[Tool]
[GlobalClass]
// Kế thừa thẳng từ Sprite2D thay vì Node cơ bản
public partial class SuperAutoAnimator : Sprite2D 
{
    [ExportGroup("Auto Animation Settings")]
    [Export] public AnimationPlayer TargetAnimPlayer { get; set; }
    [Export] public string AnimationName { get; set; } = "idle";
    [Export] public float FramesPerSecond { get; set; } = 10f;
    [Export] public bool LoopAnimation { get; set; } = true;

    private bool _generate = false;
    [Export]
    public bool Generate_Click_Here
    {
        get => _generate;
        set
        {
            if (value) GenerateAnimation();
            _generate = false; 
        }
    }

    private void GenerateAnimation()
    {
        if (TargetAnimPlayer == null)
        {
            GD.PrintErr("LỖI: Vui lòng gán AnimationPlayer!");
            return;
        }

        // Dùng thẳng thuộc tính Texture của chính nó (vì bản thân script này LÀ Sprite2D)
        if (Texture == null) 
        {
            GD.PrintErr("LỖI: Sprite2D chưa có ảnh!");
            return;
        }

        int totalFrames = Hframes * Vframes;
        float step = 1f / FramesPerSecond;
        float animLength = totalFrames * step;

        string libraryName = ""; 
        AnimationLibrary library;

        if (TargetAnimPlayer.HasAnimationLibrary(libraryName))
            library = TargetAnimPlayer.GetAnimationLibrary(libraryName);
        else
        {
            library = new AnimationLibrary();
            TargetAnimPlayer.AddAnimationLibrary(libraryName, library);
        }

        Animation anim;
        if (library.HasAnimation(AnimationName))
        {
            anim = library.GetAnimation(AnimationName);
            anim.Clear(); 
        }
        else
        {
            anim = new Animation();
            library.AddAnimation(AnimationName, anim);
        }

        anim.Length = animLength;
        anim.LoopMode = LoopAnimation ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;

        Node rootNode = TargetAnimPlayer.GetNode(TargetAnimPlayer.RootNode);
        
        // Đường dẫn bây giờ trỏ thẳng vào chính nó (this)
        string nodePath = rootNode.GetPathTo(this);

        int texTrack = anim.AddTrack(Animation.TrackType.Value);
        anim.TrackSetPath(texTrack, nodePath + ":texture");
        anim.TrackInsertKey(texTrack, 0.0, Texture);

        int hframesTrack = anim.AddTrack(Animation.TrackType.Value);
        anim.TrackSetPath(hframesTrack, nodePath + ":hframes");
        anim.TrackInsertKey(hframesTrack, 0.0, Hframes);

        int vframesTrack = anim.AddTrack(Animation.TrackType.Value);
        anim.TrackSetPath(vframesTrack, nodePath + ":vframes");
        anim.TrackInsertKey(vframesTrack, 0.0, Vframes);

        int frameTrack = anim.AddTrack(Animation.TrackType.Value);
        anim.TrackSetPath(frameTrack, nodePath + ":frame");

        for (int i = 0; i < totalFrames; i++)
        {
            anim.TrackInsertKey(frameTrack, i * step, i);
        }

        GD.Print($"THÀNH CÔNG: Đã tạo '{AnimationName}' trực tiếp từ Sprite!");
    }
}