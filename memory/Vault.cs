using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
public static class Vault {
 public static string Root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"private");
 public static string Desk {get{return Path.Combine(Root,"Workspace");}}
 public static void Safe(string path){
  if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("Link blocked");
 }
 public static void Init(){
  Directory.CreateDirectory(Root);Safe(Root);Directory.CreateDirectory(Desk);Safe(Desk);
 }
 public static string Read(){
  var p=Path.Combine(Root,"memory.dat");
  return File.Exists(p)?Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(p),null,DataProtectionScope.CurrentUser)):"";
 }
 public static void Save(string data){
  var p=Path.Combine(Root,"memory.dat");
  if(data.Trim()==""){if(File.Exists(p))File.Delete(p);return;}
  if(System.Text.RegularExpressions.Regex.IsMatch(data,@"(?i)password|token|secret|api.?key|bearer |sk-"))throw new Exception("Keep secrets out of memory");
  File.WriteAllBytes(p,ProtectedData.Protect(Encoding.UTF8.GetBytes(data),null,DataProtectionScope.CurrentUser));
 }
 public static void Log(string op,string status){
  File.AppendAllText(Path.Combine(Root,"history.log"),DateTime.Now.ToString("s")+"  "+op+"  "+status+Environment.NewLine);
 }
}
