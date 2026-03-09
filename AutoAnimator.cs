using Godot;
using System;

[Tool]
[GlobalClass]
public partial class AutoAnimator : Node
{
    [Export] public Sprite2D TargetSprite { get; set; }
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
        if (TargetSprite == null || TargetAnimPlayer == null)
        {
            GD.PrintErr("LỖI: Vui lòng gán Sprite2D và AnimationPlayer!");
            return;
        }

        if (TargetSprite.Texture == null)
        {
            GD.PrintErr("LỖI: Sprite2D chưa có Texture (ảnh sprite sheet)!");
            return;
        }

        int totalFrames = TargetSprite.Hframes * TargetSprite.Vframes;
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
            anim.Clear(); // Xóa sạch dữ liệu cũ để ghi đè
        }
        else
        {
            anim = new Animation();
            library.AddAnimation(AnimationName, anim);
        }

        anim.Length = animLength;
        anim.LoopMode = LoopAnimation ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;

        Node rootNode = TargetAnimPlayer.GetNode(TargetAnimPlayer.RootNode);
        string nodePath = rootNode.GetPathTo(TargetSprite);

        // 1. KHÓA TEXTURE (Ảnh)
        int texTrack = anim.AddTrack(Animation.TrackType.Value);
        anim.TrackSetPath(texTrack, nodePath + ":texture");
        anim.TrackInsertKey(texTrack, 0.0, TargetSprite.Texture);

        // 2. KHÓA HFRAMES (Số cột)
        int hframesTrack = anim.AddTrack(Animation.TrackType.Value);
        anim.TrackSetPath(hframesTrack, nodePath + ":hframes");
        anim.TrackInsertKey(hframesTrack, 0.0, TargetSprite.Hframes);

        // 3. KHÓA VFRAMES (Số hàng)
        int vframesTrack = anim.AddTrack(Animation.TrackType.Value);
        anim.TrackSetPath(vframesTrack, nodePath + ":vframes");
        anim.TrackInsertKey(vframesTrack, 0.0, TargetSprite.Vframes);

        // 4. TẠO KEYFRAME CHO TỪNG KHUNG HÌNH CHUYỂN ĐỘNG
        int frameTrack = anim.AddTrack(Animation.TrackType.Value);
        anim.TrackSetPath(frameTrack, nodePath + ":frame");

        for (int i = 0; i < totalFrames; i++)
        {
            anim.TrackInsertKey(frameTrack, i * step, i);
        }

        GD.Print($"THÀNH CÔNG: Đã tạo '{AnimationName}' và khóa thành công Texture/Lưới!");
    }
}