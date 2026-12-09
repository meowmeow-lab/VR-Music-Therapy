# VR Music Therapy

![VR 编钟节奏游戏](docs/readme/hero.svg)

Unity 6 的 VR 编钟节奏游戏原型。MIDI 谱面生成音符，玩家通过控制器与钟槌敲击编钟，按击打时机判定和计分。

仓库主要提供代码与工程设置。编钟模型、纹理、音频、MIDI、特效及部分插件需自行补齐，不能保证克隆后直接获得完整游戏画面。

## 打开与运行

1. 克隆仓库，在 Unity Hub 中导入。
2. 用 Unity `6000.0.40f1` 打开，按 [Packages/manifest.json](Packages/manifest.json) 还原依赖。
3. 在 XR Plug-in Management 确认 OpenXR，并连接头显与控制器。
4. 按[素材与场景说明](docs/implementation-reference.md#素材说明)补齐资源及原 `.meta` 文件。
5. 打开 `Assets/Level_green_bianzhong.unity`，进入 Play 后首次敲钟启动伴奏。

| 依赖 | 版本 |
| --- | --- |
| URP / VFX Graph | `17.0.4` |
| XR Interaction Toolkit | `3.2.1` |
| OpenXR | `1.14.3` |
| Input System | `1.13.0` |
| DryWetMIDI | 工程内附带，见[第三方许可](THIRD-PARTY-LICENSE-DryWetMIDI.txt) |

## 玩法流程

![读谱、敲钟与计分](docs/readme/workflow.svg)

`SongManager` 读谱并分配轨道，第一次敲钟后延迟启动伴奏。`Lane` 按音高筛选音符，判定逻辑记录命中、漏击和分数。

## 代码与文档

| 入口 | 内容 |
| --- | --- |
| [Assets/__Project/Scripts](Assets/__Project/Scripts) | 游戏与交互脚本 |
| [Assets/__Project/Scenes](Assets/__Project/Scenes) | 构建与关卡场景 |
| [实现、事件与素材说明](docs/implementation-reference.md) | 两代逻辑、脚本职责、事件与各场景要求 |
| [工程目录说明](Assets/__Project/README.txt) | 目录骨架与占位模块 |

代码中并存 `NewRhythmLogic` 和 `NewScripts` 两套实现，修改前先核对场景实际绑定。名称中的 Therapy 不代表项目已验证治疗效果。

## 许可证

原创代码采用 [MIT](LICENSE)。音乐、谱面与美术素材各自保留权利；另见 [Unity XRI 声明](THIRD-PARTY-NOTICE-Unity-XRI.md)与 [DryWetMIDI 许可](THIRD-PARTY-LICENSE-DryWetMIDI.txt)。
