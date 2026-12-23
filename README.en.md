# <img src="assets/mark.svg" width="32" alt=""> PRISM 折光

[简体中文](README.md) · **English**

Scramble an image before sharing it, or restore a scrambled image someone sent you. PRISM runs on Windows, Android, and the web. Even in a browser, it processes images locally without uploading them.

**[Try it online](https://prismimg.cn/tool.html) · [Windows (.exe)](https://prismimg.cn/download/prism.exe) · [Android (.apk)](https://prismimg.cn/download/prism.apk) · [Watch the demo on Bilibili](https://www.bilibili.com/video/BV1kCUxzUEPD)**

![PRISM in dark mode with the image preview on the left and processing controls on the right](assets/preview.png)

## Get started

The interface is in Chinese. Use the button colors and labels below to choose the right action.

1. **Choose a direction.** Select yellow **混淆** to scramble an original image or mint green **解混淆** to restore one.
2. **Choose a mode.** If you're restoring an image, use the same mode as the sender.
3. **Load an image.** Choose an original or a scrambled image, or try the sample below the preview.
4. **Run and save.** Check the result before saving.

| Mode | When to use it | Sharing tips |
| --- | --- | --- |
| Standard · 标准模式 | Sending the file unchanged or working with compatible tools | Send the PNG as a file. If **自动** (Auto) can't identify the strength, it defaults to 1.0. Check with the sender if the result looks wrong. |
| PRISM · 折光专属 | Sharing through platforms that may recompress images | Keep the strips along the top and bottom intact. Compression or resizing can reduce detail. Cropping may prevent recovery. |

Keep the original if you need an exact copy. **Image scrambling is no substitute for encryption.** Avoid using it for confidential files.

## Android home screen widgets · v1.2.18

Long-press the home screen, open Widgets and choose PRISM. The compact widget opens Standard mode. The wider widget also offers PRISM Exclusive. Tap an action to pick an image. Both layouts follow the system theme. Screenshots are from an emulator.

<img src="assets/satin-light.png" width="42%" alt="PRISM · light"> <img src="assets/satin-dark.png" width="42%" alt="PRISM · dark">

## Platforms

- **Windows 10 or 11 (x64)** requires Microsoft Edge WebView2. Click the version number at the top to check for updates. You can postpone the restart until you're ready.
- **Android 8.0 or later** prompts you when an update is available. Tap **下载新版** to download it, then open the APK from Downloads to confirm installation.
- **Web browsers** can run the [online tool](https://prismimg.cn/tool.html) without installation. On iPhone, press and hold the result or use the share sheet to save it.

The download links above point to the current builds on the [official website](https://prismimg.cn/). The **Source code** archives on GitHub contain the public portions of the project.

## Explore the interface

Download and extract this repository, then open [ui/index.html](ui/index.html) in your browser. The preview lets you switch themes, modes, and settings without reading or processing any images.

- [ui](ui) contains the interface markup, styles, and icons. [preview.js](preview.js) provides interactive controls for the archived layouts.
- [native](native) contains Windows and Android code for window management, file handling, and updates. The image processing core is private, so this repository alone cannot build the full applications.
- The [changelog](CHANGELOG.md) follows the version numbers on the official website. Historical tags were assembled from saved builds and source files. Commit dates reflect when they were archived. Versions with processing changes may share the same interface.

## Feedback and credits

When [reporting an issue](https://github.com/yydsyf/Prism/issues/new/choose), include your PRISM version, operating system or browser, steps to reproduce the problem, and what you expected to happen. Please keep private images and personal information out of public reports.

Standard mode draws on [the image scrambling tool by Gascy and ctnBobong32](https://gascy37.github.io/grimenc/) for compatibility. The Saira typeface is distributed under the [SIL Open Font License](assets/Saira-OFL.txt).

PRISM’s interface was designed with [hhikr’s endfield-ui skill](https://github.com/hhikr/endfield-ui-skill), inspired by the visual style of *Arknights: Endfield*. The skill is licensed under [PolyForm Noncommercial 1.0.0](https://github.com/hhikr/endfield-ui-skill/blob/HEAD/LICENSE).
