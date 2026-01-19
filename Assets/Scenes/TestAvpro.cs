//using RenderHeads.Media.AVProVideo;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class TestAvpro : MonoBehaviour
//{
//    public MediaPlayer mediaPlayer;
//    private float _blackScreenStartTime;
//    private const float BLACKSCREEN_TIMEOUT = 3.0f; // 判定黑屏超时时间，例如3秒

//    void Update()
//    {
//        if (IsPotentialBlackScreen())
//        {
//            // 首次检测到潜在黑屏
//            if (_blackScreenStartTime < 0)
//            {
//                _blackScreenStartTime = Time.time;
//            }
//            // 如果黑屏状态持续超过设定时间，触发恢复
//            else if (Time.time - _blackScreenStartTime > BLACKSCREEN_TIMEOUT)
//            {
//                Debug.LogWarning("Blackscreen detected for too long. Attempting recovery...");
//                RecoverFromBlackScreen();
//                _blackScreenStartTime = -1;
//            }
//        }
//        else
//        {
//            // 状态正常，重置计时器
//            _blackScreenStartTime = -1;
//        }
//    }

//    bool IsPotentialBlackScreen()
//    {
//        if (mediaPlayer == null || !mediaPlayer.IsPlaying) return false;

//        // 条件A: 播放时间在前进（排除卡死）
//        bool isTimeProgressing = (mediaPlayer.Control != null) && (mediaPlayer.Control.GetCurrentTime() > 0.5f);

//        // 条件B: 尝试获取视频尺寸，异常时可能为0
//        int videoWidth = 0, videoHeight = 0;
//        if (mediaPlayer.Info != null)
//        {
//            // 注意：GetVideoWidth/Height 是常见方法，如果不存在请尝试其他Info下的属性
//            videoWidth = mediaPlayer.Info.GetVideoWidth();
//            videoHeight = mediaPlayer.Info.GetVideoHeight();
//        }
//        bool hasValidVideoDimensions = (videoWidth > 0 && videoHeight > 0);

//        // 条件C: 通过Texture是否存在来判断（如果使用Render-to-Texture）
//        bool hasValidTexture = (mediaPlayer.Texture != null);

//        // 核心逻辑：时间在走，但视频尺寸无效或纹理无效，则可能黑屏
//        // 您可以根据实际情况调整逻辑，例如：isTimeProgressing && (!hasValidVideoDimensions || !hasValidTexture)
//        if (isTimeProgressing && !hasValidVideoDimensions)
//        {
//            return true;
//        }

//        return false;
//    }

//    void RecoverFromBlackScreen()
//    {
//        // 1. 尝试重新加载当前时间点
//        //double currentTime = mediaPlayer.Control.GetCurrentTime();
//        //mediaPlayer.Control.Rewind();
//        //mediaPlayer.Control.Seek(currentTime);
//        // 2. 如果步骤1无效，可以尝试更激进的重启
//        mediaPlayer.Stop();
//        mediaPlayer.Play();
//    }
//}
