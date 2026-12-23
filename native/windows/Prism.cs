using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly: AssemblyTitle("折光")]
[assembly: AssemblyProduct("PRISM 折光")]
// Assembly version is generated from the release manifest by build.cjs.

static class Prism {
    public static readonly string Home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PrismImage");
    public static string TestDir;
    public static byte[] Resource(string key) {
        using (var source = Assembly.GetExecutingAssembly().GetManifestResourceStream(key))
        using (var memory = new MemoryStream()) {
            source.CopyTo(memory);
            return memory.ToArray();
        }
    }
    public static void Error(Exception e) {
        Environment.ExitCode = 1;
        if (TestDir != null) File.WriteAllText(Path.Combine(TestDir,"error.txt"),e.ToString());
        else MessageBox.Show("启动失败，请确认已安装 Microsoft Edge WebView2 运行时。也可以直接打开折光.html。\n\n"+e.Message,"折光");
    }
    [STAThread]
    static void Main(string[] args) {
        try {
            if(args.Length==1 && args[0]=="--self-test") {
                TestDir=Path.Combine(Home, "Test-"+Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(TestDir);
            }
            // Assembly.Load(byte[]) does not unify repeated resolution requests.
            // Both the host and WinForms must use the exact same Core types.
            var coreDll = new Lazy<Assembly>(() => Assembly.Load(Resource("Microsoft.Web.WebView2.Core")));
            var formsDll = new Lazy<Assembly>(() => Assembly.Load(Resource("Microsoft.Web.WebView2.WinForms")));
            AppDomain.CurrentDomain.AssemblyResolve += (o,e) => {
                string name=new AssemblyName(e.Name).Name;
                if(name=="Microsoft.Web.WebView2.Core")return coreDll.Value;
                if(name=="Microsoft.Web.WebView2.WinForms")return formsDll.Value;
                return null;
            };
            string folder=Path.Combine(Home,"Loader-1.0.3351.48");
            Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,"WebView2Loader.dll");
            byte[] data=Resource("Loader");
            if(!File.Exists(path) || !File.ReadAllBytes(path).SequenceEqual(data))
                File.WriteAllBytes(path,data);
            if(TestDir!=null)Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Studio(folder));
        }catch(Exception e){ Error(e); }
    }
}

