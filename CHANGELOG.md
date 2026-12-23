# 折光 PRISM · 更新记录

按官网统一后的编号整理。点击版本号查看当时的界面源码。

## [1.2.18](https://github.com/yydsyf/Prism/tree/v1.2.18/ui)　桌面小组件与操作优化

安卓版新增标准和双模式桌面小组件，可直接选图，随系统切换深浅主题。优化处理方向、示例和结果操作，未识别强度时默认使用 1.0。新增等高线动效。

## [1.2.17](https://github.com/yydsyf/Prism/tree/v1.2.17/ui)　按钮对齐

统一处理模式两侧的选区宽度，调整按钮图标与文字的对齐，优化「PNG 无损」的视觉居中。

## [1.2.16](https://github.com/yydsyf/Prism/tree/v1.2.16/ui)　手机网页版

改善 iOS 长按成品图后还原和删除按钮的触控响应。「选择图片」随明暗主题切换配色。

## [1.2.15](https://github.com/yydsyf/Prism/tree/v1.2.15/ui)　折光专属提示排版

提示分两行显示。切换混淆和解混淆时，输出格式保持在原位。

## [1.2.14](https://github.com/yydsyf/Prism/tree/v1.2.14/ui)　界面细节优化

修复 Windows 版切换主题时顶部三色条下方短暂出现的细线。修复在线工具和安卓版中，自动识别失败时提示文字被强度按钮遮挡的问题。

## [1.2.13](https://github.com/yydsyf/Prism/tree/v1.2.13/ui)　客户端更新提醒

启动后自动检查并下载新版，重启折光即可生效。点击顶部版本号可手动检查或关闭自动更新。安卓版发现新版时会提醒，点「下载新版」后由系统下载，完成后点开安装包确认更新。旧版用户请先手动下载一次。

## [1.2.12](https://github.com/yydsyf/Prism/tree/v1.2.12/ui)　按钮悬停反馈

鼠标移到按钮上时，底色轻微变亮或变暗。解混淆保留薄荷绿，混淆保留黄色。

## [1.2.11](https://github.com/yydsyf/Prism/tree/v1.2.11/ui)　无标记强度识别

标准模式载入没有强度标记的图片时，会根据画面自动识别四档强度；无法可靠识别时提示手动选择。折光专属 P7 模式不受影响。

## [1.2.10](https://github.com/yydsyf/Prism/tree/v1.2.10/ui)　试用示例

两种模式都换上了新的圣诞插画。标准模式可直接试还原，折光专属可从原图开始试混淆。

## [1.2.9](https://github.com/yydsyf/Prism/tree/v1.2.9/ui)　连续处理开关

开启连续处理后，开关随处理方向变色。解混淆显示亮绿，混淆显示黄色。

## [1.2.8](https://github.com/yydsyf/Prism/tree/v1.2.8/ui)　Windows 顶栏

修复窗口右上角绿色线条局部变细的问题，三段色条保持等高。

## [1.2.7](https://github.com/yydsyf/Prism/tree/v1.2.7/ui)　预览插画配色

切换处理方向时，插画中的圆点和底板色块随图层一起过渡。解混淆显示亮绿，混淆显示黄色。

## [1.2.6](https://github.com/yydsyf/Prism/tree/v1.2.6/ui)　方向配色与动效

强度和输出格式跟随处理方向变色。解混淆用亮绿，混淆用黄色。修复切换方向时图标方块跳动的问题。

## [1.2.5](https://github.com/yydsyf/Prism/tree/v1.2.5/ui)　处理方向提示

黄色代表混淆，薄荷绿代表解混淆。预览区始终显示处理方向，切换时图标随之分离或拼合。操作按钮改为「生成混淆图」和「还原为原图」。

## [1.2.4](https://github.com/yydsyf/Prism/tree/v1.2.4/ui)　折光专属动效

切换到折光专属时，标志轻轻浮现，三色色块依次向右展开。开启减少动态效果后直接显示完整标志。

## [1.2.3](https://github.com/yydsyf/Prism/tree/v1.2.3/ui)　折光专属界面

用折光标志和三色色块替换格式编号，简化图片分享与还原提示。

## [1.2.2](https://github.com/yydsyf/Prism/tree/v1.2.2/ui)　界面与保存体验

三端顶栏显示当前版本。手机浏览器切换主题时恢复过渡动画，iOS 可长按成品图保存，或通过系统分享菜单存入相册。

## [1.2.1](https://github.com/yydsyf/Prism/tree/v1.2.1/ui)　压缩后还原

折光专属升级至 P7，减少图片压缩或缩小后还原时的杂色和方块感。接收方请使用支持 P7 的版本。

## [1.2.0](https://github.com/yydsyf/Prism/tree/v1.2.0/ui)　折光专属加固

引入 P6，每次混淆随机选择图块排列参数，同一张原图也能生成不同的混淆图。旧图仍可识别和还原。

## [1.1.4](https://github.com/yydsyf/Prism/tree/v1.1.4/ui)　窗口与手机布局

Windows 窗口按钮并入顶栏，随主题切换。手机端优先显示处理和保存按钮。在线工具点左上角的折光标志即可返回首页。

## [1.1.3](https://github.com/yydsyf/Prism/tree/v1.1.3/ui)　双模式操作

整理为「标准模式」和「折光专属」，切换时分别保留处理结果。旧版专属图片可自动识别。

## [1.1.2](https://github.com/yydsyf/Prism/tree/v1.1.2/ui)　增强混淆

引入 P4，混合不同区域的颜色和细节，减少混淆图中可辨认的局部轮廓。

## [1.1.1](https://github.com/yydsyf/Prism/tree/v1.1.1/ui)　图片分享

引入 P3，在上下识别条中记录原图尺寸，方便识别经过转码或缩放的图片。

## [1.1.0](https://github.com/yydsyf/Prism/tree/v1.1.0/ui)　折光专属

新增折光自有的图像混淆算法，保留标准模式。早期 P1、P2 图片仍可在折光专属中还原。

## [1.0.2](https://github.com/yydsyf/Prism/tree/v1.0.2/ui)　预览与分享

优化拖入、双击和缩放过渡。Windows 支持拖出处理结果，安卓可调用系统分享。

## [1.0.1](https://github.com/yydsyf/Prism/tree/v1.0.1/ui)　主题记忆

切换深浅主题后，重新打开折光沿用上次的选择。

## [1.0.0](https://github.com/yydsyf/Prism/tree/v1.0.0/ui)　首次发布

提供标准模式的图片混淆与还原，支持在本机预览和保存处理结果。
