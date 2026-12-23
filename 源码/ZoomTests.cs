using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace MiniPdf {
    internal static partial class SelfTest {
        static Bitmap ZoomCapture(PdfCanvas view){var image=new Bitmap(view.ClientSize.Width,view.ClientSize.Height);using(var graphics=Graphics.FromImage(image)){graphics.Clear(view.BackColor);typeof(PdfCanvas).GetMethod("OnPaint",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(view,new object[]{new PaintEventArgs(graphics,new Rectangle(Point.Empty,image.Size))});}return image;}
        static double BlueCoverage(Bitmap image,Rectangle page){
            var r=Rectangle.Intersect(new Rectangle(Point.Empty,image.Size),page);r.Inflate(-12,-12);int blue=0,count=0;
            for(int y=r.Top;y<r.Bottom;y+=5)for(int x=r.Left;x<r.Right;x+=5){var c=image.GetPixel(x,y);count++;if(c.B>100&&c.B>c.R*1.6&&c.B>c.G*1.3)blue++;}
            return count==0?0:(double)blue/count;
        }
        static void ZoomContinuity(string directory){
            string fixture=Path.Combine(directory,"zoom-fixture.pdf");
            using(var document=PdfDocument.New()){
                document.AddRectangle(new N.Rect(0,0,595.276f,841.89f),Color.Navy,1,Color.FromArgb(25,60,150));
                for(int y=70;y<800;y+=50)document.AddText("ZOOM CONTINUITY 123456789",40,y,18,"Helvetica",Color.White);
                document.Save(fixture);
            }
            using(var form=new MainWindow(null)){
                form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-20000,-20000);form.ShowInTaskbar=false;form.ClientSize=new Size(1080,760);
                form.LoadForTest(PdfDocument.Open(fixture,""));form.Show();Application.DoEvents();var view=form.CanvasForTest;
                form.ApplyZoom("80%");using(var warm=ZoomCapture(view)){}AwaitRaster(form);
                using(var image=ZoomCapture(view)){image.Save(Path.Combine(directory,"zoom-initial.png"),ImageFormat.Png);log.AppendLine("Initial blue coverage: "+BlueCoverage(image,view.PageRectangle));Assert(BlueCoverage(image,view.PageRectangle)>.8,"initial page raster is visible");}
                foreach(string zoom in new[]{"125%","95%","200%","450%","390%","115%"}){
                    int prior=view.PreviewFramesForTest;form.ApplyZoom(zoom);
                    // No message pump: completion callbacks cannot deliver the new
                    // resolution yet, so this captures the actual transitional frame.
                    using(var image=ZoomCapture(view)){
                        Assert(view.PreviewFramesForTest>prior&&BlueCoverage(image,view.PageRectangle)>.8,"first frame retains page content at "+zoom);
                        if(zoom=="125%")image.Save(Path.Combine(directory,"zoom-pending.png"),ImageFormat.Png);
                    }
                    AwaitRaster(form);
                    using(var image=ZoomCapture(view))Assert(BlueCoverage(image,view.PageRectangle)>.8,"completed raster stays visible at "+zoom);
                    Assert(view.CacheBytesForTest<=64L*1024*1024,"zoom cache stays within its 64 MiB budget at "+zoom);
                }
                for(int i=0;i<30;i++){form.ApplyZoom((100+i*3)+"%");using(var image=ZoomCapture(view))Assert(BlueCoverage(image,view.PageRectangle)>.8,"rapid zoom retains content "+i);}
                AwaitRaster(form);uint before=N.GetGuiResources(System.Diagnostics.Process.GetCurrentProcess().Handle,0);
                using(var image=ZoomCapture(view))image.Save(Path.Combine(directory,"zoom-sharp.png"),ImageFormat.Png);
                int previews=view.PreviewFramesForTest;using(var image=ZoomCapture(view)){}
                Assert(view.PreviewFramesForTest==previews,"ready full-resolution page bypasses scaled previews");
                // An edit is a new render epoch. Old pixels must never be reused
                // as a preview for an edited, reloaded or different document.
                form.Document.AddText("NEW EPOCH",80,400,30,"Helvetica",Color.Red);view.Rebuild(false);previews=view.PreviewFramesForTest;
                using(var image=ZoomCapture(view)){}Assert(view.PreviewFramesForTest==previews,"document edits discard all old preview pixels");
                AwaitRaster(form);Assert(N.GetGuiResources(System.Diagnostics.Process.GetCurrentProcess().Handle,0)<=before+20,"zoom transition graphics resources are released");
                form.Document.Save(fixture);form.Close();Application.DoEvents();
            }
            RenderPool.Shutdown();Assert(RenderPool.ProcessCount==0,"zoom cancellation leaves no owned render workers after shutdown");
        }
        [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint="SetScrollPos")]
        static extern int SetTestThumb(IntPtr handle, int bar, int value, bool redraw);
        static Color ScrollColor(int i) { return Color.FromArgb(30 + i * 9, 65, 155); }
        static void SettleScroll(PdfCanvas view)
        {
            // Offscreen windows don't always receive WM_PAINT. Render explicitly
            // until both the viewport and the background work have settled.
            PumpUntil(delegate {
                using (var image = ZoomCapture(view)) {}
                return view.PendingRendersForTest == 0;
            });
        }
        static bool CorrectScrollPixels(PdfCanvas view)
        {
            using (var image = ZoomCapture(view))
            {
                int checkedPages = 0;
                for (int i = 0; i < view.LayoutRectangles.Length; i++)
                {
                    var page = view.LayoutRectangles[i];
                    page.Offset(view.AutoScrollPosition);
                    page.Intersect(view.ClientRectangle);
                    if (page.Width < 24 || page.Height < 24) continue;
                    checkedPages++;
                    var expected = ScrollColor(i);
                    for (int y = page.Top + 8; y < page.Bottom - 8; y += 31)
                        for (int x = page.Left + 8; x < page.Right - 8; x += 37)
                        {
                            var c = image.GetPixel(x, y);
                            if (Math.Abs(c.R-expected.R) > 2 || Math.Abs(c.B-expected.B) > 2) return false;
                        }
                }
                return checkedPages > 0;
            }
        }
        static void DragViewport(PdfCanvas view, int dx, int dy)
        {
            var start = new Point(view.ClientSize.Width / 2, view.ClientSize.Height / 2);
            var end = new Point(start.X - dx, start.Y - dy);
            N.SendMessage(view.Handle, 0x207, new IntPtr(16), Position(start));
            N.SendMessage(view.Handle, 0x200, new IntPtr(16), Position(end));
            N.SendMessage(view.Handle, 0x208, IntPtr.Zero, Position(end));
        }
        static void TrackThumb(PdfCanvas view, int y)
        {
            SetTestThumb(view.VerticalBarForTest, 2, y, false);
            N.SendMessage(view.Handle, 0x115, new IntPtr(5), view.VerticalBarForTest);
        }
        static void ScrollContinuity(string directory)
        {
            string path = Path.Combine(directory, "scroll-fixture.pdf");
            using (var document = PdfDocument.New())
            {
                for (int i = 0; i < 18; i++)
                {
                    if (i > 0) document.InsertBlank();
                    var color = ScrollColor(i);
                    document.AddRectangle(new N.Rect(0,0,595.276f,841.89f), color, 1, color);
                }
                document.Save(path);
            }
            using (var form = new MainWindow(null))
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-20000, -20000);
                form.ShowInTaskbar = false;
                form.ClientSize = new Size(1080,760);
                form.LoadForTest(PdfDocument.Open(path,""));
                form.Show();
                var view = form.CanvasForTest;
                form.ApplyZoom("350%");
                form.Navigate(5);
                SettleScroll(view);
                var anchor = view.AutoScrollPosition;
                DragViewport(view, 0, 560);
                Assert(view.AutoScrollPosition.Y == anchor.Y-560 && CorrectScrollPixels(view),
                       "scroll: direct high zoom retains content under vertical hand drag");
                DragViewport(view, 680, 850);
                Assert(view.AutoScrollPosition.X == anchor.X-680 && CorrectScrollPixels(view),
                       "scroll: uncovered tiles in both axes use the correct page");
                SettleScroll(view);
                int preview = view.PreviewFramesForTest;
                Assert(CorrectScrollPixels(view) && view.PreviewFramesForTest == preview,
                       "scroll: settled tiles bypass previews");
                view.Fit = 1;
                view.Rebuild(true);
                SettleScroll(view);
                var layout = view.LayoutRectangles;
                TrackThumb(view, layout[4].Y);
                Assert(form.Document.Index == 4 && CorrectScrollPixels(view),
                       "scroll: reverse thumb movement shows the preceding page immediately");
                Assert(view.LayoutRectangles == layout, "scroll: same-size fit transition keeps layout and ongoing work");
                DragViewport(view, 0, layout[5].Y-layout[4].Y);
                Assert(form.Document.Index == 5 && CorrectScrollPixels(view),
                       "scroll: hand release synchronizes the page number with the viewport");
                SettleScroll(view);
                int last = layout.Length - 1;
                TrackThumb(view, layout[last].Y);
                Assert(CorrectScrollPixels(view), "scroll: cold thumb jump never clears the displayed page");
                TrackThumb(view, layout[5].Y);
                SettleScroll(view);
                Assert(form.Document.Index == 5 && CorrectScrollPixels(view),
                       "scroll: returning before delivery cancels a queued jump");
                for (int i = 0; i < 20; i++) TrackThumb(view, layout[9 + i % 8].Y);
                TrackThumb(view, layout[last].Y);
                SettleScroll(view);
                Assert(form.Document.Index == last && CorrectScrollPixels(view),
                       "scroll: rapid thumb changes finish on the last requested page");
                Assert(view.HitPage(new Point(view.ClientSize.Width/2,view.ClientSize.Height/2)) == last,
                       "scroll: final hit-test agrees with the displayed page");
                Assert(view.CacheBytesForTest <= 64L*1024*1024, "scroll: prefetch stays within 64 MiB");
                TrackThumb(view, layout[0].Y);
                form.Navigate(6);
                SettleScroll(view);
                Assert(form.Document.Index == 6 && CorrectScrollPixels(view),
                       "scroll: explicit navigation supersedes pending thumb work");
                form.Close();
                Application.DoEvents();
            }
        }
        internal static int RunZoom(string directory){
            logPath=Path.Combine(directory,"zoom-tests.txt");
            try{ZoomContinuity(directory);ScrollContinuity(directory);log.AppendLine("TOTAL: "+assertions+" zoom and scroll assertions, 0 failures");File.WriteAllText(logPath,log.ToString());return 0;}
            catch(Exception error){log.AppendLine(error.ToString());File.WriteAllText(logPath,log.ToString());return 1;}
        }
    }
}
