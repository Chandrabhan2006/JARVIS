using System;
using System.Linq;
using System.Text.RegularExpressions;
public static class Planner {
 public static Step[] Parse(string input){
  string s=Regex.Replace(input.Trim(),@"^(hey )?jarvis[ ,]+","",RegexOptions.IgnoreCase).TrimEnd('.');
    string low=s.ToLowerInvariant();
  if(Regex.IsMatch(low,@"^(click|right|double|move) #\d{1,2}$")){
   var fields=low.Split('#');return new[]{new Step{op=fields[0].Trim(),id=int.Parse(fields[1]),arg=""}};
  }
  if(low=="stop"||low=="stop what you're doing"||low=="ruk jao")return new Step[0];
  if(low=="describe"||low=="what can you see"||low=="undo")return new[]{Step.Make(low=="undo"?"undo":"describe")};
  if(Regex.IsMatch(low,@"^(organize downloads|mere downloads folder ko organize kar do|downloads organize karo)$"))return new[]{Step.Make("organize")};
  var m=Regex.Match(low,@"^(?:open |launch |खोलो )?(notepad|calculator|calc|vs code|visual studio code|code|explorer|file explorer|chrome)(?: kholo| खोलो)?$");
  if(m.Success){
   string a=m.Groups[1].Value.Replace("vs code","code").Replace("visual studio code","code").Replace("file explorer","explorer");
   return new[]{Step.Make("open",a=="calc"?"calculator":a)};
  }
  m=Regex.Match(s,@"^(?:open (?:vs code|code) and )?(?:create (?:a )?)?(?:python )?project(?: (?:named )?(.+))?$",RegexOptions.IgnoreCase);
  if(m.Success)return new[]{Step.Make("project",m.Groups[1].Success?m.Groups[1].Value:"PythonLab")};
  m=Regex.Match(s,@"^(?:create (?:a )?)?(note|folder|sheet|spreadsheet|find|search|type|key|click|double|right|drag|move|scroll) (.+)$",RegexOptions.IgnoreCase);
  if(m.Success)return new[]{Step.Make(m.Groups[1].Value.ToLowerInvariant().Replace("spreadsheet","sheet"),m.Groups[2].Value)};
  m=Regex.Match(s,@"^chrome kholo aur (.+) ke baare mein research karo$",RegexOptions.IgnoreCase);
  if(m.Success)return new[]{Step.Make("search",m.Groups[1].Value)};
  if(low.Contains(" then ")){
    var parts=Regex.Split(s," then ",RegexOptions.IgnoreCase);
    if(parts.Length>6)throw new Exception("Maximum six actions");
    var steps=parts.Select(Parse).ToArray();
    if(steps.All(x=>x!=null&&x.Length==1))return steps.SelectMany(x=>x).ToArray();
  }
  return null;
 }
}

