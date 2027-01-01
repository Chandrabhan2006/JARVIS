using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer=System.Windows.Forms.Timer;
public partial class ConsoleForm:Form {
 [DllImport("user32")] static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 readonly Color cyan=Color.FromArgb(60,223,248),panel=Color.FromArgb(26,34,46);
 TextBox chat,input;
 Label status,metrics;
 ComboBox target;
 CheckBox teach,vision,cpu,lite,talk,wake,slow,watch;
 Button mic;
 Speech speech=new Speech(); Whisper whisper=new Whisper(); CancellationTokenSource transcribing;
 NotifyIcon tray;
 CancellationTokenSource job;
 bool listening,paused,esc;
 long last;
 int angle;
 T Add<T>(T c,int x,int y,int w,int h) where T:Control{
  c.SetBounds(x,y,w,h);Controls.Add(c);return c;
 }
 Button Btn(string name,int x,int y,int w,Action fn){
  var b=Add(new Button{Text=name,FlatStyle=FlatStyle.Flat,BackColor=panel,Cursor=Cursors.Hand},x,y,w,34);
  b.FlatAppearance.BorderSize=0;
  b.Click+=(s,e)=>{try{fn();}catch(Exception ex){Print(ex.Message);}};
  return b;
 }
 CheckBox Check(string name,int x,int y,int w){return Add(new CheckBox{Text=name},x,y,w,26);}
 TextBox Box(int y,int h){return Add(new TextBox{BackColor=panel,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Multiline=true,ScrollBars=ScrollBars.Vertical},22,y,556,h);}
 public ConsoleForm(){
  Text="JARVIS   /   Local desktop";Font=new Font("Segoe UI",10);
  BackColor=Color.FromArgb(10,15,23);ForeColor=Color.White;DoubleBuffered=true;
  ClientSize=new Size(600,652);AutoScroll=true;AutoScrollMinSize=new Size(588,644);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
  Add(new Label{Text="J A R V I S",Font=new Font("Segoe UI",19,FontStyle.Bold)},116,20,200,42);
  status=Add(new Label{ForeColor=cyan},119,64,400,24);
  metrics=Add(new Label{TextAlign=ContentAlignment.MiddleRight},300,24,276,30);
  target=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,DropDownWidth=720},22,110,438,32);
  target.Items.Add("Private  /  no window selected");target.SelectedIndex=0;
  Btn("Windows",468,106,110,RefreshList);
  teach=Check("Teach",22,150,80);vision=Check("Vision",111,150,85);cpu=Check("CPU",200,150,70);
  lite=Check("Lite",275,150,65);slow=Check("Slow",345,150,75);watch=Check("Watch pixels",430,150,148);
  chat=Box(188,218);chat.ReadOnly=true;chat.ForeColor=Color.FromArgb(192,218,235);
  Print("Ready locally. Try “note Study DBMS” or “create python project Lab1”.\r\nSelect a window for control. Vision and Watch read visible pixels, including overlapping windows. Double Esc stops.");
  input=Box(420,60);input.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter&&!e.Shift){e.SuppressKeyPress=true;Run();}};
  Btn("Run   ↵",22,494,115,Run).ForeColor=cyan;
  mic=Btn("Mic off",146,494,110,Mic);
  var pause=Btn("Pause",265,494,110,()=>paused=!paused);
  Btn("STOP   Esc × 2",384,494,194,Stop).ForeColor=Color.Salmon;
  wake=Check("Hey Jarvis",22,540,125);talk=Check("Speak",151,540,105);
  var pin=Check("Always on top",263,540,160);pin.CheckedChanged+=(s,e)=>TopMost=pin.Checked;
  Btn("Workspace",22,585,134,()=>Process.Start(Vault.Desk));
  Btn("Memory",164,585,126,()=>Editor(false));
  Btn("History",298,585,126,()=>Editor(true));
  Btn("Guide",432,585,146,()=>Process.Start("notepad.exe", "\""+Path.Combine(Application.StartupPath,"README.md")+"\""));
  var clock=new Timer{Interval=40};var meter=new Timer{Interval=1200};
  clock.Tick+=(s,e)=>{
   bool down=Desktop.GetAsyncKeyState(27)<0;
   if(down&&!esc){long now=DateTime.UtcNow.Ticks;if(now-last<6500000)Stop();last=now;}esc=down;
   if(!lite.Checked&&Visible&&SystemInformation.PowerStatus.PowerLineStatus!=PowerLineStatus.Offline){angle=(angle+(job==null?2:8))%360;Invalidate(new Rectangle(12,6,100,96));}
   pause.Text=paused?"Resume":"Pause";
   status.Text=(paused?"PAUSED":job==null?"LOCAL":"WORKING")+"    /    MIC "+(listening?"ON":"OFF")+"    /    "+(watch.Checked||vision.Checked?"PIXELS ENABLED":target.SelectedIndex>0?"UI TREE":"SCREEN OFF");
  };clock.Start();
  meter.Tick+=(s,e)=>{using(var proc=Process.GetCurrentProcess())metrics.Text=proc.WorkingSet64/1048576+" MB   /   "+SystemInformation.PowerStatus.PowerLineStatus+"   •   Ctrl Alt J";Watch();};meter.Start();
  Shown+=(s,e)=>{
   if(!RegisterHotKey(Handle,1,3,74))Print("Ctrl Alt J unavailable • use the tray or taskbar");
   try{tray=new NotifyIcon{Icon=SystemIcons.Application,Visible=true,Text="JARVIS"};tray.DoubleClick+=(o,z)=>Reveal();}catch{}
   input.Focus();
  };
  Resize+=(s,e)=>{if(WindowState==FormWindowState.Minimized&&tray!=null)Hide();};
  FormClosed+=(s,e)=>{Stop();if(tray!=null)tray.Dispose();};
 }
 void Reveal(){Show();WindowState=FormWindowState.Normal;Activate();input.Focus();}
 protected override void WndProc(ref Message m){if(m.Msg==0x312)Reveal();base.WndProc(ref m);}
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
  for(int i=0;i<4;i++)using(var p=new Pen(i%2==0?cyan:Color.DodgerBlue,2))g.DrawArc(p,22+7*i,14+7*i,80-14*i,80-14*i,angle*(i%2==0?1:-1)+i*70,258);
  for(int k=-4;k<=4;k++){int a=2+(int)(10*Math.Abs(Math.Sin(k+angle*.05)));g.DrawLine(Pens.White,62+3*k,54-a,62+3*k,54+a);}
 }
 void Print(string s){chat.AppendText(s+"\r\n\r\n");}
 void RefreshList(){watch.Checked=false;target.Items.Clear();target.Items.Add("Private  /  no window selected");foreach(var w in Window.List())target.Items.Add(w);target.SelectedIndex=0;}
 void Stop(){if(whisper.Active)whisper.Cancel();if(transcribing!=null)transcribing.Cancel();if(job!=null)job.Cancel();paused=false;watch.Checked=false;listening=false;mic.Text="Mic off";try{speech.Off();}catch{}}
 async void Mic(){
 try{
  if(transcribing!=null)return;
  if(whisper.Active){
   transcribing=new CancellationTokenSource(60000);
   mic.Text="Decoding";listening=false;
   try{input.Text=await whisper.Finish(transcribing.Token);Print("Local Whisper draft • review and press Run");}
   finally{transcribing.Dispose();transcribing=null;mic.Text="Mic off";}
   return;
  }
  if(!listening && whisper.Ready && !wake.Checked){
   whisper.Start();listening=true;mic.Text="Finish";Print("Whisper • up to 20 seconds. Press Finish.");return;
  }
  if(listening){Stop();return;}
  speech.Listen(wake.Checked,(text,final)=>BeginInvoke(new Action(()=>{
   if(!listening)return;
   input.Text=text;
   if(final){
    if(System.Text.RegularExpressions.Regex.IsMatch(text,@"(?i)^(hey )?(jarvis )?(stop|stop what you're doing|ruk jao)[.!]?$")){Stop();return;}
    if(!wake.Checked){speech.Off();listening=false;mic.Text="Mic off";}
    Print("Voice draft • review and press Run");
   }
  })));
  listening=true;mic.Text="Mic ON";}catch(Exception ex){Stop();Print(ex.Message);}
 }
 void Editor(bool history){
  var f=new Form{Text=history?"Action history":"Approved memory • alias = instruction, one per line",Size=new Size(590,400),StartPosition=FormStartPosition.CenterParent};
  string path=Path.Combine(Vault.Root,"history.log");
  var b=new TextBox{Dock=DockStyle.Fill,Multiline=true,ScrollBars=ScrollBars.Vertical,ReadOnly=history,Text=history?(File.Exists(path)?File.ReadAllText(path):""):Vault.Read()};
  f.Controls.Add(b);
  if(!history){
   foreach(string name in new[]{"Save","Export plain text","Clear","Use selected line"}){
    var btn=new Button{Dock=DockStyle.Bottom,Height=32,Text=name};f.Controls.Add(btn);
    btn.Click+=(s,e)=>{try{
     if(name=="Save"){Vault.Save(b.Text);f.Close();}
     if(name=="Export plain text")using(var dialog=new SaveFileDialog{Filter="Text|*.txt"})if(dialog.ShowDialog()==DialogResult.OK)File.WriteAllText(dialog.FileName,b.Text);
     if(name=="Clear")b.Clear();
     if(name=="Use selected line"){input.Text=b.Lines[b.GetLineFromCharIndex(b.SelectionStart)].Split('=').Last().Trim();f.Close();}
    }catch(Exception ex){MessageBox.Show(ex.Message);}};
   }
  }
  f.ShowDialog(this);
 }
}


