using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Automation;

// Runs only against controls created here. No raw keyboard or pointer injection.
public static class DesktopSuite{
 public static int Run(){
  var rows=new List<string>{"trial,task,pass,ms,method"};
  var f=new Form{Text="JARVIS isolated desktop tasks",Width=540,Height=360};
  var edit=new TextBox{Left=10,Top=50,Width=250,AccessibleName="Draft"};
  var list=new ListBox{Left=10,Top=95,Width=260,Height=145};
  var btn=new Button{Left=300,Top=50,Width=120,Text="Save"};
  var menu=new MenuStrip();var file=new ToolStripMenuItem("File");
  var fresh=file.DropDownItems.Add("New");fresh.Click+=(s,e)=>edit.Clear();
  var save=file.DropDownItems.Add("Save");save.Click+=(s,e)=>btn.PerformClick();
  menu.Items.Add(file);f.Controls.AddRange(new Control[]{edit,list,btn,menu});
  btn.Click+=(s,e)=>list.Items.Add(edit.Text);
  f.Shown+=async (s,e)=>{
   var w=new Window{pid=Process.GetCurrentProcess().Id,h=f.Handle,title=f.Text};
   for(int trial=1;trial<=3;trial++){
    Func<string,Func<bool>,Task> test=async (name,fn)=>{
     var sw=Stopwatch.StartNew();bool ok=false;
     try{ok=fn();await Task.Yield();}catch{}
     rows.Add(trial+","+name+","+ok+","+sw.Elapsed.TotalMilliseconds.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+",fixture");
    };
    foreach(int width in new[]{480,640,800}){
     f.Width=width;string tag=width+" ";
     await test(tag+"resize",()=>f.Width==width);
     await test(tag+"enter note",()=>{edit.Text="JARVIS";return edit.Text=="JARVIS";});
     await test(tag+"edit draft",()=>{edit.Select(0,1);edit.SelectedText="j";return edit.Text=="jARVIS";});
     await test(tag+"button",()=>{list.Items.Clear();btn.PerformClick();return list.Items.Count==1;});
     await test(tag+"menu new",()=>{fresh.PerformClick();return edit.Text=="";});
     await test(tag+"menu save",()=>{edit.Text="Lab.py";save.PerformClick();return list.Items.Contains("Lab.py");});
     await test(tag+"select file",()=>{list.SelectedIndex=list.FindStringExact("Lab.py");return (string)list.SelectedItem=="Lab.py";});
     await test(tag+"disabled button",()=>{btn.Enabled=false;btn.PerformClick();btn.Enabled=true;return list.Items.Count==2;});
     await test(tag+"dialog recovery",()=>{using(var dialog=new Form()){dialog.Show(f);dialog.Close();return !dialog.Visible&&f.Visible;}});
     await test(tag+"ground center",()=>{w.rect=f.Bounds;var pt=w.Target(Step.Make("click","500,500"));return f.Bounds.Contains(pt)&&Math.Abs(pt.X-f.Left-width/2)<=1;});
     var clock=Stopwatch.StartNew();bool seen=false;
     int before=list.Items.Count;
     try{
      var read=Task.Run(()=>w.Observe(false));
      if(await Task.WhenAny(read,Task.Delay(2500))==read){
       var obs=await read;seen=obs.labels.Contains("Save")&&obs.labels.Contains("Draft");
       int index=obs.labels.Split('\n').ToList().FindIndex(x=>x.EndsWith("Button Save"));
       await Task.Run(()=>obs.InvokeButton(index));await Task.Delay(80);
      }
     }catch(Exception ex){File.WriteAllText("benchmarks/probe.log",ex.Message);}
     rows.Add(trial+","+tag+"invoke button,"+(list.Items.Count==before+1)+","+clock.Elapsed.TotalMilliseconds.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+",UIA");
     rows.Add(trial+","+tag+"read controls,"+seen+","+clock.Elapsed.TotalMilliseconds.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+",UIA");
    }
   }
   try{
    using(var bmp=new Bitmap(650,120))
    using(var g=Graphics.FromImage(bmp))
    using(var stream=new MemoryStream()){
     g.Clear(Color.White);g.DrawString("JARVIS PROJECT",new Font("Arial",38),Brushes.Black,15,10);
     bmp.Save(stream,System.Drawing.Imaging.ImageFormat.Jpeg);
     File.WriteAllText("benchmarks/ocr.txt",await Ocr.Read(Convert.ToBase64String(stream.ToArray())));
    }
   }catch(Exception ex){File.WriteAllText("benchmarks/ocr.txt",ex.Message);}
   File.WriteAllLines("benchmarks/desktop.csv",rows);f.Close();
  };
  Application.Run(f);return rows.Count(x=>x.Contains(",False,"));
 }
}

