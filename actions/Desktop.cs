using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Forms;
using System.Threading;
public static class Desktop {
 [DllImport("user32")] static extern void mouse_event(int flags,int x,int y,int data,UIntPtr extra);
 [DllImport("user32")] public static extern short GetAsyncKeyState(int key);
 [DllImport("user32")] static extern bool GetLastInputInfo(ref Last last);
 struct Last {public int size;public uint time;}
 public static uint Stamp(){Last l=new Last{size=8};if(!GetLastInputInfo(ref l))throw new Exception("Input guard unavailable");return l.time;}
 public static void Apply(Window w,Step a,CancellationToken t){
  a.Validate();t.ThrowIfCancellationRequested();
  if(!a.Desktop||Window.GetForegroundWindow()!=w.h||w.Bounds()!=w.rect||Control.ModifierKeys!=Keys.None||Control.MouseButtons!=MouseButtons.None)throw new Exception("Focus changed or input busy");
  if(a.op=="type"||a.op=="key"){
   var el=AutomationElement.FocusedElement;
   if(el==null||el.Current.ProcessId!=w.pid||el.Current.IsPassword)throw new Exception("Unsafe focus");
   if(a.op=="type"){
    object pat;
    if(!w.title.ToLowerInvariant().StartsWith("notepad ")||!el.TryGetCurrentPattern(ValuePattern.Pattern,out pat))throw new Exception("Typing limited to blank Notepad ValuePattern fields");
    var v=(ValuePattern)pat;
    if(v.Current.Value!=""||v.Current.IsReadOnly)throw new Exception("Use an empty document");
    t.ThrowIfCancellationRequested();v.SetValue(a.arg);
    if(v.Current.Value!=a.arg)throw new Exception("Text unverified");
   }else SendKeys.SendWait(a.arg=="ctrl f"?"^f":"{"+a.arg.ToUpperInvariant()+"}");
   return;
  }
  Point p=w.Target(a);
  if(!w.Owns(p))throw new Exception("Target covered");
  if(a.op=="click" && a.id>0 && w.InvokeButton(a.id))return;Cursor.Position=p;
  if(a.op=="move")return;
  if(a.op=="scroll"){mouse_event(2048,0,0,a.arg=="up"?360:-360,UIntPtr.Zero);return;}
  for(int k=0;k<(a.op=="double"?2:1);k++){
   t.ThrowIfCancellationRequested();
   if(!w.Owns(p)||Cursor.Position!=p||Window.GetForegroundWindow()!=w.h)throw new Exception("Pointer changed");
   bool right=a.op=="right";
   mouse_event(right?8:2,0,0,0,UIntPtr.Zero);
   try{
    if(a.op=="drag"){
     Point dest=w.Target(a,true);
     for(int i=1;i<=20;i++){
      t.ThrowIfCancellationRequested();
      if(Cursor.Position!=p||!w.Owns(dest)||Window.GetForegroundWindow()!=w.h)throw new Exception("Drag cancelled");
      p=new Point(p.X+(dest.X-p.X)/(21-i),p.Y+(dest.Y-p.Y)/(21-i));
      Cursor.Position=p;Thread.Sleep(12);
     }
    }
   }finally{mouse_event(right?16:4,0,0,0,UIntPtr.Zero);}
  }
 }
}

