using System;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Linq;
public class Speech {
 SpeechRecognitionEngine mic;
 SpeechSynthesizer speaker;
 public void Listen(bool wake,Action<string,bool> output){
  Off();
  var rec=SpeechRecognitionEngine.InstalledRecognizers().OrderByDescending(x=>x.Culture.Name=="en-US").FirstOrDefault();
  if(rec==null)throw new Exception("No offline Windows recognizer available");
  mic=new SpeechRecognitionEngine(rec);
  var source=mic;
  mic.LoadGrammar(new DictationGrammar());
  mic.SetInputToDefaultAudioDevice();
  mic.SpeechHypothesized+=(s,e)=>{if(source==mic)output(e.Result.Text,false);};
  mic.SpeechRecognized+=(s,e)=>{
   if(source!=mic||e.Result.Confidence<0.55)return;
   string text=e.Result.Text;
   if(wake&&!text.StartsWith("hey jarvis ",StringComparison.OrdinalIgnoreCase))return;
   output(text,true);
  };
  mic.RecognizeAsync(RecognizeMode.Multiple);
 }
 public void Say(string s){
  if(speaker==null)speaker=new SpeechSynthesizer();
  speaker.SpeakAsyncCancelAll();speaker.SpeakAsync(s);
 }
 public void Off(){
  var m=mic;mic=null;
  if(m!=null){m.RecognizeAsyncCancel();m.Dispose();}
  if(speaker!=null)speaker.SpeakAsyncCancelAll();
 }
}
