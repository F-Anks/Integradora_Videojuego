using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NeneshAdventure.Cutscenes;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Frame-accurate deterministic 1280x720 @ 30fps exporter and keyframe verifier for the 100% 2D C1_IntroTupu.unity.
    /// Muxes the pre-synthesized organic 87.00s backing WAV (zero voices, zero chiptune).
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
                throw new System.Exception("C1IntroCutsceneDirector or Main Camera not found.");

            Directory.CreateDirectory(outputDir);

            float[] keyTimes = {
                3.5f,   // T1: Valley 2D panorama + deer + birds
                13.0f,  // T2: Village plaza + table + anvil + tower intact
                19.8f,  // T3a: Nenesh discreet background cameo
                23.2f,  // T3b: Nenesh working reveal
                27.2f,  // T3c: Sicse chasing flapping Chicken in foreground lane
                34.1f,  // T4b: Sicse comedic trip & Chicken diving into bushes
                40.4f,  // T4d: Forest shadows capturing Sicse
                44.2f,  // T5b-pre: Boulder clearly visible flying in sky toward tall tower!
                45.0f,  // T5b: Boulder smash + tower broken + villagers shocked
                49.5f,  // T5c: Blonde alert woman screaming + background runners
                58.0f,  // T6: Raiders pouring from forest (duel, theft, flames)
                66.4f,  // T7a: Empty-handed Nenesh searching -> shocked '!'
                69.8f,  // T7b: ONLY Sicse head & bandana peeking out of burlap sack fighting Raider
                73.0f,  // T7c: Sicse sees Nenesh & lowers guard
                75.8f,  // T7d: Raider tied sack & running into forest
                80.4f,  // T8a: Furious Nenesh armed with barrel lid & forest stick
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

            return $"Captured {keyTimes.Length} 2D keyframes to {outputDir}";
        }

        public static string ExportMp4(string ffmpegExePath, string wavPath, string outputMp4Path)
        {
            EnsureSceneOpen();
            var dir = Object.FindAnyObjectByType<C1IntroCutsceneDirector>();
            var cam = Camera.main;
            if (dir == null || cam == null)
                throw new System.Exception("C1IntroCutsceneDirector or Main Camera not found.");
            if (!File.Exists(ffmpegExePath))
                throw new FileNotFoundException($"ffmpeg executable not found at: {ffmpegExePath}");
            if (!File.Exists(wavPath))
                throw new FileNotFoundException($"Organic WAV backing track not found at: {wavPath}");

            Directory.CreateDirectory(Path.GetDirectoryName(outputMp4Path) ?? ".");
            int totalFrames = Mathf.RoundToInt(C1IntroCutsceneDirector.TotalDuration * Fps); // 2610 frames = 87.00s

            var psi = new ProcessStartInfo
            {
                FileName = ffmpegExePath,
                Arguments = $"-y -f rawvideo -pix_fmt rgb24 -s {Width}x{Height} -r {Fps} -i - " +
                            $"-i \"{wavPath}\" -vf vflip -c:v libx264 -preset fast -crf 18 -pix_fmt yuv420p " +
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
                    string stderrLog = errTask.Result;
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

            return $"Exported {totalFrames} frames (87.00s @ 30fps) to {outputMp4Path}";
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
