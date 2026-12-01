using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NeneshAdventure.Cutscenes;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Frame-accurate deterministic 1280x720 @ 30fps exporter and keyframe verifier for C1_IntroTupu.unity.
    /// Renders directly through Unity 6 URP Camera.Render() (including post-processing & ScreenSpaceCamera UI).
    /// </summary>
    public static class C1VideoExporter
    {
        public const int Width = 1280;
        public const int Height = 720;
        public const int Fps = 30;

        public static string CaptureKeyShots(string outputDir)
        {
            EnsureSceneOpen();
            var dir = Object.FindAnyObjectByType<C1IntroCutsceneDirector>();
            var cam = Camera.main;
            if (dir == null || cam == null)
                throw new System.Exception("C1IntroCutsceneDirector or Main Camera not found in scene.");

            Directory.CreateDirectory(outputDir);

            float[] keyTimes = {
                3.5f,   // T1: Valley overlook + fauna + zoom
                13.0f,  // T2: Village daily life
                19.8f,  // T3a: Nenesh discreet cameo in background
                23.0f,  // T3b: Nenesh working reveal
                27.2f,  // T3c: Sicse chasing chicken in village
                34.0f,  // T4b: Sicse comedic trip & chicken diving into bushes
                40.2f,  // T4d: Dark forest shadows capturing Sicse
                44.6f,  // T5b: Boulder smashing tall building + shocked villagers
                49.5f,  // T5c: Stylized blonde woman screaming alert
                58.0f,  // T6: Raiders pouring from forest (fighting, stealing, flames)
                66.4f,  // T7a: Nenesh searching -> shocked '!'
                69.8f,  // T7b: Sicse's head out of sack fighting Raider
                73.0f,  // T7c: Sicse sees Nenesh & lowers guard
                75.8f,  // T7d: Raider tied sack & running to forest
                80.5f,  // T8a: Furious Nenesh armed with barrel lid & stick
                85.0f   // T8c: Clean Freeze-Frame (Nenesh running to forest, burning Tupu, people running, flying chicken)
            };

            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.antiAliasing = 4;
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;

            try
            {
                cam.targetTexture = rt;
                foreach (float t in keyTimes)
                {
                    dir.ApplyAtTime(t);
                    Canvas.ForceUpdateCanvases();
                    cam.Render();
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0, false);
                    tex.Apply(false);

                    string file = Path.Combine(outputDir, $"shot_t{t:00.0}.png".Replace(',', '.'));
                    File.WriteAllBytes(file, tex.EncodeToPNG());
                }
                // Restore Shot 1 frame 0
                dir.ApplyAtTime(0f);
            }
            finally
            {
                cam.targetTexture = prevTarget;
                RenderTexture.active = prevActive;
                rt.Release();
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(tex);
            }

            return $"Captured {keyTimes.Length} keyframes to {outputDir}";
        }

        public static string ExportMp4(string ffmpegExePath, string outputMp4Path)
        {
            EnsureSceneOpen();
            var dir = Object.FindAnyObjectByType<C1IntroCutsceneDirector>();
            var cam = Camera.main;
            if (dir == null || cam == null)
                throw new System.Exception("C1IntroCutsceneDirector or Main Camera not found in scene.");
            if (!File.Exists(ffmpegExePath))
                throw new FileNotFoundException($"ffmpeg executable not found at: {ffmpegExePath}");

            string outFolder = Path.GetDirectoryName(outputMp4Path) ?? ".";
            Directory.CreateDirectory(outFolder);

            string wavPath = Path.Combine(Path.GetTempPath(), "C1_IntroBackingTrack_87s.wav");
            CutsceneBackingAudio.WriteWavFile(wavPath);

            // Also copy clean WAV next to MP4 so the team has the isolated instrumental/SFX stem!
            string cleanStemPath = Path.Combine(outFolder, "C1_AudioBase_SinVoces_87s.wav");
            File.Copy(wavPath, cleanStemPath, true);

            int totalFrames = Mathf.RoundToInt(C1IntroCutsceneDirector.TotalDuration * Fps); // 2610 frames = 87.00s

            var psi = new ProcessStartInfo
            {
                FileName = ffmpegExePath,
                Arguments = $"-y -f rawvideo -pix_fmt rgb24 -s {Width}x{Height} -r {Fps} -i - " +
                            $"-i \"{wavPath}\" -vf vflip -c:v libx264 -preset fast -crf 19 -pix_fmt yuv420p " +
                            $"-c:a aac -b:a 192k -movflags +faststart -shortest \"{outputMp4Path}\"",
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.antiAliasing = 4;
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;

            using (var proc = Process.Start(psi))
            {
                if (proc == null)
                    throw new System.Exception("Failed to start ffmpeg process.");

                // Drain stderr asynchronously so ffmpeg never blocks on pipe buffer!
                string stderrLog = "";
                var errTask = proc.StandardError.ReadToEndAsync();

                try
                {
                    cam.targetTexture = rt;
                    Stream stdin = proc.StandardInput.BaseStream;

                    for (int f = 0; f < totalFrames; f++)
                    {
                        float t = f / (float)Fps;
                        dir.ApplyAtTime(t);
                        Canvas.ForceUpdateCanvases();
                        cam.Render();

                        RenderTexture.active = rt;
                        tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0, false);
                        var raw = tex.GetRawTextureData();
                        stdin.Write(raw, 0, raw.Length);
                    }

                    stdin.Flush();
                    stdin.Close();
                    proc.WaitForExit(120000);
                    stderrLog = errTask.Result;

                    if (proc.ExitCode != 0)
                        throw new System.Exception($"ffmpeg exited with code {proc.ExitCode}: {stderrLog}");
                }
                finally
                {
                    cam.targetTexture = prevTarget;
                    RenderTexture.active = prevActive;
                    rt.Release();
                    Object.DestroyImmediate(rt);
                    Object.DestroyImmediate(tex);
                    dir.ApplyAtTime(0f);
                }
            }

            return $"Exported {totalFrames} frames ({C1IntroCutsceneDirector.TotalDuration:F2}s @ {Fps}fps) to {outputMp4Path}";
        }

        static void EnsureSceneOpen()
        {
            var active = EditorSceneManager.GetActiveScene();
            if (active.path != C1IntroSceneBuilder.ScenePath)
            {
                if (File.Exists(C1IntroSceneBuilder.ScenePath))
                    EditorSceneManager.OpenScene(C1IntroSceneBuilder.ScenePath, OpenSceneMode.Single);
                else
                    C1IntroSceneBuilder.BuildFullScene();
            }
        }
    }
}
