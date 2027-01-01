using System;
using System.Threading.Tasks;
using Windows.Media.Ocr;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;
public static class Ocr{
 static async Task<T> Wait<T>(Windows.Foundation.IAsyncOperation<T> op){for(int i=0;i<400 && op.Status==Windows.Foundation.AsyncStatus.Started;i++)await Task.Delay(15);return op.GetResults();} public static async Task<string> Read(string encoded){
  var engine=OcrEngine.TryCreateFromUserProfileLanguages();
  if(engine==null)throw new Exception("Install an offline OCR language");
  using(var stream=new InMemoryRandomAccessStream()){
   using(var writer=new DataWriter(stream)){writer.WriteBytes(Convert.FromBase64String(encoded));await Wait<uint>(writer.StoreAsync());writer.DetachStream();}
   stream.Seek(0);
   var decoder=await Wait<BitmapDecoder>(BitmapDecoder.CreateAsync(stream));
   using(var bmp=await Wait(decoder.GetSoftwareBitmapAsync()))return (await Wait(engine.RecognizeAsync(bmp))).Text;
  }
 }
}


