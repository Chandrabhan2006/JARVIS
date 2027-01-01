using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
public class Whisper {
 [DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern int mciSendString(string cmd,StringBuilder error,int length,IntPtr h);
 static void Audio(string s){int n=mciSendString(s,null,0,IntPtr.Zero);if(n!=0)throw new Exception("Audio device unavailable • MCI "+n);}
 string folder=Path.Combine(Vault.Root,"whisper");
 public bool Active;
 public bool Ready{get{return File.Exists(Path.Combine(folder,"whisper-cli.exe"))&&File.Exists(Path.Combine(folder,"ggml-base.bin"));}}
 public void Start(){
  try{
   Audio("open new type waveaudio alias jarvisrec");
   Audio("set jarvisrec time format milliseconds");
   Audio("set jarvisrec bitspersample 16 channels 1 samplespersec 16000 bytespersec 32000 alignment 2");
   Audio("record jarvisrec to 20000");Active=true;
  }catch{Cancel();throw;}
 }
 public void Cancel(){mciSendString("close jarvisrec",null,0,IntPtr.Zero);Active=false;}
 public async Task<string> Finish(CancellationToken token){
  var file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".wav");
  try{
   try{Audio("stop jarvisrec");Audio("save jarvisrec \""+file+"\"");}finally{Cancel();}
   var info=new ProcessStartInfo(Path.Combine(folder,"whisper-cli.exe"),"-m ggml-base.bin -f \""+file+"\" -l auto -nt -np -t 4"){
    UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=folder,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8};
   using(var proc=Process.Start(info)){
    var result=proc.StandardOutput.ReadToEndAsync();
    try{
     while(!proc.HasExited)await Task.Delay(100,token);
     if(proc.ExitCode!=0)throw new Exception("Whisper transcription failed");
     return (await result).Trim();
    }finally{if(!proc.HasExited){proc.Kill();proc.WaitForExit();}}
   }
  }finally{if(File.Exists(file))File.Delete(file);}
 }
}
