using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
public partial class ConsoleForm {
 string fingerprint="";
 int skip;
 void Watch(){
  var w=target.SelectedItem as Window;
  if(w==null||!watch.Checked||job!=null||paused||skip-->0)return;
  try{
   w.rect=w.Bounds();w.Capture();
   if(fingerprint==w.hash)skip=SystemInformation.PowerStatus.PowerLineStatus==PowerLineStatus.Offline?5:2;
   else {fingerprint=w.hash;metrics.Text="Screen changed   •   "+metrics.Text;}
   w.image="";
  }catch{watch.Checked=false;}
 }
 async Task Gate(CancellationToken t){
  t.ThrowIfCancellationRequested();while(paused)await Task.Delay(100,t);
 }
 async void Run(){
  if(listening){Print("Turn off the microphone before running a draft.");return;}if(job!=null){Print("Stop current task before replacing it.");return;}
  string goal=input.Text.Trim();if(goal.Length==0)return;
  job=new CancellationTokenSource();var t=job.Token;
  var selected=target.SelectedItem as Window;
  bool pixels=vision.Checked,guide=teach.Checked;
  target.Enabled=teach.Enabled=vision.Enabled=false;
  try{
   Print("YOU    "+goal);
   foreach(var line in Vault.Read().Split('\n')){
    var pair=line.Split(new[]{'='},2);
    if(pair.Length==2&&pair[0].Trim().Equals(goal,StringComparison.OrdinalIgnoreCase)){goal=pair[1].Trim();Print("Workflow • "+goal);break;}
   }
   var plan=Planner.Parse(goal);
   if(plan!=null)foreach(var step in plan)step.Validate();
   if(plan!=null&&plan.Length==0){Stop();return;}
   string history="",previous="";
   for(int i=0;i<(plan==null?6:plan.Length);i++){
    await Gate(t);
    Window w=null;
    if(selected!=null&&(plan==null||plan[i].Desktop||plan[i].op=="describe")){
     var read=Task.Run(()=>selected.Observe(pixels),t);
     if(await Task.WhenAny(read,Task.Delay(7000,t))!=read)throw new Exception("Window not responding");
     w=await read;
     if(pixels && ((plan!=null&&plan[i].op=="describe")||w.items.Count<4)){
      try{w.labels+="\nOCR "+await Ocr.Read(w.image);}catch(Exception ex){Print("OCR unavailable • "+ex.Message);}
     }
    }
    Step a=plan==null?await Brain.Next(goal,w,history,pixels,cpu.Checked,t):plan[i];
    a.Validate();await Gate(t);
    if(a.op=="say"){Print("Model • "+a.arg);if(talk.Checked)speech.Say(a.arg);return;}
    if(a.op=="describe"){Print(w==null?"Select a window first":w.title+w.labels);return;}
    if(a.ToString()==previous)throw new Exception("Repeated action blocked");
    previous=a.ToString();string result="";
    if(a.Desktop&&w==null)throw new Exception("Choose Windows, then select a target.");
    string preview=a.ToString();
    if(a.Desktop){
     if(plan==null&&a.id==0&&!pixels&&"click move double right drag".Split().Contains(a.op))throw new Exception("No visual evidence");
     preview+="\n"+w.title;
     if(a.id>0)preview+="\n"+w.labels.Split('\n')[a.id];
     new Halo(w.Target(a),a.op).Show();
    }
    if(guide){Print("Guide • "+preview);return;}
    if(a.op=="organize")preview+="\nMove supported files in "+Files.Downloads+" into Jarvis-extension folders.";
    if(a.op=="search")preview+="\nSend query to Google in the default browser.";
    if(a.op=="undo")preview+="\nMay delete the last unchanged file created here.";
    if(plan==null||a.Desktop||a.op=="organize"||a.op=="undo"||a.op=="search"){
     if(MessageBox.Show(this,preview+"\n\nAllow this one action?","JARVIS • Verify target",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)throw new OperationCanceledException();
    }
    await Gate(t);
    Vault.Log(a.op,"start");
    if(a.Desktop){
     if(!Window.SetForegroundWindow(w.h))throw new Exception("Cannot activate target");
     uint stamp=Desktop.Stamp();
     await Task.Delay(slow.Checked?1300:420,t);
     var fresh=await Task.Run(()=>selected.Observe(pixels),t);
     await Gate(t);
     if((pixels&&a.id==0&&a.op!="key"&&a.op!="type"&&fresh.hash!=w.hash)||stamp!=Desktop.Stamp()||fresh.rect!=w.rect||(a.id>0&&(fresh.labels!=w.labels.Split(new[]{"\nOCR "},StringSplitOptions.None)[0]||fresh.Target(a)!=w.Target(a))))throw new Exception("Input or window changed. Review again.");
     Desktop.Apply(fresh,a,t);
     await Task.Delay(450,t);
     var after=await Task.Run(()=>selected.Observe(pixels),t);
     if(a.op!="move"&&a.op!="type"&&after.labels==fresh.labels&&after.hash==w.hash)throw new Exception("No observable change. Check the window before retrying.");
     result="Observed • "+a.op;
    }else result=await Task.Run(()=>Files.Run(a,t),t);
    Vault.Log(a.op,"returned");Print(result);history+=a+" -> "+result+"\n";
    if(talk.Checked)speech.Say(a.op+" returned");
    if(plan==null&&(a.op=="open"||a.op=="search"||a.op=="project")){Print("Select the new window before continuing.");return;}
   }
   if(plan==null)Print("Six-step limit reached");
  }catch(OperationCanceledException){Print("Stopped");}
  catch(HttpRequestException){Print("No local Ollama connection • see Setup-AI.cmd");}
  catch(Exception ex){Print("Stopped • "+ex.Message);try{Vault.Log("task","stopped");}catch{}}
  finally{job.Dispose();job=null;target.Enabled=teach.Enabled=vision.Enabled=true;}
 }
 [STAThread] public static int Main(string[] args){
  try{
   Window.SetProcessDpiAwarenessContext(new IntPtr(-4));
   Application.EnableVisualStyles();
   if(args.Contains("--desktop-test"))return DesktopSuite.Run(); if(args.Contains("--test"))return Bench.Run();
   Vault.Init();
   var form=new ConsoleForm();
   if(args.Contains("--smoke"))form.Shown+=(s,e)=>{form.input.Text="note JARVIS startup verification";form.Run();
    var timer=new System.Windows.Forms.Timer{Interval=1500};timer.Tick+=(o,z)=>{if(form.job==null){System.IO.File.WriteAllText("smoke.log",form.chat.Text);form.Close();}};timer.Start();};
   Application.Run(form);return 0;
  }catch(Exception e){System.IO.File.WriteAllText("startup-error.log",e.ToString());return 1;}
 }
}




