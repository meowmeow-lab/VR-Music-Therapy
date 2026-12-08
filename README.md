<p align="center">
  <img src="./docs/readme/hero.svg" width="100%" alt="VR Music Therapy：Unity 6 的 VR 编钟节奏游戏原型，右侧示意 MIDI 谱面经 SongManager 分发到五条音符轨道，音符落到判定线时敲对应编钟">
</p>

# VR Music Therapy

用 Unity 做的 VR 编钟节奏游戏原型。玩家拿控制器操作钟槌敲虚拟编钟，音符由 MIDI 谱面生成，按击打时机判定和计分。

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

> **仓库里只有代码和工程设置。** 编钟模型、贴图、材质、特效、光照贴图、音频和 MIDI 谱面都不在仓库里，需要你自行准备，否则场景打开会是一片丢失引用。要放哪些路径见[素材说明](#素材说明)。

## 一局游戏怎么跑起来

<p align="center">
  <img src="./docs/readme/workflow.svg" width="100%" alt="四个阶段：读取谱面、分发音符、敲钟启动、判定计分；判定阈值为 accuracy 0.8 Perfect、0.5 Great、0.2 Good">
</p>

伴奏不是进场就响的。`SongManager` 读完谱面后只是把时间点分给各条轨道，要等玩家第一次敲钟（`GameEvents.OnBellHit`）才延迟 `songDelayInSeconds` 开始播放。这样玩家可以先适应钟槌的手感，再进入节奏。

音符的落点由 `Lane` 按音高筛选，每条轨道绑定一只编钟和它的音高限制，敲错钟不会得分。

## 上手

```bash
git clone https://github.com/meowmeow-lab/VR-Music-Therapy.git
```

1. 在 Unity Hub 里选 **Add project from disk**，添加克隆下来的项目根目录。
2. 用 Unity **6000.0.40f1** 打开工程，等资源导入和 Package Manager 还原依赖。第一次打开要几分钟。
3. 在 **Edit → Project Settings → XR Plug-in Management** 里确认 **PC, Mac & Linux Standalone** 的 OpenXR 已启用，接上使用 OpenXR 运行时的头显和手柄。
4. 按[素材说明](#素材说明)补齐模型、音频和谱面。
5. 打开 [Assets/Level_green_bianzhong.unity](Assets/Level_green_bianzhong.unity)，点 **Play**，敲任意一只编钟开始。

| 依赖 | 版本 | 来源 |
| --- | --- | --- |
| Universal Render Pipeline | 17.0.4 | Package Manager 自动还原 |
| XR Interaction Toolkit | 3.2.1 | Package Manager 自动还原 |
| OpenXR | 1.14.3 | Package Manager 自动还原 |
| Input System | 1.13.0 | Package Manager 自动还原 |
| Visual Effect Graph | 17.0.4 | Package Manager 自动还原 |
| DryWetMIDI | 随工程提供 | `Assets/__Project/Plugin/Melanchall.DryWetMidi.dll`，[MIT 许可证](THIRD-PARTY-LICENSE-DryWetMIDI.txt) |

`Assets/level_green_bianzhong_8(only BZ).unity` 引用了 Dynamic Bone。这个插件有独立授权，不在仓库里。要用这个场景，从你已授权的副本把插件导入到 `Assets/DynamicBone/`，并保留插件原有的 `.meta` 文件，这样 Unity 才能恢复组件引用。

## 仓库里有什么

| 路径 | 内容 |
| --- | --- |
| `Assets/__Project/Scripts` | 全部游戏脚本，23 个 `.cs` |
| `Assets/__Project/Scenes` | 构建场景和关卡场景 |
| `Assets/__Project/Content/Levels` | 关卡目录结构，素材内容不入库 |
| `Assets/__Project/Plugin` | DryWetMIDI DLL |
| `Assets/StreamingAssets` | 运行时读取谱面和伴奏的目录，内容不入库 |
| `Assets/Samples` | XR Interaction Toolkit 官方示例资源 |
| `Packages/manifest.json` | Unity 包依赖 |

代码里并存两代实现，职责有重叠，改动前先看清用的是哪一套。

- `NewRhythmLogic/` 以 `SongManager`、`Lane`、`Note` 为核心，读谱、生成音符、判定计分都在这里。
- `NewScripts/` 以 `Instrument`、`Bell`、`GameEvents` 为核心，用事件把击打、判定和计分解耦。

### 核心脚本

| 脚本 | 作用 |
| --- | --- |
| `NewRhythmLogic/SongManager.cs` | 从 `Application.streamingAssetsPath` 读 `fileLocation` 指定的 MIDI，把音符分给各条 `Lane`，第一次敲钟后启动伴奏。用 `timeSamples / frequency` 计算播放时间。 |
| `NewRhythmLogic/Lane.cs` | 一条音符轨道，绑定一只编钟和音高限制 `noteRestriction`。`SetTimeStamps(Note[])` 筛出属于本轨的时间点。 |
| `NewRhythmLogic/Note.cs` | 单个音符。`assignedTime` 是该被击中的时刻，`GetCurrentY()` 按当前歌曲时间算出位置。 |
| `NewRhythmLogic/ScoreManager.cs` | 单例。`Hit()` 和 `Miss()` 记分，分数显示在 `scoreText`（TextMeshPro）上。 |
| `NewRhythmLogic/SoundManager.cs` | 维护 `noteName` 到 `AudioClip` 的映射，`PlayNote(noteName)` 从 16 个 `AudioSource` 的池里取一个播放。 |
| `NewRhythmLogic/BellHitChanged.cs` | 实现 `Ihitable`。`HitBell(force)` 给钟体施加扭矩，三种判定各配一套材质。 |
| `NewRhythmLogic/Hammerwithcontroller.cs` | 每帧把钟槌的位置和旋转对齐到右手控制器。 |
| `NewRhythmLogic/HeartRateReceiver.cs` | 监听 UDP 12345，把收到的 UTF-8 整数当心率，驱动 `targetCube` 的颜色从绿变红。收不到数据时停在默认值 60。 |
| `NewScripts/Instrument.cs` | 抽象基类，实现 `Ihitable`，提供 `OnHit()` 和 `GetTargetID()`。 |
| `NewScripts/Bell.cs` | 继承 `Instrument`，带 `bellID`（`Bells` 枚举，Bell1 到 Bell5）、`audioClip` 和 `hitForce`。 |
| `NewScripts/HitToken.cs` | 一次击打的记录，包含 `hitTime` 和被击中的 `bell`。 |
| `NewScripts/AudioPool.cs` | 单例。`Play(clip, bell, position, volume)` 在指定位置播放钟音。 |
| `NewScripts/HandleNoteHit.cs` | 订阅 `GameEvents.OnNoteHit`，按 accuracy 打日志：0.8 以上 Perfect，0.5 以上 Great，0.2 以上 Good，其余 Missed。 |
| `Environments/PictureFloat.cs`、`Environments/fish.cs` | 场景环境动效。 |
| `scripts08312/Blit.cs`、`MainCameraTagFinder.cs` | 渲染特性与相机查找工具。 |
| `Grab/ToggleGrabOnTrigger.cs` | 目前是空文件。 |

### 事件

`NewScripts/GameEvents.cs` 是静态事件总线，脚本之间靠它通信：

| 事件 | 参数 | 触发时机 |
| --- | --- | --- |
| `OnSongStarted` | 无 | 伴奏开始播放 |
| `OnSongEnded` | 无 | 伴奏播放结束 |
| `OnSongPaused` | 无 | 暂停 |
| `OnNoteSpawned` / `OnNoteDespawned` | `Note` | 音符生成、销毁 |
| `OnNoteArrived` | `Note` | 音符到达判定位置 |
| `OnNoteHit` | `float accuracy` | 音符被击中 |
| `OnNoteMiss` | 无 | 音符错过 |
| `OnBellHit` | `HitToken` | 编钟被击中 |
| `OnJudgement` | `Bell bell, float accuracy` | 击打判定 |
| `OnScoreComboChanged` | `int, int` | 分数或连击变化 |

### 关卡场景

以下场景挂载了 `SongManager`，第一次敲钟后启动伴奏：

| 场景 |
| --- |
| `Assets/Level_green_bianzhong.unity` |
| `Assets/Level_green_bianzhong_2.unity` |
| `Assets/Level_green_bianzhong_3.unity` |
| `Assets/Level_green_bianzhong_4.unity` |
| `Assets/__Project/Scenes/level_green_bianzhong_6.unity` |
| `Assets/level_green_bianzhong_7(scene).unity` |
| `Assets/level_green_bianzhong_8(only BZ).unity` |

**Build Profiles** 里当前启用的场景是 [Assets/__Project/Scenes/Scenes_ori.unity](Assets/__Project/Scenes/Scenes_ori.unity)。要打包节奏关卡，在 **File → Build Profiles → Scene List** 里添加并启用对应场景。

## 素材说明

这些路径被 `.gitignore` 忽略，仓库里只有目录结构，没有内容：

| 路径 | 期望内容 |
| --- | --- |
| `Assets/__Project/Content/Levels/*/Art/` | 模型、贴图、材质、着色器 |
| `Assets/__Project/Content/Levels/*/Audio/` | 伴奏和钟音 |
| `Assets/__Project/Content/Levels/*/Prefabs/`、`VFX/`、`Lighting/` | 特效预制体、VFX Graph、光照数据 |
| `Assets/__Project/Content/Levels/Scenes_ori/Scenes_ori_Lightmap/` | 烘焙好的光照贴图 |
| `Assets/StreamingAssets/**/*.wav`、`*.mid` | 伴奏和 MIDI 谱面 |
| `Assets/scene1_xy_pack_re_2.fbx` | 场景打包模型 |
| `Assets/DynamicBone/` | 需自行导入的插件 |

把素材按原路径放回去即可，`.meta` 文件要一起放，否则 Unity 会重新生成 GUID，场景里的引用会全部断开。

## 已知情况

- 部分脚本的中文注释是 GBK 编码，在默认按 UTF-8 读取的编辑器里会显示成乱码，不影响运行。
- 仓库里没有游戏画面截图，因为画面素材不在仓库里。想看实际效果，需要在本地补齐素材后运行。

## 许可证

项目原创游戏代码采用 [MIT 许可证](LICENSE)。音乐、MIDI 谱面、模型、贴图及其他非代码素材保留各自权利。

- 仓库中的 XR Interaction Toolkit Starter Assets 适用 [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license)，见 [Unity 版权声明](THIRD-PARTY-NOTICE-Unity-XRI.md)。
- DryWetMIDI 随附自己的 [MIT 许可证](THIRD-PARTY-LICENSE-DryWetMIDI.txt)。
