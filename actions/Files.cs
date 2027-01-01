using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading;
public static class Files {
 static Stack<Action> undo=new Stack<Action>();
 public static string Downloads=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");
 static string Code=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),@"AppData\Local\Programs\Microsoft VS Code\Code.exe");
 public static string Run(Step a,CancellationToken t,bool sandbox=false){
  a.Validate();t.ThrowIfCancellationRequested();Vault.Init();
  string p=Path.Combine(Vault.Desk,a.arg.Trim()),data="";
  switch(a.op){
   case "open":
    string exe=a.arg=="code"?Code:a.arg=="chrome"?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"Google\Chrome\Application\chrome.exe"):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),a.arg=="explorer"?"explorer.exe":@"System32\"+(a.arg=="calculator"?"calc":a.arg)+".exe");
    Process.Start(new ProcessStartInfo(exe){UseShellExecute=false});return "Launch requested • "+a.arg;
   case "search":Process.Start("https://www.google.com/search?q="+Uri.EscapeDataString(a.arg));return "Search opened in default browser";
   case "undo":if(undo.Count==0)throw new Exception("Nothing to undo in this session");undo.Peek()();undo.Pop();return "Reversed last file change";
   case "organize":
    Vault.Safe(Downloads);int count=0;
    foreach(string f in Directory.GetFiles(Downloads).Take(200)){
     t.ThrowIfCancellationRequested();string ext=Path.GetExtension(f).ToLowerInvariant();
     if(!new[]{".pdf",".docx",".txt",".jpg",".png",".csv",".xlsx"}.Contains(ext))continue;
     Vault.Safe(f);
     var dest=Path.Combine(Downloads,"Jarvis-"+ext.Substring(1));
     Directory.CreateDirectory(dest);Vault.Safe(dest);
     var target=Path.Combine(dest,Path.GetFileName(f));
     if(File.Exists(target))continue;
     string source=f;
     File.Move(f,target);undo.Push(()=>{Vault.Safe(Downloads);Vault.Safe(dest);Vault.Safe(target);File.Move(target,source);});
     count++;
    }
    return "Moved "+count+" files • undo one at a time";
   case "find":
    var hit=Directory.EnumerateFileSystemEntries(Vault.Desk).FirstOrDefault(x=>Path.GetFileName(x).IndexOf(a.arg,StringComparison.OrdinalIgnoreCase)>=0);
    if(hit==null)throw new IOException("No match in Workspace");
    if(!sandbox)Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),"/select,\""+hit+"\"");
    return hit;
   case "folder":case "project":
    if(Directory.Exists(p))throw new IOException("Name already in use");
    Directory.CreateDirectory(p);Vault.Safe(p);
    if(a.op=="folder"){undo.Push(()=>Directory.Delete(p,false));return p;}
    p=Path.Combine(p,"main.py");data="print('Hello from JARVIS')\r\n";break;
   case "note":p=Path.Combine(Vault.Desk,"Note-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff")+".txt");data=a.arg;break;
   case "sheet":p+=".csv";data="Subject,Hours\r\nPython,2\r\nDBMS,1\r\n";break;
   default:throw new Exception("Not a file tool");
  }
  using(var writer=new StreamWriter(new FileStream(p,FileMode.CreateNew,FileAccess.Write)))writer.Write(data);
  if(File.ReadAllText(p)!=data)throw new IOException("Verification failed");
  undo.Push(()=>{Vault.Safe(Path.GetDirectoryName(p));Vault.Safe(p);if(File.ReadAllText(p)!=data)throw new IOException("File edited. Undo blocked");File.Delete(p);});
  if(a.op=="project"&&!sandbox){t.ThrowIfCancellationRequested();Process.Start(Code,"\""+Path.GetDirectoryName(p)+"\"");}
  return p;
 }
}
