$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot '..')
Add-Type -AssemblyName System.Drawing
$bmp = New-Object Drawing.Bitmap 640,240
$g = [Drawing.Graphics]::FromImage($bmp)
$g.Clear([Drawing.Color]::White)
$g.DrawString("Export", (New-Object Drawing.Font "Arial",32), [Drawing.Brushes]::Black, 220,90)
$stream = New-Object IO.MemoryStream
$bmp.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
$img = [Convert]::ToBase64String($stream.ToArray())
$g.Dispose()
$bmp.Dispose()
$stream.Dispose()
$rows = foreach($model in "qwen3:1.7b","qwen3-vl:2b"){
 foreach($trial in 1..3){
  $msg=@{role="user";content='Output JSON {"op":"open","arg":"calculator"} to launch Calculator.'}
  if($model -like "*vl*"){$msg.images=@($img);$msg.content='Read the image. Return its one word as JSON property arg.'}
  $body=@{model=$model;messages=@($msg);format="json";think=$false;stream=$false;keep_alive="90s";options=@{temperature=0;num_ctx=3072}}|ConvertTo-Json -Depth 8
  $sw=[Diagnostics.Stopwatch]::StartNew()
  $r=Invoke-RestMethod -Method Post -Uri http://127.0.0.1:11434/api/chat -Body $body -ContentType application/json -MaximumRedirection 0
  $sw.Stop()
  $a=$r.message.content|ConvertFrom-Json
  $ok=if($model -like "*vl*"){$a.arg -eq "Export"}else{$a.op -eq "open" -and $a.arg -eq "calculator"}
  [pscustomobject]@{model=$model;trial=$trial;pass=$ok;ms=$sw.ElapsedMilliseconds;gpu=(& nvidia-smi --query-gpu=utilization.gpu,memory.used,temperature.gpu --format=csv,noheader)}
 }
}
$rows | Export-Csv benchmarks/models.csv -NoTypeInformation
$rows | Format-Table
