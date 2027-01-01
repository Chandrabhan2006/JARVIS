using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
public static class Bench{
 public static int Run(){
  var p=Process.GetCurrentProcess();var start=p.TotalProcessorTime;
  var rows=new List<string>{"trial,case,pass,ms"};
  int failed=0;var t=CancellationToken.None;
  for(int trial=1;trial<=3;trial++){
   Vault.Root=Path.Combine(Path.GetTempPath(),"JarvisTest-"+Guid.NewGuid());Vault.Init();
   Files.Downloads=Path.Combine(Vault.Root,"Downloads");Directory.CreateDirectory(Files.Downloads);
   Action<string,Func<bool>> test=(name,fn)=>{
    var sw=Stopwatch.StartNew();bool ok=false;
    try{ok=fn();}catch(Exception e){File.AppendAllText("benchmarks/errors.txt",name+e+"\n");}
    sw.Stop();if(!ok)failed++;
    rows.Add(trial+","+name+","+ok+","+sw.Elapsed.TotalMilliseconds.ToString("F4",System.Globalization.CultureInfo.InvariantCulture));
   };
   foreach(string line in new[]{"open notepad|open notepad","open calculator|open calculator","open VS Code|open code","open file explorer|open explorer","chrome kholo|open chrome","Jarvis, open VS Code and create a Python project.|project PythonLab","mere Downloads folder ko organize kar do|organize ","chrome kholo aur AI ke baare mein research karo|search AI","key tab|key tab","type hello|type hello","scroll down|scroll down","click 500,200|click 500,200","folder Notes|folder Notes","find Lab|find Lab","describe|describe ","create spreadsheet Time|sheet Time"}){
    var pair=line.Split('|');test("parse "+pair[0].Replace(","," "),()=>{var a=Planner.Parse(pair[0]).Single();a.Validate();return a.ToString()==pair[1];});
   }
   test("stop",()=>Planner.Parse("Hey Jarvis stop").Length==0);
   test("ambiguous",()=>Planner.Parse("open it")==null);
   test("sequence",()=>Planner.Parse("open code then open calculator").Length==2);
   foreach(var a in new[]{Step.Make("folder","..\\x"),Step.Make("sheet","NUL"),Step.Make("shell","cmd"),Step.Make("open","powershell"),Step.Make("type","x\n"),Step.Make("key","enter"),Step.Make("click","1000,1"),Step.Make("drag","1,2"),Step.Make("search","")}){
    test("reject "+a.op,()=>{try{a.Validate();return false;}catch{return true;}});
   }
   Func<string,string> run=s=>Files.Run(Planner.Parse(s).Single(),t,true);
   test("note",()=>File.ReadAllText(run("note नमस्ते"))=="नमस्ते");
   test("project",()=>File.ReadAllText(run("project Lab")).Contains("print("));
   test("find",()=>Directory.Exists(run("find Lab")));
   test("csv",()=>File.ReadAllLines(run("sheet Demo")).Length==3);
   test("collision",()=>{try{run("sheet Demo");return false;}catch(IOException){return true;}});
   test("recover new name",()=>File.Exists(run("sheet Demo2")));
   test("undo",()=>{run("undo");return !File.Exists(Path.Combine(Vault.Desk,"Demo2.csv"));});
   test("edit protection",()=>{var path=run("note old");File.WriteAllText(path,"changed");try{run("undo");return false;}catch(IOException){return File.ReadAllText(path)=="changed";}});
   test("organize",()=>{File.WriteAllText(Path.Combine(Files.Downloads,"a.pdf"),"x");run("organize downloads");return File.Exists(Path.Combine(Files.Downloads,@"Jarvis-pdf\a.pdf"));});
   test("restore",()=>{run("undo");return File.Exists(Path.Combine(Files.Downloads,"a.pdf"));});
   test("interrupt",()=>{try{Files.Run(Step.Make("folder","Abort"),new CancellationToken(true),true);return false;}catch(OperationCanceledException){return !Directory.Exists(Path.Combine(Vault.Desk,"Abort"));}});
   test("scale",()=>new Window{rect=new System.Drawing.Rectangle(-800,0,800,600)}.Target(Step.Make("click","500,500")).X==-400);
   test("scale wide",()=>new Window{rect=new System.Drawing.Rectangle(100,50,1920,900)}.Target(Step.Make("click","500,500")).Y==500);
   Directory.Delete(Vault.Root,true);
  }
  p.Refresh();File.WriteAllLines("benchmarks/results.csv",rows);
  File.WriteAllText("benchmarks/summary.txt","Checks "+(rows.Count-1)+" failed "+failed+" CPU ms "+(p.TotalProcessorTime-start).TotalMilliseconds+" peak working set bytes "+p.PeakWorkingSet64);
  return failed;
 }
}
