# Moonlit Bloom

*I couldn't find the words, so I wrote them in C#.* 🌸

**[Watch the original Reel on Instagram ↗](https://www.instagram.com/p/DhbtJoAvPy7/)** · [Read the C# source](MoonlitBloom.cs)

[![Three frames from Moonlit Bloom. A green ASCII tree grows under the moon, pink blossoms open as cranes fly past, and a single petal drifts toward the lake.](docs/preview.png)](https://www.instagram.com/p/DhbtJoAvPy7/)

**20 seconds · 600 frames · 1080 × 1920 · One C# file**

A peach tree grows from the very characters that describe it. The program reads its own source, takes a section of the tree code, strips out the whitespace and uses the remaining characters to draw the scene.

The Rider-inspired editor is part of the animation too. It reads the same file and highlights each method as its part of the scene unfolds.

## Render a frame

On 64-bit Windows with .NET Framework 4.x, open PowerShell in the repository folder and run

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /platform:x64 /resource:MoonlitBloom.cs,MoonlitBloom.cs MoonlitBloom.cs
.\MoonlitBloom.exe 10.23
```

Open `p10.23.png` to see the tree in bloom. You can pass several timestamps in seconds, for example `.\MoonlitBloom.exe 3.6 10.23 13.5` for the three frames above.

The compiler embeds the source in the executable. Recompile after editing so the on-screen code changes too. The renderer uses System.Drawing and the Windows fonts Consolas, Segoe UI, Arial and Times New Roman.

## Render the film

Put `ffmpeg.exe` with libx264 support next to the executable or on your PATH. Both commands below overwrite `MoonlitBloom.mp4` in the current directory.

```powershell
# Silent video
.\MoonlitBloom.exe --silent

# Optional local soundtrack, starting at 01:42.050 in the audio file
.\MoonlitBloom.exe --clip "audio.mp3"
```

The [Instagram Reel](https://www.instagram.com/p/DhbtJoAvPy7/) features *Love Me* by JMSN. The recording is separate from the renderer and is not included here.

## Try changing the wind

In [`Wind(Vec p)`](MoonlitBloom.cs#L261), change the `17+6` in the gust term to `35+6`. Recompile and render the same timestamp at 9 seconds. The branches near the top sway farther while the trunk stays rooted.
