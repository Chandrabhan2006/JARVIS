using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Windows.Automation;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
public class Window {
 [DllImport("user32")] public static extern bool SetProcessDpiAwarenessContext(IntPtr c);
 [DllImport("user32")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32")] public static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32")] static extern bool GetWindowRect(IntPtr h,out Box r);
 [DllImport("user32")] static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32")] static extern bool IsIconic(IntPtr h);
 [DllImport("user32")] static extern int GetWindowThreadProcessId(IntPtr h,out int pid);
 [DllImport("user32")] static extern IntPtr WindowFromPoint(Point p);
 [DllImport("user32")] static extern IntPtr GetAncestor(IntPtr h,int flags);
 [DllImport("user32")] static extern bool EnumWindows(Visitor f,IntPtr p);
 delegate bool Visitor(IntPtr h,IntPtr p);
 struct Box {public int l,t,r,b;}
 public IntPtr h;
 public int pid;
 public string title;
 public Rectangle rect;
 public string labels="",image="",hash="";
 public List<AutomationElement> nodes=new List<AutomationElement>(); public List<Rectangle> items=new List<Rectangle>();
 public override string ToString(){return title;}
 public static List<Window> List(){
  var list=new List<Window>();
  EnumWindows((w,p)=>{
   try{
    int id;GetWindowThreadProcessId(w,out id);
    if(!IsWindowVisible(w)||IsIconic(w))return true;
    var proc=Process.GetProcessById(id);
    if(proc.MainWindowHandle==w && Regex.IsMatch(proc.ProcessName,@"(?i)^(notepad|calculatorapp|calculator|chrome|msedge|firefox|code|explorer|mspaint|excel|winword|jarvisfixture)$"))
     list.Add(new Window{h=w,pid=id,title=proc.ProcessName+"  •  "+proc.MainWindowTitle});
   }catch{}
   return true;
  },IntPtr.Zero);
  return list;
 }
 public Rectangle Bounds(){
  int id;Box b;
  GetWindowThreadProcessId(h,out id);
  if(pid!=id||!IsWindowVisible(h)||IsIconic(h)||!GetWindowRect(h,out b))throw new Exception("Select a visible window again");
  return Rectangle.FromLTRB(b.l,b.t,b.r,b.b);
 }
 public bool Owns(Point pt){return rect.Contains(pt)&&GetAncestor(WindowFromPoint(pt),2)==h;}
 public Window Observe(bool pixels){
  var snap=(Window)MemberwiseClone();snap.rect=Bounds();snap.nodes=new List<AutomationElement>();snap.items=new List<Rectangle>();snap.labels="";
  var root=AutomationElement.FromHandle(h);
  var walk=TreeWalker.ControlViewWalker;
  var q=new Queue<AutomationElement>();q.Enqueue(root);
  int limit=180;
  while(q.Count>0&&limit>0&&snap.items.Count<80){
   var el=q.Dequeue();
   try{
    if(el.Current.IsPassword)continue;
    string name=el.Current.Name??"";
    var r=el.Current.BoundingRectangle;
    if(!r.IsEmpty && !el.Current.IsOffscreen && name.Length>0 && el!=root){
     var box=Rectangle.Intersect(snap.rect,new Rectangle((int)r.X,(int)r.Y,(int)r.Width,(int)r.Height));
     if(box.Width>1&&box.Height>1){
      snap.nodes.Add(el);snap.items.Add(box);
      snap.labels+="\n"+snap.items.Count+" "+el.Current.ControlType.ProgrammaticName.Replace("ControlType.","")+" "+name.Substring(0,Math.Min(name.Length,65));
     }
    }
    for(var x=walk.GetFirstChild(el);x!=null&&limit-->0;x=walk.GetNextSibling(x))q.Enqueue(x);
   }catch(ElementNotAvailableException){}
  }
  if(pixels)snap.Capture();
  return snap;
 }
 public bool InvokeButton(int id){
  if(id<1||id>nodes.Count)return false;
  var node=nodes[id-1];object pattern;
  if(node.Current.ControlType!=ControlType.Button||!node.Current.IsEnabled||node.Current.IsOffscreen||!node.TryGetCurrentPattern(InvokePattern.Pattern,out pattern))return false;
  ((InvokePattern)pattern).Invoke();return true;
 }
 public void Capture(){
  if(rect.Width<30||rect.Height<30||rect.Width*1L*rect.Height>18000000)throw new Exception("Resize target");
  using(var b=new Bitmap(rect.Width,rect.Height))
  using(var g=Graphics.FromImage(b)){
   g.CopyFromScreen(rect.Location,Point.Empty,rect.Size);
   int w=Math.Min(960,b.Width);
   using(var small=new Bitmap(b,w,Math.Max(1,b.Height*w/b.Width)))
   using(var ms=new MemoryStream()){
    small.Save(ms,ImageFormat.Jpeg);
    image=Convert.ToBase64String(ms.ToArray());
    hash=Convert.ToBase64String(System.Security.Cryptography.SHA256.Create().ComputeHash(ms.ToArray()));
   }
  }
 }
 public Point Target(Step a,bool end=false){
  if(a.id>0){
   if(a.id>items.Count)throw new Exception("No matching control");
   var b=items[a.id-1];return new Point(b.Left+b.Width/2,b.Top+b.Height/2);
  }
  if(a.op=="type"||a.op=="key"||a.op=="scroll")return new Point(rect.Left+rect.Width/2,rect.Top+rect.Height/2);
  var v=a.arg.Split(',').Select(int.Parse).ToArray();int i=end?2:0;
  return new Point(rect.Left+rect.Width*v[i]/1000,rect.Top+rect.Height*v[i+1]/1000);
 }
}

