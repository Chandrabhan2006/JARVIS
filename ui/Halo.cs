using System;
using System.Drawing;
using System.Windows.Forms;
public class Halo:Form {
 protected override CreateParams CreateParams{get{var c=base.CreateParams;c.ExStyle|=0x080800A0;return c;}}
 protected override bool ShowWithoutActivation{get{return true;}}
 public Halo(Point p,string label){
  Text=label;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
  Bounds=new Rectangle(p.X-55,p.Y-55,320,115);ShowInTaskbar=false;TopMost=true;BackColor=TransparencyKey=Color.Magenta;
  var clock=new Timer{Interval=1800};clock.Tick+=(s,e)=>{clock.Dispose();Close();};clock.Start();
 }
 protected override void OnPaint(PaintEventArgs e){
  using(var pen=new Pen(Color.Cyan,3)){
   e.Graphics.DrawEllipse(pen,29,29,52,52);pen.EndCap=System.Drawing.Drawing2D.LineCap.ArrowAnchor;
   e.Graphics.DrawLine(pen,120,13,78,39);
   e.Graphics.FillRectangle(Brushes.Black,120,0,195,28);e.Graphics.DrawString(Text,Font,Brushes.Cyan,124,6);
  }
 }
}
