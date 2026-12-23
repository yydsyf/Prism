# <img src="assets/mark.svg" width="32" alt=""> 折光 PRISM

**简体中文** · [English](README.en.md)

在本机打乱图片，或将混淆图还原。支持 Windows、Android 和手机浏览器，处理图片无需上传。

**[在线使用](https://prismimg.cn/tool.html)　·　[Windows 下载](https://prismimg.cn/download/prism.exe)　·　[Android 下载](https://prismimg.cn/download/prism.apk)　·　[观看演示](https://www.bilibili.com/video/BV1kCUxzUEPD)**

![折光深色界面，左侧预览，右侧选择处理方向和强度](assets/preview.png)

## 从一张图片开始

1. 选好处理方向。**黄色「混淆」**用于生成混淆图，**薄荷绿「解混淆」**用于还原别人发来的图片。
2. 选择与发送方相同的模式，载入图片。如果只想体验，可以点「试用示例原图」或「试用混淆示例」。
3. 检查结果并保存。需要可靠保留原始像素时，请另外保存原图。

| 模式 | 适用场景 | 分享时注意 |
| --- | --- | --- |
| 标准模式 | 传输原文件，兼容部分其他工具 | 推荐以文件形式发送 PNG。自动识别不到强度时默认使用 1.0。还原效果不对时，请向发送者确认强度和处理次数。 |
| 折光专属 | 分享到可能重新压缩图片的平台 | 保留上下识别条。压缩、缩放可能损失细节，裁剪可能导致无法还原。 |

图像混淆不能代替安全加密。请勿用它保护机密文件。

## Android 桌面小组件 · v1.2.18

长按桌面，在小组件列表中找到「折光」。小号组件提供标准模式，宽版还可选择折光专属。点「混淆」或「解混淆」就能直接选图。组件跟随系统切换浅色和深色，以下为模拟器截图。

<img src="assets/satin-light.png" width="42%" alt="PRISM · light"> <img src="assets/satin-dark.png" width="42%" alt="PRISM · dark">

## 选择平台

- **Windows 10 / 11 x64**　需要 Edge WebView2。点击顶部版本号可检查更新。新版下载好后可以选择稍后重启。
- **Android 8.0 及以上**　发现新版时会提示。点击「下载新版」后由系统下载，在下载记录中打开 APK 确认安装。
- **浏览器**　打开[在线工具](https://prismimg.cn/tool.html)即可使用。iPhone 上可以长按处理结果，或使用系统分享菜单保存。

上面的下载链接指向[折光官网](https://prismimg.cn/)当前提供的安装包。GitHub 各版本的 Source code 压缩包供查看公开代码使用。

## 查看源码

下载本仓库并解压，直接打开 [ui/index.html](ui/index.html)。可以切换主题、模式和选项。预览不读取图片，也不执行混淆与还原。

- [ui](ui) 收录主界面 HTML、样式和图标代码。[preview.js](preview.js) 为本次归档编写，方便在浏览器里预览历史界面。
- [native](native) 收录 Windows 和 Android 客户端的窗口、文件交互及更新相关代码。仓库不含图像处理核心，也不能单独编译完整客户端。
- [版本记录](CHANGELOG.md) 按官网统一后的编号排列。历史标签由留存的构建与源码整理，提交日期为归档日期。部分版本只调整了处理逻辑，公开的界面代码可能相同。

## 反馈与致谢

[提交问题](https://github.com/yydsyf/Prism/issues/new/choose)时，请附上版本、系统、操作步骤和期望结果。请勿公开上传私人图片或个人信息。

标准模式兼容性参考 [Gascy、ctnBobong32 的图片混淆工具](https://gascy37.github.io/grimenc/)。Saira 字体按 [SIL Open Font License](assets/Saira-OFL.txt) 分发。

折光的界面设计使用了 [hhikr 的「终末地风味 UI」设计技能（endfield-ui）](https://github.com/hhikr/endfield-ui-skill)，视觉灵感来自《明日方舟：终末地》。该技能采用 [PolyForm Noncommercial 1.0.0 许可](https://github.com/hhikr/endfield-ui-skill/blob/HEAD/LICENSE)。
