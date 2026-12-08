# VR Music Therapy · VR 编钟音乐游戏

这是一个用 Unity 制作的 VR 音乐游戏原型。玩家用 VR 控制器操作钟槌，敲响虚拟编钟。节奏关卡从 MIDI 谱面生成音符，按击打时机给出反馈。使用 `SongManager` 的关卡会在第一次敲钟后启动伴奏。

## 在 Unity 中运行

1. 克隆仓库。在 Unity Hub 中选择 **Add project from disk**，添加克隆后的项目根目录。
2. 使用 Unity **6000.0.40f1** 打开工程，等待资源导入和 Package Manager 安装依赖。
3. 在 **Edit → Project Settings → XR Plug-in Management** 中确认 **PC, Mac & Linux Standalone** 的 OpenXR 设置，并连接使用 OpenXR 运行时的头显和控制器。
4. 打开 [Level_green_bianzhong.unity](Assets/Level_green_bianzhong.unity)，点击 **Play**。用控制器操作钟槌，先敲击一次编钟启动伴奏，再跟随音符提示击打。

```bash
git clone https://github.com/XHxh007/VR-Music-Therapy.git
```

当前 **Build Profiles** 中启用的场景是 [Scenes_ori.unity](Assets/__Project/Scenes/Scenes_ori.unity)。要打包节奏关卡，在 **File → Build Profiles → Scene List** 中添加并启用对应的场景。

## 工程结构

| 路径 | 内容 |
| --- | --- |
| [Assets/__Project/Scenes](Assets/__Project/Scenes) | 构建场景和关卡场景 |
| [Assets/__Project/Scripts](Assets/__Project/Scripts) | 编钟击打、谱面读取、音符轨道与判定逻辑 |
| [Assets/__Project/Content/Levels](Assets/__Project/Content/Levels) | 编钟模型、材质、关卡美术和音效 |
| [Assets/StreamingAssets](Assets/StreamingAssets) | `A.mid`、`B.mid`、`C.mid` 谱面及分难度整理的伴奏 |
| [Packages/manifest.json](Packages/manifest.json) | Unity 包依赖 |

## 主要依赖

- Universal Render Pipeline 17.0.4、XR Interaction Toolkit 3.2.1、OpenXR 1.14.3 和 Input System 1.13.0，由 Unity Package Manager 还原。
- DryWetMIDI 用于读取 MIDI，DLL 随工程提供。[MIT 许可证](THIRD-PARTY-LICENSE-DryWetMIDI.txt)
- `Assets/level_green_bianzhong_8(only BZ).unity` 引用了 Dynamic Bone。使用该场景前，从已授权的副本导入插件到 `Assets/DynamicBone/`，并保留插件原有的 `.meta` 文件，使 Unity 能恢复组件引用。

## 许可证

项目原创游戏代码采用 [MIT 许可证](LICENSE)。音乐、MIDI 谱面、模型、贴图及其他非代码素材保留各自权利。

- 仓库中的 XR Interaction Toolkit Starter Assets 适用 [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license)。[Unity 版权声明](THIRD-PARTY-NOTICE-Unity-XRI.md)
- DryWetMIDI 随附自己的 [MIT 许可证](THIRD-PARTY-LICENSE-DryWetMIDI.txt)。
