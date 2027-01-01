using System;
using System.Linq;
using System.Text.RegularExpressions;
public class Step {
 public string op {get;set;}
 public string arg {get;set;}
 public int id {get;set;}
 public override string ToString(){return op+" "+arg+(id>0?" #"+id:"");}
 public static Step Make(string op,string arg=""){return new Step{op=op,arg=arg};}
 public bool Desktop {get{return "click right double move drag type key scroll".Split().Contains(op);}}
 public void Validate(){
  arg=arg??"";
  if(arg.Length>1800 || arg.Any(char.IsControl) || id<0 || id>80) throw new Exception("Invalid argument");
  switch(op){
   case "open": if("notepad calculator code explorer chrome".Split().Contains(arg))return; break;
   case "project": case "sheet":case "folder":case "find":
    if(Regex.IsMatch(arg,@"^[a-zA-Z0-9_-][a-zA-Z0-9 _-]{0,54}$")&&!Regex.IsMatch(arg.Trim(),@"(?i)^(con|prn|aux|nul|com\d|lpt\d)$"))return;break;
   case "note":case "say":case "search":case "type": if(arg.Trim().Length>0)return;break;
   case "describe":case "undo":case "organize": if(arg=="")return;break;
   case "key":if("tab escape down up left right home end f6".Split().Contains(arg)||arg=="ctrl f")return;break;
   case "scroll":if(arg=="down"||arg=="up")return;break;
   case "click":case "right":case "double":case "move":case "drag":
    if(id>0 && op!="drag")return;
    if(id==0 && Regex.IsMatch(arg,op=="drag"?@"^\d{1,3},\d{1,3},\d{1,3},\d{1,3}$":@"^\d{1,3},\d{1,3}$"))return;
    break;
  }
  throw new Exception("Blocked unsupported action or argument");
 }
}