sealed partial class Studio : Form {
    WebView2 view;
    Panel startupCover;
    readonly string initialTheme;
    void RevealPage(){
        if(startupCover==null)return;
        startupCover.Dispose();
        startupCover=null;
        if(windowReady&&startedChecks)DesktopInstall.Ready();
        view.Focus();
    }
    bool testing = Prism.TestDir!=null;
    bool started;
    bool windowReady, wasMaximized;
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr hwnd);
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr wp,IntPtr lp);
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    // Retain WS_THICKFRAME, system menu, snap and monitor work areas.
    // Let Windows calculate the resize borders, dropping only the caption.
    protected override void WndProc(ref Message m) {
        const int WM_NCCALCSIZE=0x83, WM_NCHITTEST=0x84;
        if(m.Msg==WM_NCCALCSIZE && m.WParam!=IntPtr.Zero){
            int left=Marshal.ReadInt32(m.LParam),top=Marshal.ReadInt32(m.LParam,4);
            base.WndProc(ref m);
            int frame=Marshal.ReadInt32(m.LParam)-left;
            Marshal.WriteInt32(m.LParam,4,top+(IsZoomed(m.HWnd)?frame:0));
            m.Result=IntPtr.Zero;
            return;
        }
        base.WndProc(ref m);
        if(m.Msg==WM_NCHITTEST && m.Result==(IntPtr)1 && !IsZoomed(m.HWnd)){
            var p=PointToClient(new Point(unchecked((int)m.LParam.ToInt64())));
            if(p.Y>=0 && p.Y<Padding.Top)
                m.Result=(IntPtr)(p.X<10?13:p.X>=ClientSize.Width-10?14:12);
        }
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        // Leave the DWM edge alone. End exactly at the WebView, with no
        // native theme-colored row ahead of the animated HTML header.
        int w=ClientSize.Width,h=Padding.Top-1;
        using(var edge=new SolidBrush(BackColor.R<128?Color.FromArgb(22,22,22):Color.White))
            e.Graphics.FillRectangle(edge,0,0,w,Padding.Top);
        e.Graphics.FillRectangle(Brushes.Magenta,0,1,w/3,h);
        using(var y=new SolidBrush(Color.FromArgb(255,250,0)))
            e.Graphics.FillRectangle(y,w/3,1,w/3,h);
        using(var g=new SolidBrush(Color.FromArgb(0,255,162)))
            e.Graphics.FillRectangle(g,2*(w/3),1,w-2*(w/3),h);
    }
    protected override void OnResize(EventArgs e){
        base.OnResize(e);
        if(!IsHandleCreated || WindowState==FormWindowState.Minimized)return;
        Invalidate(new Rectangle(0,0,ClientSize.Width,Padding.Top));
        if(windowReady && wasMaximized!=IsZoomed(Handle))SyncWindow();
    }
    void SyncWindow(){
        wasMaximized=IsZoomed(Handle);
        view.CoreWebView2.PostWebMessageAsString(wasMaximized?"maximized":"normal");
    }
    void FrameTheme(bool dark){
        int flag=dark?1:0;
        DwmSetWindowAttribute(Handle,20,ref flag,4);
        BackColor=dark?Color.FromArgb(21,21,21):Color.FromArgb(237,237,234);
        view.DefaultBackgroundColor=BackColor;
    }
    readonly string themePath=Path.Combine(Prism.TestDir ?? Prism.Home, "theme.txt");
    readonly string dragRoot=Path.Combine(Prism.TestDir ?? Prism.Home, "DragCache");
    FileStream dragStream;
    string dragPath;
    long dragSize;
    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int key);
    string ReadTheme() {
        try {
            if(File.Exists(themePath) && File.ReadAllText(themePath)=="dark")return "dark";
        } catch(IOException){} catch(UnauthorizedAccessException){}
        return "light";
    }
    void PageMessage(object sender, CoreWebView2WebMessageReceivedEventArgs e) {
        if(e.Source!="https://prism.invalid/index.html")return;
        string message=e.TryGetWebMessageAsString();
        if(message!=null&&message.StartsWith("update:",StringComparison.Ordinal)){UpdateMessage(message);return;}
        switch(message){
            case "paintReady":RevealPage();return;
            case "winReady":windowReady=true;SyncWindow();return;
            case "winMin":WindowState=FormWindowState.Minimized;return;
            case "winMax":WindowState=IsZoomed(Handle)?FormWindowState.Normal:FormWindowState.Maximized;return;
            case "winClose":BeginInvoke((Action)Close);return;
            case "winDrag":
                if((Control.MouseButtons & MouseButtons.Left)!=0){
                    ReleaseCapture();SendMessage(Handle,0xa1,(IntPtr)2,IntPtr.Zero);
                }
                return;
        }
        if(message.StartsWith("drag:",StringComparison.Ordinal)){
            DragMessage(message.Substring(5));return;
        }
        string value=e.WebMessageAsJson;
        if(value!="\"light\"" && value!="\"dark\"")return;
        FrameTheme(message=="dark");
        try {
            File.WriteAllText(themePath,value=="\"dark\""?"dark":"light");
        } catch(Exception) {
            view.CoreWebView2.ExecuteScriptAsync("notify('主题已切换，但无法保存偏好')");
        }
    }
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int value,int size);
    public Studio(string loader) {
        CoreWebView2Environment.SetLoaderDllFolderPath(loader);
        Text="PRISM   /   折光    图片混淆工具";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        initialTheme=ReadTheme();
        BackColor=initialTheme=="dark"?Color.FromArgb(21,21,21):Color.FromArgb(237,237,234);
        Padding=new Padding(0,4,0,0);
        StartPosition=FormStartPosition.CenterScreen;
        AutoScaleMode=AutoScaleMode.None;
        var bounds=Screen.PrimaryScreen.WorkingArea;
        float scale;
        using(var g=Graphics.FromHwnd(IntPtr.Zero)) scale=g.DpiX/96;
        MinimumSize=new Size(Math.Min(bounds.Width,(int)(850*scale)),Math.Min(bounds.Height,(int)(642*scale)));
        ClientSize=new Size(Math.Min((int)(1220*scale),bounds.Width-32),Math.Min((int)(792*scale),bounds.Height-(int)(75*scale)));
        if(testing){Opacity=0; ShowInTaskbar=false;}
        // Match the host even before the browser controller is available.
        Environment.SetEnvironmentVariable("WEBVIEW2_DEFAULT_BACKGROUND_COLOR",BackColor.ToArgb().ToString("X8"),EnvironmentVariableTarget.Process);
        view=new WebView2{Dock=DockStyle.Fill,BackColor=BackColor,DefaultBackgroundColor=BackColor};
        Controls.Add(view);
        startupCover=new Panel{Dock=DockStyle.Fill,BackColor=BackColor,TabStop=false};
        Controls.Add(startupCover);
        startupCover.BringToFront();
        Shown+=Initialize;
        FormClosing+=(o,e)=>{if(installing)e.Cancel=true;};
        FormClosed+=(o,e)=>{CancelTransfer();if(updateStop!=null)updateStop.Cancel();};
        Task.Run((Action)PurgeOldDrags);
    }
    async void Initialize(object sender, EventArgs args) {
        try {
            FrameTheme(initialTheme=="dark");
            string profile=Path.Combine(Prism.Home, "WebView2");
            var env=await CoreWebView2Environment.CreateAsync(null,profile);
            await view.EnsureCoreWebView2Async(env);
            var core=view.CoreWebView2;
            try{
                core.Profile.PreferredColorScheme=initialTheme=="dark"?CoreWebView2PreferredColorScheme.Dark:CoreWebView2PreferredColorScheme.Light;
            }catch(NotImplementedException){}
            var settings=core.Settings;
            settings.IsStatusBarEnabled=false;
            settings.AreDefaultContextMenusEnabled=false;
            settings.IsZoomControlEnabled=false;
            settings.AreBrowserAcceleratorKeysEnabled=false;
            settings.AreDevToolsEnabled=false;
            settings.AreHostObjectsAllowed=false;
            settings.IsWebMessageEnabled=true;
            bool nativeDrag=true;
            try{settings.IsNonClientRegionSupportEnabled=true;}
            catch(NotImplementedException){nativeDrag=false;}
            core.WebMessageReceived+=PageMessage;
            core.NewWindowRequested+=(o,e)=>e.Handled=true;
            core.NavigationStarting+=(o,e)=>{if(started)e.Cancel=true; started=true;};
            core.DownloadStarting+=Save;
            core.NavigationCompleted+=async (o,e)=>{
                if(!e.IsSuccess || !testing)return;
                try{await RunTest(core);}
                catch(Exception ex){Prism.Error(ex);Close();}
            };
            string page=Encoding.UTF8.GetString(Prism.Resource("Page"));
            page=page.Replace("</body>",Encoding.UTF8.GetString(Prism.Resource("Updates"))+"</body>");
            page=page.Replace("<body>", "<body>"+Encoding.UTF8.GetString(Prism.Resource("Launch")));
            page=page.Replace("<html lang=", "<html "+(nativeDrag?"":"data-fallback-drag ")+"data-desktop-theme=\""+initialTheme+"\" lang=");
            // Web Crypto requires a secure origin. Serve the embedded page in memory only.
            const string home="https://prism.invalid/index.html";
            var document=Encoding.UTF8.GetBytes(page);
            core.AddWebResourceRequestedFilter("https://prism.invalid/*",CoreWebView2WebResourceContext.All);
            core.WebResourceRequested+=(o,e)=>{
                bool main=e.Request.Uri==home;
                e.Response=env.CreateWebResourceResponse(main?new MemoryStream(document,false):null,
                    main?200:404,main?"OK":"Not Found","Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store");
            };
            core.Navigate(home);
            // A minimized or occluded WebView may throttle animation frames.
            await Task.Delay(1800);
            if(!IsDisposed && !Disposing && startupCover!=null)RevealPage();
        }catch(Exception ex){Prism.Error(ex);Close();}
    }
    void PurgeOldDrags() {
        // Some chat clients read CF_HDROP paths only when the user sends the message.
        try {
            if(!Directory.Exists(dragRoot))return;
            foreach(string dir in Directory.EnumerateDirectories(dragRoot)){
                Guid id;
                if(!Guid.TryParseExact(Path.GetFileName(dir),"N",out id))continue;
                if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)continue;
                if(Directory.GetLastWriteTimeUtc(dir)>DateTime.UtcNow.AddDays(-1))continue;
                try{
                    foreach(string path in Directory.EnumerateFiles(dir)){
                        var name=Path.GetFileName(path);
                        if((name.StartsWith("encrypted_")||name.StartsWith("decrypted_")) &&
                            (name.EndsWith(".png")||name.EndsWith(".jpg")))File.Delete(path);
                    }
                    Directory.Delete(dir,false);
                }catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void CancelTransfer() {
        try{if(dragStream!=null)dragStream.Dispose();}catch(IOException){}
        dragStream=null;
        if(dragPath==null)return;
        try{File.Delete(dragPath);Directory.Delete(Path.GetDirectoryName(dragPath),false);}
        catch(IOException){}catch(UnauthorizedAccessException){}
        dragPath=null;
    }
    void DragMessage(string payload) {
        try{
            if(payload.StartsWith("start:")){
                CancelTransfer();
                var parts=payload.Split(new[]{':'},3);
                if(parts.Length!=3||!long.TryParse(parts[1],out dragSize)||dragSize<=0)throw new InvalidDataException();
                string name=parts[2];
                if(!(name.StartsWith("encrypted_")||name.StartsWith("decrypted_")) ||
                    !(name.EndsWith(".png")||name.EndsWith(".jpg")) ||
                    name.IndexOfAny(Path.GetInvalidFileNameChars())>=0)throw new InvalidDataException();
                var dir=Path.Combine(dragRoot,Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(dir);
                dragPath=Path.Combine(dir,name);
                dragStream=new FileStream(dragPath,FileMode.CreateNew,FileAccess.Write,FileShare.None,65536);
            }else if(dragStream!=null && payload.StartsWith("bytes:")){
                var bytes=Convert.FromBase64String(payload.Substring(6));
                if(dragStream.Length+bytes.Length>dragSize)throw new InvalidDataException();
                dragStream.Write(bytes,0,bytes.Length);
            }else if(dragStream!=null && payload=="end"){
                if(dragStream.Length!=dragSize)throw new InvalidDataException();
                dragStream.Dispose();dragStream=null;
                string ready=dragPath;dragPath=null;
                BeginInvoke((Action)(()=>FinishDrag(ready)));
            }else if(payload=="cancel")CancelTransfer();
        }catch(Exception ex){
            CancelTransfer();
            view.CoreWebView2.ExecuteScriptAsync("setExporting(false);report('无法准备拖出文件，请检查磁盘空间')");
            if(testing)Prism.Error(ex);
        }
    }
    void FinishDrag(string path) {
        bool keep=false;
        string feedback="";
        try{
            if(!File.Exists(path))throw new IOException("Missing export");
            var files=new System.Collections.Specialized.StringCollection();
            files.Add(path);
            var data=new DataObject();
            data.SetFileDropList(files);
            if(testing){
                // Exercise the shell file payload without opening any external app.
                string received=((string[])data.GetData(DataFormats.FileDrop))[0];
                string output=Path.Combine(Prism.TestDir,"dragged"+Path.GetExtension(received));
                File.Copy(received,output,true);
                verifiedDrags++;
            }else if((GetAsyncKeyState(SystemInformation.MouseButtonsSwapped?2:1)&0x8000)!=0){
                view.AllowExternalDrop=false;
                keep=DoDragDrop(data,DragDropEffects.Copy)!=DragDropEffects.None;
            }else feedback="notify('请按住鼠标，拖到目标窗口后再松开')";
        }catch(Exception ex){
            if(testing)Prism.Error(ex);
            feedback="report('无法拖出图片，请尝试保存图片')";
        }finally{
            if(!IsDisposed && !Disposing){
                view.AllowExternalDrop=true;
                view.CoreWebView2.ExecuteScriptAsync("setExporting(false);"+feedback);
            }
            if(!keep){
                try{File.Delete(path);Directory.Delete(Path.GetDirectoryName(path),false);}
                catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
    }
    void Save(object sender,CoreWebView2DownloadStartingEventArgs e) {
        var wait=e.GetDeferral();
        e.Handled=true;
        BeginInvoke((Action)delegate{
            try{
                string name=Path.GetFileName(e.ResultFilePath);
                bool png=name.EndsWith(".png",StringComparison.OrdinalIgnoreCase);
                if(testing)e.ResultFilePath=Path.Combine(Prism.TestDir,name);
                else {
                    using(var dialog=new SaveFileDialog()){
                        dialog.FileName=name;
                        dialog.Filter=png?"PNG 图片|*.png":"JPG 图片|*.jpg";
                        dialog.DefaultExt=png?"png":"jpg";
                        dialog.Title="保存图片";
                        dialog.OverwritePrompt=true;
                        dialog.RestoreDirectory=true;
                        if(dialog.ShowDialog(this)!=DialogResult.OK){e.Cancel=true;return;}
                        e.ResultFilePath=dialog.FileName;
                    }
                }
                var op=e.DownloadOperation;
                op.StateChanged+=(o,args)=>{
                    if(IsDisposed||Disposing)return;
                    if(op.State==CoreWebView2DownloadState.Completed){
                        view.CoreWebView2.ExecuteScriptAsync("notify('已保存图片')");
                        if(testing)BeginInvoke((Action)Close);
                    }else if(op.State==CoreWebView2DownloadState.Interrupted){
                        view.CoreWebView2.ExecuteScriptAsync("setExporting(false);report('保存未完成，请检查目标文件夹和磁盘空间')");
                    }
                };
            }catch(Exception ex){
                e.Cancel=true;
                view.CoreWebView2.ExecuteScriptAsync("setExporting(false)");
                if(testing)Prism.Error(ex);
                else MessageBox.Show(this,ex.Message,"保存未完成");
            }finally{wait.Complete();}
        });
    }
    int verifiedDrags;
    async Task TestDrag(CoreWebView2 core,string target) {
        // Drive only the embedded preview. Never move the user's system cursor.
        string raw=await core.ExecuteScriptAsync("(()=>{const r=document.querySelector('"+target+"').getBoundingClientRect();return [Math.round(r.left+r.width/2),Math.round(r.top+r.height/2)]})()");
        string[] xy=raw.Trim('[',']').Split(',');
        int x=int.Parse(xy[0]),y=int.Parse(xy[1]),before=verifiedDrags;
        foreach(string kind in new[]{"mousePressed","mouseMoved","mouseReleased"}){
            bool down=kind=="mousePressed";
            string args="{\"type\":\""+kind+"\",\"x\":"+(down?x:x+12)+",\"y\":"+y+",\"button\":\"left\",\"buttons\":"+(kind=="mouseReleased"?0:1)+",\"clickCount\":1}";
            await core.CallDevToolsProtocolMethodAsync("Input.dispatchMouseEvent",args);
            await Task.Delay(70);
        }
        for(int i=0;i<40 && verifiedDrags==before;i++)await Task.Delay(50);
        if(verifiedDrags==before)throw new Exception("Drag did not start: "+target);
    }
    async Task RunTest(CoreWebView2 core) {
        await Task.Delay(910);
        using(var file=File.Create(Path.Combine(Prism.TestDir,"launch.png")))
            await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,file);
        await Task.Delay(1050);
        if(await core.ExecuteScriptAsync("!!document.getElementById('launch')")!="false")
            throw new Exception("Launch overlay did not clear");
        if(startupCover!=null)throw new Exception("First paint not received");
        if(!windowReady)throw new Exception("Window controls not ready");
        if(!startedChecks)throw new Exception("Update bridge not ready");
        if(await core.ExecuteScriptAsync("document.querySelector('.app-version').click();updateBox.open && updateEnabled.checked==="+(DesktopUpdate.Enabled?"true":"false"))!="true")throw new Exception("Update dialog failed");
        await Task.Delay(380);
        using(var file=File.Create(Path.Combine(Prism.TestDir,"update.png")))await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,file);
        await core.ExecuteScriptAsync("updateLater.click()");
        foreach(string action in new[]{"winMax","winMax","winMin","theme","theme"}){
            var prev=WindowState;
            await core.ExecuteScriptAsync("document.getElementById('"+action+"').click()");
            await Task.Delay(440);
            if(action=="winMin"){
                if(WindowState!=FormWindowState.Minimized)throw new Exception("Minimize failed");
                WindowState=FormWindowState.Normal;
                await Task.Delay(250);
            }else if(action=="winMax"){
                if(WindowState==prev || await core.ExecuteScriptAsync("document.documentElement.classList.contains('maximized')")!=(IsZoomed(Handle)?"true":"false"))
                    throw new Exception("Window state mismatch");
            }else{
                string mode=ReadTheme();
                string bg=await core.ExecuteScriptAsync("getComputedStyle(document.querySelector('header')).backgroundColor");
                if(bg!=(mode=="dark"?"\"rgb(22, 22, 22)\"":"\"rgb(255, 255, 255)\""))throw new Exception("Header color: "+bg);
                using(var file=File.Create(Path.Combine(Prism.TestDir,mode+".png")))
                    await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,file);
            }
        }
        using(var dest=File.Create(Path.Combine(Prism.TestDir,"window.png")))
            await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,dest);
        foreach(string id in new[]{"social","encode","sample","run","dragOut","decode","run","dragOut","clear",
            "standard","sample","run","dragOut","save"}) {
            if(id=="dragOut"){
                await Task.Delay(280);
                await TestDrag(core,"#dragOut");
                await TestDrag(core,"#surface img");
                string name=await core.ExecuteScriptAsync("algorithm!=='standard' ? 'p7-'+(current.mode==='encode'?1:2) : ''");
                if(name!="\"\"")
                    File.Copy(Path.Combine(Prism.TestDir,"dragged.png"),Path.Combine(Prism.TestDir,name.Trim('"')+".png"));
            }else{
                await core.ExecuteScriptAsync("document.getElementById('"+id+"').click()");

            }
            for(int n=0;n<120;n++){
                await Task.Delay(100);
                if(IsDisposed || Disposing)return;
                if(id!="save" && await core.ExecuteScriptAsync("!busy && !exportingFile && !errors.length && !$('passwordBox').open")== "true")break;
                if(n==119) throw new Exception(id+" timeout: "+await core.ExecuteScriptAsync("document.body.innerText+' '+window.errors+' '+document.getElementById('messages').innerText"));
            }
        }
    }
}
